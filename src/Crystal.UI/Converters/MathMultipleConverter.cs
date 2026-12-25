using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Applies an arithmetic operation to the first two of the given values.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public sealed class MathMultipleConverter : IMultiValueConverter
    {
        /// <summary>Gets or sets the arithmetic operation applied to the values; addition by default.</summary>
        public MathOperation Operation { get; set; }

        /// <summary>Applies <c>Operation</c> to the first two values, returning zero when they are not numbers and nothing when fewer than two values are given.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object[]? value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || value.Length < 2)
            {
                return Binding.DoNothing;
            }

            if (!TryConvertToDouble(value[0], culture, out var result1) || !TryConvertToDouble(value[1], culture, out var result2))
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

        // Culture-correct numeric read (round-15 F15-I18N-03): numeric values convert
        // directly with the binding culture; strings parse with that same culture
        // instead of round-tripping through ambient-culture ToString()/TryParse().
        private static bool TryConvertToDouble(object? value, CultureInfo culture, out double result)
        {
            if (value is string text)
            {
                return double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out result);
            }

            if (value is null || value is bool)
            {
                result = 0.0;
                return false;
            }

            try
            {
                result = System.Convert.ToDouble(value, culture);
                return true;
            }
            catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
            {
                result = 0.0;
                return false;
            }
        }

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}