using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Extended <see cref="TreeView"/> with a direct two-way <see cref="BindableSelectedItem"/> binding,
    /// the <see cref="ItemCheckedChanged"/> event and group expand/collapse methods.
    /// </summary>
    public class CrystalTreeView : TreeView
    {
        private bool _isSyncingBindableSelectedItem;

        /// <summary>
        /// Identifies the <c>ItemCheckedChanged</c> routed event, shared with <c>TreeViewAssist</c>.
        /// </summary>
        public static readonly RoutedEvent ItemCheckedChangedEvent =
            TreeViewAssist.ItemCheckedChangedEvent.AddOwner(typeof(CrystalTreeView));

        static CrystalTreeView()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalTreeView),
                new FrameworkPropertyMetadata(typeof(CrystalTreeView)));
        }

        /// <summary>
        /// Occurs when the checked state of a tree item changes.
        /// </summary>
        public event EventHandler<TreeViewItemCheckedChangedEventArgs> ItemCheckedChanged
        {
            add => AddHandler(ItemCheckedChangedEvent, value);
            remove => RemoveHandler(ItemCheckedChangedEvent, value);
        }

        /// <summary>
        /// Identifies the <c>BindableSelectedItem</c> dependency property.
        /// Bound two ways by default.
        /// </summary>
        public static readonly DependencyProperty BindableSelectedItemProperty =
            DependencyProperty.Register(
                nameof(BindableSelectedItem),
                typeof(object),
                typeof(CrystalTreeView),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnBindableSelectedItemPropertyChanged));

        /// <summary>
        /// Selected tree item with two-way MVVM binding support. A target that is not in the
        /// tree yet stays pending and is selected when it arrives (round-14 F14-CMP-05);
        /// data-item matching is equality-based (first match), like <see cref="TreeView.SelectedItem"/>.
        /// </summary>
        public object? BindableSelectedItem
        {
            get => GetValue(BindableSelectedItemProperty);
            set => SetValue(BindableSelectedItemProperty, value);
        }

        private static void OnBindableSelectedItemPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not CrystalTreeView treeView || treeView._isSyncingBindableSelectedItem)
                return;

            TreeViewAssist.SelectItemInTree(treeView, e.NewValue);
        }

        /// <summary>
        /// Synchronizes <c>BindableSelectedItem</c> with the item the user has selected in the tree.
        /// </summary>
        /// <param name="e">The event data that carries the previously and currently selected items.</param>
        protected override void OnSelectedItemChanged(RoutedPropertyChangedEventArgs<object> e)
        {
            base.OnSelectedItemChanged(e);

            if (_isSyncingBindableSelectedItem)
                return;

            // A user selection supersedes a pending programmatic one (round-12 F12-CMP-07).
            TreeViewAssist.ClearPendingSelection(this);

            try
            {
                _isSyncingBindableSelectedItem = true;
                SetCurrentValue(BindableSelectedItemProperty, e.NewValue);
            }
            finally
            {
                _isSyncingBindableSelectedItem = false;
            }
        }

        /// <summary>
        /// Expands all generated tree nodes.
        /// </summary>
        public void ExpandAll() => SetSubtreeExpandedRecursive(this, true);

        /// <summary>
        /// Collapses all generated tree nodes.
        /// </summary>
        public void CollapseAll() => SetSubtreeExpandedRecursive(this, false);

        private static void SetSubtreeExpandedRecursive(ItemsControl parent, bool isExpanded)
        {
            var boxed = TreeViewAssist.BooleanBoxes.Box(isExpanded);
            var count = parent.Items.Count;

            for (var i = 0; i < count; i++)
            {
                var raw = parent.Items[i];
                var container = raw as TreeViewItem ?? parent.ItemContainerGenerator.ContainerFromIndex(i) as TreeViewItem;
                if (container is null)
                    continue;

                if (container.HasItems)
                {
                    if (isExpanded)
                    {
                        container.SetCurrentValue(TreeViewItem.IsExpandedProperty, boxed);
                        container.UpdateLayout();
                        SetSubtreeExpandedRecursive(container, true);
                    }
                    else
                    {
                        SetSubtreeExpandedRecursive(container, false);
                        container.SetCurrentValue(TreeViewItem.IsExpandedProperty, boxed);
                    }
                }
            }
        }
    }
}