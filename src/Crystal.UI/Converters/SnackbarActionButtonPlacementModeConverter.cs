using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Controls;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that decides where the action button of a snackbar goes: beside the message or on its own line below it.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class SnackbarActionButtonPlacementModeConverter : IMultiValueConverter
    {
        /// <summary>
        /// Returns <c>Dock.Right</c> when the button fits beside the message and <c>Dock.Bottom</c> when it must move to its own line.
        /// </summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var mode = (SnackbarActionButtonPlacementMode)values[0];
            var inlineMaxHeight = (double)values[1];
            var actualHeight = (double)values[2];

            return mode switch
            {
                SnackbarActionButtonPlacementMode.Auto when actualHeight <= inlineMaxHeight => Dock.Right,
                SnackbarActionButtonPlacementMode.Auto => Dock.Bottom,
                SnackbarActionButtonPlacementMode.Inline => Dock.Right,
                SnackbarActionButtonPlacementMode.SeparateLine => Dock.Bottom,
                _ => Dock.Right
            };
            ;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new InvalidOperationException();
        }
    }
}