using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class SliderToolTipConverter : IMultiValueConverter
    {
        /// <summary>
        /// Formats the slider value with the format string given as the second value; falls back to the value converted
        /// to the target type, and to <c>DependencyProperty.UnsetValue</c> when neither is possible.
        /// </summary>
        public object Convert(object[] values, Type? targetType, object parameter, CultureInfo culture)
        {
            if (values?.Length >= 2 && values[1] is string format && !string.IsNullOrEmpty(format))
            {
                try
                {
                    return string.Format(culture, format, values[0]);
                }
                catch (FormatException) { }
            }
            if (values?.Length >= 1 && targetType != null)
            {
                return System.Convert.ChangeType(values[0], targetType, culture);
            }
            return DependencyProperty.UnsetValue;
        }

        /// <summary>Not supported: always throws <c>NotImplementedException</c>.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}