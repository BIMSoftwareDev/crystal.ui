using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Crystal.UI.Converters
{
    public sealed class ExpanderHeaderCornerRadiusConverter : IMultiValueConverter
    {
        public static readonly ExpanderHeaderCornerRadiusConverter Instance = new();

        private ExpanderHeaderCornerRadiusConverter()
        { }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 1 || values[0] is not CornerRadius outer)
                return default(CornerRadius);

            var border = values.Length > 1 && values[1] is Thickness t ? t : default;
            var isExpanded = values.Length > 2 && values[2] is true;
            var direction = values.Length > 3 && values[3] is ExpandDirection dir ? dir : ExpandDirection.Down;
            var hasContent = values.Length <= 4 || values[4] is not false;

            var tl = Math.Max(0.0, outer.TopLeft - Math.Max(border.Left, border.Top));
            var tr = Math.Max(0.0, outer.TopRight - Math.Max(border.Right, border.Top));
            var br = Math.Max(0.0, outer.BottomRight - Math.Max(border.Right, border.Bottom));
            var bl = Math.Max(0.0, outer.BottomLeft - Math.Max(border.Left, border.Bottom));

            if (!isExpanded || !hasContent)
                return new CornerRadius(tl, tr, br, bl);

            return direction switch
            {
                ExpandDirection.Up => new CornerRadius(0.0, 0.0, br, bl),
                ExpandDirection.Right => new CornerRadius(tl, 0.0, 0.0, bl),
                ExpandDirection.Left => new CornerRadius(0.0, tr, br, 0.0),
                _ => new CornerRadius(tl, tr, 0.0, 0.0)
            };
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}