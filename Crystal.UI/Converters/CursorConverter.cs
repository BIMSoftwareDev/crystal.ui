using System.Globalization;
using System.Windows.Data;
using System.Windows.Input;

namespace Crystal.UI.Converters
{
    public sealed class CursorConverter : IValueConverter
    {
        public Cursor FallbackCursor { get; set; } = Cursors.Arrow;

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value as Cursor ?? FallbackCursor;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}