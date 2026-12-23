using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converts several boolean values to a visibility: visible when at least one value is true.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class BooleanOrToVisibilityConverter : IMultiValueConverter
    {
        private readonly BooleanOrConverter _booleanOrConverter = new();
        private readonly BooleanToVisibilityConverter _boolToVisibilityConverter = new();

        /// <summary>Gets or sets the visibility shown when no value is true; collapsed by default.</summary>
        public Visibility FalseValue
        {
            get => _boolToVisibilityConverter.FalseValue;
            set => _boolToVisibilityConverter.FalseValue = value;
        }

        /// <summary>Gets or sets the visibility shown when at least one value is true; visible by default.</summary>
        public Visibility TrueValue
        {
            get => _boolToVisibilityConverter.TrueValue;
            set => _boolToVisibilityConverter.TrueValue = value;
        }

        /// <summary>Returns <c>TrueValue</c> when at least one of the given values is true, and <c>FalseValue</c> otherwise.</summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var b = (bool)_booleanOrConverter.Convert(values, targetType, parameter, culture);
            return _boolToVisibilityConverter.Convert(b, targetType, parameter, culture);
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