using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converts a <c>bool</c> to one of two values of type <c>T</c>, and back by comparing with the true value.
    /// </summary>
    public class BooleanConverter<T>(T trueValue, T falseValue) : IValueConverter
    {
        /// <summary>
        /// Gets or sets the value returned for <c>true</c>.
        /// </summary>
        public T TrueValue { get; set; } = trueValue;
        /// <summary>
        /// Gets or sets the value returned for anything other than <c>true</c>.
        /// </summary>
        public T FalseValue { get; set; } = falseValue;

        /// <summary>
        /// Returns <c>TrueValue</c> when the input is <c>true</c> and <c>FalseValue</c> otherwise.
        /// </summary>
        public virtual object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is true
                ? TrueValue
                : FalseValue;
        }

        /// <summary>
        /// Returns <c>true</c> when the input equals <c>TrueValue</c> and <c>false</c> otherwise.
        /// </summary>
        public virtual object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is T tValue && EqualityComparer<T>.Default.Equals(tValue, TrueValue);
        }
    }
}