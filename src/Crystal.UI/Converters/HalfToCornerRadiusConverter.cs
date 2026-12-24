using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Returns a uniform corner radius of half the given size plus the offset taken from the
    /// converter parameter (round-11 F11-ARCH-05: one shared implementation for the former
    /// diverged CheckBox/RadioButton copies; with no parameter the offset is 0, which
    /// reproduces the CheckBox behavior exactly).
    /// </summary>
    internal sealed class HalfToCornerRadiusConverter : IValueConverter
    {
        /// <summary>The shared converter instance.</summary>
        internal static readonly HalfToCornerRadiusConverter Instance = new();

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
}
