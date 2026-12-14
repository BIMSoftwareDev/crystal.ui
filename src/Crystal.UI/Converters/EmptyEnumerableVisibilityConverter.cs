using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class EmptyEnumerableVisibilityConverter : IValueConverter
    {
        public Visibility EmptyVisibility { get; set; } = Visibility.Collapsed;
        public Visibility NotEmptyVisibility { get; set; } = Visibility.Visible;

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is IEnumerable enumerable)
            {
                return enumerable.GetEnumerator().MoveNext()
                    ? NotEmptyVisibility
                    : EmptyVisibility;
            }

            return Binding.DoNothing;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}