using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converts the helper text of a text field to a visibility: visible when the text is not empty.</summary>
    public class TextFieldHelperTextVisibilityConverter : IValueConverter
    {
        /// <summary>Gets or sets the visibility shown when the value is null or an empty string; collapsed by default.</summary>
        public Visibility IsEmptyValue { get; set; } = Visibility.Collapsed;
        /// <summary>Gets or sets the visibility shown when the value is not empty; visible by default.</summary>
        public Visibility IsNotEmptyValue { get; set; } = Visibility.Visible;

        /// <summary>Returns <c>IsEmptyValue</c> when the value is null or an empty string, and <c>IsNotEmptyValue</c> otherwise.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return string.IsNullOrEmpty((value ?? "").ToString())
                ? IsEmptyValue
                : IsNotEmptyValue;
        }

        /// <summary>Not supported; the conversion calls <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}