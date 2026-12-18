using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that tells whether a bound value is a non-zero number.</summary>
    public class NotZeroConverter : IValueConverter
    {
        /// <summary>Returns <c>true</c> for a numeric value other than zero, <c>false</c> for zero, and <c>null</c> when the value is not numeric.</summary>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (double.TryParse((value ?? "").ToString(), out var val))
            {
                return Math.Abs(val) > 0.0;
            }

            return null;
        }

        /// <summary>Not supported: returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}