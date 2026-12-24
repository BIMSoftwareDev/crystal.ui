using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Grows every corner of the source corner radius by the offset given as the converter parameter
    /// (2 when the parameter is neither a number nor a numeric string), clamping the result at zero.
    /// Shared by the check-box and radio-button focus-ring radius bindings (F10-ARCH-07: the two
    /// private copies were equivalent and diverged independently).
    /// </summary>
    internal sealed class AddCornerRadiusConverter : IValueConverter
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
}
