using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that customize the size, content placement and focus visuals of a <c>RadioButton</c>.
    /// </summary>
    public static partial class RadioButtonAssist
    {
        #region FocusVisible (:focus-visible)

        private static readonly DependencyPropertyKey IsFocusVisiblePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsFocusVisible",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the read-only attached property that tells whether the focus ring should be shown, following the focus-visible behaviour of the web.
        /// </summary>
        public static readonly DependencyProperty IsFocusVisibleProperty =
            IsFocusVisiblePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether the focus ring of the radio button should be visible.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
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

        /// <summary>
        /// Identifies the <c>Size</c> attached property.
        /// Default is <c>RadioButtonSize.Md</c>.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(RadioButtonSize),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(RadioButtonSize.Md));

        /// <summary>
        /// Gets the value of the <c>Size</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static RadioButtonSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (RadioButtonSize)element.GetValue(SizeProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Size</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSize(DependencyObject element, RadioButtonSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ContentPlacement</c> attached property.
        /// Default is <c>RadioButtonContentPlacement.Right</c>.
        /// </summary>
        public static readonly DependencyProperty ContentPlacementProperty =
            DependencyProperty.RegisterAttached(
                "ContentPlacement",
                typeof(RadioButtonContentPlacement),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(RadioButtonContentPlacement.Right));

        /// <summary>
        /// Gets the value of the <c>ContentPlacement</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static RadioButtonContentPlacement GetContentPlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (RadioButtonContentPlacement)element.GetValue(ContentPlacementProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ContentPlacement</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetContentPlacement(DependencyObject element, RadioButtonContentPlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ContentPlacementProperty, value);
        }

        #endregion Size & Layout
    }
}
