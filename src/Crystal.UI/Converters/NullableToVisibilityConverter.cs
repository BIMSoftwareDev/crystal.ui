using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that maps a <c>null</c> value to one visibility and any other value to another.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class NullableToVisibilityConverter : IValueConverter
    {
        /// <summary>Visibility returned when the bound value is <c>null</c>; defaults to <c>Collapsed</c>.</summary>
        public Visibility NullValue { get; set; } = Visibility.Collapsed;
        /// <summary>Visibility returned when the bound value is not <c>null</c>; defaults to <c>Visible</c>.</summary>
        public Visibility NotNullValue { get; set; } = Visibility.Visible;

        /// <summary>Returns <c>NullValue</c> for a <c>null</c> input and <c>NotNullValue</c> otherwise.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value == null
                ? NullValue
                : NotNullValue;
        }

        /// <summary>Not supported: returns <c>Binding.DoNothing</c>.</summary>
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