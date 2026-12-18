using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    /// <summary>Creates a copy of a solid colour brush with the opacity given by the converter parameter.</summary>
    public class BrushOpacityConverter : IValueConverter
    {
        /// <summary>
        /// Returns a new <c>SolidColorBrush</c> with the colour of the source brush and the opacity
        /// read from the converter parameter, or <c>null</c> when the value is not a solid colour brush.
        /// </summary>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not SolidColorBrush brush)
                return null;

            var opacity = System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture);

            return new SolidColorBrush(brush.Color)
            {
                Opacity = opacity
            };
        }

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}