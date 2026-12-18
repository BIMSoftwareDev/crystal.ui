using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    /// <summary>Picks a light or a dark brush according to the perceived brightness of the source colour.</summary>
    public class BrushRoundConverter : IValueConverter
    {
        /// <summary>Brush returned for light source colours; white by default.</summary>
        public Brush HighValue { get; set; } = Brushes.White;
        /// <summary>Brush returned for dark source colours; black by default.</summary>
        public Brush LowValue { get; set; } = Brushes.Black;

        /// <summary>
        /// Returns <c>HighValue</c> or <c>LowValue</c> according to the brightness of the source solid
        /// colour brush, or <c>null</c> when the value is not a solid colour brush.
        /// </summary>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not SolidColorBrush solidColorBrush)
            {
                return null;
            }

            var color = solidColorBrush.Color;

            var brightness = 0.3 * color.R + 0.59 * color.G + 0.11 * color.B;
            return brightness < 123 ? LowValue : HighValue;
        }

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}