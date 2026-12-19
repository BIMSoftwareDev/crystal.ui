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
        private static readonly List<WeakThemeSubscription> _weakSubscriptions = [];
        private static readonly List<StrongThemeSubscription> _strongSubscriptions = [];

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

            var args = new CrystalThemeChangedEventArgs(old, theme);
            ThemeChanged?.Invoke(null, args);
            NotifySubscriptions(args);
        }

        /// <summary>
        /// Subscribes a handler that is called after <c>SetTheme</c> switched the theme. The subscription
        /// holds the handler strongly — an inline lambda keeps working — until the returned token is disposed;
        /// a window or pane that subscribes should dispose the token when it closes (or use
        /// <see cref="SubscribeWeak"/> for a subscription that does not keep it alive).
        /// </summary>
        /// <param name="handler">The handler invoked with the old and the new theme variant.</param>
        /// <returns>A token that ends the subscription when disposed; disposing it twice is safe.</returns>
        public static IDisposable Subscribe(Action<CrystalThemeChangedEventArgs> handler)
        {
            if (handler is null)
                throw new ArgumentNullException(nameof(handler));

            var subscription = new StrongThemeSubscription(handler);
            lock (_strongSubscriptions)
            {
                _strongSubscriptions.Add(subscription);
            }

            return subscription;
        }

        /// <summary>
        /// Subscribes a handler that is called after <c>SetTheme</c> switched the theme and is held weakly:
        /// a window or pane that forgot to unsubscribe is not kept alive by the subscription. The handler stops
        /// being called once the object it is bound to (including a lambda closure) is collected; dispose the
        /// returned token to unsubscribe earlier. Handlers of static methods are held strongly until disposed.
        /// </summary>
        /// <param name="handler">The handler invoked with the old and the new theme variant.</param>
        /// <returns>A token that ends the subscription when disposed; disposing it twice is safe.</returns>
        public static IDisposable SubscribeWeak(Action<CrystalThemeChangedEventArgs> handler)
        {
            if (handler is null)
                throw new ArgumentNullException(nameof(handler));

            var subscription = new WeakThemeSubscription(handler);
            lock (_weakSubscriptions)
            {
                _weakSubscriptions.Add(subscription);
            }

            return subscription;
        }

        private static void NotifySubscriptions(CrystalThemeChangedEventArgs args)
        {
            StrongThemeSubscription[] strong;
            lock (_strongSubscriptions)
            {
                strong = [.. _strongSubscriptions];
            }

            foreach (var subscription in strong)
            {
                subscription.Invoke(args);
            }

            WeakThemeSubscription[] weak;
            lock (_weakSubscriptions)
            {
                _weakSubscriptions.RemoveAll(s => !s.IsAlive);
                weak = [.. _weakSubscriptions];
            }

            foreach (var subscription in weak)
            {
                subscription.Invoke(args);
            }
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

        /// <summary>One <c>Subscribe</c> registration: the handler is held until the token is disposed.</summary>
        private sealed class StrongThemeSubscription(Action<CrystalThemeChangedEventArgs> handler) : IDisposable
        {
            public void Invoke(CrystalThemeChangedEventArgs args) => handler(args);

            public void Dispose()
            {
                lock (_strongSubscriptions)
                {
                    _strongSubscriptions.Remove(this);
                }
            }
        }

        /// <summary>One <c>SubscribeWeak</c> registration: a weak reference to the handler target (or the static handler until disposed).</summary>
        private sealed class WeakThemeSubscription : IDisposable
        {
            private readonly WeakReference? _target;
            private readonly System.Reflection.MethodInfo? _method;
            private readonly Action<CrystalThemeChangedEventArgs>? _staticHandler;

            public WeakThemeSubscription(Action<CrystalThemeChangedEventArgs> handler)
            {
                if (handler.Target is null)
                {
                    _staticHandler = handler;
                }
                else
                {
                    _target = new WeakReference(handler.Target);
                    _method = handler.Method;
                }
            }

            public bool IsAlive => _staticHandler is not null || _target?.IsAlive == true;

            public void Invoke(CrystalThemeChangedEventArgs args)
            {
                if (_staticHandler is not null)
                {
                    _staticHandler(args);
                    return;
                }

                if (_target?.Target is { } target)
                {
                    _method!.Invoke(target, [args]);
                }
            }

            public void Dispose()
            {
                lock (_weakSubscriptions)
                {
                    _weakSubscriptions.Remove(this);
                }
            }
        }
    }
}