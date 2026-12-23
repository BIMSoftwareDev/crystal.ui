using System.Collections;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Value converter that makes an element visible only when the bound collection has at least one item.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class ObjectCollectionToVisibilityConverter : IValueConverter
    {
        /// <summary>Visibility returned when the bound collection is empty or is not a collection. Default is <c>Visibility.Collapsed</c>.</summary>
        public Visibility EmptyValue { get; set; } = Visibility.Collapsed;

        /// <summary>Returns <c>Visibility.Visible</c> for a non-empty collection, <c>EmptyValue</c> otherwise.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is ICollection { Count: > 0 } or Collection<object> { Count: > 0 }
                ? Visibility.Visible
                : EmptyValue;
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