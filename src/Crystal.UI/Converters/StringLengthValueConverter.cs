using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class StringLengthValueConverter : IValueConverter
    {
        /// <summary>Shared instance of the converter.</summary>
        public static readonly StringLengthValueConverter Instance = new();

        /// <summary>Returns the length of the bound string, or zero when the value is not a string.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string stringValue)
            {
                return stringValue.Length;
            }

            return 0;
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}