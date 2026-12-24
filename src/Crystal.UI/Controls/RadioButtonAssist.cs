using System.Globalization;
using Crystal.UI.Converters;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Size of the radio button indicator and its label.</summary>
    public enum RadioButtonSize
    {
        /// <summary>Small size.</summary>
        Sm,
        /// <summary>Default size.</summary>
        Md,
        /// <summary>Large size.</summary>
        Lg
    }

    /// <summary>Side of the indicator that the label of the radio button is placed on.</summary>
    public enum RadioButtonContentPlacement
    {
        /// <summary>Label to the right of the indicator; the default.</summary>
        Right,
        /// <summary>Label to the left of the indicator.</summary>
        Left
    }

    /// <summary>Assist class for <c>RadioButton</c>: extra sizes, label placement and converters for the focus ring.</summary>
    public static partial class RadioButtonAssist
    {
        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        static RadioButtonAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(RadioButton),
                UIElement.PreviewMouseDownEvent,
                new MouseButtonEventHandler(OnRadioButtonPreviewMouseDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(RadioButton),
                UIElement.PreviewKeyDownEvent,
                new KeyEventHandler(OnRadioButtonPreviewKeyDown),
                handledEventsToo: true);

            EventManager.RegisterClassHandler(
                typeof(RadioButton),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnRadioButtonGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(RadioButton),
                UIElement.LostKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnRadioButtonLostKeyboardFocus));
        }

        /// <summary>Converter that turns the size of the indicator into a uniform corner radius of half that size.</summary>
        public static IValueConverter HalfRadiusConverter { get; } = HalfToCornerRadiusConverter.Instance;
        /// <summary>Converter that grows a corner radius by the converter parameter, used to lay out the focus ring around the indicator.</summary>
        public static IValueConverter FocusRingRadiusConverter { get; } = new AddCornerRadiusConverter();


    }
}