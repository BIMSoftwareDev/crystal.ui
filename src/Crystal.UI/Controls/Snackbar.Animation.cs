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
    public partial class Snackbar : Control
    {
        #region Animation Settings (Durations & Easing)

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(true));

        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, value);
        }

        public static readonly DependencyProperty ActivateDurationProperty =
            DependencyProperty.Register(
                nameof(ActivateDuration),
                typeof(TimeSpan),
                typeof(Snackbar),
                new PropertyMetadata(TimeSpan.FromMilliseconds(250)));

        public TimeSpan ActivateDuration
        {
            get => (TimeSpan)GetValue(ActivateDurationProperty);
            set => SetValue(ActivateDurationProperty, value);
        }

        public static readonly DependencyProperty DeactivateDurationProperty =
            DependencyProperty.Register(
                nameof(DeactivateDuration),
                typeof(TimeSpan),
                typeof(Snackbar),
                new PropertyMetadata(TimeSpan.FromMilliseconds(250)));

        public TimeSpan DeactivateDuration
        {
            get => (TimeSpan)GetValue(DeactivateDurationProperty);
            set => SetValue(DeactivateDurationProperty, value);
        }

        public static readonly DependencyProperty ActivateEasingProperty =
            DependencyProperty.Register(
                nameof(ActivateEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public IEasingFunction? ActivateEasing
        {
            get => (IEasingFunction?)GetValue(ActivateEasingProperty);
            set => SetValue(ActivateEasingProperty, value);
        }

        public static readonly DependencyProperty DeactivateEasingProperty =
            DependencyProperty.Register(
                nameof(DeactivateEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public IEasingFunction? DeactivateEasing
        {
            get => (IEasingFunction?)GetValue(DeactivateEasingProperty);
            set => SetValue(DeactivateEasingProperty, value);
        }

        public static readonly DependencyProperty OpacityEasingProperty =
            DependencyProperty.Register(
                nameof(OpacityEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public IEasingFunction? OpacityEasing
        {
            get => (IEasingFunction?)GetValue(OpacityEasingProperty);
            set => SetValue(OpacityEasingProperty, value);
        }

        #endregion Animation Settings (Durations & Easing)
    }
}
