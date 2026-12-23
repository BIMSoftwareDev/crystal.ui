using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Shows or hides the hint text of a text field depending on whether the field is empty.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class TextFieldHintVisibilityConverter : IValueConverter
    {
        /// <summary>Visibility used when the value is empty; <c>Visibility.Visible</c> by default.</summary>
        public Visibility IsEmptyValue { get; set; } = Visibility.Visible;
        /// <summary>Visibility used when the value is not empty; <c>Visibility.Hidden</c> by default.</summary>
        public Visibility IsNotEmptyValue { get; set; } = Visibility.Hidden;

        /// <summary>Returns <c>IsEmptyValue</c> when the value is null or an empty string and <c>IsNotEmptyValue</c> otherwise.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return string.IsNullOrEmpty((value ?? "").ToString())
                ? IsEmptyValue
                : IsNotEmptyValue;
        }

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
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