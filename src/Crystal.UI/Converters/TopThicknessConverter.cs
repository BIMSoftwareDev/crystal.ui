using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class TopThicknessConverter : IValueConverter
    {
        /// <summary>Returns a <c>Thickness</c> with the top value of the source thickness and zero on the other three sides.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is Thickness thickness
                ? new Thickness(0, thickness.Top, 0, 0)
                : Binding.DoNothing;
        }

        /// <summary>Not supported; the converter is one-way only.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}