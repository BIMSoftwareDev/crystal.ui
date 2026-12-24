using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Effects;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Shadow effects per theme variant, cached by the scheme dictionary instance the effects were
    /// read from: the schemes define per-theme shadows (Dark is light-edged, HighContrast has none),
    /// and a variant-keyed cache alone would keep serving a previous theme instance's shadows after
    /// the scheme dictionary is rebuilt. The cached source is the scheme dictionary itself, never
    /// the whole <see cref="CrystalTheme"/> root (round-11 F11-ARCH-02/F11-PERF-02: a long-lived
    /// host must not retain full theme graphs through this cache), and the active theme's
    /// already-parsed scheme is preferred over re-parsing the scheme file (F8-PERF-05).
    /// Elevation is addressed by ordinal (the <c>Crystal.UI.Controls.Elevation</c> values) so this
    /// Theming type does not reference Controls (round-11 F11-ARCH-04); the public façade is
    /// <c>ElevationAssist.GetDropShadow</c>.
    /// </summary>
    internal static class ElevationInfo
    {
        private static readonly Dictionary<CrystalThemeVariant, (ResourceDictionary Source, IDictionary<int, DropShadowEffect?> Shadows)> _byVariant = new();
        private static readonly Dictionary<CrystalThemeVariant, ResourceDictionary> _schemeSnapshots = new();
        private static readonly object _sync = new();
        private static readonly object _snapshotSync = new();

        /// <summary>Returns the shadow effect of the CURRENT theme variant for the elevation ordinal
        /// (<c>Crystal.UI.Controls.Elevation</c> value; 0 is <c>None</c> and returns <c>null</c>).</summary>
        /// <param name="elevationOrdinal">The elevation ordinal (1 = Small, 2 = Medium, 3 = Large, 4 = Huge).</param>
        public static DropShadowEffect? GetDropShadow(int elevationOrdinal)
        {
            if (elevationOrdinal == 0)
                return null;

            var variant = ThemeManager.Theme;

            // Resolved outside _sync (round-11 F11-PERF-03): the source lookup reads the
            // volatile active-instance hint instead of allocating a target snapshot.
            var source = ResolveSource(variant);

            lock (_sync)
            {
                if (!_byVariant.TryGetValue(variant, out var cached) || !ReferenceEquals(cached.Source, source))
                {
                    cached = (source, ShadowsFrom(source));
                    _byVariant[variant] = cached;
                }

                return cached.Shadows.TryGetValue(elevationOrdinal, out var effect) ? effect : null;
            }
        }

        /// <summary>Pre-loads the shadow cache from a parsed scheme dictionary, so the first
        /// elevated render on a fresh theme pays no cold scheme parse (F10-PERF-05). Called by
        /// <see cref="CrystalTheme.ApplyTheme" /> once the variant's scheme is merged; the scheme
        /// dictionary is cached as the source, not the theme root (F11-PERF-02).</summary>
        internal static void Preload(CrystalThemeVariant variant, ResourceDictionary scheme)
        {
            lock (_sync)
            {
                _byVariant[variant] = (scheme, ShadowsFrom(scheme));
            }
        }

        private static ResourceDictionary ResolveSource(CrystalThemeVariant variant)
        {
            // Prefer the active theme instance's already-applied scheme dictionary over parsing
            // the scheme file again on a first-frame path (round-8 F8-PERF-05). The instance comes
            // from ThemeManager's volatile hint (Register/SetTheme), not a fresh snapshot, and its
            // CurrentScheme is the scheme it actually applied last — so a stale instance whose
            // variant differs from the global one is verified, not trusted blindly (F11-ARCH-02).
            var active = ThemeManager.ElevationTheme;
            if (active is not null && variant == ThemeManager.Theme && active.CurrentScheme is { } current)
                return current;

            lock (_snapshotSync)
            {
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
        }

        private static IDictionary<int, DropShadowEffect?> ShadowsFrom(ResourceDictionary dictionary) =>
            new Dictionary<int, DropShadowEffect?>
            {
                { 1, dictionary["Crystal.Shadow.Sm"] as DropShadowEffect },
                { 2, dictionary["Crystal.Shadow.Md"] as DropShadowEffect },
                { 3, dictionary["Crystal.Shadow.Lg"] as DropShadowEffect },
                { 4, dictionary["Crystal.Shadow.Xl"] as DropShadowEffect },
            };
    }
}
