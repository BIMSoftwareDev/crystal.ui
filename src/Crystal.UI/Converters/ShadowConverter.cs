using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Effects;
using Crystal.UI.Controls;
using Crystal.UI.Theming;

namespace Crystal.UI.Converters
{
    /// <summary>
    /// Converts an <c>Elevation</c> into a fresh copy of the drop shadow effect for that elevation.
    /// </summary>
    public class ShadowConverter : IValueConverter
    {
        /// <summary>
        /// Gets the shared converter instance.
        /// </summary>
        public static readonly ShadowConverter Instance = new();

        // One frozen clone per elevation (round-9 F9-PERF-03): the converter formerly cloned the
        // shared elevation effect on every conversion. A frozen effect is shareable across
        // elements, and consumers only assign it to Effect - they never mutate it.
        private static readonly Dictionary<(double BlurRadius, System.Windows.Media.Color Color, double Direction, double Opacity, System.Windows.Media.Effects.RenderingBias RenderingBias, double ShadowDepth), DropShadowEffect> CloneCache = new();

        /// <summary>
        /// Returns the shared frozen drop shadow effect of the given elevation, or <c>null</c> when the value is not an elevation.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value switch
            {
                Elevation elevation => GetCachedClone(elevation),
                _ => null
            };
        }

        /// <summary>
        /// Not supported; the conversion is one way only.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns the shared drop shadow effect registered for the given elevation.
        /// </summary>
        /// <param name="elevation">The elevation level whose shared drop shadow is returned.</param>
        public static DropShadowEffect? Convert(Elevation elevation) => ElevationInfo.GetDropShadow((int)elevation);

        private static DropShadowEffect? GetCachedClone(Elevation elevation)
        {
            var source = Convert(elevation);
            if (source is null)
            {
                return null;
            }

            // Keyed by every copied property, not by elevation alone: elevation shadow values
            // differ per theme, so an elevation-only cache would serve the previous theme's
            // shadow after a theme switch (caught by the Card goldens in round 9).
            var key = (source.BlurRadius, source.Color, source.Direction, source.Opacity, source.RenderingBias, source.ShadowDepth);
            lock (CloneCache)
            {
                if (CloneCache.TryGetValue(key, out var cached))
                {
                    return cached;
                }

                var clone = Clone(source);
                clone!.Freeze();
                CloneCache[key] = clone;
                return clone;
            }
        }

        private static DropShadowEffect? Clone(DropShadowEffect? dropShadowEffect)
        {
            if (dropShadowEffect is null)
            {
                return null;
            }

            return new DropShadowEffect()
            {
                BlurRadius = dropShadowEffect.BlurRadius,
                Color = dropShadowEffect.Color,
                Direction = dropShadowEffect.Direction,
                Opacity = dropShadowEffect.Opacity,
                RenderingBias = dropShadowEffect.RenderingBias,
                ShadowDepth = dropShadowEffect.ShadowDepth
            };
        }
    }
}