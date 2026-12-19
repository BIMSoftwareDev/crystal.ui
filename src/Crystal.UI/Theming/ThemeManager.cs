using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>Light or dark variant of the Crystal theme.</summary>
    public enum CrystalThemeVariant
    {
        /// <summary>Light theme variant.</summary>
        Light,
        /// <summary>Dark theme variant.</summary>
        Dark
    }

    /// <summary>Arguments of the <c>ThemeChanged</c> event: the variant that was active before and after the switch.</summary>
    public sealed class CrystalThemeChangedEventArgs(CrystalThemeVariant oldTheme, CrystalThemeVariant newTheme) : EventArgs
    {
        /// <summary>Theme variant that was active before the switch.</summary>
        public CrystalThemeVariant OldTheme { get; } = oldTheme;
        /// <summary>Theme variant that became active.</summary>
        public CrystalThemeVariant NewTheme { get; } = newTheme;
    }

    /// <summary>
    /// Application-wide theme switch. Call from the UI thread only.
    /// <see cref="CrystalThemeVariant.Light"/> is used by default.
    /// </summary>
    public static class ThemeManager
    {
        private static readonly List<WeakReference<CrystalTheme>> _targets = [];

        /// <summary>Theme variant every registered element is currently using; <c>Light</c> until changed.</summary>
        public static CrystalThemeVariant Theme { get; private set; } = CrystalThemeVariant.Light;

        /// <summary>Occurs after <c>SetTheme</c> switched the theme, once every registered element has been updated.</summary>
        public static event EventHandler<CrystalThemeChangedEventArgs>? ThemeChanged;

        /// <summary>
        /// Switches the application theme to the given variant, updates every registered theme and raises
        /// <c>ThemeChanged</c>. Does nothing when the variant is already active. Call from the UI thread only.
        /// </summary>
        /// <param name="theme">The theme variant to switch to.</param>
        public static void SetTheme(CrystalThemeVariant theme)
        {
            VerifyAccess();

            if (theme == Theme)
                return;

            var old = Theme;
            Theme = theme;

            for (var i = _targets.Count - 1; i >= 0; i--)
            {
                if (_targets[i].TryGetTarget(out var target))
                {
                    target.ApplyTheme(theme);
                }
                else
                {
                    _targets.RemoveAt(i);
                }
            }

            ThemeChanged?.Invoke(null, new CrystalThemeChangedEventArgs(old, theme));
        }

        /// <summary>Switches between the light and the dark variant.</summary>
        public static void Toggle()
            => SetTheme(Theme == CrystalThemeVariant.Light ? CrystalThemeVariant.Dark : CrystalThemeVariant.Light);

        internal static void Register(CrystalTheme theme)
        {
            VerifyAccess();

            var alreadyRegistered = false;
            for (var i = _targets.Count - 1; i >= 0; i--)
            {
                if (!_targets[i].TryGetTarget(out var existing))
                {
                    _targets.RemoveAt(i);
                }
                else if (ReferenceEquals(existing, theme))
                {
                    alreadyRegistered = true;
                }
            }

            if (!alreadyRegistered)
                _targets.Add(new WeakReference<CrystalTheme>(theme));

            theme.ApplyTheme(Theme);
        }

        private static void VerifyAccess() => Application.Current?.Dispatcher.VerifyAccess();
    }
}