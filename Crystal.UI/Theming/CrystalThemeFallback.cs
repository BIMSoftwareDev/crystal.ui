using System.Windows;

namespace Crystal.UI.Theming
{
    internal static class CrystalThemeFallback
    {
        [ThreadStatic]
        private static CrystalTheme? _sharedFallbackTheme;

        public static void EnsureTheme(FrameworkElement? element)
        {
            if (element is null)
                return;

            if (HasCrystalTheme(Application.Current?.Resources) || HasCrystalTheme(element.Resources))
                return;

            _sharedFallbackTheme ??= new CrystalTheme(ThemeManager.Theme);
            element.Resources.MergedDictionaries.Insert(0, _sharedFallbackTheme);
        }

        private static bool HasCrystalTheme(ResourceDictionary? dictionary)
        {
            if (dictionary is null)
                return false;

            if (dictionary is CrystalTheme)
                return true;

            var merged = dictionary.MergedDictionaries;
            for (var i = merged.Count - 1; i >= 0; i--)
            {
                if (HasCrystalTheme(merged[i]))
                    return true;
            }

            return false;
        }
    }
}