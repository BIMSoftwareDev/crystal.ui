using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Multi-value converter that returns <c>true</c> only when every bound value is a boolean equal to <c>true</c>.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class BooleanAndConverter : IMultiValueConverter
    {
        /// <summary>
        /// Returns <c>true</c> when all values are <c>true</c> booleans; an empty array counts as <c>false</c>.
        /// </summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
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
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}