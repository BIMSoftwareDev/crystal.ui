using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    internal class FallbackBrushConverter : IMultiValueConverter
    {
        /// <summary>Returns the first solid color brush whose color is neither the default color nor transparent, or null when there is none.</summary>
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            return values?
                .OfType<SolidColorBrush>()
                .FirstOrDefault(x => x.Color != default && x.Color != Colors.Transparent);
        }

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}