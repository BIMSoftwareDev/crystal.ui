using System;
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

    private static void PumpUntil(Func<bool> condition, string because, Func<string>? state = null)
    {
        var frame = new DispatcherFrame();
        for (var i = 0; i < 250 && !condition(); i++)
        {
            Dispatcher.CurrentDispatcher.BeginInvoke(
                DispatcherPriority.Background,
                () => frame.Continue = false);
            Dispatcher.PushFrame(frame);
            frame.Continue = true;
        }

        Assert.True(condition(), state is null ? because : $"{because} [{state()}]");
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

            PumpUntil(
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
            PumpUntil(
                () => (rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem) is not null,
                "the root container is realized");

            TreeViewItemAssist.SetIsChecked(rootContainer!, true);
            rootContainer!.IsExpanded = true;

            PumpUntil(
                () => rootContainer.ItemContainerGenerator.ContainerFromItem(child) is TreeViewItem childContainer &&
                      TreeViewItemAssist.GetIsChecked(childContainer) == true,
                "the pending cascade reaches the child once its container generates");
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
            PumpUntil(() => ReferenceEquals(tree.SelectedItem, leaf), "the deep item becomes selected");

            var rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem;
            Assert.True(rootContainer!.IsExpanded);
            var branchContainer = rootContainer.ItemContainerGenerator.ContainerFromItem(branch) as TreeViewItem;
            Assert.True(branchContainer!.IsExpanded);
            var siblingContainer = rootContainer.ItemContainerGenerator.ContainerFromItem(sibling) as TreeViewItem;
            Assert.NotNull(siblingContainer);
            Assert.False(siblingContainer!.IsExpanded);
        });
    }

    [Fact]
    public void Absent_bindable_target_rolls_back_and_restores_collapsed_state()
    {
        StaRunner.Run(() =>
        {
            var tree = NewTree(out var root, out _, out _, checkboxes: false);
            Realize(tree);

            tree.BindableSelectedItem = new Node("absent");
            PumpUntil(
                () => tree.BindableSelectedItem is null,
                "the give-up path rolls the bound value back to the actual (empty) selection",
                () => $"bindable={tree.BindableSelectedItem} selected={tree.SelectedItem}");

            Assert.Null(tree.SelectedItem);
            var rootContainer = tree.ItemContainerGenerator.ContainerFromItem(root) as TreeViewItem;
            Assert.NotNull(rootContainer);
            Assert.False(rootContainer!.IsExpanded);
        });
    }
}
