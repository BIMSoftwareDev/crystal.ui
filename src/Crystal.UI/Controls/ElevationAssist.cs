using System.Globalization;
using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Effects;

namespace Crystal.UI.Controls
{
    /// <summary>Depth of the shadow an element casts, from none to the largest elevation of the design system.</summary>
    public enum Elevation
    {
        /// <summary>No shadow.</summary>
        None,
        /// <summary>Small shadow, for controls raised slightly off the surface.</summary>
        Small,
        /// <summary>Medium shadow, for menus and popovers.</summary>
        Medium,
        /// <summary>Large shadow, for dialogs and panels floating above the page.</summary>
        Large,
        /// <summary>The largest shadow, for full overlay surfaces.</summary>
        Huge
    }

    internal static class ElevationInfo
    {
        private static readonly Dictionary<CrystalThemeVariant, IDictionary<Elevation, DropShadowEffect?>> _byVariant = new();
        private static readonly object _sync = new();

        /// <summary>Returns the shadow effect of the CURRENT theme variant for the given elevation (round-7
        /// F7-ARCH-04: the schemes define per-theme shadows — Dark is light-edged, HighContrast has none —
        /// so the effects are read from the active variant's scheme, cached per variant).</summary>
        /// <param name="elevation">The elevation level whose shadow effect is returned.</param>
        public static DropShadowEffect? GetDropShadow(Elevation elevation)
        {
            if (elevation == Elevation.None)
                return null;

            var variant = ThemeManager.Theme;
            lock (_sync)
            {
                if (!_byVariant.TryGetValue(variant, out var shadows))
                {
                    shadows = LoadShadows(variant);
                    _byVariant[variant] = shadows;
                }

                return shadows[elevation];
            }
        }

        private static IDictionary<Elevation, DropShadowEffect?> LoadShadows(CrystalThemeVariant variant)
        {
            // Prefer the active theme instance's already-parsed scheme dictionary over parsing
            // the scheme file again on a first-frame path (round-8 F8-PERF-05).
            var active = ThemeManager.FindCurrentInstance();
            if (active is not null && variant == ThemeManager.Theme)
                return ShadowsFrom(active);

            var scheme = variant switch
            {
                CrystalThemeVariant.Dark => "Dark",
                CrystalThemeVariant.HighContrast => "HighContrast",
                _ => "Light",
            };
            var resourceDictionary = new ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/Crystal.UI;component/Themes/Schemes/{scheme}.xaml", UriKind.Absolute)
            };

            return ShadowsFrom(resourceDictionary);
        }

        private static IDictionary<Elevation, DropShadowEffect?> ShadowsFrom(ResourceDictionary dictionary) =>
            new Dictionary<Elevation, DropShadowEffect?>
            {
                { Elevation.Small, dictionary["Crystal.Shadow.Sm"] as DropShadowEffect },
                { Elevation.Medium, dictionary["Crystal.Shadow.Md"] as DropShadowEffect },
                { Elevation.Large, dictionary["Crystal.Shadow.Lg"] as DropShadowEffect },
                { Elevation.Huge, dictionary["Crystal.Shadow.Xl"] as DropShadowEffect },
            };
    }

    /// <summary>Attached properties that give an element the drop shadow of one of the elevation levels.</summary>
    public static class ElevationAssist
    {
        #region Elevation

        /// <summary>Identifies the <c>Elevation</c> attached property.</summary>
        public static readonly DependencyProperty ElevationProperty
            = DependencyProperty.RegisterAttached("Elevation", typeof(Elevation), typeof(ElevationAssist),
                new FrameworkPropertyMetadata(default(Elevation), FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Sets the value of the <c>Elevation</c> attached property on the specified element.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetElevation(DependencyObject element, Elevation value) => element.SetValue(ElevationProperty, value);

        /// <summary>Gets the value of the <c>Elevation</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Elevation GetElevation(DependencyObject element) => (Elevation)element.GetValue(ElevationProperty);

        #endregion Elevation

        /// <summary>Returns the drop shadow effect of the given elevation level.</summary>
        /// <param name="elevation">The elevation level whose drop shadow effect is returned.</param>
        public static DropShadowEffect? GetDropShadow(Elevation elevation) => ElevationInfo.GetDropShadow(elevation);
    }

    /// <summary>Converter that turns an elevation into a margin wide enough to hold the blur of its shadow.</summary>
    public class ElevationMarginConverter : IValueConverter
    {
        /// <summary>Returns a uniform margin as wide as the blur radius of the shadow, or zero for <c>None</c>.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Elevation elevation && elevation != Elevation.None)
            {
                return new Thickness(ElevationInfo.GetDropShadow(elevation)!.BlurRadius);
            }

            return new Thickness(0);
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>Converter that turns an elevation into the blur radius of its shadow.</summary>
    public class ElevationRadiusConverter : IValueConverter
    {
        /// <summary>Factor applied to the blur radius of the shadow; defaults to 1.</summary>
        public double Multiplier { get; set; } = 1.0;

        /// <summary>Returns the blur radius of the shadow multiplied by <c>Multiplier</c>, or zero for <c>None</c>.</summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Elevation elevation && elevation != Elevation.None)
            {
                return ElevationInfo.GetDropShadow(elevation)!.BlurRadius * Multiplier;
            }

            return 0;
        }

        /// <summary>Not supported: this converter is one-way.</summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetType">The type of the binding source property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}