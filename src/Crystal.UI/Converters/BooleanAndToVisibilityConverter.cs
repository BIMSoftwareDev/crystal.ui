using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that shows an element only when every bound boolean value is <c>true</c>.</summary>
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
        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var b = (bool)_booleanAndConverter.Convert(values, targetType, parameter, culture);
            return _boolToVisibilityConverter.Convert(b, targetType, parameter, culture);
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}