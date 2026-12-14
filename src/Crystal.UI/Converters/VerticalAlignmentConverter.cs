using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class VerticalAlignmentConverter : IValueConverter
    {
        public VerticalAlignment StretchReplacement { get; set; } = VerticalAlignment.Top;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is VerticalAlignment.Stretch
                ? StretchReplacement
                : value;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}