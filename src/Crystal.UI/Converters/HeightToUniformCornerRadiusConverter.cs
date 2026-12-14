using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class HeightToUniformCornerRadiusConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => (double)(value ?? throw new ArgumentNullException(nameof(value))) / 2;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}