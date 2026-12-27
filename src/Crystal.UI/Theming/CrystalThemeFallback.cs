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

            // Affinity first (round-16 F16-ARCH-12): the Dispatcher property read itself
            // is safe off-thread; the resource walk below touches the element's merged
            // dictionaries, which the owning thread may be mutating concurrently.
            var dispatcher = element.Dispatcher;
            if (!dispatcher.CheckAccess())
            {
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: skipping the fallback theme insertion from a thread that does not own the element's dispatcher.");
                return;
            }

            if (HasCrystalTheme(Application.Current?.Resources) || HasCrystalTheme(element.Resources))
                return;

            if (_sharedFallbackTheme is null || !_sharedFallbackTheme.TryGetTarget(out var fallbackTheme))
            {
                // Register-only construction (round-18 F18-ARCH-01): the public ctor
                // would call SetTheme(current) and, mid-switch, clobber the coalesced
                // pending request with the outgoing variant.
                fallbackTheme = ThemeManager.FindCurrentInstanceOnDispatcher(dispatcher)
                    ?? CrystalTheme.CreateRegisteredFallback();
                _sharedFallbackTheme = new WeakReference<CrystalTheme>(fallbackTheme);
            }

            element.Resources.MergedDictionaries.Insert(0, fallbackTheme);
        }

        private static bool HasCrystalTheme(ResourceDictionary? dictionary)
        {
            if (dictionary is null)
                return false;

            // Iterative walk (round-16 F16-ARCH-06): a deep merged chain must not
            // recurse to a process-fatal stack overflow, and the visited set keeps a
            // cyclic graph (round-7 F7-ARCH-07) from looping forever. Existence only,
            // so visit order does not matter here.
            var visited = new HashSet<ResourceDictionary>();
            var pending = new Stack<ResourceDictionary>();
            pending.Push(dictionary);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                if (!visited.Add(current))
                    continue;

                if (current is CrystalTheme)
                    return true;

                var merged = current.MergedDictionaries;
                for (var i = 0; i < merged.Count; i++)
                    pending.Push(merged[i]);
            }

            return false;
        }
    }
}
