using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public sealed class MathConverter : IValueConverter
    {
        public MathOperation Operation { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            try
            {
                var value1 = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
                var value2 = System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture);

                return Operation switch
                {
                    MathOperation.Add => value1 + value2,
                    MathOperation.Divide => value1 / value2,
                    MathOperation.Multiply => value1 * value2,
                    MathOperation.Subtract => value1 - value2,
                    MathOperation.Pow => Math.Pow(value1, value2),
                    _ => Binding.DoNothing
                };
            }
            catch (FormatException)
            {
                return Binding.DoNothing;
            }
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}