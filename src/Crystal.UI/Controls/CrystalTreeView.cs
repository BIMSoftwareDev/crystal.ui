using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Расширенный <see cref="TreeView"/> с прямой двусторонней привязкой <see cref="BindableSelectedItem"/>,
    /// событием <see cref="ItemCheckedChanged"/> и методами группового раскрытия/сворачивания.
    /// </summary>
    public class CrystalTreeView : TreeView
    {
        private bool _isSyncingBindableSelectedItem;

        public static readonly RoutedEvent ItemCheckedChangedEvent =
            TreeViewAssist.ItemCheckedChangedEvent.AddOwner(typeof(CrystalTreeView));

        static CrystalTreeView()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalTreeView),
                new FrameworkPropertyMetadata(typeof(CrystalTreeView)));
        }

        public event EventHandler<TreeViewItemCheckedChangedEventArgs> ItemCheckedChanged
        {
            add => AddHandler(ItemCheckedChangedEvent, value);
            remove => RemoveHandler(ItemCheckedChangedEvent, value);
        }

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
        /// Выбранный элемент дерева с поддержкой двусторонней MVVM-привязки.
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

        protected override void OnSelectedItemChanged(RoutedPropertyChangedEventArgs<object> e)
        {
            base.OnSelectedItemChanged(e);

            if (_isSyncingBindableSelectedItem)
                return;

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
        /// Раскрывает все сгенерированные узлы дерева.
        /// </summary>
        public void ExpandAll() => SetSubtreeExpandedRecursive(this, true);

        /// <summary>
        /// Сворачивает все сгенерированные узлы дерева.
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