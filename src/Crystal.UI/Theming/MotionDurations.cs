using System;
using System.Diagnostics;
using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Reads animation durations from the active theme so a user theme can retune the motion of
    /// code-driven animations, with the built-in timings as fallbacks when no theme resource exists.
    /// Reduced-motion ownership (F10-ARCH-01): <see cref="ThemeManager"/> is the single subscriber
    /// to <see cref="SystemParameters.StaticPropertyChanged" />; this class only broadcasts the
    /// completed refresh so running animations can stop.
    /// </summary>
    internal static class MotionDurations
    {
        /// <summary>
        /// Raised after a reduced-motion refresh completes (ThemeManager calls
        /// <see cref="NotifyReducedMotionRefreshed" />). Multicast by design: handlers subscribe
        /// and unsubscribe themselves; no owner overwrites another's handler.
        /// </summary>
        internal static event Action? ReducedMotionRefreshed;

        /// <summary>Publishes a completed reduced-motion refresh to running animations.</summary>
        internal static void NotifyReducedMotionRefreshed()
        {
            if (ReducedMotionRefreshed is null)
                return;

            foreach (Action handler in ReducedMotionRefreshed.GetInvocationList())
            {
                try
                {
                    handler();
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: reduced-motion refresh handler failed: {ex}");
                }
            }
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
