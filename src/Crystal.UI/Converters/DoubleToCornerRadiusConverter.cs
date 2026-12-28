using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class DoubleToCornerRadiusConverter : IValueConverter
    {
        /// <summary>Gets the shared instance of the converter, for use in XAML.</summary>
        public static readonly DoubleToCornerRadiusConverter Instance = new();

        /// <summary>Returns a corner radius built from the given number, clamped to zero when it is negative or not finite.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var radius = (double)(value ?? throw new ArgumentNullException(nameof(value)));

            // Round-20 F20-CMP-07: Math.Max propagates NaN and +Infinity straight into
            // the CornerRadius; a non-finite or negative binding result means no radius.
            if (double.IsNaN(radius) || double.IsInfinity(radius) || radius < 0)
            {
                radius = 0;
            }

            return new CornerRadius(radius);
        }

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}