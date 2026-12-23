using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Decides whether the overflow button of a tool bar is visible, from the overflow mode and from whether items actually overflow.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class ToolBarOverflowButtonVisibilityConverter : IMultiValueConverter
    {
        /// <summary>
        /// Returns <c>Visible</c> when the overflow mode is <c>Always</c> or when it is <c>AsNeeded</c> and items overflow; otherwise <c>Hidden</c>.
        /// </summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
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
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}