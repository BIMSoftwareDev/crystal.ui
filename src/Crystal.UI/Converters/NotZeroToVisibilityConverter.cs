using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Shows an element when its numeric value is not zero and collapses it otherwise.</summary>
    public class NotZeroToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Returns <c>Visibility.Visible</c> when the value parses to a non-zero number and
        /// <c>Visibility.Collapsed</c> otherwise.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            double.TryParse((value ?? "").ToString(), out var val);
            return Math.Abs(val) > 0.0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}