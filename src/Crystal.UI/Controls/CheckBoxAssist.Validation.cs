using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties of a <c>CheckBox</c>: its content, template parts and validation state.</summary>
    public static partial class CheckBoxAssist
    {
        #region Validation & Error State

        /// <summary>Identifies the <c>IsInvalid</c> attached property.</summary>
        public static readonly DependencyProperty IsInvalidProperty =
            DependencyProperty.RegisterAttached(
                "IsInvalid",
                typeof(bool),
                typeof(CheckBoxAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>IsInvalid</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsInvalid(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsInvalidProperty);
        }

        /// <summary>Sets the value of the <c>IsInvalid</c> attached property, marking the element as failing validation.</summary>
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
                typeof(CheckBoxAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read-only <c>HasErrorText</c> attached property.</summary>
        public static readonly DependencyProperty HasErrorTextProperty =
            HasErrorTextPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasErrorText</c> attached property for the specified element:
        /// <c>true</c> while <c>ErrorText</c> holds any non-blank text.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasErrorText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasErrorTextProperty);
        }

        /// <summary>Identifies the <c>ErrorText</c> attached property.</summary>
        public static readonly DependencyProperty ErrorTextProperty =
            DependencyProperty.RegisterAttached(
                "ErrorText",
                typeof(string),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null, OnErrorTextChanged));

        /// <summary>Gets the value of the <c>ErrorText</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetErrorText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(ErrorTextProperty);
        }

        /// <summary>Sets the value of the <c>ErrorText</c> attached property; a non-blank text turns <c>HasErrorText</c> on.</summary>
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

        private sealed class AddCornerRadiusConverter : IValueConverter
        {
            /// <summary>
            /// Grows every corner of the source corner radius by the offset given as the converter parameter
            /// (2 when the parameter is neither a number nor a numeric string), clamping the result at zero.
            /// </summary>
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

            /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
            /// <param name="value">The value that the binding target produces.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
                => Binding.DoNothing;
        }

        private sealed class HalfToCornerRadiusConverter : IValueConverter
        {
            /// <summary>
            /// Returns a uniform corner radius of half the size given by the value, or an empty radius when the value
            /// is not a positive finite number.
            /// </summary>
            /// <param name="value">The value produced by the binding source.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
            public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                if (value is double size && !double.IsNaN(size) && !double.IsInfinity(size) && size > 0.0)
                {
                    return new CornerRadius(size * 0.5);
                }

                return default(CornerRadius);
            }

            /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
            /// <param name="value">The value that the binding target produces.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
                => Binding.DoNothing;
        }

        private sealed class SwitchThumbOffsetMultiConverter : IMultiValueConverter
        {
            /// <summary>
            /// Computes the offset of a switch thumb: the free travel left after the thumb width, multiplied by the
            /// progress given as the third value. Returns 0 when a value is missing or not a number.
            /// </summary>
            /// <param name="values">The values produced by the binding sources.</param>
            /// <param name="targetType">The type of the binding target property.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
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

            /// <summary>Not supported; the converter is one-way only.</summary>
            /// <param name="value">The value that the binding target produces.</param>
            /// <param name="targetTypes">The types of the binding target properties.</param>
            /// <param name="parameter">The converter parameter to use.</param>
            /// <param name="culture">The culture to use in the conversion.</param>
            public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
                => throw new NotSupportedException();
        }

        #endregion Internal Converters
    }
}
