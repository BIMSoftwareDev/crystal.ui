using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that shows its target depending on whether the bound text is empty or whitespace-only (round-28 F28-CMP-01).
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
        /// Returns <c>IsEmptyValue</c> for an empty, whitespace-only or missing text and <c>IsNotEmptyValue</c> otherwise.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return string.IsNullOrWhiteSpace((value ?? "").ToString())
                ? IsEmptyValue
                : IsNotEmptyValue;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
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