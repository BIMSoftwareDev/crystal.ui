using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public sealed class MathMultipleConverter : IMultiValueConverter
    {
        public MathOperation Operation { get; set; }

        public object Convert(object[]? value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || value.Length < 2)
            {
                return Binding.DoNothing;
            }

            if (!double.TryParse(value[0].ToString(), out var result1) || !double.TryParse(value[1].ToString(), out var result2))
            {
                return 0;
            }

            return Operation switch
            {
                MathOperation.Subtract => result1 - result2,
                MathOperation.Multiply => result1 * result2,
                MathOperation.Divide => result1 / result2,
                _ => result1 + result2
            };
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}