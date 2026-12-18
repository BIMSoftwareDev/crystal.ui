using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that shows its target depending on whether the bound text is empty.
    /// </summary>
    public class TextVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Visibility returned when the text is empty. <c>Collapsed</c> by default.
        /// </summary>
        public Visibility IsEmptyValue { get; set; } = Visibility.Collapsed;
        /// <summary>
        /// Visibility returned when the text is not empty. <c>Visible</c> by default.
        /// </summary>
        public Visibility IsNotEmptyValue { get; set; } = Visibility.Visible;

        /// <summary>
        /// Returns <c>IsEmptyValue</c> for an empty or missing text and <c>IsNotEmptyValue</c> otherwise.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return string.IsNullOrEmpty((value ?? "").ToString())
                ? IsEmptyValue
                : IsNotEmptyValue;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}