using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class TextFieldClearButtonVisibilityConverter : IMultiValueConverter
    {
        /// <summary>Returns <c>Collapsed</c> when the first bound value is <c>false</c>, <c>Hidden</c> when the second one is <c>true</c>, and <c>Visible</c> otherwise.</summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(bool)values[0])
            {
                return Visibility.Collapsed;
            }

            return (bool)values[1]
                ? Visibility.Hidden
                : Visibility.Visible;
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}