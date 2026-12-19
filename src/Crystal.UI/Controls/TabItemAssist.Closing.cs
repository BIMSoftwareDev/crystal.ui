using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Provides attached properties that configure the icon, the close button and the tooltips of a tab item.</summary>
    public static partial class TabItemAssist
    {
        #region Per-Tab Closing

        /// <summary>Identifies the <c>IsClosable</c> attached property.</summary>
        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.RegisterAttached(
                "IsClosable",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsClosable</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsClosable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsClosableProperty);
        }

        /// <summary>Sets the value of the <c>IsClosable</c> attached property, which shows a close button on the tab item; disabled by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIsClosable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsClosableProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>CloseCommand</c> attached property.</summary>
        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommand",
                typeof(ICommand),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>CloseCommand</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ICommand? GetCloseCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CloseCommandProperty);
        }

        /// <summary>Sets the value of the <c>CloseCommand</c> attached property, the command executed by the close button of the tab item.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCloseCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandProperty, value);
        }

        /// <summary>Identifies the <c>CloseCommandParameter</c> attached property.</summary>
        public static readonly DependencyProperty CloseCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommandParameter",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>CloseCommandParameter</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetCloseCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CloseCommandParameterProperty);
        }

        /// <summary>Sets the value of the <c>CloseCommandParameter</c> attached property, the parameter passed to the close command of the tab item.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCloseCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandParameterProperty, value);
        }

        /// <summary>Identifies the <c>CloseToolTip</c> attached property.</summary>
        public static readonly DependencyProperty CloseToolTipProperty =
            DependencyProperty.RegisterAttached(
                "CloseToolTip",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>CloseToolTip</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetCloseToolTip(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(CloseToolTipProperty);
        }

        /// <summary>Sets the value of the <c>CloseToolTip</c> attached property, the tooltip shown on the close button of the tab item.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCloseToolTip(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseToolTipProperty, value);
        }

        #endregion Per-Tab Closing
    }
}
