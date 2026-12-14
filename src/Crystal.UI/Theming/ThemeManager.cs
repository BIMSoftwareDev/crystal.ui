using System.Windows;

namespace Crystal.UI.Theming
{
    public enum CrystalThemeVariant
    {
        Light,
        Dark
    }

    public sealed class CrystalThemeChangedEventArgs(CrystalThemeVariant oldTheme, CrystalThemeVariant newTheme) : EventArgs
    {
        public CrystalThemeVariant OldTheme { get; } = oldTheme;
        public CrystalThemeVariant NewTheme { get; } = newTheme;
    }

    /// <summary>
    /// Переключение темы для всего приложения. Вызывать только из UI-потока.
    /// По умолчанию используется <see cref="CrystalThemeVariant.Light"/>.
    /// </summary>
    public static class ThemeManager
    {
        private static readonly List<WeakReference<CrystalTheme>> _targets = [];

        public static CrystalThemeVariant Theme { get; private set; } = CrystalThemeVariant.Light;

        public static event EventHandler<CrystalThemeChangedEventArgs>? ThemeChanged;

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