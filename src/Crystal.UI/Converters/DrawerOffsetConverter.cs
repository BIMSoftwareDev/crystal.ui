using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converts a drawer offset and a dock side to the margin that moves the drawer out of view.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public sealed class DrawerOffsetConverter : IValueConverter
    {
        /// <summary>Gets the shared instance of the converter, for use in XAML.</summary>
        public static DrawerOffsetConverter Instance { get; } = new();

        /// <summary>Returns a margin that pushes the drawer out of view along the given dock side by the given offset; the parameter selects the dock side and defaults to the left.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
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

        /// <summary>Not supported; the conversion calls <c>Binding.DoNothing</c>.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}