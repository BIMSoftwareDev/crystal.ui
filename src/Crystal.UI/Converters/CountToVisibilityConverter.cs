using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that shows its target when the bound count is greater than zero and hides it otherwise.
    /// </summary>
    public class CountToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Visibility returned when the count is greater than zero. <c>Visible</c> by default.
        /// </summary>
        public Visibility TrueValue { get; set; } = Visibility.Visible;
        /// <summary>
        /// Visibility returned when the count is zero or the value is not a number. <c>Collapsed</c> by default.
        /// </summary>
        public Visibility FalseValue { get; set; } = Visibility.Collapsed;

        /// <summary>
        /// Returns <c>TrueValue</c> when the value is greater than zero and <c>FalseValue</c> otherwise.
        /// </summary>
        public virtual object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is > 0
                ? TrueValue
                : FalseValue;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        public virtual object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}