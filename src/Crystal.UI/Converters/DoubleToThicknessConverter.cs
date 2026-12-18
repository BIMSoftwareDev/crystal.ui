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
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}