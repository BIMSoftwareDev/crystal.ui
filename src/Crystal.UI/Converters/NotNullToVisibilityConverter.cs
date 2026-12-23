using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that shows its target while the bound value is not <c>null</c>.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class NotNullToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Visibility returned when the value is <c>null</c>. <c>Collapsed</c> by default.
        /// </summary>
        public Visibility NullValue { get; set; } = Visibility.Collapsed;

        /// <summary>
        /// Returns <c>NullValue</c> when the value is <c>null</c> and <c>Visible</c> otherwise.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value == null
                ? NullValue
                : Visibility.Visible;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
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