using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;


namespace Crystal.UI.Controls
{
    public static partial class TreeViewAssist
    {
        #region Node CheckBoxes & Tri-State Cascading

        public static readonly DependencyProperty IsCheckBoxVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxVisible",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsCheckBoxVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxVisibleProperty);
        }

        public static void SetIsCheckBoxVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxVisibleProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsThreeStateProperty =
            DependencyProperty.RegisterAttached(
                "IsThreeState",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsThreeState(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsThreeStateProperty);
        }

        public static void SetIsThreeState(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsThreeStateProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Автоматически синхронизировать состояние <see cref="TreeViewItemAssist.IsCheckedProperty"/>
        /// вниз по дочерним узлам и вверх к родителям (с поддержкой неопределенного состояния <c>null</c>).
        /// </summary>
        public static readonly DependencyProperty IsCheckBoxCascadingProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxCascading",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsCheckBoxCascading(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxCascadingProperty);
        }

        public static void SetIsCheckBoxCascading(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxCascadingProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CheckCommandProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommand",
                typeof(ICommand),
                typeof(TreeViewAssist),
                new PropertyMetadata(null));

        public static ICommand? GetCheckCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CheckCommandProperty);
        }

        public static void SetCheckCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandProperty, value);
        }

        internal static void NotifyItemCheckedChanged(TreeViewItem treeViewItem, bool? newValue)
        {
            var ownerTree = FindAncestorTreeView(treeViewItem);

            if (!_isCascadingCheckState && ownerTree is not null && GetIsCheckBoxCascading(ownerTree))
            {
                try
                {
                    _isCascadingCheckState = true;

                    if (newValue.HasValue)
                        SetDescendantsCheckedRecursive(treeViewItem, newValue.Value);

                    UpdateAncestorsCheckedState(treeViewItem);
                }
                finally
                {
                    _isCascadingCheckState = false;
                }
            }

            var dataItem = ResolveDataItem(treeViewItem);
            var args = new TreeViewItemCheckedChangedEventArgs(
                ItemCheckedChangedEvent,
                (object?)ownerTree ?? treeViewItem,
                treeViewItem,
                dataItem,
                newValue);
            treeViewItem.RaiseEvent(args);

            if (!_isCascadingCheckState)
            {
                var command = TreeViewItemAssist.GetCheckCommand(treeViewItem)
                              ?? (ownerTree is not null ? GetCheckCommand(ownerTree) : null);

                if (command is not null)
                {
                    var parameter = TreeViewItemAssist.GetCheckCommandParameter(treeViewItem) ?? dataItem;
                    if (command.CanExecute(parameter))
                        command.Execute(parameter);
                }
            }
        }

        private static void SetDescendantsCheckedRecursive(ItemsControl parent, bool isChecked)
        {
            var count = parent.Items.Count;
            var boxed = BooleanBoxes.Box(isChecked);

            for (var i = 0; i < count; i++)
            {
                if (GetContainerAtIndex(parent, i) is not TreeViewItem child)
                    continue;

                child.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, boxed);

                if (child.HasItems)
                    SetDescendantsCheckedRecursive(child, isChecked);
            }
        }

        private static void UpdateAncestorsCheckedState(TreeViewItem changedItem)
        {
            var parent = ItemsControl.ItemsControlFromItemContainer(changedItem) as TreeViewItem;
            while (parent is not null)
            {
                var count = parent.Items.Count;
                var anyRealized = false;
                var allTrue = true;
                var allFalse = true;

                for (var i = 0; i < count; i++)
                {
                    if (GetContainerAtIndex(parent, i) is not TreeViewItem sibling)
                        continue;

                    anyRealized = true;
                    var state = TreeViewItemAssist.GetIsChecked(sibling);
                    if (state != true)
                        allTrue = false;
                    if (state != false)
                        allFalse = false;
                }

                if (anyRealized)
                {
                    bool? parentState = allTrue ? true : (allFalse ? false : null);
                    parent.SetCurrentValue(TreeViewItemAssist.IsCheckedProperty, BooleanBoxes.BoxNullable(parentState));
                }

                parent = ItemsControl.ItemsControlFromItemContainer(parent) as TreeViewItem;
            }
        }

        private static object? ResolveDataItem(TreeViewItem treeViewItem)
        {
            var parentItemsControl = ItemsControl.ItemsControlFromItemContainer(treeViewItem);
            if (parentItemsControl is null)
                return treeViewItem;

            var item = parentItemsControl.ItemContainerGenerator.ItemFromContainer(treeViewItem);
            return item == DependencyProperty.UnsetValue ? treeViewItem : item;
        }

        #endregion Node CheckBoxes & Tri-State Cascading

    }
}
