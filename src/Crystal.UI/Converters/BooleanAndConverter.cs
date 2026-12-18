using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Multi-value converter that returns <c>true</c> only when every bound value is a boolean equal to <c>true</c>.
    /// </summary>
    public class BooleanAndConverter : IMultiValueConverter
    {
        /// <summary>
        /// Returns <c>true</c> when all values are <c>true</c> booleans; an empty array counts as <c>false</c>.
        /// </summary>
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

        /// <summary>Not supported: always throws <c>NotImplementedException</c>.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}