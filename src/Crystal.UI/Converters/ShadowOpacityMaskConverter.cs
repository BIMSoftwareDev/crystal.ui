using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Crystal.UI.Controls;

namespace Crystal.UI.Converters
{
    public class ShadowOpacityMaskConverter : IMultiValueConverter
    {
        public static readonly ShadowOpacityMaskConverter Instance = new();

        public object? Convert(object[]? values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null
                || values.Length < 3)
            {
                return null;
            }

            if (GetDropShadow(values[2]) is not { } dropShadow)
            {
                return null;
            }

            var width = GetValidSize(values[0]);
            var height = GetValidSize(values[1]);

            var blurRadius = dropShadow.BlurRadius;

            var rect = new Rect(
                -blurRadius,
                -blurRadius,
                width + blurRadius + blurRadius,
                height + blurRadius + blurRadius);

            var drawing = new GeometryDrawing(Brushes.White, null, new RectangleGeometry(rect));
            var rv = new DrawingBrush(drawing)
            {
                Stretch = Stretch.None,
                TileMode = TileMode.None,
                Viewport = rect,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewbox = rect,
                ViewboxUnits = BrushMappingMode.Absolute
            };

            rv.Freeze();
            return rv;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotImplementedException();

        private static double GetValidSize(object value) => value is double d && !double.IsNaN(d) && !double.IsInfinity(d) ? d : 0;

        private static DropShadowEffect? GetDropShadow(object value)
        {
            return value switch
            {
                Elevation elevation => ElevationAssist.GetDropShadow(elevation),
                _ => null
            };
        }
    }
}