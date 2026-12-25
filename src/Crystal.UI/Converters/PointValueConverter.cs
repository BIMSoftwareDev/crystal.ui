using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Combines two numbers into a <c>Point</c> and splits a <c>Point</c> back into its coordinates.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class PointValueConverter : IMultiValueConverter
    {
        /// <summary>
        /// Combines the two values into a <c>Point</c>; returns an empty point when the values are missing or are not numbers.
        /// </summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values?.Length != 2)
            {
                return new Point();
            }

            if (TryConvertToDouble(values[0], culture, out var x) && TryConvertToDouble(values[1], culture, out var y))
            {
                return new Point(x, y);
            }

            return new Point();
        }

        // Culture-correct numeric read (round-15 F15-I18N-03): numeric values convert
        // directly with the binding culture; strings parse with that same culture
        // instead of round-tripping through ambient-culture ToString()/TryParse().
        private static bool TryConvertToDouble(object? value, CultureInfo culture, out double result)
        {
            if (value is string text)
            {
                return double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out result);
            }

            if (value is null || value is bool)
            {
                result = 0.0;
                return false;
            }

            try
            {
                result = System.Convert.ToDouble(value, culture);
                return true;
            }
            catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
            {
                result = 0.0;
                return false;
            }
        }

        /// <summary>
        /// Returns the horizontal and vertical coordinates of the given <c>Point</c>, or an empty array when the value is not a point.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value is Point point)
            {
                return [point.X, point.Y];
            }

            return [];
        }
    }
}