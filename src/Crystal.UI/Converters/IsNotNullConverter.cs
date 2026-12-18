using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converts a value to <c>true</c> when it is not null.
    /// </summary>
    public class IsNotNullConverter : IValueConverter
    {
        /// <summary>
        /// Returns <c>true</c> when the value is not <c>null</c>.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value != null;

        /// <summary>
        /// Not supported; the conversion is one way only.
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}