using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Visual variant of node selection for <see cref="TreeView"/>.
    /// </summary>
    public enum CrystalTreeVariant
    {
        /// <summary>Neutral background of the selected row + left accent indicator (GitHub Primer).</summary>
        Subtle = 0,

        /// <summary>Accent background and text of the selected row (Material / shadcn Accent).</summary>
        Accent = 1
    }

    /// <summary>
    /// Size scale of tree rows.
    /// </summary>
    public enum CrystalTreeSize
    {
        /// <summary>Small row size.</summary>
        Sm = 0,
        /// <summary>Default row size.</summary>
        Md = 1,
        /// <summary>Large row size.</summary>
        Lg = 2
    }

    /// <summary>
    /// Display mode of the right action slot (<see cref="TreeViewItemAssist.TrailingContentProperty"/>).
    /// </summary>
    public enum TreeTrailingContentDisplay
    {
        /// <summary>The slot is always visible.</summary>
        Always = 0,

        /// <summary>The slot is visible on row hover or on the selected node.</summary>
        HoverOrSelected = 1,

        /// <summary>The slot is visible only on mouse hover over the row.</summary>
        HoverOnly = 2
    }

    /// <summary>
    /// Arguments of the event raised when a tree node's checkbox state changes.
    /// </summary>
    public sealed class TreeViewItemCheckedChangedEventArgs(
        RoutedEvent routedEvent,
        object source,
        TreeViewItem treeViewItem,
        object? item,
        bool? isChecked)
        : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>Gets the tree item whose check state changed.</summary>
        public TreeViewItem TreeViewItem { get; } = treeViewItem ?? throw new ArgumentNullException(nameof(treeViewItem));

        /// <summary>Gets the data item of that tree item.</summary>
        public object? Item { get; } = item;

        /// <summary>Gets the new check state of the item; <c>null</c> when the state is indeterminate.</summary>
        public bool? IsChecked { get; } = isChecked;
    }

    /// <summary>
    /// Attached properties, routed events and handlers at the <see cref="TreeView"/> level.
    /// </summary>
    public static partial class TreeViewAssist
    {
        internal const string HeaderRowPartName = "PART_HeaderRow";

        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;

            internal static object? BoxNullable(bool? value) => value.HasValue ? (value.Value ? TrueBox : FalseBox) : null;
        }

        // Round-19 F19-CMP-05: the cascade guard is per TreeView (keyed weakly),
        // not process-wide: a cascade running in one tree must not silently drop
        // a reentrant cascade or check command in another tree on this thread.
        private sealed class CascadeGuardState
        {
            public bool IsCascading { get; set; }
        }

        private static readonly ConditionalWeakTable<TreeView, CascadeGuardState> _cascadeGuards = new();

        private static readonly CascadeGuardState _detachedCascadeGuard = new();

        private static CascadeGuardState GetCascadeGuard(TreeView? treeView)
            => treeView is null
                ? _detachedCascadeGuard
                : _cascadeGuards.GetValue(treeView, static _ => new CascadeGuardState());

        [ThreadStatic]
        private static bool _isBringingHeaderIntoView;

        static TreeViewAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.MouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnTreeViewItemMouseLeftButtonDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.PreviewMouseRightButtonDownEvent,
                new MouseButtonEventHandler(OnTreeViewItemPreviewMouseRightButtonDown),
                handledEventsToo: false);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.PreviewMouseDownEvent,
                new MouseButtonEventHandler(OnTreeViewItemPreviewMouseDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnTreeViewItemGotKeyboardFocus),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.LostKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnTreeViewItemLostKeyboardFocus),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                UIElement.KeyDownEvent,
                new KeyEventHandler(OnTreeViewItemKeyDown),
                handledEventsToo: false);

            EventManager.RegisterClassHandler(
                typeof(TreeViewItem),
                FrameworkElement.RequestBringIntoViewEvent,
                new RequestBringIntoViewEventHandler(OnTreeViewItemRequestBringIntoView),
                handledEventsToo: false);
        }

        #region Routed Events (ItemCheckedChanged)

        /// <summary>The routed event raised when the check state of a tree item changes.</summary>
        public static readonly RoutedEvent ItemCheckedChangedEvent =
            EventManager.RegisterRoutedEvent(
                "ItemCheckedChanged",
                RoutingStrategy.Bubble,
                typeof(EventHandler<TreeViewItemCheckedChangedEventArgs>),
                typeof(TreeViewAssist));

        /// <summary>Adds a handler for the item checked changed event to the specified element.</summary>
        /// <param name="element">The element the handler is attached to.</param>
        /// <param name="handler">The handler to add for the item checked changed event.</param>
        public static void AddItemCheckedChangedHandler(DependencyObject element, EventHandler<TreeViewItemCheckedChangedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.AddHandler(ItemCheckedChangedEvent, handler);
        }

        /// <summary>Removes a handler for the item checked changed event from the specified element.</summary>
        /// <param name="element">The element the handler is detached from.</param>
        /// <param name="handler">The handler to remove for the item checked changed event.</param>
        public static void RemoveItemCheckedChangedHandler(DependencyObject element, EventHandler<TreeViewItemCheckedChangedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.RemoveHandler(ItemCheckedChangedEvent, handler);
        }

        #endregion Routed Events (ItemCheckedChanged)


        #region Interaction, Animation & MVVM SelectedItem

        /// <summary>Identifies the attached property that says whether expanding and collapsing a node is animated. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty IsExpandAnimationEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsExpandAnimationEnabled",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether expanding and collapsing a node is animated.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsExpandAnimationEnabled(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsExpandAnimationEnabledProperty);
        }

        /// <summary>Sets whether expanding and collapsing a node is animated.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsExpandAnimationEnabled(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsExpandAnimationEnabledProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that says whether a click on the row expands or collapses the node. The default is <c>false</c>, so only the chevron toggles.</summary>
        public static readonly DependencyProperty ExpandOnClickProperty =
            DependencyProperty.RegisterAttached(
                "ExpandOnClick",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets whether a click on the row expands or collapses the node.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetExpandOnClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ExpandOnClickProperty);
        }

        /// <summary>Sets whether a click on the row expands or collapses the node.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetExpandOnClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ExpandOnClickProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that says whether a right click selects the row before its context menu opens. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty SelectOnRightClickProperty =
            DependencyProperty.RegisterAttached(
                "SelectOnRightClick",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether a right click selects the row before its context menu opens.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetSelectOnRightClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(SelectOnRightClickProperty);
        }

        /// <summary>Sets whether a right click selects the row before its context menu opens.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectOnRightClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectOnRightClickProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that says whether the horizontal scroll into view of a row is suppressed. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty SuppressHorizontalAutoScrollProperty =
            DependencyProperty.RegisterAttached(
                "SuppressHorizontalAutoScroll",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the horizontal scroll into view of a row is suppressed.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetSuppressHorizontalAutoScroll(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(SuppressHorizontalAutoScrollProperty);
        }

        /// <summary>Sets whether the horizontal scroll into view of a row is suppressed.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSuppressHorizontalAutoScroll(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SuppressHorizontalAutoScrollProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyProperty _isSelectionHookedProperty =
            DependencyProperty.RegisterAttached(
                "IsSelectionHooked",
                typeof(bool),
                typeof(TreeViewAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        private static readonly DependencyProperty _isSyncingSelectionProperty =
            DependencyProperty.RegisterAttached(
                "IsSyncingSelection",
                typeof(bool),
                typeof(TreeViewAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        private static readonly DependencyProperty _pendingSelectedItemProperty =
            DependencyProperty.RegisterAttached(
                "PendingBindableSelectedItem",
                typeof(object),
                typeof(TreeViewAssist),
                new PropertyMetadata(null));

        private static readonly DependencyProperty _pendingSelectionAttemptsProperty =
            DependencyProperty.RegisterAttached(
                "PendingBindableSelectionAttempts",
                typeof(int),
                typeof(TreeViewAssist),
                new PropertyMetadata(0));

        // Expanded state of every realized container when a pending programmatic selection
        // starts (round-13 F13-CMP-03): ending the attempt restores it (see
        // RestoreExpansionSnapshot) so unrelated branches do not stay unfolded.
        private static readonly DependencyProperty _pendingExpansionSnapshotProperty =
            DependencyProperty.RegisterAttached(
                "PendingExpansionSnapshot",
                typeof(object),
                typeof(TreeViewAssist),
                new PropertyMetadata(null));

        // Frontier already exhausted for the current data state (round-16
        // F16-CMP-05 loop fix): while set, retries must not re-expand the frontier —
        // the restore collapse would retrigger LayoutUpdated retries forever and
        // the tree would never settle. Collection/generator signals clear it.
        private static readonly DependencyProperty _pendingFrontierExhaustedProperty =
            DependencyProperty.RegisterAttached(
                "PendingFrontierExhausted",
                typeof(bool),
                typeof(TreeViewAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        private static readonly DependencyProperty _pendingRetryHookedProperty =
            DependencyProperty.RegisterAttached(
                "PendingSelectionRetryHooked",
                typeof(bool),
                typeof(TreeViewAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        private static readonly DependencyProperty _isApplyingPendingProperty =
            DependencyProperty.RegisterAttached(
                "IsApplyingPendingSelection",
                typeof(bool),
                typeof(TreeViewAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        private static readonly ConditionalWeakTable<TreeView, PendingRetryHook> _pendingRetryHooks = new();

        /// <summary>
        /// Two-way binding of the selected item for the standard <see cref="TreeView"/>.
        /// Data-item matching is equality-based (first equal container wins), consistent with
        /// <see cref="TreeView.SelectedItem"/>. A <see cref="TreeViewItem"/> target must belong
        /// to this tree; a foreign container is traced and ignored (round-14 F14-CMP-06). A
        /// target that is not in the tree yet stays pending and is selected when it arrives
        /// (round-14 F14-CMP-05).
        /// </summary>
        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.RegisterAttached(
                "SelectedItem",
                typeof(object),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnBindableSelectedItemChanged));

        /// <summary>Gets the selected item of the tree view kept in sync with the selection of its rows.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetSelectedItem(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(SelectedItemProperty);
        }

        /// <summary>Sets the selected item of the tree view and selects the row of that item.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectedItem(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedItemProperty, value);
        }

        private static void OnBindableSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TreeView treeView)
                return;

            EnsureSelectionHooked(treeView);

            if ((bool)treeView.GetValue(_isSyncingSelectionProperty))
                return;

            SelectItemInTree(treeView, e.NewValue);
        }

        internal static void EnsureSelectionHooked(TreeView treeView)
        {
            if ((bool)treeView.GetValue(_isSelectionHookedProperty))
                return;

            treeView.SetValue(_isSelectionHookedProperty, BooleanBoxes.TrueBox);
            treeView.SelectedItemChanged += OnTreeViewSelectedItemChanged;
        }

        private static void OnTreeViewSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (sender is not TreeView treeView || (bool)treeView.GetValue(_isSyncingSelectionProperty))
                return;

            // A user selection supersedes a pending programmatic one (round-12 F12-CMP-07).
            if (treeView.GetValue(_pendingSelectedItemProperty) is { } pending && !Equals(pending, e.NewValue))
            {
                ClearPendingSelection(treeView);
            }

            try
            {
                treeView.SetValue(_isSyncingSelectionProperty, BooleanBoxes.TrueBox);
                treeView.SetCurrentValue(SelectedItemProperty, e.NewValue);
            }
            finally
            {
                treeView.SetValue(_isSyncingSelectionProperty, BooleanBoxes.FalseBox);
            }
        }

        internal static void SelectItemInTree(TreeView treeView, object? targetItem)
        {
            if (Equals(treeView.SelectedItem, targetItem))
            {
                ClearPendingSelection(treeView);
                return;
            }

            if (targetItem is null)
            {
                ClearTreeSelection(treeView);
                ClearPendingSelection(treeView);
                return;
            }

            if (targetItem is TreeViewItem directContainer)
            {
                // A container from another tree (or a bare container) must not be selected
                // here: it would set its own IsSelected while this tree's SelectedItem stays
                // unchanged, desyncing BindableSelectedItem (round-14 F14-CMP-06).
                if (!IsContainerOfTree(directContainer, treeView))
                {
                    System.Diagnostics.Trace.TraceWarning("Crystal.UI: BindableSelectedItem was given a TreeViewItem that does not belong to this tree; the selection is unchanged.");
                    return;
                }

                for (var ancestor = FindParentTreeViewItem(directContainer); ancestor is not null; ancestor = FindParentTreeViewItem(ancestor))
                {
                    ancestor.SetCurrentValue(TreeViewItem.IsExpandedProperty, BooleanBoxes.TrueBox);
                }

                directContainer.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.TrueBox);
                ClearPendingSelection(treeView);
                return;
            }

            // Pending selection (round-12 F12-CMP-07, round-14 F14-CMP-05): the target may sit
            // under collapsed or not-yet-generated containers, where ContainerFromItem cannot
            // reach it, or may not be in the data yet at all. Remember the target, expand its
            // ancestor path (generating frontier levels only while the path is not yet
            // visible); while it remains unreachable the attempt stays armed and the bound
            // value is not overwritten, retrying on the next layout pass, which
            // late-arriving data necessarily produces.
            // A new target supersedes an in-flight pending attempt: undo the previous
            // attempt's expansions before snapshotting for this one (round-13 F13-CMP-03).
            if (treeView.GetValue(_pendingSelectedItemProperty) is not null)
            {
                ClearPendingSelection(treeView);
            }

            treeView.SetValue(_pendingSelectedItemProperty, targetItem);
            treeView.SetValue(_pendingSelectionAttemptsProperty, 0);
            treeView.SetValue(_pendingFrontierExhaustedProperty, BooleanBoxes.FalseBox);
            CaptureExpansionSnapshot(treeView);
            TryApplyPendingSelection(treeView);
        }

        internal static void ClearPendingSelection(TreeView treeView)
        {
            UnhookPendingRetry(treeView);

            // Undo the pending attempt's expansions (round-13 F13-CMP-03): every realized
            // container returns to its snapshot state except the ancestors of the item that
            // is actually selected now (the pending target on success, a user selection on
            // supersede, the previous selection on give-up), which must stay expanded.
            RestoreExpansionSnapshot(treeView);
            treeView.SetValue(_pendingSelectedItemProperty, null);
            treeView.SetValue(_pendingSelectionAttemptsProperty, 0);
            treeView.SetValue(_pendingFrontierExhaustedProperty, BooleanBoxes.FalseBox);
        }

        private static void CaptureExpansionSnapshot(TreeView treeView)
        {
            var snapshot = new Dictionary<TreeViewItem, bool>();
            foreach (var container in EnumerateRealizedContainers(treeView))
            {
                snapshot[container] = container.IsExpanded;
            }

            treeView.SetValue(_pendingExpansionSnapshotProperty, snapshot);
        }

        private static void RestoreExpansionSnapshot(TreeView treeView, bool clearSnapshot = true)
        {
            if (treeView.GetValue(_pendingExpansionSnapshotProperty) is not Dictionary<TreeViewItem, bool> snapshot)
            {
                return;
            }

            if (clearSnapshot)
            {
                treeView.SetValue(_pendingExpansionSnapshotProperty, null);
            }

            var keepExpanded = new HashSet<TreeViewItem>();
            if (treeView.SelectedItem is not null &&
                FindGeneratedContainer(treeView, treeView.SelectedItem) is { } selectedContainer)
            {
                for (var ancestor = selectedContainer; ancestor is not null; ancestor = FindParentTreeViewItem(ancestor))
                {
                    keepExpanded.Add(ancestor);
                }
            }

            foreach (var container in EnumerateRealizedContainers(treeView))
            {
                if (keepExpanded.Contains(container))
                {
                    continue;
                }

                // Containers generated during the attempt were collapsed by default before
                // the retry loop expanded them, so absence from the snapshot means collapsed.
                var wasExpanded = snapshot.TryGetValue(container, out var expanded) && expanded;
                if (container.IsExpanded != wasExpanded)
                {
                    container.SetCurrentValue(TreeViewItem.IsExpandedProperty, BooleanBoxes.Box(wasExpanded));
                }
            }
        }

        private static IEnumerable<TreeViewItem> EnumerateRealizedContainers(ItemsControl parent)
        {
            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is TreeViewItem container)
                {
                    yield return container;
                    if (container.HasItems)
                    {
                        foreach (var nested in EnumerateRealizedContainers(container))
                        {
                            yield return nested;
                        }
                    }
                }
            }
        }

        private static TreeViewItem? FindGeneratedContainer(ItemsControl parent, object targetItem)
        {
            if (parent.ItemContainerGenerator.ContainerFromItem(targetItem) is TreeViewItem direct)
            {
                return direct;
            }

            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is TreeViewItem childContainer &&
                    childContainer.HasItems &&
                    FindGeneratedContainer(childContainer, targetItem) is { } nested)
                {
                    return nested;
                }
            }

            return null;
        }

        private static TreeViewItem? FindParentTreeViewItem(TreeViewItem item)
        {
            for (DependencyObject? current = VisualTreeHelper.GetParent(item);
                 current is not null && current is not TreeView;
                 current = VisualTreeHelper.GetParent(current))
            {
                if (current is TreeViewItem parent)
                {
                    return parent;
                }
            }

            return null;
        }

        // Retry subscriptions for one armed pending selection (round-14 F14-CMP-05): late
        // data arrives through an observable ItemsSource on some realized container, or
        // through container generation — either signal re-runs the pending apply.
        private sealed class PendingRetryHook(TreeView treeView)
        {
            public List<INotifyCollectionChanged> Sources { get; } = [];

            public HashSet<ItemContainerGenerator> Generators { get; } = [];

            // Last ItemsSource seen by the hook (round-17 F17-CMP-02): a replaced
            // reference earns a fresh frontier pass like a collection change does.
            public object? LastItemsSource { get; set; }

            // Round-21 F21-ARCH-02: set once the tree has been loaded while armed;
            // synchronous entries while detached must neither re-hook the external
            // sources (rooting the discarded tree) nor run frontier work on it.
            // A never-loaded measure-only host keeps WasLoaded false and its retries.
            public bool WasLoaded { get; set; }

            public bool LoadedSubscribed { get; set; }

            // Signature of the last exhausted-frontier walk (round-19 F19-PERF-01):
            // a LayoutUpdated retry while exhausted re-walks only when the
            // realized container count or the ItemsSource changed since then.
            public int LastExhaustedWalkContainerCount { get; set; } = -1;

            public object? LastExhaustedWalkItemsSource { get; set; }

            public void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
            {
                // New data may make the target reachable: allow one fresh frontier
                // pass (round-16 F16-CMP-05).
                treeView.SetValue(_pendingFrontierExhaustedProperty, BooleanBoxes.FalseBox);
                TryApplyPendingSelection(treeView);
            }

            public void OnGeneratorStatusChanged(object? sender, EventArgs e)
            {
                // Deliberately does NOT clear the frontier-exhausted flag
                // (round-16 F16-CMP-05 loop fix): generation completes as a
                // consequence of the frontier's own expansions and the restore
                // collapse, so clearing here re-armed the expand/restore cycle
                // until the tree settled hundreds of ms late. A target made
                // reachable by generation is still found by the
                // ExpandTowardsTarget walk at the top of TryApplyPendingSelection;
                // only genuinely new data (CollectionChanged) earns a fresh
                // frontier pass.
                TryApplyPendingSelection(treeView);
            }
        }

        private static bool IsContainerOfTree(DependencyObject container, TreeView treeView)
        {
            for (DependencyObject? current = container; current is not null; current = VisualTreeHelper.GetParent(current))
            {
                if (ReferenceEquals(current, treeView))
                {
                    return true;
                }
            }

            for (DependencyObject? current = container; current is not null; current = LogicalTreeHelper.GetParent(current))
            {
                if (ReferenceEquals(current, treeView))
                {
                    return true;
                }
            }

            return false;
        }

        private static void HookPendingRetry(TreeView treeView)
        {
            if (!_pendingRetryHooks.TryGetValue(treeView, out var hook))
            {
                // Track the source the pending state pertains to from creation on
                // (round-17 F17-CMP-02): later HookPendingRetry calls must not
                // overwrite it, or an unconsumed ItemsSource replacement signal
                // would be lost before the detection in TryApplyPendingSelection
                // can earn the fresh frontier pass.
                hook = new PendingRetryHook(treeView) { LastItemsSource = treeView.ItemsSource };
                _pendingRetryHooks.Add(treeView, hook);
            }

            if (treeView.IsLoaded)
            {
                hook.WasLoaded = true;
            }
            else if (hook.WasLoaded)
            {
                // Round-21 F21-ARCH-02: detached after unload, stay unhooked from the
                // external sources until a reload re-arms through the Loaded handler
                // below (subscribing the tree to itself roots nothing).
                if (!hook.LoadedSubscribed)
                {
                    treeView.Loaded += OnPendingRetryTreeLoaded;
                    hook.LoadedSubscribed = true;
                }

                return;
            }

            if (!(bool)treeView.GetValue(_pendingRetryHookedProperty))
            {
                treeView.SetValue(_pendingRetryHookedProperty, BooleanBoxes.TrueBox);
                treeView.LayoutUpdated += OnPendingRetryLayoutUpdated;
                treeView.Unloaded += OnPendingRetryTreeUnloaded;
                treeView.Loaded += OnPendingRetryTreeLoaded;
                hook.LoadedSubscribed = true;
            }

            // (Re)subscribe sources of containers realized since the last arm: a
            // late-arriving item surfaces through an observable ItemsSource or a generator
            // status change, not only through layout (round-14 F14-CMP-05).
            SubscribePendingRetrySources(treeView, hook);
        }

        private static void SubscribePendingRetrySources(TreeView treeView, PendingRetryHook hook)
        {
            void Subscribe(ItemsControl parent)
            {
                if (parent.ItemContainerGenerator is { } generator && hook.Generators.Add(generator))
                {
                    generator.StatusChanged += hook.OnGeneratorStatusChanged;
                }

                if (parent.ItemsSource is INotifyCollectionChanged observable && !hook.Sources.Contains(observable))
                {
                    observable.CollectionChanged += hook.OnCollectionChanged;
                    hook.Sources.Add(observable);
                }
            }

            Subscribe(treeView);
            foreach (var container in EnumerateRealizedContainers(treeView))
            {
                Subscribe(container);
            }
        }

        // Fresh-pass subscription rebuild (round-18 F18-CMP-06): when the ItemsSource
        // replacement signal is consumed, unsubscribe everything the hook still holds
        // that is no longer reachable from the current source or the realized
        // containers. A detached old source must neither clear the frontier latch
        // (churn against the new source) nor root the old source and the tree until
        // the pending selection clears; dead generators accumulate the same way.
        private static void PruneAndResubscribePendingRetrySources(TreeView treeView, PendingRetryHook hook)
        {
            var reachableSources = new HashSet<INotifyCollectionChanged>();
            var reachableGenerators = new HashSet<ItemContainerGenerator>();

            void Collect(ItemsControl parent)
            {
                if (parent.ItemContainerGenerator is { } generator)
                {
                    reachableGenerators.Add(generator);
                }

                if (parent.ItemsSource is INotifyCollectionChanged observable)
                {
                    reachableSources.Add(observable);
                }
            }

            Collect(treeView);
            foreach (var container in EnumerateRealizedContainers(treeView))
            {
                Collect(container);
            }

            for (var i = hook.Sources.Count - 1; i >= 0; i--)
            {
                if (!reachableSources.Contains(hook.Sources[i]))
                {
                    hook.Sources[i].CollectionChanged -= hook.OnCollectionChanged;
                    hook.Sources.RemoveAt(i);
                }
            }

            foreach (var generator in hook.Generators)
            {
                if (!reachableGenerators.Contains(generator))
                {
                    generator.StatusChanged -= hook.OnGeneratorStatusChanged;
                }
            }

            hook.Generators.IntersectWith(reachableGenerators);

            SubscribePendingRetrySources(treeView, hook);
        }

        private static void UnhookPendingRetry(TreeView treeView)
        {
            if (!(bool)treeView.GetValue(_pendingRetryHookedProperty))
            {
                return;
            }

            treeView.LayoutUpdated -= OnPendingRetryLayoutUpdated;
            treeView.Unloaded -= OnPendingRetryTreeUnloaded;
            if (_pendingRetryHooks.TryGetValue(treeView, out var loadedHook))
            {
                if (loadedHook.LoadedSubscribed)
                {
                    treeView.Loaded -= OnPendingRetryTreeLoaded;
                    loadedHook.LoadedSubscribed = false;
                }
            }

            treeView.SetValue(_pendingRetryHookedProperty, BooleanBoxes.FalseBox);

            if (_pendingRetryHooks.TryGetValue(treeView, out var hook))
            {
                foreach (var source in hook.Sources)
                {
                    source.CollectionChanged -= hook.OnCollectionChanged;
                }

                hook.Sources.Clear();

                foreach (var generator in hook.Generators)
                {
                    generator.StatusChanged -= hook.OnGeneratorStatusChanged;
                }

                hook.Generators.Clear();
            }
        }

        private static void OnPendingRetryTreeLoaded(object? sender, RoutedEventArgs e)
        {
            // Round-21 F21-ARCH-02: a tree reloaded after a detached re-arm rejoins
            // here: re-hook the external sources (now loaded) and run the pending apply.
            if (sender is TreeView treeView && treeView.GetValue(_pendingSelectedItemProperty) is not null)
            {
                HookPendingRetry(treeView);
                TryApplyPendingSelection(treeView);
            }
        }

        private static void OnPendingRetryTreeUnloaded(object? sender, RoutedEventArgs e)
        {
            // Unhook on unload (round-16 F16-ARCH-08): an abandoned pending selection
            // must not root the tree through external sources (the long-lived
            // ItemsSource) for the host lifetime. The pending DP state is left as-is;
            // re-setting PendingSelectedItem re-arms through HookPendingRetry.
            if (sender is TreeView treeView)
            {
                if (_pendingRetryHooks.TryGetValue(treeView, out var hook))
                {
                    hook.WasLoaded = true;
                }

                UnhookPendingRetry(treeView);
            }
        }

        private static void OnPendingRetryLayoutUpdated(object? sender, EventArgs e)
        {
            // A late-arriving target (async-loaded child collection) surfaces through a
            // layout pass: generation or an Items change invalidates layout, and only then
            // is a retry worthwhile (round-14 F14-CMP-05). No layout, no retry, no spin.
            if (sender is TreeView treeView && treeView.GetValue(_pendingSelectedItemProperty) is not null)
            {
                // Round-19 F19-PERF-01: while the frontier is exhausted, a layout
                // pass re-walks only when the realized container count or the
                // ItemsSource changed since the last exhausted walk; collection
                // and generator signals still drive fresh attempts directly.
                if ((bool)treeView.GetValue(_pendingFrontierExhaustedProperty)
                    && _pendingRetryHooks.TryGetValue(treeView, out var hook))
                {
                    // Round-20 F20-PERF-04: the exhausted signature is cached at exhaust
                    // time (in TryApplyPendingSelection below); collection, generator and
                    // ItemsSource signals clear the exhausted flag and drive fresh
                    // attempts, so a layout pass while exhausted must not recount the
                    // realized containers on every pass.
                    if (hook.LastExhaustedWalkContainerCount >= 0
                        && ReferenceEquals(treeView.ItemsSource, hook.LastExhaustedWalkItemsSource))
                    {
                        return;
                    }

                    hook.LastExhaustedWalkContainerCount = EnumerateRealizedContainers(treeView).Count();
                    hook.LastExhaustedWalkItemsSource = treeView.ItemsSource;
                }

                TryApplyPendingSelection(treeView);
            }
        }

        private static void TryApplyPendingSelection(TreeView treeView)
        {
            if ((bool)treeView.GetValue(_isApplyingPendingProperty))
            {
                return;
            }

            // Round-21 F21-ARCH-02: synchronous entries (a DP push while detached,
            // collection/generator signals) must not act or re-hook external sources
            // on a tree that was loaded and has since unloaded; the pending state
            // stays armed for the reload. Never-loaded hosts are exempt.
            if (!treeView.IsLoaded
                && _pendingRetryHooks.TryGetValue(treeView, out var pendingHook)
                && pendingHook.WasLoaded)
            {
                // Stay subscribed to the tree's own Loaded (roots nothing) so the
                // pending apply rejoins on reload instead of stranding armed.
                if (!pendingHook.LoadedSubscribed)
                {
                    treeView.Loaded += OnPendingRetryTreeLoaded;
                    pendingHook.LoadedSubscribed = true;
                }

                return;
            }

            var targetItem = treeView.GetValue(_pendingSelectedItemProperty);
            if (targetItem is null)
            {
                return;
            }

            // ItemsSource replaced while armed (round-17 F17-CMP-02): the new data
            // earns a fresh frontier pass like a collection change does. Checked on
            // every apply attempt, because a queued retry can run before the next
            // layout pass would notice the replacement - but the signal is consumed
            // only once the new source's containers are generated: a generator
            // status retry can run before the first layout generated them (or while
            // only stale containers of the old source are realized), and consuming
            // it there would re-latch the exhausted flag against a source whose
            // containers do not exist yet and never earn the fresh pass.
            if (_pendingRetryHooks.TryGetValue(treeView, out var hook) &&
                !ReferenceEquals(hook.LastItemsSource, treeView.ItemsSource) &&
                treeView.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated &&
                EnumerateRealizedContainers(treeView).Any())
            {
                hook.LastItemsSource = treeView.ItemsSource;
                treeView.SetValue(_pendingFrontierExhaustedProperty, BooleanBoxes.FalseBox);
                PruneAndResubscribePendingRetrySources(treeView, hook);
            }

            treeView.SetValue(_isApplyingPendingProperty, BooleanBoxes.TrueBox);
            try
            {
                if (Equals(treeView.SelectedItem, targetItem))
                {
                    ClearPendingSelection(treeView);
                    return;
                }

                if (TrySelectGeneratedContainerRecursive(treeView, targetItem))
                {
                    ClearPendingSelection(treeView);
                    return;
                }

                var found = ExpandTowardsTarget(treeView, targetItem, out var expandedAny);
                if (!found && !expandedAny)
                {
                    // The data path is not visible through realized containers yet: expanding
                    // the realized frontier one level generates the next level, through which
                    // the path (or the target's absence) becomes decidable (round-14
                    // F14-CMP-05). Frontier progress is bounded by generation, not a fixed
                    // pass count, and the bound value is never discarded: when the frontier
                    // is exhausted the attempt stays armed for late-arriving data.
                    if (!(bool)treeView.GetValue(_pendingFrontierExhaustedProperty) && ExpandRealizedFrontier(treeView))
                    {
                        treeView.UpdateLayout();
                        var wasLoadedAtQueue = treeView.IsLoaded;
                        treeView.Dispatcher.BeginInvoke(
                            DispatcherPriority.Background,
                            new Action(() =>
                            {
                                // Round-20 F20-ARCH-02: a retry queued while loaded must
                                // not act after unload unhooked the external sources and
                                // re-hook them from a detached tree. A never-loaded host
                                // (measure-only realization) keeps its queued retries.
                                if (wasLoadedAtQueue && !treeView.IsLoaded)
                                {
                                    return;
                                }

                                TryApplyPendingSelection(treeView);
                            }));
                        return;
                    }

                    // Frontier exhausted without reaching the target (round-16
                    // F16-CMP-05): undo the frontier expansions while staying armed
                    // (the snapshot is kept, so the final clear restores again), so a
                    // selection-only request never leaves the tree bulk-expanded.
                    // The exhausted flag then blocks LayoutUpdated retries from
                    // re-expanding in a loop (the restore collapse itself raises
                    // layout); collection/generator signals clear it for a fresh pass.
                    if (!(bool)treeView.GetValue(_pendingFrontierExhaustedProperty))
                    {
                        treeView.SetValue(_pendingFrontierExhaustedProperty, BooleanBoxes.TrueBox);
                        RestoreExpansionSnapshot(treeView, clearSnapshot: false);
                    }

                    HookPendingRetry(treeView);

                    // Round-20 F20-PERF-04: cache the exhausted signature once here so
                    // LayoutUpdated passes while exhausted do not recount containers.
                    if (_pendingRetryHooks.TryGetValue(treeView, out var exhaustedHook))
                    {
                        exhaustedHook.LastExhaustedWalkContainerCount = EnumerateRealizedContainers(treeView).Count();
                        exhaustedHook.LastExhaustedWalkItemsSource = treeView.ItemsSource;
                    }

                    return;
                }

                treeView.UpdateLayout();

                if (expandedAny)
                {
                    treeView.SetValue(_pendingSelectionAttemptsProperty, 0);
                }

                var attempts = (int)treeView.GetValue(_pendingSelectionAttemptsProperty);
                if (attempts < 25)
                {
                    treeView.SetValue(_pendingSelectionAttemptsProperty, attempts + 1);
                    var wasLoadedAtQueue = treeView.IsLoaded;
                    treeView.Dispatcher.BeginInvoke(
                        DispatcherPriority.Background,
                        new Action(() =>
                        {
                            // Round-20 F20-ARCH-02: see the frontier-progress retry above.
                            if (wasLoadedAtQueue && !treeView.IsLoaded)
                            {
                                return;
                            }

                            TryApplyPendingSelection(treeView);
                        }));
                }
                else
                {
                    // Progress passes are exhausted without a selection (containers found
                    // but not selectable/generated yet): stop spinning on Background retries
                    // but stay armed for the next layout pass instead of rolling back.
                    HookPendingRetry(treeView);
                }
            }
            finally
            {
                treeView.SetValue(_isApplyingPendingProperty, BooleanBoxes.FalseBox);
            }
        }

        // Expands every currently realized, collapsed container with items by one level
        // (round-14 F14-CMP-05): generation of the next level is the progress signal that
        // separates a deep target from an absent one. Returns true when at least one
        // container was newly expanded.
        private static bool ExpandRealizedFrontier(TreeView treeView)
        {
            var expandedAny = false;
            foreach (var container in EnumerateRealizedContainers(treeView).ToList())
            {
                if (!container.IsExpanded && (container.HasItems || container.Items.Count > 0))
                {
                    container.SetCurrentValue(TreeViewItem.IsExpandedProperty, BooleanBoxes.TrueBox);
                    expandedAny = true;
                }
            }

            return expandedAny;
        }

        // Expands containers on the data path to the target (round-13 F13-CMP-03): only
        // ancestors of the target expand when the walk can see the path through realized
        // containers' Items. Returns true when a generated container for the target is now
        // reachable; expandedAny reports whether this call newly expanded at least one
        // container (the round-14 F14-CMP-05 progress signal). False with expandedAny false
        // means no realized container leads to the target yet; callers must not fall back to
        // expanding unrelated branches.
        private static bool ExpandTowardsTarget(ItemsControl parent, object targetItem, out bool expandedAny)
        {
            expandedAny = false;
            if (parent.ItemContainerGenerator.ContainerFromItem(targetItem) is TreeViewItem)
            {
                return true;
            }

            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is not TreeViewItem childContainer ||
                    !DataSubtreeContains(childContainer, targetItem))
                {
                    continue;
                }

                if (!childContainer.IsExpanded)
                {
                    childContainer.SetCurrentValue(TreeViewItem.IsExpandedProperty, BooleanBoxes.TrueBox);
                    expandedAny = true;
                }

                var foundDeeper = ExpandTowardsTarget(childContainer, targetItem, out var deeperExpanded);
                expandedAny |= deeperExpanded;
                return foundDeeper;
            }

            return false;
        }

        private static bool DataSubtreeContains(ItemsControl parent, object targetItem)
        {
            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                var item = parent.Items[i];
                if (Equals(item, targetItem))
                {
                    return true;
                }

                var container = item as TreeViewItem ?? GetContainerAtIndex(parent, i);
                if (container is TreeViewItem childContainer &&
                    (childContainer.HasItems || childContainer.Items.Count > 0) &&
                    DataSubtreeContains(childContainer, targetItem))
                {
                    return true;
                }
            }

            return false;
        }

        private static void ClearTreeSelection(ItemsControl parent)
        {
            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is not TreeViewItem container)
                    continue;

                if (container.IsSelected)
                {
                    container.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.FalseBox);
                    return;
                }

                if (container.HasItems)
                    ClearTreeSelection(container);
            }
        }

        private static bool TrySelectGeneratedContainerRecursive(ItemsControl parent, object targetItem)
        {
            if (parent.ItemContainerGenerator.ContainerFromItem(targetItem) is TreeViewItem directMatch)
            {
                directMatch.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.TrueBox);
                directMatch.BringIntoView();
                return true;
            }

            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is TreeViewItem childContainer &&
                    (childContainer.HasItems || childContainer.Items.Count > 0) &&
                    TrySelectGeneratedContainerRecursive(childContainer, targetItem))
                {
                    return true;
                }
            }

            return false;
        }

        private static DependencyObject? GetContainerAtIndex(ItemsControl parent, int index)
        {
            var rawItem = parent.Items[index];
            return rawItem is TreeViewItem direct
                ? direct
                : parent.ItemContainerGenerator.ContainerFromIndex(index);
        }

        #endregion Interaction, Animation & MVVM SelectedItem


    }
}
