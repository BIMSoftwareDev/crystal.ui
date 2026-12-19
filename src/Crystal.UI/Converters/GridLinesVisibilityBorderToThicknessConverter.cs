using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class GridLinesVisibilityBorderToThicknessConverter : IValueConverter
    {
        private const double _gridLinesThickness = 1;

        /// <summary>
        /// Turns the grid lines visibility of a <c>DataGrid</c> into the thickness of the trailing and bottom border of its cells.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not DataGridGridLinesVisibility visibility)
            {
                return Binding.DoNothing;
            }

            var thickness = parameter as double? ?? _gridLinesThickness;

            return visibility switch
            {
                (DataGridGridLinesVisibility.All) => new Thickness(0, 0, thickness, thickness),
                (DataGridGridLinesVisibility.Horizontal) => new Thickness(0, 0, 0, thickness),
                (DataGridGridLinesVisibility.Vertical) => new Thickness(0, 0, thickness, 0),
                (DataGridGridLinesVisibility.None) => new Thickness(0),
                _ => throw new ArgumentOutOfRangeException()
            };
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
            throw new NotSupportedException();
        }
    }
}