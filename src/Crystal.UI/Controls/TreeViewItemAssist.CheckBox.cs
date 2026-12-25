using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that give a <c>TreeViewItem</c> a check box for selecting nodes, with cascading to the children.
    /// </summary>
    public static partial class TreeViewItemAssist
    {
        #region Node CheckBox

        /// <summary>
        /// Whether the tree view item shows a check box. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty IsCheckBoxVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxVisible",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets the value of the <c>IsCheckBoxVisible</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsCheckBoxVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxVisibleProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IsCheckBoxVisible</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsCheckBoxVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxVisibleProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Checked state of the check box of the tree view item: <c>true</c>, <c>false</c>, or <c>null</c> when the children are only partly checked.
        /// </summary>
        public static readonly DependencyProperty IsCheckedProperty =
            DependencyProperty.RegisterAttached(
                "IsChecked",
                typeof(bool?),
                typeof(TreeViewItemAssist),
                new FrameworkPropertyMetadata(
                    TreeViewAssist.BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsCheckedChanged));

        /// <summary>
        /// Gets the value of the <c>IsChecked</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool? GetIsChecked(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool?)element.GetValue(IsCheckedProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IsChecked</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsChecked(DependencyObject element, bool? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckedProperty, TreeViewAssist.BooleanBoxes.BoxNullable(value));
        }

        internal static readonly DependencyProperty _pendingDescendantCheckStateProperty =
            DependencyProperty.RegisterAttached(
                "PendingDescendantCheckState",
                typeof(bool?),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        internal static readonly DependencyProperty _cascadeHookedProperty =
            DependencyProperty.RegisterAttached(
                "CascadeHooked",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TreeViewItem treeViewItem)
                TreeViewAssist.NotifyItemCheckedChanged(treeViewItem, (bool?)e.NewValue);
        }

        /// <summary>
        /// Command executed when the check box of the tree view item changes state.
        /// </summary>
        public static readonly DependencyProperty CheckCommandProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommand",
                typeof(ICommand),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>CheckCommand</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ICommand? GetCheckCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CheckCommandProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CheckCommand</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCheckCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandProperty, value);
        }

        /// <summary>
        /// Parameter passed to <c>CheckCommand</c> when the check box changes state.
        /// </summary>
        public static readonly DependencyProperty CheckCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommandParameter",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>CheckCommandParameter</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetCheckCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CheckCommandParameterProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CheckCommandParameter</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCheckCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandParameterProperty, value);
        }

        #endregion Node CheckBox
    }
}
