using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that answers <c>true</c> when at least one bound boolean value is <c>true</c>.</summary>
    public class BooleanOrConverter : IMultiValueConverter
    {
        /// <summary>Returns <c>true</c> when any of the bound values is <c>true</c>, and <c>false</c> otherwise.</summary>
        public object Convert(object[]? values, Type targetType, object? parameter, CultureInfo culture)
        {
            var result = false;

            if (values == null)
                return result;

            for (var i = 0; i < values.Length && !result; i++)
            {
                if (values[i] is bool b)
                {
                    result = result || b;
                }
            }

            return result;
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}