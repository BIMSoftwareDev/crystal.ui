using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that reports whether the bound enumerable is empty: the result is <c>EmptyValue</c> for an empty or non-enumerable value and its negation otherwise.
    /// </summary>
    public class EmptyEnumerableToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Value returned when the enumerable is empty.
        /// </summary>
        public bool EmptyValue { get; set; }

        /// <summary>
        /// Returns <c>EmptyValue</c> when the value is empty and its negation when it has at least one item.
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is IEnumerable enumerable)
            {
                return enumerable.GetEnumerator().MoveNext()
                    ? !EmptyValue
                    : EmptyValue;
            }
            else
            {
                return EmptyValue;
            }
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}