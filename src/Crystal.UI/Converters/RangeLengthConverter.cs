using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class RangeLengthConverter : IMultiValueConverter
    {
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

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}