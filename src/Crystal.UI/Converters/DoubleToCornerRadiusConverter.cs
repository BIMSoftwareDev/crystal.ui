using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class DoubleToCornerRadiusConverter : IValueConverter
    {
        /// <summary>Gets the shared instance of the converter, for use in XAML.</summary>
        public static readonly DoubleToCornerRadiusConverter Instance = new();

        /// <summary>Returns a corner radius built from the given number, clamped to zero when it is negative.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => new CornerRadius(Math.Max(0, (double)(value ?? throw new ArgumentNullException(nameof(value)))));

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}