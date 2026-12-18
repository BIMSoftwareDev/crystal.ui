using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class BooleanAndConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
        {
            var booleanValues = values.Select(value => value as bool?)
                .Select(b => b != null && b.Value)
                .ToArray();

            if (booleanValues.Length <= 0)
                return false;

            var result = booleanValues[0];

            for (var i = 1; i < booleanValues.Length && result; i++)
            {
                result = result && booleanValues[i];
            }

            return result;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}