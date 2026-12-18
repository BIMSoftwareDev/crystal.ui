using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Value converter that turns a value into a boolean telling whether it is present:
    /// a non-blank string or any other non-null object.
    /// </summary>
    public class NotNullBooleanConverter : IValueConverter
    {
        /// <summary>Returns <c>true</c> for a non-whitespace string or any other non-null value, <c>false</c> otherwise.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string str)
            {
                return !string.IsNullOrWhiteSpace(str);
            }

            return value != null;
        }

        /// <summary>Not supported: always returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}