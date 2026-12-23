using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converter that reports whether the bound enumerable is empty: the result is <c>EmptyValue</c> for an empty or non-enumerable value and its negation otherwise.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class EmptyEnumerableToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Value returned when the enumerable is empty.
        /// </summary>
        public bool EmptyValue { get; set; }

        /// <summary>
        /// Returns <c>EmptyValue</c> when the value is empty and its negation when it has at least one item.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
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
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}