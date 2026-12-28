using System;
using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Applies an arithmetic operation to the bound value and the converter parameter.
    /// </summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public sealed class MathConverter : IValueConverter
    {
        /// <summary>
        /// Gets or sets the arithmetic operation applied to the value and the parameter.
        /// </summary>
        public MathOperation Operation { get; set; }

        /// <summary>
        /// Applies <c>Operation</c> to the value and the parameter and returns the result, or does nothing when either of them is not a finite number or the operation is unknown.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // Bound value: binding culture (round-16 F16-I18N-05), so a localized
            // numeric string keeps its decimal separator. Parameter: invariant
            // (round-17 F17-I18N-01) - it is XAML-authored, and "0.5" must mean one
            // half in every culture, not five in comma-decimal ones. Operands that
            // do not parse as finite numbers do nothing instead of throwing
            // (round-18 F18-I18N-04: an overflowing parameter such as "1e999"
            // used to escape as OverflowException).
            if (!TryConvertToDouble(value, culture, out var value1)
                || !TryConvertToDouble(parameter, CultureInfo.InvariantCulture, out var value2))
            {
                return Binding.DoNothing;
            }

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

        private static bool TryConvertToDouble(object? value, CultureInfo culture, out double result)
        {
            result = 0.0;
            if (value is null)
            {
                return false;
            }

            if (value is string text)
            {
                return double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out result)
                       && !double.IsNaN(result) && !double.IsInfinity(result);
            }

            try
            {
                result = System.Convert.ToDouble(value, culture);
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is InvalidOperationException || ex is ArgumentException)
            {
                return false;
            }

            return !double.IsNaN(result) && !double.IsInfinity(result);
        }

        /// <summary>
        /// Always does nothing; the conversion is one way only.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}