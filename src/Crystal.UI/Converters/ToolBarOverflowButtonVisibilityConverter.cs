using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Decides whether the overflow button of a tool bar is visible, from the overflow mode and from whether items actually overflow.
    /// </summary>
    public class ToolBarOverflowButtonVisibilityConverter : IMultiValueConverter
    {
        /// <summary>
        /// Returns <c>Visible</c> when the overflow mode is <c>Always</c> or when it is <c>AsNeeded</c> and items overflow; otherwise <c>Hidden</c>.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var overflowMode = (OverflowMode)values[0];
            var hasOverflowItems = (bool)values[1];

            if (overflowMode == OverflowMode.AsNeeded && hasOverflowItems)
            {
                return Visibility.Visible;
            }

            return overflowMode switch
            {
                OverflowMode.Always => Visibility.Visible,
                OverflowMode.Never => Visibility.Hidden,
                _ => Visibility.Hidden
            };
            ;
        }

        /// <summary>
        /// Not supported; the visibility is computed one way only.
        /// </summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}