using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Shows the prefix text of a text field only when the field has a prefix and its hint floats.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class TextFieldPrefixTextVisibilityConverter : IMultiValueConverter
    {
        /// <summary>
        /// Takes the hint state and the prefix text from the values array and returns the visibility of the
        /// prefix: collapsed without a prefix, visible for a floating hint, hidden otherwise.
        /// </summary>
        /// <param name="values">The values produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var prefixText = (string)values[1];
            if (string.IsNullOrEmpty(prefixText))
            {
                return Visibility.Collapsed;
            }

            var isHintInFloatingPosition = (bool)values[0];
            return isHintInFloatingPosition ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>Not supported; the converter is one-way only.</summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetTypes">The types to convert to.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}