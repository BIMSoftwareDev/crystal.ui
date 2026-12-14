using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class ExpanderRotateAngleConverter : IValueConverter
    {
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

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}