using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converts the width of a combo box into the width of its drop-down, adding room for the popup chrome.
    /// </summary>
    public class ComboBoxDropdownMenuWidthConverter : IValueConverter
    {
        /// <summary>
        /// Returns the given width plus <c>32</c>, or <c>0</c> when the value is not a number.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double width)
            {
                return width + 32;
            }

            return 0;
        }

        /// <summary>
        /// Not supported; the width of the drop-down is computed one way only.
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}