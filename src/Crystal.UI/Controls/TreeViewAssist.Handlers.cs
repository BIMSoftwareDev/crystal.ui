using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;


namespace Crystal.UI.Controls
{
    /// <summary>TreeViewAssist part that handles the mouse, keyboard and focus input of tree items.</summary>
    public static partial class TreeViewAssist
    {
        #region Class Event Handlers

        private static void OnTreeViewItemMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 1 || sender is not TreeViewItem { IsEnabled: true, HasItems: true } treeViewItem)
                return;

            if (!IsWithinOwnHeaderRow(treeViewItem, e.OriginalSource as DependencyObject, out var headerRow))
                return;

            if (IsInteractiveDescendant(e.OriginalSource as DependencyObject, headerRow))
                return;

            var expandOnClick = GetExpandOnClick(treeViewItem);
            if (!expandOnClick)
            {
                var ownerTree = FindAncestorTreeView(treeViewItem);
                if (ownerTree is not null)
                    expandOnClick = GetExpandOnClick(ownerTree);
            }

            if (expandOnClick)
                treeViewItem.SetCurrentValue(TreeViewItem.IsExpandedProperty, BooleanBoxes.Box(!treeViewItem.IsExpanded));
        }

        private static void OnTreeViewItemPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not TreeViewItem { IsEnabled: true } treeViewItem)
                return;

            if (!IsWithinOwnHeaderRow(treeViewItem, e.OriginalSource as DependencyObject, out _))
                return;

            var ownerTree = FindAncestorTreeView(treeViewItem);
            var selectOnRightClick = ownerTree is not null
                ? GetSelectOnRightClick(ownerTree)
                : GetSelectOnRightClick(treeViewItem);

            if (selectOnRightClick && !treeViewItem.IsSelected)
            {
                treeViewItem.SetCurrentValue(TreeViewItem.IsSelectedProperty, BooleanBoxes.TrueBox);
                treeViewItem.Focus();
            }
        }

        private static void OnTreeViewItemPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is TreeViewItem treeViewItem && TreeViewItemAssist.GetIsKeyboardFocusVisible(treeViewItem))
                TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, false);
        }

        private static void OnTreeViewItemGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not TreeViewItem treeViewItem || !ReferenceEquals(e.NewFocus, treeViewItem))
                return;

            var fromKeyboard = InputManager.Current.MostRecentInputDevice is KeyboardDevice;
            TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, fromKeyboard);
        }

        private static void OnTreeViewItemLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is TreeViewItem treeViewItem)
                TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, false);
        }

        private static void OnTreeViewItemKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Handled || sender is not TreeViewItem { IsEnabled: true } treeViewItem)
                return;

            if (!ReferenceEquals(e.OriginalSource, treeViewItem))
                return;

            if (e.Key is Key.Up or Key.Down or Key.Left or Key.Right or Key.Home or Key.End)
                TreeViewItemAssist.SetIsKeyboardFocusVisible(treeViewItem, true);

            if (e.Key == Key.Space && TreeViewItemAssist.GetIsCheckBoxVisible(treeViewItem))
            {
                var current = TreeViewItemAssist.GetIsChecked(treeViewItem);
                var next = current != true;
                treeViewItem.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, BooleanBoxes.Box(next));
                e.Handled = true;
            }
        }

        private static void OnTreeViewItemRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
        {
            if (_isBringingHeaderIntoView ||
                sender is not TreeViewItem treeViewItem ||
                !ReferenceEquals(e.TargetObject, treeViewItem))
            {
                return;
            }

            var ownerTree = FindAncestorTreeView(treeViewItem);
            var suppressHorizontal = ownerTree is not null
                ? GetSuppressHorizontalAutoScroll(ownerTree)
                : GetSuppressHorizontalAutoScroll(treeViewItem);

            if (!suppressHorizontal)
                return;

            if (treeViewItem.Template?.FindName(HeaderRowPartName, treeViewItem) is not FrameworkElement headerRow)
                return;

            e.Handled = true;

            try
            {
                _isBringingHeaderIntoView = true;
                var targetWidth = Math.Min(16.0, Math.Max(1.0, headerRow.ActualWidth));
                var targetHeight = Math.Max(1.0, headerRow.ActualHeight);
                headerRow.BringIntoView(new Rect(0.0, 0.0, targetWidth, targetHeight));
            }
            finally
            {
                _isBringingHeaderIntoView = false;
            }
        }

        internal static TreeView? FindAncestorTreeView(DependencyObject? current)
        {
            while (current is not null)
            {
                if (current is TreeView treeView)
                    return treeView;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        private static bool IsWithinOwnHeaderRow(
            TreeViewItem treeViewItem,
            DependencyObject? source,
            out DependencyObject? headerRow)
        {
            headerRow = treeViewItem.Template?.FindName(HeaderRowPartName, treeViewItem) as DependencyObject;
            if (source is null)
                return false;

            var stopAt = headerRow ?? treeViewItem;
            var current = source;

            while (current is not null)
            {
                if (ReferenceEquals(current, stopAt))
                    return true;

                // Cut off events coming from child TreeViewItem nodes of the subtree
                if (current is TreeViewItem && !ReferenceEquals(current, treeViewItem))
                    return false;

                if (headerRow is not null && ReferenceEquals(current, treeViewItem))
                    return false;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        private static bool IsInteractiveDescendant(DependencyObject? current, DependencyObject? stopAt)
        {
            while (current is not null && !ReferenceEquals(current, stopAt))
            {
                if (current is ButtonBase or TextBoxBase or Thumb)
                    return true;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        #endregion Class Event Handlers

    }
}
