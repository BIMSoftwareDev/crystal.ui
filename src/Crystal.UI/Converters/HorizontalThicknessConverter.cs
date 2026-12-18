using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Keeps only the left and right values of a <c>Thickness</c>, dropping the vertical ones.</summary>
    public class HorizontalThicknessConverter : IValueConverter
    {
        /// <summary>Returns a <c>Thickness</c> with the left and right values of the source thickness and zero top and bottom.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Thickness thickness)
            {
                return new Thickness(thickness.Left, 0, thickness.Right, 0);
            }

            return Binding.DoNothing;
        }

        /// <summary>Not supported; the converter is one-way only.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}