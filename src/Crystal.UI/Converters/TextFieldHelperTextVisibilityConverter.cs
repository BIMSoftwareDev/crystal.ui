using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converts the helper text of a text field to a visibility: visible when the text is not empty.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class TextFieldHelperTextVisibilityConverter : IValueConverter
    {
        /// <summary>Gets or sets the visibility shown when the value is null or an empty string; collapsed by default.</summary>
        public Visibility IsEmptyValue { get; set; } = Visibility.Collapsed;
        /// <summary>Gets or sets the visibility shown when the value is not empty; visible by default.</summary>
        public Visibility IsNotEmptyValue { get; set; } = Visibility.Visible;

        /// <summary>Returns <c>IsEmptyValue</c> when the value is null or an empty string, and <c>IsNotEmptyValue</c> otherwise.</summary>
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

        /// <summary>Not supported; the conversion calls <c>Binding.DoNothing</c>.</summary>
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