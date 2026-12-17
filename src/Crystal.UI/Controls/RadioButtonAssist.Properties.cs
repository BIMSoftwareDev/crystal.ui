using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class RadioButtonAssist
    {
        #region FocusVisible (:focus-visible)

        private static readonly DependencyPropertyKey IsFocusVisiblePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsFocusVisible",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsFocusVisibleProperty =
            IsFocusVisiblePropertyKey.DependencyProperty;

        public static bool GetIsFocusVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsFocusVisibleProperty);
        }

        private static void OnRadioButtonPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                d.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.FalseBox);
            }
        }

        private static void OnRadioButtonPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is UIElement { IsKeyboardFocused: true } element &&
                e.Key is Key.Tab or Key.Space or Key.Enter or Key.Up or Key.Down or Key.Left or Key.Right)
            {
                element.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.TrueBox);
            }
        }

        private static void OnRadioButtonGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                var isKeyboard = InputManager.Current?.MostRecentInputDevice is KeyboardDevice;
                d.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.Box(isKeyboard));
            }
        }

        private static void OnRadioButtonLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                d.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.FalseBox);
            }
        }

        #endregion FocusVisible (:focus-visible)
        #region Size & Layout

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(RadioButtonSize),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(RadioButtonSize.Md));

        public static RadioButtonSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (RadioButtonSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, RadioButtonSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ContentPlacementProperty =
            DependencyProperty.RegisterAttached(
                "ContentPlacement",
                typeof(RadioButtonContentPlacement),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(RadioButtonContentPlacement.Right));

        public static RadioButtonContentPlacement GetContentPlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (RadioButtonContentPlacement)element.GetValue(ContentPlacementProperty);
        }

        public static void SetContentPlacement(DependencyObject element, RadioButtonContentPlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ContentPlacementProperty, value);
        }

        #endregion Size & Layout
    }
}
