using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Combines two numbers into a <c>Point</c> and splits a <c>Point</c> back into its coordinates.
    /// </summary>
    public class PointValueConverter : IMultiValueConverter
    {
        /// <summary>
        /// Combines the two values into a <c>Point</c>; returns an empty point when the values are missing or are not numbers.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values?.Length != 2)
            {
                return new Point();
            }

            if (double.TryParse(values[0].ToString(), out var x) && double.TryParse(values[1].ToString(), out var y))
            {
                return new Point(x, y);
            }

            return new Point();
        }

        /// <summary>
        /// Returns the horizontal and vertical coordinates of the given <c>Point</c>, or an empty array when the value is not a point.
        /// </summary>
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