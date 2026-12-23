using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that negates a boolean value.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class NotConverter : IValueConverter
    {
        /// <summary>
        /// Returns the negation of the boolean value, or <c>null</c> when the value is not a boolean.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value as bool?);

        /// <summary>
        /// Returns the negation of the boolean value, so the converter can be used in both directions.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value as bool?);
    }
}