using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    /// <summary>Reduces an outer corner radius by the border thickness to get the radius of the inner GroupBox header surface.</summary>
    public sealed class GroupBoxHeaderCornerRadiusConverter : IMultiValueConverter
    {
        /// <summary>Shared instance of the converter.</summary>
        public static readonly GroupBoxHeaderCornerRadiusConverter Instance = new();

        private GroupBoxHeaderCornerRadiusConverter()
        { }

        /// <summary>
        /// Takes the outer corner radius, the border thickness and whether the header has content from the
        /// values array and returns the inner radius; the bottom corners are rounded only without content.
        /// </summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] is not CornerRadius outer)
                return default(CornerRadius);

            var border = values[1] is Thickness t ? t : default;
            var hasContent = values.Length < 3 || values[2] is not false;

            var topLeft = Math.Max(0.0, outer.TopLeft - Math.Max(border.Left, border.Top));
            var topRight = Math.Max(0.0, outer.TopRight - Math.Max(border.Right, border.Top));

            if (hasContent)
                return new CornerRadius(topLeft, topRight, 0.0, 0.0);

            var bottomRight = Math.Max(0.0, outer.BottomRight - Math.Max(border.Right, border.Bottom));
            var bottomLeft = Math.Max(0.0, outer.BottomLeft - Math.Max(border.Left, border.Bottom));

            return new CornerRadius(topLeft, topRight, bottomRight, bottomLeft);
        }

        /// <summary>Not supported; the converter is one-way only.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}