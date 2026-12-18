using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Controls;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that decides where the action button of a snackbar goes: beside the message or on its own line below it.
    /// </summary>
    public class SnackbarActionButtonPlacementModeConverter : IMultiValueConverter
    {
        /// <summary>
        /// Returns <c>Dock.Right</c> when the button fits beside the message and <c>Dock.Bottom</c> when it must move to its own line.
        /// </summary>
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
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new InvalidOperationException();
        }
    }
}