using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-12 TreeView facts for unrealized subtrees (F12-CMP-07/F12-CMP-08): a programmatic
/// BindableSelectedItem under collapsed parents expands its path and selects; a cascading
/// check applied while children are unrealized reaches them once they generate.
/// </summary>
public class TreeViewSelectionTests
{
    private sealed class Node
    {
        public Node(string name, params Node[] children)
        {
            Name = name;
            Children = children;
        }

        public string Name { get; }

        public Node[] Children { get; }

        public override string ToString() => Name;
    }

    private sealed class MutableNode
    {
        public MutableNode(string name)
        {
            Name = name;
        }

        public string Name { get; }

        public ObservableCollection<MutableNode> Children { get; } = [];

        public override string ToString() => Name;
    }



    private static CrystalTreeView Realize(CrystalTreeView tree)
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var host = new Border { Width = 900, Height = 600, Child = tree };
        host.Measure(new Size(900, 600));
        host.Arrange(new Rect(0, 0, 900, 600));
        tree.ApplyTemplate();
        if (tree.Template is null)
        {
            tree.SetResourceReference(FrameworkElement.StyleProperty, "Crystal." + tree.GetType().Name);
            tree.ApplyTemplate();
        }

        host.UpdateLayout();
        return tree;
    }

    private static CrystalTreeView NewTree(out Node root, out Node child, out Node leaf, bool checkboxes)
    {
        leaf = new Node("leaf");
        child = new Node("child", leaf);
        root = new Node("root", child, new Node("other"));

        var template = new DataTemplate(typeof(Node));
        var factory = new FrameworkElementFactory(typeof(TextBlock));
        factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(Node.Name)));
        template.VisualTree = factory;

        var style = new Style(typeof(TreeViewItem));
        style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
        style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(Node.Children))));
        if (checkboxes)
        {
            style.Setters.Add(new Setter(TreeViewItemAssist.IsCheckBoxVisibleProperty, true));
        }

        return new CrystalTreeView
        {
            ItemsSource = new[] { root },
            ItemContainerStyle = style,
        };
    }

    [Fact]
    public void BindableSelectedItem_selects_a_deep_item_under_collapsed_parents()
    {
        StaRunner.Run(() =>
        {
            var tree = NewTree(out var root, out var child, out var leaf, checkboxes: false);
            Realize(tree);

            tree.BindableSelectedItem = leaf;

            StaRunner.PumpUntil(
                () => ReferenceEquals(tree.SelectedItem, leaf),
                "the deep item becomes selected after its collapsed ancestors expand",
                () =>
                {
                    var rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem;
                    var childContainer = rootContainer?.ItemContainerGenerator.ContainerFromItem(child) as TreeViewItem;
                    return $"selected={tree.SelectedItem} bindable={tree.BindableSelectedItem} rootExpanded={rootContainer?.IsExpanded} rootHasItems={rootContainer?.HasItems} rootItems={rootContainer?.Items.Count} childExists={childContainer is not null} childExpanded={childContainer?.IsExpanded} rootGen={rootContainer?.ItemContainerGenerator.Status}";
                });
        });
    }

    [Fact]
    public void Cascading_check_reaches_children_generated_after_the_check()
    {
        StaRunner.Run(() =>
        {
            var tree = NewTree(out var root, out var child, out _, checkboxes: true);
            TreeViewAssist.SetIsCheckBoxCascading(tree, true);
            Realize(tree);

            TreeViewItem? rootContainer = null;
            StaRunner.PumpUntil(
                () => (rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem) is not null,
                "the root container is realized");

            TreeViewItemAssist.SetIsChecked(rootContainer!, true);
            rootContainer!.IsExpanded = true;

            StaRunner.PumpUntil(
                () => rootContainer.ItemContainerGenerator.ContainerFromItem(child) is TreeViewItem childContainer &&
                      TreeViewItemAssist.GetIsChecked(childContainer) == true,
                "the pending cascade reaches the child once its container generates");
        });
    }

    /// <summary>Round-20 F20-CMP-01/11: applying a deferred cascade when a container
    /// generates must not replay the check command per descendant, and clearing the
    /// pending state unsubscribes the generator handler (hooked flag reset).</summary>
    [Fact]
    public void Deferred_cascade_application_does_not_replay_the_check_command()
    {
        StaRunner.Run(() =>
        {
            var tree = NewTree(out var root, out var child, out _, checkboxes: true);
            TreeViewAssist.SetIsCheckBoxCascading(tree, true);
            var executions = 0;
            TreeViewAssist.SetCheckCommand(tree, new RelayCommand(_ => executions++));
            Realize(tree);

            TreeViewItem? rootContainer = null;
            StaRunner.PumpUntil(
                () => (rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem) is not null,
                "the root container is realized");

            TreeViewItemAssist.SetIsChecked(rootContainer!, true);
            Assert.Equal(1, executions);

            rootContainer!.IsExpanded = true;
            StaRunner.PumpUntil(
                () => rootContainer.ItemContainerGenerator.ContainerFromItem(child) is TreeViewItem childContainer &&
                      TreeViewItemAssist.GetIsChecked(childContainer) == true,
                "the pending cascade reaches the child once its container generates");
            Assert.Equal(1, executions);

            var hookedField = typeof(TreeViewItemAssist).GetField(
                "_cascadeHookedProperty", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(hookedField);
            var hookedProperty = (DependencyProperty)hookedField!.GetValue(null)!;
            Assert.False((bool)rootContainer.GetValue(hookedProperty));
        });
    }

    /// <summary>Round-20 F20-ARCH-02: a pending-selection retry queued before unload
    /// must not act or re-hook external sources after the tree unloads.</summary>
    [Fact]
    public void Pending_selection_retry_queued_before_unload_does_not_rehook_sources()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var absent = new MutableNode("absent");
            var root = new MutableNode("root");
            root.Children.Add(new MutableNode("child"));

            var template = new DataTemplate(typeof(MutableNode));
            var factory = new FrameworkElementFactory(typeof(TextBlock));
            factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(MutableNode.Name)));
            template.VisualTree = factory;
            var style = new Style(typeof(TreeViewItem));
            style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
            style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(MutableNode.Children))));

            var tree = new CrystalTreeView { ItemsSource = new[] { root }, ItemContainerStyle = style };
            var window = new Window { Content = tree, Width = 900, Height = 600 };
            var closed = false;
            window.Show();
            try
            {
                StaRunner.PumpUntil(
                    () => tree.ItemContainerGenerator.ContainerFromItem(root) is not null,
                    "the root container is realized");

                // An absent deep target: the first attempt expands the frontier and
                // queues a Background-priority retry instead of settling synchronously.
                tree.BindableSelectedItem = absent;
                window.Close();
                closed = true;

                void PumpBackground()
                {
                    var frame = new DispatcherFrame();
                    Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, () => frame.Continue = false);
                    Dispatcher.PushFrame(frame);
                    frame.Continue = true;
                }

                PumpBackground();
                PumpBackground();

                var hooksField = typeof(TreeViewAssist).GetField("_pendingRetryHooks", BindingFlags.NonPublic | BindingFlags.Static);
                Assert.NotNull(hooksField);
                var hooks = hooksField!.GetValue(null);
                var args = new object?[] { tree, null };
                var found = (bool)hooks!.GetType().GetMethod("TryGetValue")!.Invoke(hooks, args)!;
                Assert.False(found, "a queued retry after unload must not re-hook the pending-retry sources");
                Assert.Same(absent, tree.BindableSelectedItem);
            }
            finally
            {
                if (!closed)
                {
                    window.Close();
                }
            }
        });
    }

    /// <summary>Round-19 F19-CMP-05: a cascade in one tree must not silently drop a
    /// reentrant cascade in another tree (the guard is per-tree, not process-wide).</summary>
    [Fact]
    public void Cascade_in_one_tree_does_not_block_a_reentrant_cascade_in_another_tree()
    {
        StaRunner.Run(() =>
        {
            var treeA = NewTree(out var rootA, out var childA, out _, checkboxes: true);
            var treeB = NewTree(out var rootB, out var childB, out _, checkboxes: true);
            TreeViewAssist.SetIsCheckBoxCascading(treeA, true);
            TreeViewAssist.SetIsCheckBoxCascading(treeB, true);
            Realize(treeA);
            Realize(treeB);

            TreeViewItem? rootAContainer = null;
            TreeViewItem? rootBContainer = null;
            TreeViewItem? childAContainer = null;
            TreeViewItem? childBContainer = null;
            StaRunner.PumpUntil(
                () => (rootAContainer = treeA.ItemContainerGenerator.ContainerFromItem(rootA) as TreeViewItem) is not null,
                "tree A root container is realized");
            StaRunner.PumpUntil(
                () => (rootBContainer = treeB.ItemContainerGenerator.ContainerFromItem(rootB) as TreeViewItem) is not null,
                "tree B root container is realized");

            rootAContainer!.IsExpanded = true;
            rootBContainer!.IsExpanded = true;
            treeA.UpdateLayout();
            treeB.UpdateLayout();
            StaRunner.PumpUntil(
                () => (childAContainer = rootAContainer!.ItemContainerGenerator.ContainerFromItem(childA) as TreeViewItem) is not null,
                "tree A child container is realized",
                () => $"rootAExpanded={rootAContainer!.IsExpanded} rootAGen={rootAContainer.ItemContainerGenerator.Status} rootAItems={rootAContainer.Items.Count} childA={(rootAContainer.ItemContainerGenerator.ContainerFromItem(childA) is null ? "none" : "ok")} rootBExpanded={rootBContainer!.IsExpanded}");
            StaRunner.PumpUntil(
                () => (childBContainer = rootBContainer!.ItemContainerGenerator.ContainerFromItem(childB) as TreeViewItem) is not null,
                "tree B child container is realized");
            Assert.True(TreeViewItemAssist.GetIsChecked(childAContainer!) != true);
            Assert.True(TreeViewItemAssist.GetIsChecked(childBContainer!) != true);

            var fired = false;
            TreeViewAssist.AddItemCheckedChangedHandler(treeA, (_, _) =>
            {
                if (!fired)
                {
                    fired = true;
                    TreeViewItemAssist.SetIsChecked(rootBContainer!, true);
                }
            });

            TreeViewItemAssist.SetIsChecked(rootAContainer!, true);

            Assert.True(fired, "the tree A checked-changed handler ran during the cascade");
            Assert.True(TreeViewItemAssist.GetIsChecked(childAContainer!) == true, "tree A cascade checks its realized child");
            Assert.True(TreeViewItemAssist.GetIsChecked(childBContainer!) == true, "tree B reentrant cascade checks its realized child");
        });
    }

    /// <summary>Round-19 F19-PERF-01: an exhausted pending selection still picks
    /// up a deep late-arriving target after layout passes ran (the collection
    /// signal earns the fresh pass the layout signature skip defers).</summary>
    [Fact]
    public void Absent_pending_selection_resolves_deep_late_arrival_after_layout_passes()
    {
        StaRunner.Run(() =>
        {
            var leaf = new MutableNode("late-leaf");
            var mid = new MutableNode("mid");
            var root = new MutableNode("root");
            root.Children.Add(mid);

            var template = new DataTemplate(typeof(MutableNode));
            var factory = new FrameworkElementFactory(typeof(TextBlock));
            factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(MutableNode.Name)));
            template.VisualTree = factory;
            var style = new Style(typeof(TreeViewItem));
            style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
            style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(MutableNode.Children))));
            var tree = new CrystalTreeView { ItemsSource = new[] { root }, ItemContainerStyle = style };
            Realize(tree);

            tree.BindableSelectedItem = leaf;
            StaRunner.PumpBackgroundPasses(35);
            Assert.Null(tree.SelectedItem);

            mid.Children.Add(leaf);
            StaRunner.PumpUntil(
                () => ReferenceEquals(tree.SelectedItem, leaf),
                "the deep late-arriving item is selected after the exhausted layout passes");
        });
    }

    [Fact]
    public void Deep_selection_leaves_the_sibling_subtree_collapsed()
    {
        StaRunner.Run(() =>
        {
            var leaf = new Node("leaf");
            var branch = new Node("branch", leaf);
            var siblingLeaf = new Node("sibling-leaf");
            var sibling = new Node("sibling", siblingLeaf);
            var root = new Node("root", branch, sibling);

            var template = new DataTemplate(typeof(Node));
            var factory = new FrameworkElementFactory(typeof(TextBlock));
            factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(Node.Name)));
            template.VisualTree = factory;
            var style = new Style(typeof(TreeViewItem));
            style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
            style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(Node.Children))));
            var tree = new CrystalTreeView { ItemsSource = new[] { root }, ItemContainerStyle = style };
            Realize(tree);

            tree.BindableSelectedItem = leaf;
            StaRunner.PumpUntil(() => ReferenceEquals(tree.SelectedItem, leaf), "the deep item becomes selected");

            var rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem;
            Assert.True(rootContainer!.IsExpanded);
            var branchContainer = rootContainer.ItemContainerGenerator.ContainerFromItem(branch) as TreeViewItem;
            Assert.True(branchContainer!.IsExpanded);
            var siblingContainer = rootContainer.ItemContainerGenerator.ContainerFromItem(sibling) as TreeViewItem;
            Assert.NotNull(siblingContainer);
            Assert.False(siblingContainer!.IsExpanded);
        });
    }

    /// <summary>Round-14 F14-CMP-05: an absent target no longer overwrites the bound value
    /// at a fixed give-up; the pending selection stays armed until it is superseded, and
    /// clearing it restores the pre-attempt collapsed state.</summary>
    [Fact]
    public void Absent_bindable_target_stays_armed_and_restores_on_clear()
    {
        StaRunner.Run(() =>
        {
            var tree = NewTree(out var root, out _, out _, checkboxes: false);
            Realize(tree);

            TreeViewItem? rootContainer = null;
            StaRunner.PumpUntil(
                () => (rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem) is not null,
                "the root container is realized");

            var absent = new Node("absent");
            tree.BindableSelectedItem = absent;
            StaRunner.PumpBackgroundPasses(35);

            Assert.Same(absent, tree.BindableSelectedItem);
            Assert.Null(tree.SelectedItem);

            tree.BindableSelectedItem = null;
            StaRunner.PumpBackgroundPasses(2);
            Assert.False(rootContainer!.IsExpanded, "clearing the pending selection restores the pre-attempt collapsed state");
        });
    }

    /// <summary>Round-14 F14-CMP-05: a target added to the (observable) data after the old
    /// 25-pass give-up horizon is still selected, without the caller re-setting the bound value.</summary>
    [Fact]
    public void Late_arriving_bindable_target_is_selected_when_it_appears_in_the_data()
    {
        StaRunner.Run(() =>
        {
            var leaf = new MutableNode("late-leaf");
            var root = new MutableNode("root");

            var template = new DataTemplate(typeof(MutableNode));
            var factory = new FrameworkElementFactory(typeof(TextBlock));
            factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(MutableNode.Name)));
            template.VisualTree = factory;
            var style = new Style(typeof(TreeViewItem));
            style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
            style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(MutableNode.Children))));
            var tree = new CrystalTreeView { ItemsSource = new[] { root }, ItemContainerStyle = style };
            Realize(tree);

            tree.BindableSelectedItem = leaf;
            StaRunner.PumpBackgroundPasses(35);

            Assert.Same(leaf, tree.BindableSelectedItem);
            Assert.Null(tree.SelectedItem);

            root.Children.Add(leaf);

            StaRunner.PumpUntil(
                () => ReferenceEquals(tree.SelectedItem, leaf),
                "the armed pending selection picks up the late-arriving item without re-setting the bound value",
                () => $"bindable={tree.BindableSelectedItem} selected={tree.SelectedItem}");
        });
    }

    /// <summary>Round-17 F17-CMP-02: replacing ItemsSource while a pending selection is
    /// armed (frontier already exhausted) earns a fresh frontier pass over the new
    /// source, like a collection change does, without re-setting the bound value.
    /// The tree is shown: generation after the swap is driven by render layout,
    /// as in a real consumer window.</summary>
    [Fact]
    public void Replaced_items_source_earns_fresh_pass_for_armed_target()
    {
        StaRunner.Run(() =>
        {
            var leaf = new MutableNode("late-leaf");
            var mid = new MutableNode("mid");
            mid.Children.Add(leaf);
            var root1 = new MutableNode("root1");
            var root2 = new MutableNode("root2");
            root2.Children.Add(mid);

            var template = new DataTemplate(typeof(MutableNode));
            var factory = new FrameworkElementFactory(typeof(TextBlock));
            factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(MutableNode.Name)));
            template.VisualTree = factory;
            var style = new Style(typeof(TreeViewItem));
            style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
            style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(MutableNode.Children))));
            var tree = new CrystalTreeView { ItemsSource = new[] { root1 }, ItemContainerStyle = style };
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var window = new Window { Content = tree, Width = 900, Height = 600 };
            try
            {
                window.Show();
                window.Activate();
                StaRunner.PumpUntil(() => tree.IsVisible, "the tree is visible in the shown window");

                tree.BindableSelectedItem = leaf;
                StaRunner.PumpBackgroundPasses(35);

                Assert.Same(leaf, tree.BindableSelectedItem);
                Assert.Null(tree.SelectedItem);
                Assert.True(PendingFrontierExhausted(tree), "frontier exhausted against the first source");

                tree.ItemsSource = new[] { root2 };

                StaRunner.PumpUntil(
                    () => ReferenceEquals(tree.SelectedItem, leaf),
                    "the armed pending selection expands the replacement source's frontier without re-setting the bound value",
                    () => $"bindable={tree.BindableSelectedItem} selected={tree.SelectedItem} exhausted={PendingFrontierExhausted(tree)}");
            }
            finally
            {
                window.Close();
            }
        });
    }


    private static bool PendingFrontierExhausted(TreeView tree)
    {
        var field = typeof(TreeViewAssist).GetField("_pendingFrontierExhaustedProperty", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(field);
        var property = (DependencyProperty)field!.GetValue(null)!;
        return (bool)tree.GetValue(property);
    }

    /// <summary>Round-18 F18-CMP-06: consuming the fresh-pass signal for a replaced
    /// ItemsSource unsubscribes the detached old source from the retry hook, so a
    /// later change on the old collection cannot churn against the new source; the
    /// replacement source stays subscribed and still earns the selection.</summary>
    [Fact]
    public void Replaced_items_source_unsubscribes_the_detached_source_from_the_retry_hook()
    {
        StaRunner.Run(() =>
        {
            var leaf = new MutableNode("late-leaf");
            var mid = new MutableNode("mid");
            mid.Children.Add(leaf);
            var root1 = new MutableNode("root1");
            var root2 = new MutableNode("root2");

            var firstSource = new System.Collections.ObjectModel.ObservableCollection<MutableNode> { root1 };
            var secondSource = new System.Collections.ObjectModel.ObservableCollection<MutableNode> { root2 };

            var template = new DataTemplate(typeof(MutableNode));
            var factory = new FrameworkElementFactory(typeof(TextBlock));
            factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(MutableNode.Name)));
            template.VisualTree = factory;
            var style = new Style(typeof(TreeViewItem));
            style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
            style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(MutableNode.Children))));
            var tree = new CrystalTreeView { ItemsSource = firstSource, ItemContainerStyle = style };
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var window = new Window { Content = tree, Width = 900, Height = 600 };
            try
            {
                window.Show();
                window.Activate();
                StaRunner.PumpUntil(() => tree.IsVisible, "the tree is visible in the shown window");

                tree.BindableSelectedItem = leaf;
                StaRunner.PumpBackgroundPasses(35);

                Assert.Same(leaf, tree.BindableSelectedItem);
                Assert.Null(tree.SelectedItem);
                Assert.True(PendingFrontierExhausted(tree), "frontier exhausted against the first source");
                Assert.Contains(firstSource, PendingRetryHookSources(tree));

                tree.ItemsSource = secondSource;

                // The fresh-pass signal is consumed against the replacement source
                // while the target stays unreachable, so the hook stays armed and
                // its subscription set is inspectable: the detached first source
                // must be gone, the replacement must be present.
                StaRunner.PumpUntil(
                    () => PendingRetryHookSources(tree).Contains(secondSource) && !PendingRetryHookSources(tree).Contains(firstSource),
                    "the fresh pass prunes the detached source and subscribes the replacement");

                // A change on the detached old source must not select anything.
                firstSource.Add(new MutableNode("stale-root"));
                StaRunner.PumpBackgroundPasses(10);
                Assert.Null(tree.SelectedItem);

                // The replacement source is still subscribed: adding the path there
                // earns the selection without re-setting the bound value.
                root2.Children.Add(mid);
                StaRunner.PumpUntil(
                    () => ReferenceEquals(tree.SelectedItem, leaf),
                    "the armed pending selection picks up the late-arriving item from the replacement source",
                    () => $"bindable={tree.BindableSelectedItem} selected={tree.SelectedItem} exhausted={PendingFrontierExhausted(tree)}");
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static object PendingRetryHook(TreeView tree)
    {
        // _pendingRetryHooks is a ConditionalWeakTable (not an IDictionary): read it
        // back through its TryGetValue method via reflection.
        var field = typeof(TreeViewAssist).GetField("_pendingRetryHooks", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(field);
        var hooks = field!.GetValue(null)!;
        Assert.NotNull(hooks);
        var tryGet = hooks.GetType().GetMethod("TryGetValue");
        Assert.NotNull(tryGet);
        var args = new object?[] { tree, null };
        var found = (bool)tryGet!.Invoke(hooks, args)!;
        Assert.True(found, "an armed pending selection must hold a retry hook");
        return args[1]!;
    }

    private static System.Collections.Generic.List<System.Collections.Specialized.INotifyCollectionChanged> PendingRetryHookSources(TreeView tree)
    {
        var hook = PendingRetryHook(tree);
        var property = hook.GetType().GetProperty("Sources");
        Assert.NotNull(property);
        return (System.Collections.Generic.List<System.Collections.Specialized.INotifyCollectionChanged>)property!.GetValue(hook)!;
    }

    /// <summary>Round-14 F14-CMP-06: a TreeViewItem realized in another tree must not be
    /// selected through this tree's BindableSelectedItem (no cross-tree contamination).</summary>
    [Fact]
    public void Foreign_treeviewitem_target_is_ignored_without_selecting_in_either_tree()
    {
        StaRunner.Run(() =>
        {
            var treeA = NewTree(out _, out _, out _, checkboxes: false);
            Realize(treeA);
            var treeB = NewTree(out var rootB, out _, out _, checkboxes: false);
            Realize(treeB);

            TreeViewItem? foreign = null;
            StaRunner.PumpUntil(
                () => (foreign = treeB.ItemContainerGenerator.ContainerFromItem(rootB) as TreeViewItem) is not null,
                "the foreign container is realized in tree B");

            treeA.BindableSelectedItem = foreign;
            StaRunner.PumpBackgroundPasses(5);

            Assert.Null(treeA.SelectedItem);
            Assert.Null(treeB.SelectedItem);
            Assert.False(foreign!.IsSelected);
        });
    }
}
