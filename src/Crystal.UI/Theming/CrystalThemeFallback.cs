using System;
using System.Windows;

namespace Crystal.UI.Theming
{
    internal static class CrystalThemeFallback
    {
        // Weak by design (round-13 F13-ARCH-02): the thread-static slot must not pin a full
        // theme graph for the thread's lifetime; live elements keep it alive through their
        // own merged dictionaries.
        [ThreadStatic]
        private static WeakReference<CrystalTheme>? _sharedFallbackTheme;

        /// <summary>
        /// Makes sure the element has a Crystal theme: when neither the application nor the element carries one, a shared theme with the current theme of the theme manager is added to it.
        /// Affinity (round-12 F12-ARCH-03, round-13 F13-ARCH-02): the shared fallback is
        /// [ThreadStatic] by design \u2014 each thread owns its fallback theme and it is never handed
        /// across threads; the slot holds it weakly, insertion is declined unless the
        /// calling thread owns the element's dispatcher (round-15 F15-ARCH-01), and a
        /// registered theme is reused only when it lives on that same dispatcher.
        /// </summary>
        /// <param name="element">The element that receives a Crystal theme when it has none.</param>
        public static void EnsureTheme(FrameworkElement? element)
        {
            if (element is null)
                return;

            if (HasCrystalTheme(Application.Current?.Resources) || HasCrystalTheme(element.Resources))
                return;

            var dispatcher = element.Dispatcher;
            if (!dispatcher.CheckAccess())
            {
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: skipping the fallback theme insertion from a thread that does not own the element's dispatcher.");
                return;
            }

            if (_sharedFallbackTheme is null || !_sharedFallbackTheme.TryGetTarget(out var fallbackTheme))
            {
                fallbackTheme = ThemeManager.FindCurrentInstanceOnDispatcher(dispatcher)
                    ?? new CrystalTheme(ThemeManager.Theme);
                _sharedFallbackTheme = new WeakReference<CrystalTheme>(fallbackTheme);
            }

            element.Resources.MergedDictionaries.Insert(0, fallbackTheme);
        }

        private static bool HasCrystalTheme(ResourceDictionary? dictionary) =>
            HasCrystalTheme(dictionary, new HashSet<ResourceDictionary>());

        private static bool HasCrystalTheme(ResourceDictionary? dictionary, HashSet<ResourceDictionary> visited)
        {
            // A cyclic MergedDictionaries graph (a dictionary merging itself or an ancestor) must not
            // recurse forever (round-7 F7-ARCH-07).
            if (dictionary is null || !visited.Add(dictionary))
                return false;

            if (dictionary is CrystalTheme)
                return true;

            var merged = dictionary.MergedDictionaries;
            for (var i = merged.Count - 1; i >= 0; i--)
            {
                if (HasCrystalTheme(merged[i], visited))
                    return true;
            }

            return false;
        }
    }
}
