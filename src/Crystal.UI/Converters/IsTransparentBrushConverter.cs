using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Converters
{
    /// <summary>Reports whether a brush is missing or fully transparent.</summary>
    public sealed class IsTransparentBrushConverter : IValueConverter
    {
        /// <summary>Returns true when the value is null or the transparent brush, and false otherwise.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is null || Equals(value, Brushes.Transparent);

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}