using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Multi-value converter that returns the first non-null value, used to fall back from an optional
    /// attached brush to the element's own <c>Foreground</c>.
    /// </summary>
    public class CoalesceValueConverter : IMultiValueConverter
    {
        /// <summary>
        /// Returns the first non-null value of <paramref name="values"/>.
        /// </summary>
        /// <param name="values">The binding source values.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        /// <returns>The first non-null value, or <see cref="Binding.DoNothing" /> when every value is null.</returns>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            foreach (var value in values)
            {
                if (value is not null)
                    return value;
            }

            return Binding.DoNothing;
        }

        /// <summary>
        /// Not supported: the conversion is one way.
        /// </summary>
        /// <param name="value">The value produced by the binding target.</param>
        /// <param name="targetTypes">The types of the binding targets.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        /// <returns>Always <see cref="Binding.DoNothing" />.</returns>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
            [Binding.DoNothing];
    }
}
