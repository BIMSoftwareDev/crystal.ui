using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public sealed class DrawerOffsetConverter : IValueConverter
    {
        public static DrawerOffsetConverter Instance { get; } = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var offset = value is double d && !double.IsNaN(d) && !double.IsInfinity(d) ? d : 0d;
            var dock = parameter is Dock parsedDock ? parsedDock : Dock.Left;

            return dock switch
            {
                Dock.Top => new Thickness(0, -offset, 0, 0),
                Dock.Bottom => new Thickness(0, 0, 0, -offset),
                Dock.Right => new Thickness(0, 0, -offset, 0),
                _ => new Thickness(-offset, 0, 0, 0)
            };
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}