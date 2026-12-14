using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class NotConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value as bool?);

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value as bool?);
    }
}