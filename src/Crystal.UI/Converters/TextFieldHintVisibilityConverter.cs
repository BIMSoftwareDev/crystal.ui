using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Shows or hides the hint text of a text field depending on whether the field is empty.</summary>
    public class TextFieldHintVisibilityConverter : IValueConverter
    {
        /// <summary>Visibility used when the value is empty; <c>Visibility.Visible</c> by default.</summary>
        public Visibility IsEmptyValue { get; set; } = Visibility.Visible;
        /// <summary>Visibility used when the value is not empty; <c>Visibility.Hidden</c> by default.</summary>
        public Visibility IsNotEmptyValue { get; set; } = Visibility.Hidden;

        /// <summary>Returns <c>IsEmptyValue</c> when the value is null or an empty string and <c>IsNotEmptyValue</c> otherwise.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return string.IsNullOrEmpty((value ?? "").ToString())
                ? IsEmptyValue
                : IsNotEmptyValue;
        }

        /// <summary>Not supported; returns <c>Binding.DoNothing</c>.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}