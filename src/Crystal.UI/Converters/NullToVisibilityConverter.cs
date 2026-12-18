using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that maps a <c>null</c> value to one visibility and any other value to another.</summary>
    public class NullableToVisibilityConverter : IValueConverter
    {
        /// <summary>Visibility returned when the bound value is <c>null</c>; defaults to <c>Collapsed</c>.</summary>
        public Visibility NullValue { get; set; } = Visibility.Collapsed;
        /// <summary>Visibility returned when the bound value is not <c>null</c>; defaults to <c>Visible</c>.</summary>
        public Visibility NotNullValue { get; set; } = Visibility.Visible;

        /// <summary>Returns <c>NullValue</c> for a <c>null</c> input and <c>NotNullValue</c> otherwise.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value == null
                ? NullValue
                : NotNullValue;
        }

        /// <summary>Not supported: returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}