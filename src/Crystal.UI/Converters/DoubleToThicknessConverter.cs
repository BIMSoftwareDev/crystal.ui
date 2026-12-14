using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class DoubleToThicknessConverter : IValueConverter
    {
        public double InitialOffset { get; set; }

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

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}