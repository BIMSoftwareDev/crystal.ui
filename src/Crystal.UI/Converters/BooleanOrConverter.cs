using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class BooleanOrConverter : IMultiValueConverter
    {
        public object Convert(object[]? values, Type targetType, object? parameter, CultureInfo culture)
        {
            var result = false;

            if (values == null)
                return result;

            for (var i = 0; i < values.Length && !result; i++)
            {
                if (values[i] is bool b)
                {
                    result = result || b;
                }
            }

            return result;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}