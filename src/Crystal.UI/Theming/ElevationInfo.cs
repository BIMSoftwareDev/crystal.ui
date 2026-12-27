using System;
using System.Collections.Concurrent;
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
    /// <c>ElevationAssist.GetDropShadow</c>. Snapshot affinity (round-12 F12-ARCH-03,
    /// round-13 F13-ARCH-02/03): scheme snapshots are single-flight per variant and created on
    /// the application dispatcher when one exists (never under a cache lock), and shadow reads
    /// are marshaled to that dispatcher for the same reason; in dispatcher-less hosts
    /// (Revit/test harness) the creating thread owns the snapshot and reads stay serialized
    /// by the cache lock.
    /// </summary>
    internal static class ElevationInfo
    {
        private static readonly Dictionary<CrystalThemeVariant, (ResourceDictionary Source, IDictionary<int, DropShadowEffect?> Shadows)> _byVariant = new();

        // Single-flight snapshot creation per variant (round-13 F13-ARCH-03): the Lazy is
        // stored without evaluating it, so a first-call race creates (and parses) exactly one
        // snapshot instead of discarding losers created outside the lock.
        private static readonly ConcurrentDictionary<CrystalThemeVariant, Lazy<ResourceDictionary>> _snapshotFactories = new();

        private static readonly object _sync = new();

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
                if (_byVariant.TryGetValue(variant, out var cached) && ReferenceEquals(cached.Source, source))
                {
                    return cached.Shadows.TryGetValue(elevationOrdinal, out var hit) ? hit : null;
                }
            }

            // Computed outside _sync (round-13 F13-ARCH-02): the read may marshal to the
            // application dispatcher, and holding _sync across that Invoke could deadlock
            // against a UI thread waiting for _sync. A null result means the marshal failed
            // (round-14 F14-ARCH-01): serve the last cached shadows for the variant if any,
            // without caching the fallback under the current source.
            var shadows = ShadowsFromSource(source, variant);
            if (shadows is null)
            {
                lock (_sync)
                {
                    if (_byVariant.TryGetValue(variant, out var cached) &&
                        cached.Shadows.TryGetValue(elevationOrdinal, out var hit))
                    {
                        return hit;
                    }

                    return null;
                }
            }

            lock (_sync)
            {
                if (!_byVariant.TryGetValue(variant, out var current) || !ReferenceEquals(current.Source, source))
                {
                    current = (source, shadows);
                    _byVariant[variant] = current;
                }

                return current.Shadows.TryGetValue(elevationOrdinal, out var effect) ? effect : null;
            }
        }

        /// <summary>Pre-loads the shadow cache from a parsed scheme dictionary, so the first
        /// elevated render on a fresh theme pays no cold scheme parse (F10-PERF-05). Called by
        /// <see cref="CrystalTheme.ApplyTheme" /> once the variant's scheme is merged; the scheme
        /// dictionary is cached as the source, not the theme root (F11-PERF-02).</summary>
        internal static void Preload(CrystalThemeVariant variant, ResourceDictionary scheme)
        {
            // Computed outside _sync for the same marshaling reason as GetDropShadow. A
            // failed marshal (round-14 F14-ARCH-01) is not an apply failure: shadows simply
            // are not preloaded and the first successful read computes them.
            var shadows = ShadowsFromSource(scheme, variant);
            if (shadows is null)
            {
                return;
            }

            lock (_sync)
            {
                _byVariant[variant] = (scheme, shadows);
            }
        }

        private static ResourceDictionary ResolveSource(CrystalThemeVariant variant)
        {
            // Prefer the active theme instance's already-applied scheme dictionary over parsing
            // the scheme file again on a first-frame path (round-8 F8-PERF-05). The instance comes
            // from ThemeManager's weak hint (Register/SetTheme), not a fresh snapshot, and is
            // trusted only when the variant it actually applied matches (round-12 F12-ARCH-01):
            // a stale instance whose applied variant differs from the global one must not leak
            // its scheme into this variant's shadows.
            var active = ThemeManager.ElevationTheme;
            // One volatile holder read (round-16 F16-ARCH-03): the (variant, scheme)
            // pair below can never tear into a stale mix across a switch.
            var snapshot = active?.AppliedSnapshot;
            if (snapshot is not null && variant == ThemeManager.Theme && snapshot.Variant == variant)
                return snapshot.Scheme;

            // Single-flight per variant (round-13 F13-ARCH-03): GetOrAdd only stores the Lazy;
            // evaluating it (on the creating thread, lock-free) is single-flight, so a
            // first-call race parses the scheme once instead of discarding loser snapshots.
            // Creation itself marshals to the application dispatcher (round-12 F12-ARCH-03):
            // ResourceDictionary is thread-affine, and first-caller-wins creation on a
            // background thread would pin the snapshot (and its scheme load) to that thread.
            // In dispatcher-less hosts (Revit/test harness) the calling thread creates it.
            var factory = _snapshotFactories.GetOrAdd(
                variant,
                v => new Lazy<ResourceDictionary>(() => CreateSnapshot(v), LazyThreadSafetyMode.ExecutionAndPublication));
            try
            {
                return factory.Value;
            }
            catch
            {
                // ExecutionAndPublication caches a factory exception forever: one transient
                // failure (dispatcher closing mid-Invoke, a pack-URI load hiccup) would
                // poison this variant for the process lifetime (round-14 F14-ARCH-04).
                // Evict so the next caller retries creation — but only the exact Lazy
                // instance that failed (round-15 F15-ARCH-04): a blind remove could evict
                // a healthy replacement factory a racing caller already published.
                var factories = (IDictionary<CrystalThemeVariant, Lazy<ResourceDictionary>>)_snapshotFactories;
                var failedEntry = new KeyValuePair<CrystalThemeVariant, Lazy<ResourceDictionary>>(variant, factory);
                if (factories.Contains(failedEntry))
                {
                    factories.Remove(failedEntry);
                }
                throw;
            }
        }

        private static ResourceDictionary CreateSnapshot(CrystalThemeVariant variant)
        {
            ResourceDictionary Create() => new ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/Crystal.UI;component/Themes/Schemes/{SchemeName(variant)}.xaml", UriKind.Absolute)
            };

            var dispatcher = Application.Current?.Dispatcher;
            return dispatcher is not null && !dispatcher.CheckAccess()
                ? dispatcher.Invoke(Create)
                : Create();
        }

        // Shadow reads follow the same affinity contract as creation (round-13 F13-ARCH-02):
        // when an application dispatcher exists, a caller without access marshals the read to
        // it instead of touching a dispatcher-owned dictionary cross-thread. Dispatcher-less
        // hosts fall back to the creating-thread-owned snapshot read under _sync.
        // Returns null only when the marshal to the application dispatcher failed: the
        // dictionary is dispatcher-owned, so the fallback must never read it on the calling
        // thread (round-14 F14-ARCH-01). The lock-guarded direct read below is reserved for
        // dispatcher-less hosts. Callers treat null as "shadows unavailable right now".
        private static IDictionary<int, DropShadowEffect?>? ShadowsFromSource(ResourceDictionary source, CrystalThemeVariant variant)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher is not null && !dispatcher.CheckAccess())
            {
                try
                {
                    return dispatcher.Invoke(() => ShadowsFrom(source));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceWarning($"Crystal.UI: marshaling the elevation shadow read for the {variant} variant to the application dispatcher failed ({ex.Message}); shadows are unavailable until a later read succeeds.");
                    return null;
                }
            }

            lock (_sync)
            {
                return ShadowsFrom(source);
            }
        }

        private static string SchemeName(CrystalThemeVariant variant) => variant switch
        {
            CrystalThemeVariant.Dark => "Dark",
            CrystalThemeVariant.HighContrast => "HighContrast",
            _ => "Light",
        };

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
