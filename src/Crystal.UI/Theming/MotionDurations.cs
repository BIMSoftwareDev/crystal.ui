using System;
using System.ComponentModel;
using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Reads animation durations from the active theme so a user theme can retune the motion of
    /// code-driven animations, with the built-in timings as fallbacks when no theme resource exists.
    /// </summary>
    internal static class MotionDurations
    {
        static MotionDurations()
        {
            SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        }

        /// <summary>Raised when the OS animation setting changes; the active theme refreshes its
        /// motion tokens (the last registered theme wins).</summary>
        internal static Action? ReducedMotionChanged { get; set; }

        private static void OnSystemParametersChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SystemParameters.ClientAreaAnimation))
                ReducedMotionChanged?.Invoke();
        }

        /// <summary>
        /// Gets the duration stored under <paramref name="key" /> in the element's resources, or
        /// <paramref name="fallback" /> when the theme does not define it.
        /// </summary>
        internal static TimeSpan Get(FrameworkElement element, string key, TimeSpan fallback) =>
            element.TryFindResource(key) is Duration duration && duration.HasTimeSpan
                ? duration.TimeSpan
                : fallback;

        /// <summary>
        /// Gets the duration stored under <paramref name="key" /> in the element's resources, or
        /// <paramref name="fallback" /> when the theme does not define it.
        /// </summary>
        internal static Duration GetDuration(FrameworkElement element, string key, TimeSpan fallback) =>
            new(Get(element, key, fallback));

        /// <summary>
        /// The given duration, or zero while the theme's motion tokens are zeroed (reduced motion):
        /// a DP-backed duration keeps the user's value, but an instant switch wins while animations
        /// are off (round-7 F7-A11Y-04).
        /// </summary>
        internal static TimeSpan GetReducedAware(FrameworkElement element, string key, TimeSpan value) =>
            element.TryFindResource(key) is Duration duration && duration.HasTimeSpan && duration.TimeSpan == TimeSpan.Zero
                ? TimeSpan.Zero
                : value;
    }
}
