using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class BooleanAllConverter : IMultiValueConverter
    {
        /// <summary>Returns <c>true</c> when every bound value is a <c>bool</c> equal to <c>true</c>.</summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
            => values.OfType<bool>().All(b => b);

        /// <summary>Not supported: this converter is one-way.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}