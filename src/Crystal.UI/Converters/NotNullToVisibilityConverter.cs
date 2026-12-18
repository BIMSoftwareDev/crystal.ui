using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that shows its target while the bound value is not <c>null</c>.
    /// </summary>
    public class NotNullToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Visibility returned when the value is <c>null</c>. <c>Collapsed</c> by default.
        /// </summary>
        public Visibility NullValue { get; set; } = Visibility.Collapsed;

        /// <summary>
        /// Returns <c>NullValue</c> when the value is <c>null</c> and <c>Visible</c> otherwise.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value == null
                ? NullValue
                : Visibility.Visible;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}