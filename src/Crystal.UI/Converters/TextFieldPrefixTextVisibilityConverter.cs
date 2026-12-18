using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Shows the prefix text of a text field only when the field has a prefix and its hint floats.</summary>
    public class TextFieldPrefixTextVisibilityConverter : IMultiValueConverter
    {
        /// <summary>
        /// Takes the hint state and the prefix text from the values array and returns the visibility of the
        /// prefix: collapsed without a prefix, visible for a floating hint, hidden otherwise.
        /// </summary>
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
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}