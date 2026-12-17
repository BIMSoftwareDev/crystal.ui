using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TabItemAssist
    {
        #region Per-Tab Closing

        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.RegisterAttached(
                "IsClosable",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static bool GetIsClosable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsClosableProperty);
        }

        public static void SetIsClosable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsClosableProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommand",
                typeof(ICommand),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static ICommand? GetCloseCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CloseCommandProperty);
        }

        public static void SetCloseCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty CloseCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommandParameter",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static object? GetCloseCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CloseCommandParameterProperty);
        }

        public static void SetCloseCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseToolTipProperty =
            DependencyProperty.RegisterAttached(
                "CloseToolTip",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static object? GetCloseToolTip(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CloseToolTipProperty);
        }

        public static void SetCloseToolTip(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseToolTipProperty, value);
        }

        #endregion Per-Tab Closing
    }
}
