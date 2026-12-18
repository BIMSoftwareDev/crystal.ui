using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Applies an arithmetic operation to the bound value and the converter parameter.
    /// </summary>
    public sealed class MathConverter : IValueConverter
    {
        /// <summary>
        /// Gets or sets the arithmetic operation applied to the value and the parameter.
        /// </summary>
        public MathOperation Operation { get; set; }

        /// <summary>
        /// Applies <c>Operation</c> to the value and the parameter and returns the result, or does nothing when either of them is not a number or the operation is unknown.
        /// </summary>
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

        /// <summary>
        /// Always does nothing; the conversion is one way only.
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}