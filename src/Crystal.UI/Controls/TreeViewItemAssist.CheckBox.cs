using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TreeViewItemAssist
    {
        #region Node CheckBox

        public static readonly DependencyProperty IsCheckBoxVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsCheckBoxVisible",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetIsCheckBoxVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsCheckBoxVisibleProperty);
        }

        public static void SetIsCheckBoxVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckBoxVisibleProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsCheckedProperty =
            DependencyProperty.RegisterAttached(
                "IsChecked",
                typeof(bool?),
                typeof(TreeViewItemAssist),
                new FrameworkPropertyMetadata(
                    TreeViewAssist.BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsCheckedChanged));

        public static bool? GetIsChecked(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool?)element.GetValue(IsCheckedProperty);
        }

        public static void SetIsChecked(DependencyObject element, bool? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsCheckedProperty, TreeViewAssist.BooleanBoxes.BoxNullable(value));
        }

        private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TreeViewItem treeViewItem)
                TreeViewAssist.NotifyItemCheckedChanged(treeViewItem, (bool?)e.NewValue);
        }

        public static readonly DependencyProperty CheckCommandProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommand",
                typeof(ICommand),
                typeof(TreeViewItemAssist),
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

        public static readonly DependencyProperty CheckCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "CheckCommandParameter",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static object? GetCheckCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CheckCommandParameterProperty);
        }

        public static void SetCheckCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckCommandParameterProperty, value);
        }

        #endregion Node CheckBox
    }
}
