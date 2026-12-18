using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converts several boolean values to a visibility: visible when at least one value is true.</summary>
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
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var b = (bool)_booleanOrConverter.Convert(values, targetType, parameter, culture);
            return _boolToVisibilityConverter.Convert(b, targetType, parameter, culture);
        }

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}