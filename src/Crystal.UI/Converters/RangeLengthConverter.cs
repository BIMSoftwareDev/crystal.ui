using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converts a value within a range and the length of the container to the length of the filled part of the range.</summary>
    public class RangeLengthConverter : IMultiValueConverter
    {
        /// <summary>Returns the part of the container length that corresponds to the position of the value within the minimum and maximum values, limited to the container length; the values are the minimum, the maximum, the value and the container length.</summary>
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
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}