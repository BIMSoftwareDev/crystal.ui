using System.Windows;

namespace Crystal.UI.Theming
{
    internal static class CrystalThemeFallback
    {
        [ThreadStatic]
        private static CrystalTheme? _sharedFallbackTheme;

        /// <summary>
        /// Makes sure the element has a Crystal theme: when neither the application nor the element carries one, a shared theme with the current theme of the theme manager is added to it.
        /// Affinity (round-12 F12-ARCH-03): the shared fallback is [ThreadStatic] by design — each
        /// thread owns its fallback theme and it is never handed across threads.
        /// </summary>
        /// <param name="element">The element that receives a Crystal theme when it has none.</param>
        public static void EnsureTheme(FrameworkElement? element)
        {
            if (element is null)
                return;

            if (HasCrystalTheme(Application.Current?.Resources) || HasCrystalTheme(element.Resources))
                return;

            _sharedFallbackTheme ??= ThemeManager.FindCurrentInstance() ?? new CrystalTheme(ThemeManager.Theme);
            element.Resources.MergedDictionaries.Insert(0, _sharedFallbackTheme);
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