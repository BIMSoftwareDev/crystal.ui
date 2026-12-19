using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    internal class DoubleToCornerRadiusConverter : IValueConverter
    {
        /// <summary>Gets the shared instance of the converter, for use in XAML.</summary>
        public static readonly DoubleToCornerRadiusConverter Instance = new();

        /// <summary>Returns a corner radius built from the given number, clamped to zero when it is negative.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => new CornerRadius(Math.Max(0, (double)(value ?? throw new ArgumentNullException(nameof(value)))));

        /// <summary>Not supported; the conversion works in one direction only.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}