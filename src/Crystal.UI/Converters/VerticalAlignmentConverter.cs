using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Converter that replaces a <c>Stretch</c> vertical alignment with a concrete one.</summary>
    public class VerticalAlignmentConverter : IValueConverter
    {
        /// <summary>Alignment returned instead of <c>Stretch</c>; defaults to <c>Top</c>.</summary>
        public VerticalAlignment StretchReplacement { get; set; } = VerticalAlignment.Top;

        /// <summary>Returns <c>StretchReplacement</c> when the bound value is <c>Stretch</c>, and the value itself otherwise.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is VerticalAlignment.Stretch
                ? StretchReplacement
                : value;
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}