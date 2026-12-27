using System.ComponentModel;
using System.Windows.Automation;
using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Control that draws a vector icon and applies flip, rotation and spin transforms to it.
    /// </summary>
    public partial class PackIcon : Control
    {
        #region Template & Transform Lifecycle

        /// <summary>
        /// Stops the spin animation, binds the path part of the template, resets the cached transforms and restarts the animation when the icon spins.
        /// </summary>
        public override void OnApplyTemplate()
        {
            StopSpinAnimation();
            base.OnApplyTemplate();

            _pathElement = GetTemplateChild(PathPartName) as Path;
            _flipTransform = null;
            _rotateTransform = null;
            _spinTransform = null;

            SyncTransforms();
            UpdateSpinAnimation(restartIfRunning: false);
        }

        private void UpdateSpinLifecycleSubscription(bool enableSpin)
        {
            if (enableSpin && !_spinEventsAttached)
            {
                Loaded += OnSpinLifecycleEvent;
                Unloaded += OnSpinLifecycleEvent;
                IsVisibleChanged += OnSpinVisibleChanged;
                _spinEventsAttached = true;
                AttachSpinMotionSubscription();
            }
            else if (!enableSpin && _spinEventsAttached)
            {
                Loaded -= OnSpinLifecycleEvent;
                Unloaded -= OnSpinLifecycleEvent;
                IsVisibleChanged -= OnSpinVisibleChanged;
                _spinEventsAttached = false;
                DetachSpinMotionSubscription();
            }
        }

        // The static reduced-motion broadcast must never root a dropped icon
        // (round-16 F16-ARCH-01): subscribe only while loaded, detach on Unloaded,
        // re-attach on Loaded. _spinEventsAttached gates the instance handlers;
        // _spinMotionAttached gates the static event subscription itself.
        private void AttachSpinMotionSubscription()
        {
            if (!_spinMotionAttached && IsLoaded)
            {
                MotionDurations.ReducedMotionRefreshed += OnReducedMotionRefreshed;
                _spinMotionAttached = true;
            }
        }

        private void DetachSpinMotionSubscription()
        {
            if (_spinMotionAttached)
            {
                MotionDurations.ReducedMotionRefreshed -= OnReducedMotionRefreshed;
                _spinMotionAttached = false;
            }
        }

        private void OnSpinLifecycleEvent(object sender, RoutedEventArgs e)
        {
            if (e.RoutedEvent == FrameworkElement.UnloadedEvent)
            {
                DetachSpinMotionSubscription();
            }
            else if (e.RoutedEvent == FrameworkElement.LoadedEvent)
            {
                AttachSpinMotionSubscription();
            }

            UpdateSpinAnimation(restartIfRunning: false);
        }

        private void OnSpinVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
            => UpdateSpinAnimation(restartIfRunning: false);

        private void SyncTransforms()
        {
            if (_pathElement is null)
                return;

            var flip = Flip;
            var rotation = Rotation;
            var spin = Spin;

            var needsAnyTransform = flip != PackIconFlipOrientation.None
                                    || Math.Abs(rotation) > 0.0001
                                    || spin;

            if (!needsAnyTransform)
            {
                if (_flipTransform is not null || _rotateTransform is not null || _spinTransform is not null)
                {
                    // The part's RenderTransform is owned by this control and replaces any template-authored transform (round-15 F15-CMP-18).
                    _pathElement.RenderTransform = Transform.Identity;
                    _flipTransform = null;
                    _rotateTransform = null;
                    _spinTransform = null;
                }
                return;
            }

            EnsureTransformGroup();

            if (_flipTransform is not null)
            {
                _flipTransform.ScaleX = flip is PackIconFlipOrientation.Horizontal or PackIconFlipOrientation.Both ? -1.0 : 1.0;
                _flipTransform.ScaleY = flip is PackIconFlipOrientation.Vertical or PackIconFlipOrientation.Both ? -1.0 : 1.0;
            }

            if (_rotateTransform is not null)
            {
                _rotateTransform.Angle = rotation;
            }
        }

        private void EnsureTransformGroup()
        {
            if (_pathElement is null || _spinTransform is not null)
                return;

            _flipTransform = new ScaleTransform(1.0, 1.0);
            _rotateTransform = new RotateTransform(0.0);
            _spinTransform = new RotateTransform(0.0);

            var group = new TransformGroup();
            group.Children.Add(_flipTransform);
            group.Children.Add(_rotateTransform);
            group.Children.Add(_spinTransform);

            _pathElement.RenderTransformOrigin = new Point(0.5, 0.5);
            // The part's RenderTransform is owned by this control and replaces any template-authored transform (round-15 F15-CMP-18).
            _pathElement.RenderTransform = group;
        }

        private void OnReducedMotionRefreshed()
        {
            // Stop a running spin the OS just asked to freeze (F10-A11Y-07); the gate in
            // UpdateSpinAnimation keeps it from restarting while reduced motion is on.
            if (MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, TimeSpan.FromSeconds(SpinDuration)) == TimeSpan.Zero)
                StopSpinAnimation();
        }

        private void UpdateSpinAnimation(bool restartIfRunning)
        {
            var shouldSpin = Spin && _pathElement is not null && IsLoaded && IsVisible;

            if (!shouldSpin)
            {
                StopSpinAnimation();
                return;
            }

            if (_isSpinning && !restartIfRunning)
                return;

            if (MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, TimeSpan.FromSeconds(SpinDuration)) == TimeSpan.Zero)
            {
                StopSpinAnimation();
                return;
            }

            EnsureTransformGroup();
            if (_spinTransform is null)
                return;

            var animation = new DoubleAnimation(0.0, 360.0, new Duration(TimeSpan.FromSeconds(SpinDuration)))
            {
                RepeatBehavior = RepeatBehavior.Forever,
                AutoReverse = SpinAutoReverse,
                EasingFunction = SpinEasingFunction
            };

            _spinTransform.BeginAnimation(RotateTransform.AngleProperty, animation);
            _isSpinning = true;
        }

        private void StopSpinAnimation()
        {
            if (!_isSpinning)
                return;

            _spinTransform?.BeginAnimation(RotateTransform.AngleProperty, null);
            _isSpinning = false;
        }

        /// <summary>
        /// Creates the automation peer that exposes this icon to UI automation clients.
        /// </summary>
        protected override AutomationPeer OnCreateAutomationPeer()
        {
            // Decorative icons leave the automation tree: only an explicitly named icon gets a
            // peer. A nameless icon stays silent decoration inside its named parent instead of
            // being announced by its kind.
            return AutomationProperties.GetName(this) is { Length: > 0 }
                ? new PackIconAutomationPeer(this)
                : null!;
        }

        #endregion Template & Transform Lifecycle
    }
}
