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
    /// Attached properties, routed events and handlers at the level of a tree view;
    /// this part covers the node check boxes and their tri-state cascading.
    /// </summary>
    public static partial class TreeViewAssist
    {
        #region Node CheckBoxes & Tri-State Cascading

        /// <summary>Identifies the <c>IsCheckBoxVisible</c> attached property.</summary>
        public static readonly DependencyProperty IsCheckBoxVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxVisible",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsCheckBoxVisible</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsCheckBoxVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxVisibleProperty);
        }

        /// <summary>Sets the value of the <c>IsCheckBoxVisible</c> attached property: shows a check box in front of the tree nodes; <c>false</c> by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsCheckBoxVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxVisibleProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IsThreeState</c> attached property.</summary>
        public static readonly DependencyProperty IsThreeStateProperty =
            DependencyProperty.RegisterAttached(
                "IsThreeState",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsThreeState</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsThreeState(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsThreeStateProperty);
        }

        /// <summary>Sets the value of the <c>IsThreeState</c> attached property, letting the node check boxes take the indeterminate state.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsThreeState(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsThreeStateProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Automatically sync the state of <see cref="TreeViewItemAssist.IsCheckedProperty"/>
        /// down to child nodes and up to the parents (supporting the indeterminate <c>null</c> state).
        /// </summary>
        public static readonly DependencyProperty IsCheckBoxCascadingProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxCascading",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsCheckBoxCascading</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsCheckBoxCascading(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxCascadingProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IsCheckBoxCascading</c> attached property: a check state change propagates down to the
        /// child nodes and up to the parents, keeping the indeterminate state in step.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsCheckBoxCascading(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxCascadingProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>CheckCommand</c> attached property.</summary>
        public static readonly DependencyProperty CheckCommandProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommand",
                typeof(ICommand),
                typeof(TreeViewAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>CheckCommand</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ICommand? GetCheckCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CheckCommandProperty);
        }

        /// <summary>Sets the value of the <c>CheckCommand</c> attached property, the command run when the user ticks a node check box.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
