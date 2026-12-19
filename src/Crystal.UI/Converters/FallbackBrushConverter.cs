using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    internal class FallbackBrushConverter : IMultiValueConverter
    {
        /// <summary>Returns the first solid color brush whose color is neither the default color nor transparent, or null when there is none.</summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            return values?
                .OfType<SolidColorBrush>()
                .FirstOrDefault(x => x.Color != default && x.Color != Colors.Transparent);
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