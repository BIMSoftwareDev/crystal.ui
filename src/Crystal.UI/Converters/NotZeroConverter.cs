using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class NotZeroConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (double.TryParse((value ?? "").ToString(), out var val))
            {
                return Math.Abs(val) > 0.0;
            }

            return null;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}