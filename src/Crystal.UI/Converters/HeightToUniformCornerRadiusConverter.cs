using System.Globalization;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that turns a height into a uniform corner radius, giving a control pill-shaped ends.</summary>
    public class HeightToUniformCornerRadiusConverter : IValueConverter
    {
        /// <summary>Returns half of the bound height, so both ends of a control become fully rounded.</summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => (double)(value ?? throw new ArgumentNullException(nameof(value))) / 2;

        /// <summary>Not supported: this converter is one-way.</summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}