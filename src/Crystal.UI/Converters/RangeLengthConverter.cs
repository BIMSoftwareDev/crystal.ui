using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converts a value within a range and the length of the container to the length of the filled part of the range.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class RangeLengthConverter : IMultiValueConverter
    {
        /// <summary>Returns the part of the container length that corresponds to the position of the value within the minimum and maximum values, limited to the container length; the values are the minimum, the maximum, the value and the container length.</summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object[]? values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is not { Length: 4 } || values.Any(v => v == null)
                                            || !double.TryParse(values[0].ToString(), out var min)
                                            || !double.TryParse(values[1].ToString(), out var max)
                                            || !double.TryParse(values[2].ToString(), out var value)
                                            || !double.TryParse(values[3].ToString(), out var containerLength))
            {
                return Binding.DoNothing;
            }

            var percent = (value - min) / (max - min);
            var length = percent * containerLength;

            return length > containerLength ? containerLength : length;
        }

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}