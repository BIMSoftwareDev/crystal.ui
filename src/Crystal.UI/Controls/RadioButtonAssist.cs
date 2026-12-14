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

    public static class RadioButtonAssist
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

        #region Indicator Geometry & Brushes

        public static readonly DependencyProperty IndicatorSizeProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(16.0));

        public static double GetIndicatorSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorSizeProperty);
        }

        public static void SetIndicatorSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorSizeProperty, value);
        }

        public static readonly DependencyProperty DotSizeProperty =
            DependencyProperty.RegisterAttached(
                "DotSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(6.0));

        public static double GetDotSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(DotSizeProperty);
        }

        public static void SetDotSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DotSizeProperty, value);
        }

        /// <summary>
        /// Радиус скругления контейнера для карточного стиля CrystalCardRadioButton.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(new CornerRadius(8.0)));

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty CheckedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedBackground",
                typeof(Brush),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null));

        public static Brush? GetCheckedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedBackgroundProperty);
        }

        public static void SetCheckedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedBackgroundProperty, value);
        }

        public static readonly DependencyProperty CheckedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedForeground",
                typeof(Brush),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null));

        public static Brush? GetCheckedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedForegroundProperty);
        }

        public static void SetCheckedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedForegroundProperty, value);
        }

        #endregion Indicator Geometry & Brushes

        #region HelperText

        private static readonly DependencyPropertyKey HasHelperTextPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHelperText",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHelperTextProperty =
            HasHelperTextPropertyKey.DependencyProperty;

        public static bool GetHasHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHelperTextProperty);
        }

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(string),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null, OnHelperTextChanged));

        public static string? GetHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(HelperTextProperty);
        }

        public static void SetHelperText(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextProperty, value);
        }

        private static void OnHelperTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasText = !string.IsNullOrWhiteSpace(e.NewValue as string);
            d.SetValue(HasHelperTextPropertyKey, BooleanBoxes.Box(hasText));
        }

        public static readonly DependencyProperty HelperTextForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextForeground",
                typeof(Brush),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null));

        public static Brush? GetHelperTextForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HelperTextForegroundProperty);
        }

        public static void SetHelperTextForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextForegroundProperty, value);
        }

        public static readonly DependencyProperty HelperTextFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new PropertyMetadata(12.0));

        public static double GetHelperTextFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(HelperTextFontSizeProperty);
        }

        public static void SetHelperTextFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontSizeProperty, value);
        }

        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(RadioButtonAssist),
                new PropertyMetadata(FontWeights.Regular));

        public static FontWeight GetHelperTextFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(HelperTextFontWeightProperty);
        }

        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontWeightProperty, value);
        }

        #endregion HelperText

        #region Validation & Error State

        public static readonly DependencyProperty IsInvalidProperty =
            DependencyProperty.RegisterAttached(
                "IsInvalid",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsInvalid(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsInvalidProperty);
        }

        public static void SetIsInvalid(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsInvalidProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyPropertyKey HasErrorTextPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasErrorText",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasErrorTextProperty =
            HasErrorTextPropertyKey.DependencyProperty;

        public static bool GetHasErrorText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasErrorTextProperty);
        }

        public static readonly DependencyProperty ErrorTextProperty =
            DependencyProperty.RegisterAttached(
                "ErrorText",
                typeof(string),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null, OnErrorTextChanged));

        public static string? GetErrorText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(ErrorTextProperty);
        }

        public static void SetErrorText(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ErrorTextProperty, value);
        }

        private static void OnErrorTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasError = !string.IsNullOrWhiteSpace(e.NewValue as string);
            d.SetValue(HasErrorTextPropertyKey, BooleanBoxes.Box(hasError));
        }

        #endregion Validation & Error State

        #region Internal Converters

        private sealed class HalfToCornerRadiusConverter : IValueConverter
        {
            public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                var offset = 0.0;
                if (parameter is double d)
                {
                    offset = d;
                }
                else if (parameter is string s &&
                         double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                {
                    offset = parsed;
                }

                if (value is double size && !double.IsNaN(size) && !double.IsInfinity(size) && size > 0.0)
                {
                    return new CornerRadius(Math.Max(0.0, size * 0.5 + offset));
                }

                return new CornerRadius(Math.Max(0.0, offset));
            }

            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
                => Binding.DoNothing;
        }

        private sealed class AddCornerRadiusConverter : IValueConverter
        {
            public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                var offset = 2.0;
                if (parameter is double d)
                {
                    offset = d;
                }
                else if (parameter is string s &&
                         double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                {
                    offset = parsed;
                }

                if (value is CornerRadius cr)
                {
                    return new CornerRadius(
                        Math.Max(0.0, cr.TopLeft + offset),
                        Math.Max(0.0, cr.TopRight + offset),
                        Math.Max(0.0, cr.BottomRight + offset),
                        Math.Max(0.0, cr.BottomLeft + offset));
                }

                return new CornerRadius(Math.Max(0.0, offset));
            }

            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
                => Binding.DoNothing;
        }

        #endregion Internal Converters
    }
}