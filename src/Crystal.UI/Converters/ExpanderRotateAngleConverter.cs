using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class ExpanderRotateAngleConverter : IValueConverter
    {
        /// <summary>
        /// Returns the rotation angle of the toggle arrow for the given <c>ExpandDirection</c>: <c>90</c> degrees for <c>Left</c>, <c>-90</c> for <c>Right</c> and <c>0</c> for the other directions. An optional numeric parameter scales the angle.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var factor = 1.0;

            if (parameter == null)
                return value switch
                {
                    ExpandDirection.Left => 90 * factor,
                    ExpandDirection.Right => -90 * factor,
                    _ => 0
                };

            if (!double.TryParse(parameter.ToString(), out factor))
            {
                factor = 1.0;
            }

            return value switch
            {
                ExpandDirection.Left => 90 * factor,
                ExpandDirection.Right => -90 * factor,
                _ => 0
            };
        }

        /// <summary>
        /// Not supported; the angle is computed one way only.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}