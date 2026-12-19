using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>RadioButtonAssist part with the validation state of a radio button: the invalid flag and the error text shown as its helper text.</summary>
    public static partial class RadioButtonAssist
    {
        #region Validation & Error State

        /// <summary>Identifies the attached property that says whether the radio button failed validation. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty IsInvalidProperty =
            DependencyProperty.RegisterAttached(
                "IsInvalid",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets whether the radio button failed validation.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsInvalid(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsInvalidProperty);
        }

        /// <summary>Sets whether the radio button failed validation.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>Identifies the attached read-only property that says whether an error text is set.</summary>
        public static readonly DependencyProperty HasErrorTextProperty =
            HasErrorTextPropertyKey.DependencyProperty;

        /// <summary>Gets whether an error text is set for the radio button.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasErrorText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasErrorTextProperty);
        }

        /// <summary>Identifies the attached property that holds the validation error text of the radio button.</summary>
        public static readonly DependencyProperty ErrorTextProperty =
            DependencyProperty.RegisterAttached(
                "ErrorText",
                typeof(string),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null, OnErrorTextChanged));

        /// <summary>Gets the validation error text of the radio button.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetErrorText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(ErrorTextProperty);
        }

        /// <summary>Sets the validation error text of the radio button; a non-blank text also sets the has error text flag.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
            /// <summary>Returns a uniform corner radius of half the given size plus the offset taken from the converter parameter.</summary>
            /// <param name="value">The value produced by the binding source.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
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

            /// <summary>Not supported: always returns <c>Binding.DoNothing</c>.</summary>
            /// <param name="value">The value that the binding target produces.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
                => Binding.DoNothing;
        }

        private sealed class AddCornerRadiusConverter : IValueConverter
        {
            /// <summary>Returns the given corner radius with the offset from the converter parameter (2 by default) added to every corner.</summary>
            /// <param name="value">The value produced by the binding source.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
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

            /// <summary>Not supported: always returns <c>Binding.DoNothing</c>.</summary>
            /// <param name="value">The value that the binding target produces.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
                => Binding.DoNothing;
        }

        #endregion Internal Converters
    }
}
