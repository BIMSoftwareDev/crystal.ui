using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Value converter that shows an element when the bound value equals the converter parameter.
    /// </summary>
    public class EqualityToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Returns <c>Visibility.Visible</c> when <c>value</c> is not null and equals <c>parameter</c>;
        /// otherwise <c>Visibility.Collapsed</c>.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value != null && value.Equals(parameter))
            {
                return Visibility.Visible;
            }

            return Visibility.Collapsed;
        }

        /// <summary>Not supported: always throws <c>NotImplementedException</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}