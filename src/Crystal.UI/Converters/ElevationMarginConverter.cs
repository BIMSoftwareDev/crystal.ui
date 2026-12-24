using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Crystal.UI.Theming;

namespace Crystal.UI.Controls
{
    /// <summary>Converter that turns an elevation into a margin wide enough to hold the blur of its shadow.</summary>
    public class ElevationMarginConverter : IValueConverter
    {
        /// <summary>Returns a uniform margin as wide as the blur radius of the shadow, or zero for <c>None</c>.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Elevation elevation && elevation != Elevation.None)
            {
                return new Thickness(ElevationInfo.GetDropShadow((int)elevation)?.BlurRadius ?? 0);
            }

            return new Thickness(0);
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
