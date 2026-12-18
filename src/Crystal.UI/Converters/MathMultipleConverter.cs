using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Applies an arithmetic operation to the first two of the given values.</summary>
    public sealed class MathMultipleConverter : IMultiValueConverter
    {
        /// <summary>Gets or sets the arithmetic operation applied to the values; addition by default.</summary>
        public MathOperation Operation { get; set; }

        /// <summary>Applies <c>Operation</c> to the first two values, returning zero when they are not numbers and nothing when fewer than two values are given.</summary>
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

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}