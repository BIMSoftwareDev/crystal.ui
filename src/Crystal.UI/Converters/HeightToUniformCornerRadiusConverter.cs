using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that turns a height into a uniform corner radius, giving a control pill-shaped ends.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class HeightToUniformCornerRadiusConverter : IValueConverter
    {
        /// <summary>Returns half of the bound height, so both ends of a control become fully rounded.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => (double)(value ?? throw new ArgumentNullException(nameof(value))) / 2;

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}