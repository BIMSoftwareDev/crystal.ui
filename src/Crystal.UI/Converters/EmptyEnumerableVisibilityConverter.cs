using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Value converter that maps an empty enumerable to one visibility and a non-empty one to another.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class EmptyEnumerableVisibilityConverter : IValueConverter
    {
        /// <summary>Visibility returned when the bound enumerable contains no items. Default is <c>Visibility.Collapsed</c>.</summary>
        public Visibility EmptyVisibility { get; set; } = Visibility.Collapsed;
        /// <summary>Visibility returned when the bound enumerable contains at least one item. Default is <c>Visibility.Visible</c>.</summary>
        public Visibility NotEmptyVisibility { get; set; } = Visibility.Visible;

        /// <summary>
        /// Returns <c>NotEmptyVisibility</c> for a non-empty enumerable, <c>EmptyVisibility</c> for an empty one,
        /// and <c>Binding.DoNothing</c> when the value is not an enumerable.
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
                    ? NotEmptyVisibility
                    : EmptyVisibility;
            }

            return Binding.DoNothing;
        }

        /// <summary>Not supported: always returns <c>Binding.DoNothing</c>.</summary>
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