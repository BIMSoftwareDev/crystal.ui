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

        [ThreadStatic]
        private static bool _isCascadingCheckState;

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

        /// <summary>
        /// Two-way binding of the selected item for the standard <see cref="TreeView"/>.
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
                directContainer.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.TrueBox);
                ClearPendingSelection(treeView);
                return;
            }

            // Pending selection (round-12 F12-CMP-07): the target may sit under collapsed or
            // not-yet-generated containers, where ContainerFromItem cannot reach it. Remember
            // the target, expand its ancestor path and retry as containers generate; give up
            // (traced) after a bounded number of Loaded passes instead of silently desyncing
            // BindableSelectedItem from SelectedItem.
            treeView.SetValue(_pendingSelectedItemProperty, targetItem);
            treeView.SetValue(_pendingSelectionAttemptsProperty, 0);
            TryApplyPendingSelection(treeView);
        }

        internal static void ClearPendingSelection(TreeView treeView)
        {
            treeView.SetValue(_pendingSelectedItemProperty, null);
            treeView.SetValue(_pendingSelectionAttemptsProperty, 0);
        }

        private static void TryApplyPendingSelection(TreeView treeView)
        {
            var targetItem = treeView.GetValue(_pendingSelectedItemProperty);
            if (targetItem is null)
            {
                return;
            }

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

            ExpandPathToItem(treeView, targetItem);

            var attempts = (int)treeView.GetValue(_pendingSelectionAttemptsProperty);
            if (attempts < 25)
            {
                treeView.SetValue(_pendingSelectionAttemptsProperty, attempts + 1);
                treeView.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => TryApplyPendingSelection(treeView)));
            }
            else
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: BindableSelectedItem '{targetItem}' was not found in the tree; the selection is unchanged.");
                ClearPendingSelection(treeView);
            }
        }

        // Expands realized ancestors of the target (data-level search, so collapsed levels are
        // found before their containers exist); each expansion generates the next level for the
        // retry loop in TryApplyPendingSelection.
        private static bool ExpandPathToItem(ItemsControl parent, object targetItem)
        {
            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                var rawItem = parent.Items[i];
                if (Equals(rawItem, targetItem))
                {
                    return true;
                }

                if (GetContainerAtIndex(parent, i) is TreeViewItem childContainer &&
                    (childContainer.HasItems || childContainer.ItemsSource is not null) &&
                    ContainsItemDeep(childContainer, targetItem))
                {
                    childContainer.SetCurrentValue(TreeViewItem.IsExpandedProperty, BooleanBoxes.TrueBox);
                    childContainer.UpdateLayout();
                    return ExpandPathToItem(childContainer, targetItem);
                }
            }

            return false;
        }

        private static bool ContainsItemDeep(ItemsControl parent, object targetItem)
        {
            var count = parent.Items.Count;
            for (var i = 0; i < count; i++)
            {
                var rawItem = parent.Items[i];
                if (Equals(rawItem, targetItem))
                {
                    return true;
                }

                if (GetContainerAtIndex(parent, i) is TreeViewItem childContainer &&
                    (childContainer.HasItems || childContainer.ItemsSource is not null) &&
                    ContainsItemDeep(childContainer, targetItem))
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
                    childContainer.HasItems &&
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
