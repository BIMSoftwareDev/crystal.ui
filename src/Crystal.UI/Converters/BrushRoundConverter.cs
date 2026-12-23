using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    /// <summary>Picks a light or a dark brush according to the perceived brightness of the source colour.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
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
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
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
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}