using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Effects;
using Crystal.UI.Controls;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Shadow effects per theme variant, cached by the scheme dictionary instance the effects were
    /// read from (F10-ARCH-03): the schemes define per-theme shadows (Dark is light-edged,
    /// HighContrast has none), and a variant-keyed cache alone would keep serving a previous theme
    /// instance's shadows after the scheme dictionary is rebuilt. The loader prefers the active
    /// theme instance's already-parsed scheme over parsing the scheme file again (F8-PERF-05);
    /// other variants resolve through a per-variant snapshot loaded once.
    /// </summary>
    internal static class ElevationInfo
    {
        private static readonly Dictionary<CrystalThemeVariant, (ResourceDictionary Source, IDictionary<Elevation, DropShadowEffect?> Shadows)> _byVariant = new();
        private static readonly Dictionary<CrystalThemeVariant, ResourceDictionary> _schemeSnapshots = new();
        private static readonly object _sync = new();

        /// <summary>Returns the shadow effect of the CURRENT theme variant for the given elevation.</summary>
        /// <param name="elevation">The elevation level whose shadow effect is returned.</param>
        public static DropShadowEffect? GetDropShadow(Elevation elevation)
        {
            if (elevation == Elevation.None)
                return null;

            var variant = ThemeManager.Theme;
            lock (_sync)
            {
                var source = ResolveSource(variant);
                if (!_byVariant.TryGetValue(variant, out var cached) || !ReferenceEquals(cached.Source, source))
                {
                    cached = (source, ShadowsFrom(source));
                    _byVariant[variant] = cached;
                }

                return cached.Shadows[elevation];
            }
        }

        /// <summary>Pre-loads the shadow cache from a parsed scheme dictionary, so the first
        /// elevated render on a fresh theme pays no cold scheme parse (F10-PERF-05). Called by
        /// <see cref="CrystalTheme.ApplyTheme" /> once the variant's scheme is merged.</summary>
        internal static void Preload(CrystalThemeVariant variant, ResourceDictionary scheme)
        {
            lock (_sync)
            {
                _byVariant[variant] = (scheme, ShadowsFrom(scheme));
            }
        }

        private static ResourceDictionary ResolveSource(CrystalThemeVariant variant)
        {
            // Prefer the active theme instance's already-parsed scheme dictionary over parsing
            // the scheme file again on a first-frame path (round-8 F8-PERF-05).
            var active = ThemeManager.FindCurrentInstance();
            if (active is not null && variant == ThemeManager.Theme)
                return active;

            if (!_schemeSnapshots.TryGetValue(variant, out var snapshot))
            {
                var scheme = variant switch
                {
                    CrystalThemeVariant.Dark => "Dark",
                    CrystalThemeVariant.HighContrast => "HighContrast",
                    _ => "Light",
                };
                snapshot = new ResourceDictionary
                {
                    Source = new Uri($"pack://application:,,,/Crystal.UI;component/Themes/Schemes/{scheme}.xaml", UriKind.Absolute)
                };
                _schemeSnapshots[variant] = snapshot;
            }

            return snapshot;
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
}
