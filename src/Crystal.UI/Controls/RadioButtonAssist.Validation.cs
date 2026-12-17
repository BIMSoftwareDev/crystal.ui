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
