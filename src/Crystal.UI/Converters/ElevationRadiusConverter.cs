using System.Globalization;
using System.Windows.Data;
using Crystal.UI.Theming;

namespace Crystal.UI.Controls
{
    /// <summary>Converter that turns an elevation into the blur radius of its shadow.</summary>
    public class ElevationRadiusConverter : IValueConverter
    {
        /// <summary>Factor applied to the blur radius of the shadow; defaults to 1.</summary>
        public double Multiplier { get; set; } = 1.0;

        /// <summary>Returns the blur radius of the shadow multiplied by <c>Multiplier</c>, or zero for <c>None</c>.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Elevation elevation && elevation != Elevation.None)
            {
                return (ElevationInfo.GetDropShadow((int)elevation)?.BlurRadius ?? 0) * Multiplier;
            }

            return 0;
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
