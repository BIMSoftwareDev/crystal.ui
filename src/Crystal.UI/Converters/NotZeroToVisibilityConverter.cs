using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Shows an element when its numeric value is not zero and collapses it otherwise.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class NotZeroToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Returns <c>Visibility.Visible</c> when the value parses to a non-zero number and
        /// <c>Visibility.Collapsed</c> otherwise.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            TryConvertToDouble(value, culture, out var val);
            return Math.Abs(val) > 0.0 ? Visibility.Visible : Visibility.Collapsed;
        }

        // Culture-correct numeric read (round-15 F15-I18N-03): numeric values convert
        // directly with the binding culture; strings parse with that same culture
        // instead of round-tripping through ambient-culture ToString()/TryParse().
        private static bool TryConvertToDouble(object? value, CultureInfo culture, out double result)
        {
            if (value is string text)
            {
                return double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out result);
            }

            if (value is null || value is bool)
            {
                result = 0.0;
                return false;
            }

            try
            {
                result = System.Convert.ToDouble(value, culture);
                return true;
            }
            catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
            {
                result = 0.0;
                return false;
            }
        }

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}