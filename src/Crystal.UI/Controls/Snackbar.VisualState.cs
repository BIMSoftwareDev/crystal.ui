using System.ComponentModel;
using Crystal.UI.Theming;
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
    /// Snackbar part that switches the visual state of the toast and plays its enter and exit animations.
    /// </summary>
    public partial class Snackbar : Control
    {
        private void ApplyVisualState(bool active, bool animate)
        {
            var generation = ++_animationGeneration;

            if (_toastHost is null || _slideTransform is null || _scaleTransform is null)
                return;

            var useAnimations = animate && IsAnimationEnabled;

            if (active)
            {
                var wasMidExit = _isDeactivating &&
                                 _toastHost.Visibility == Visibility.Visible &&
                                 _toastHost.Opacity > 0.01;

                _isDeactivating = false;
                _deactivatingMessage = null;
                _toastHost.Visibility = Visibility.Visible;

                if (!useAnimations || ActivateDuration <= TimeSpan.Zero)
                {
                    ClearTransformAnimations();
                    _toastHost.BeginAnimation(OpacityProperty, null);
                    _toastHost.Opacity = 1.0;
                    return;
                }

                if (wasMidExit)
                {
                    var slideEase = ActivateEasing ?? _defaultSlideEnterEase;
                    var fadeEase = OpacityEasing ?? _defaultOpacityEase;
                    var duration = new Duration(MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, ActivateDuration));

                    _toastHost.BeginAnimation(
                        OpacityProperty,
                        new DoubleAnimation(1.0, duration) { EasingFunction = fadeEase });

                    _slideTransform.BeginAnimation(
                        TranslateTransform.XProperty,
                        new DoubleAnimation(0.0, duration) { EasingFunction = slideEase });

                    _slideTransform.BeginAnimation(
                        TranslateTransform.YProperty,
                        new DoubleAnimation(0.0, duration) { EasingFunction = slideEase });

                    var restoreScale = new DoubleAnimation(1.0, duration) { EasingFunction = slideEase };
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, restoreScale);
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, restoreScale);
                    return;
                }

                // Phase 1: keep Opacity = 0 while the template is laid out and the shadow buffer is created
                ClearTransformAnimations();
                _toastHost.BeginAnimation(OpacityProperty, null);
                _toastHost.Opacity = 0.0;

                // Phase 2: start the synchronous Slide + Opacity pair as soon as the tree is ready
                Dispatcher.BeginInvoke(
                    DispatcherPriority.Loaded,
                    new Action(() => StartEnterAnimation(generation)));
            }
            else
            {
                _deactivatingMessage = Message;

                if (!useAnimations ||
                    DeactivateDuration <= TimeSpan.Zero ||
                    _toastHost.Visibility != Visibility.Visible ||
                    _toastHost.Opacity <= 0.01)
                {
                    FinishDeactivation();
                    return;
                }

                _isDeactivating = true;

                var slideEase = DeactivateEasing ?? _defaultSlideExitEase;
                var fadeEase = OpacityEasing ?? _defaultOpacityEase;
                var duration = new Duration(MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, DeactivateDuration));
                var (offsetX, offsetY, useScale) = ComputeSlideVector(isExit: true);

                var exitOpacityAnim = new DoubleAnimation(0.0, duration)
                {
                    EasingFunction = fadeEase
                };
                exitOpacityAnim.Completed += (_, _) =>
                {
                    if (generation == _animationGeneration && !IsActive)
                    {
                        FinishDeactivation();
                    }
                };

                _toastHost.BeginAnimation(OpacityProperty, exitOpacityAnim);

                _slideTransform.BeginAnimation(
                    TranslateTransform.XProperty,
                    new DoubleAnimation(offsetX, duration) { EasingFunction = slideEase });

                _slideTransform.BeginAnimation(
                    TranslateTransform.YProperty,
                    new DoubleAnimation(offsetY, duration) { EasingFunction = slideEase });

                if (useScale)
                {
                    var scaleAnim = new DoubleAnimation(0.96, duration) { EasingFunction = slideEase };
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
                }
            }
        }

        private void StartEnterAnimation(int generation)
        {
            if (generation != _animationGeneration ||
                !IsActive ||
                _toastHost is null ||
                _slideTransform is null ||
                _scaleTransform is null)
            {
                return;
            }

            _toastHost.UpdateLayout();

            var slideEase = ActivateEasing ?? _defaultSlideEnterEase;
            var fadeEase = OpacityEasing ?? _defaultOpacityEase;
            var (offsetX, offsetY, useScale) = ComputeSlideVector(isExit: false);
            var duration = new Duration(MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, ActivateDuration));

            _slideTransform.X = offsetX;
            _slideTransform.Y = offsetY;

            // Smooth Opacity 0 -> 1 across the whole slide duration with a zero derivative at the start
            _toastHost.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(0.0, 1.0, duration) { EasingFunction = fadeEase });

            if (Math.Abs(offsetX) > 0.01)
            {
                _slideTransform.BeginAnimation(
                    TranslateTransform.XProperty,
                    new DoubleAnimation(offsetX, 0.0, duration) { EasingFunction = slideEase });
            }

            if (Math.Abs(offsetY) > 0.01)
            {
                _slideTransform.BeginAnimation(
                    TranslateTransform.YProperty,
                    new DoubleAnimation(offsetY, 0.0, duration) { EasingFunction = slideEase });
            }

            if (useScale)
            {
                var scaleAnim = new DoubleAnimation(0.95, 1.0, duration) { EasingFunction = slideEase };
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }
        }

        private (double OffsetX, double OffsetY, bool UseScale) ComputeSlideVector(bool isExit)
        {
            var configuredOffset = SlideOffset;
            var fullEdgeSlide = double.IsNaN(configuredOffset);

            double verticalDistance;
            double horizontalDistance;

            if (fullEdgeSlide)
            {
                var width = _toastHost is { ActualWidth: > 1.0 }
                    ? _toastHost.ActualWidth
                    : (_toastHost is { DesiredSize.Width: > 1.0 } ? _toastHost.DesiredSize.Width : Math.Max(MinToastWidth, 280.0));

                var height = _toastHost is { ActualHeight: > 1.0 }
                    ? _toastHost.ActualHeight
                    : (_toastHost is { DesiredSize.Height: > 1.0 } ? _toastHost.DesiredSize.Height : 48.0);

                var pad = Padding;
                verticalDistance = height + Math.Max(pad.Top, pad.Bottom);
                horizontalDistance = width + Math.Max(pad.Left, pad.Right);
            }
            else
            {
                var baseDist = Math.Max(0.0, configuredOffset) * (isExit ? 0.75 : 1.0);
                verticalDistance = baseDist;
                horizontalDistance = baseDist * _horizontalMultiplier;
            }

            var centerDistance = (fullEdgeSlide ? _defaultSlideOffset : Math.Max(0.0, configuredOffset)) * _centerSlideFactor;
            var placement = Placement;
            var direction = SlideDirection;

            if (direction == SnackbarSlideDirection.Vertical)
            {
                return placement switch
                {
                    SnackbarPlacement.TopCenter or SnackbarPlacement.TopLeft or SnackbarPlacement.TopRight =>
                        (0.0, -verticalDistance, false),
                    SnackbarPlacement.BottomCenter or SnackbarPlacement.BottomLeft or SnackbarPlacement.BottomRight =>
                        (0.0, +verticalDistance, false),
                    _ => (0.0, -centerDistance, true)
                };
            }

            if (direction == SnackbarSlideDirection.Horizontal)
            {
                return placement switch
                {
                    SnackbarPlacement.TopLeft or SnackbarPlacement.BottomLeft =>
                        (-horizontalDistance, 0.0, false),
                    _ =>
                        (+horizontalDistance, 0.0, false)
                };
            }

            return placement switch
            {
                SnackbarPlacement.TopCenter => (0.0, -verticalDistance, false),
                SnackbarPlacement.BottomCenter => (0.0, +verticalDistance, false),
                SnackbarPlacement.TopRight or SnackbarPlacement.BottomRight => (+horizontalDistance, 0.0, false),
                SnackbarPlacement.TopLeft or SnackbarPlacement.BottomLeft => (-horizontalDistance, 0.0, false),
                _ => (0.0, -centerDistance, true)
            };
        }

        private void FinishDeactivation()
        {
            _isDeactivating = false;

            if (_toastHost is not null)
            {
                ClearTransformAnimations();
                _toastHost.BeginAnimation(OpacityProperty, null);
                _toastHost.Opacity = 0.0;
                _toastHost.Visibility = Visibility.Collapsed;
            }

            var completedMessage = _deactivatingMessage;
            _deactivatingMessage = null;
            try
            {
                RaiseEvent(new SnackbarMessageEventArgs(DeactivateStoryboardCompletedEvent, this, completedMessage));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a Snackbar DeactivateStoryboardCompleted handler threw: {ex}");
            }
        }

        private void ClearTransformAnimations()
        {
            if (_slideTransform is not null)
            {
                _slideTransform.BeginAnimation(TranslateTransform.XProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _slideTransform.X = 0.0;
                _slideTransform.Y = 0.0;
            }

            if (_scaleTransform is not null)
            {
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                _scaleTransform.ScaleX = 1.0;
                _scaleTransform.ScaleY = 1.0;
            }
        }

        private static CubicEase CreateFrozenCubicEase(EasingMode mode)
        {
            var ease = new CubicEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }

        private static SineEase CreateFrozenSineEase(EasingMode mode)
        {
            var ease = new SineEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }
    }
}
