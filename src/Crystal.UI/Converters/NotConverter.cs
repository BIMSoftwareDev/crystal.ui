using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that negates a boolean value.
    /// </summary>
    public class NotConverter : IValueConverter
    {
        /// <summary>
        /// Returns the negation of the boolean value, or <c>null</c> when the value is not a boolean.
        /// </summary>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value as bool?);

        /// <summary>
        /// Returns the negation of the boolean value, so the converter can be used in both directions.
        /// </summary>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value as bool?);
    }
}