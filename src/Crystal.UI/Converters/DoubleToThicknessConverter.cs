using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class DoubleToThicknessConverter : IValueConverter
    {
        /// <summary>
        /// Base value added to the converted double before it becomes the thickness of the edge.
        /// </summary>
        public double InitialOffset { get; set; }

        /// <summary>
        /// Turns a double into a thickness on the edge named by the parameter, with <c>InitialOffset</c> added to it.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return (Dock)(parameter ?? throw new ArgumentNullException(nameof(parameter))) switch
            {
                (Dock.Left) => new Thickness(InitialOffset + (double)(value ?? throw new ArgumentNullException(nameof(value))), 0, 0, 0),
                (Dock.Top) => new Thickness(0, InitialOffset + (double)(value ?? throw new ArgumentNullException(nameof(value))), 0, 0),
                (Dock.Right) => new Thickness(0, 0, InitialOffset + (double)(value ?? throw new ArgumentNullException(nameof(value))), 0),
                (Dock.Bottom) => new Thickness(0, 0, 0, InitialOffset + (double)(value ?? throw new ArgumentNullException(nameof(value)))),
                _ => Binding.DoNothing
            };
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}