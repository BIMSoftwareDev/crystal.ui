using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum CheckBoxSize
    {
        Sm,
        Md,
        Lg
    }

    public enum CheckBoxContentPlacement
    {
        Right,
        Left
    }

    public static class CheckBoxAssist
    {
        public static IValueConverter FocusRingRadiusConverter { get; } = new AddCornerRadiusConverter();
        public static IValueConverter HalfRadiusConverter { get; } = new HalfToCornerRadiusConverter();
        public static IMultiValueConverter ThumbOffsetConverter { get; } = new SwitchThumbOffsetMultiConverter();

        #region Size & Layout

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CheckBoxSize),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(CheckBoxSize.Md));

        public static CheckBoxSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CheckBoxSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CheckBoxSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ContentPlacementProperty =
            DependencyProperty.RegisterAttached(
                "ContentPlacement",
                typeof(CheckBoxContentPlacement),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(CheckBoxContentPlacement.Right));

        public static CheckBoxContentPlacement GetContentPlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CheckBoxContentPlacement)element.GetValue(ContentPlacementProperty);
        }

        public static void SetContentPlacement(DependencyObject element, CheckBoxContentPlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ContentPlacementProperty, value);
        }

        #endregion Size & Layout

        #region Indicator Geometry & Brushes

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(new CornerRadius(4.0)));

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

        public static readonly DependencyProperty IndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorWidth",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(16.0));

        public static double GetIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorWidthProperty);
        }

        public static void SetIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorWidthProperty, value);
        }

        public static readonly DependencyProperty IndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorHeight",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(16.0));

        public static double GetIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorHeightProperty);
        }

        public static void SetIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorHeightProperty, value);
        }

        public static readonly DependencyProperty ThumbSizeProperty =
            DependencyProperty.RegisterAttached(
                "ThumbSize",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(14.0));

        public static double GetThumbSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ThumbSizeProperty);
        }

        public static void SetThumbSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbSizeProperty, value);
        }

        public static readonly DependencyProperty CheckedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedBackground",
                typeof(Brush),
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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

        public static readonly DependencyProperty ThumbBrushProperty =
            DependencyProperty.RegisterAttached(
                "ThumbBrush",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        public static Brush? GetThumbBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ThumbBrushProperty);
        }

        public static void SetThumbBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbBrushProperty, value);
        }

        /// <summary>
        /// Нормализованный прогресс положения бегунка Switch (0.0 — выкл, 0.5 — неопределённо, 1.0 — вкл).
        /// Анимируется через VisualStateManager без привязки к пиксельным размерам.
        /// </summary>
        public static readonly DependencyProperty ThumbProgressProperty =
            DependencyProperty.RegisterAttached(
                "ThumbProgress",
                typeof(double),
                typeof(CheckBoxAssist),
                new PropertyMetadata(0.0));

        public static double GetThumbProgress(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ThumbProgressProperty);
        }

        public static void SetThumbProgress(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbProgressProperty, value);
        }

        #endregion Indicator Geometry & Brushes

        #region HelperText

        private static readonly DependencyPropertyKey HasHelperTextPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHelperText",
                typeof(bool),
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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
                typeof(CheckBoxAssist),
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

        private sealed class HalfToCornerRadiusConverter : IValueConverter
        {
            public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                if (value is double size && !double.IsNaN(size) && !double.IsInfinity(size) && size > 0.0)
                {
                    return new CornerRadius(size * 0.5);
                }

                return default(CornerRadius);
            }

            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
                => Binding.DoNothing;
        }

        private sealed class SwitchThumbOffsetMultiConverter : IMultiValueConverter
        {
            public object Convert(object[]? values, Type targetType, object? parameter, CultureInfo culture)
            {
                if (values is null || values.Length < 3)
                {
                    return 0.0;
                }

                if (values[0] is not double trackInnerWidth ||
                    values[1] is not double thumbWidth ||
                    values[2] is not double progress ||
                    double.IsNaN(trackInnerWidth) ||
                    double.IsNaN(thumbWidth) ||
                    double.IsNaN(progress))
                {
                    return 0.0;
                }

                return Math.Max(0.0, trackInnerWidth - thumbWidth) * progress;
            }

            public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
                => throw new NotSupportedException();
        }

        #endregion Internal Converters
    }
}