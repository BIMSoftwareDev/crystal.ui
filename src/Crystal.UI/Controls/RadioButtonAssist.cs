using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum RadioButtonSize
    {
        Sm,
        Md,
        Lg
    }

    public enum RadioButtonContentPlacement
    {
        Right,
        Left
    }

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

        public static IValueConverter HalfRadiusConverter { get; } = new HalfToCornerRadiusConverter();
        public static IValueConverter FocusRingRadiusConverter { get; } = new AddCornerRadiusConverter();


    }
}