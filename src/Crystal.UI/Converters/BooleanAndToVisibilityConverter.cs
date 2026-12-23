using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that shows an element only when every bound boolean value is <c>true</c>.</summary>
    [System.Obsolete("Not used by the Crystal.UI theme; scheduled for removal in 2.0.")]
    public class BooleanAndToVisibilityConverter : IMultiValueConverter
    {
        private readonly BooleanAndConverter _booleanAndConverter = new();
        private readonly BooleanToVisibilityConverter _boolToVisibilityConverter = new();

        /// <summary>Visibility used when at least one bound value is <c>false</c>; defaults to <c>Collapsed</c>.</summary>
        public Visibility FalseValue
        {
            get => _boolToVisibilityConverter.FalseValue;
            set => _boolToVisibilityConverter.FalseValue = value;
        }

        /// <summary>Visibility used when every bound value is <c>true</c>; defaults to <c>Visible</c>.</summary>
        public Visibility TrueValue
        {
            get => _boolToVisibilityConverter.TrueValue;
            set => _boolToVisibilityConverter.TrueValue = value;
        }

        /// <summary>Combines the bound booleans with a logical AND and maps the result to <c>TrueValue</c> or <c>FalseValue</c>.</summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var b = (bool)_booleanAndConverter.Convert(values, targetType, parameter, culture);
            return _boolToVisibilityConverter.Convert(b, targetType, parameter, culture);
        }

        /// <summary>Not supported: this converter is one-way.</summary>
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