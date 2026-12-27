using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    /// <summary>Creates a copy of a solid colour brush with the opacity given by the converter parameter.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class BrushOpacityConverter : IValueConverter
    {
        /// <summary>
        /// Returns a new <c>SolidColorBrush</c> with the colour of the source brush and the opacity
        /// read from the converter parameter, or <c>null</c> when the value is not a solid colour brush.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not SolidColorBrush brush)
                return null;

            // Binding culture (round-16 F16-I18N-05), matching the documented parameter.
            var opacity = System.Convert.ToDouble(parameter, culture);

            return new SolidColorBrush(brush.Color)
            {
                Opacity = opacity
            };
        }

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}