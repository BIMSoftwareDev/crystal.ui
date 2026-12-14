using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public class BooleanAndToVisibilityConverter : IMultiValueConverter
    {
        private readonly BooleanAndConverter _booleanAndConverter = new();
        private readonly BooleanToVisibilityConverter _boolToVisibilityConverter = new();

        public Visibility FalseValue
        {
            get => _boolToVisibilityConverter.FalseValue;
            set => _boolToVisibilityConverter.FalseValue = value;
        }

        public Visibility TrueValue
        {
            get => _boolToVisibilityConverter.TrueValue;
            set => _boolToVisibilityConverter.TrueValue = value;
        }

        public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var b = (bool)_booleanAndConverter.Convert(values, targetType, parameter, culture);
            return _boolToVisibilityConverter.Convert(b, targetType, parameter, culture);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}