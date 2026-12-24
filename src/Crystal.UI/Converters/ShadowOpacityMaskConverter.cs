using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Crystal.UI.Controls;
using Crystal.UI.Theming;

namespace Crystal.UI.Converters
{
    /// <summary>Builds the opacity mask brush of the drop shadow of an <c>Elevation</c>.</summary>
    public class ShadowOpacityMaskConverter : IMultiValueConverter
    {
        /// <summary>Shared instance of the converter.</summary>
        public static readonly ShadowOpacityMaskConverter Instance = new();

        // Frozen mask brushes by (width, height, blur radius): a card resize used to rebuild the
        // drawing brush per element per size (round-9 F9-PERF-03). A frozen brush is shareable, so
        // cards of the same size and elevation reuse one instance; the cache is keyed by exact
        // doubles (no rounding), so a stale-size mask can never be served.
        private static readonly Dictionary<(double Width, double Height, double BlurRadius), DrawingBrush> MaskCache = new();
        private static readonly Queue<(double Width, double Height, double BlurRadius)> _maskOrder = new();

        private const int MaxCachedMasks = 128;

        /// <summary>Current mask-cache size (tests; F10-PERF-01).</summary>
        internal static int CachedMaskCount
        {
            get
            {
                lock (MaskCache)
                {
                    return MaskCache.Count;
                }
            }
        }

        /// <summary>Empties the mask cache (tests; mirrors PackIconDataFactory.ClearGeometryCache).</summary>
        internal static void ClearMaskCache()
        {
            lock (MaskCache)
            {
                MaskCache.Clear();
                _maskOrder.Clear();
            }
        }

        /// <summary>
        /// Takes the element width, height and elevation from the values array and returns a white drawing
        /// brush covering the blur radius of the shadow, or <c>null</c> when the elevation carries no drop shadow.
        /// </summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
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

            var cacheKey = (width, height, blurRadius);
            lock (MaskCache)
            {
                if (MaskCache.TryGetValue(cacheKey, out var cached))
                {
                    return cached;
                }
            }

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
            lock (MaskCache)
            {
                if (!MaskCache.ContainsKey(cacheKey))
                {
                    _maskOrder.Enqueue(cacheKey);
                    while (MaskCache.Count >= MaxCachedMasks && _maskOrder.Count > 0)
                        MaskCache.Remove(_maskOrder.Dequeue());
                }

                MaskCache[cacheKey] = rv;
            }

            return rv;
        }

        /// <summary>Not supported; the converter is one-way only.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotImplementedException();

        private static double GetValidSize(object value) => value is double d && !double.IsNaN(d) && !double.IsInfinity(d) ? d : 0;

        private static DropShadowEffect? GetDropShadow(object value)
        {
            return value switch
            {
                Elevation elevation => ElevationInfo.GetDropShadow((int)elevation),
                _ => null
            };
        }
    }
}