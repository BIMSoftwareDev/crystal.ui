using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Snackbar message bar that slides in at the bottom of a window; this part holds the durations and easing
    /// of its appearing and disappearing animations.
    /// </summary>
    public partial class Snackbar : Control
    {
        #region Animation Settings (Durations & Easing)

        /// <summary>Identifies the <c>IsAnimationEnabled</c> dependency property.</summary>
        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(true));

        /// <summary>Gets or sets a value indicating whether the snackbar animates when it appears and disappears; <c>true</c> by default.</summary>
        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, value);
        }

        /// <summary>Identifies the <c>ActivateDuration</c> dependency property.</summary>
        public static readonly DependencyProperty ActivateDurationProperty =
            DependencyProperty.Register(
                nameof(ActivateDuration),
                typeof(TimeSpan),
                typeof(Snackbar),
                new PropertyMetadata(TimeSpan.FromMilliseconds(250)),
                IsValidDuration);

        // Round-20 F20-CMP-05: a negative activation/deactivation duration shrank the
        // effective display time toward instant dismissal; both are now validated.
        private static bool IsValidDuration(object value)
            => value is TimeSpan duration && duration >= TimeSpan.Zero;

        /// <summary>Gets or sets how long the snackbar takes to appear; 250 ms by default.</summary>
        public TimeSpan ActivateDuration
        {
            get => (TimeSpan)GetValue(ActivateDurationProperty);
            set => SetValue(ActivateDurationProperty, value);
        }

        /// <summary>Identifies the <c>DeactivateDuration</c> dependency property.</summary>
        public static readonly DependencyProperty DeactivateDurationProperty =
            DependencyProperty.Register(
                nameof(DeactivateDuration),
                typeof(TimeSpan),
                typeof(Snackbar),
                new PropertyMetadata(TimeSpan.FromMilliseconds(250)),
                IsValidDuration);

        /// <summary>Gets or sets how long the snackbar takes to disappear; 250 ms by default.</summary>
        public TimeSpan DeactivateDuration
        {
            get => (TimeSpan)GetValue(DeactivateDurationProperty);
            set => SetValue(DeactivateDurationProperty, value);
        }

        /// <summary>Identifies the <c>ActivateEasing</c> dependency property.</summary>
        public static readonly DependencyProperty ActivateEasingProperty =
            DependencyProperty.Register(
                nameof(ActivateEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the easing function of the appearing animation; <c>null</c> leaves the theme default.</summary>
        public IEasingFunction? ActivateEasing
        {
            get => (IEasingFunction?)GetValue(ActivateEasingProperty);
            set => SetValue(ActivateEasingProperty, value);
        }

        /// <summary>Identifies the <c>DeactivateEasing</c> dependency property.</summary>
        public static readonly DependencyProperty DeactivateEasingProperty =
            DependencyProperty.Register(
                nameof(DeactivateEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the easing function of the disappearing animation; <c>null</c> leaves the theme default.</summary>
        public IEasingFunction? DeactivateEasing
        {
            get => (IEasingFunction?)GetValue(DeactivateEasingProperty);
            set => SetValue(DeactivateEasingProperty, value);
        }

        /// <summary>Identifies the <c>OpacityEasing</c> dependency property.</summary>
        public static readonly DependencyProperty OpacityEasingProperty =
            DependencyProperty.Register(
                nameof(OpacityEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the easing function of the opacity animation; <c>null</c> leaves the theme default.</summary>
        public IEasingFunction? OpacityEasing
        {
            get => (IEasingFunction?)GetValue(OpacityEasingProperty);
            set => SetValue(OpacityEasingProperty, value);
        }

        #endregion Animation Settings (Durations & Easing)
    }
}
