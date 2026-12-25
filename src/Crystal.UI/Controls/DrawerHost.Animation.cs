using System.Windows;
using Crystal.UI.Theming;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a host that shows drawers docked to its edges, either inside its content area or in a modal layer over it.</summary>
    public partial class DrawerHost
    {
        #region Animation engine (GPU TranslateTransform for Modal / Layout Margin for Standard)

        private bool ShouldUseTransitions()
            => IsLoaded && IsVisible && !TransitionAssist.GetDisableTransitions(this);

        private void SyncAllDrawersImmediate()
        {
            _syncingDrawersImmediate = true;
            try
            {
                var anyOpen = IsLeftDrawerOpen || IsTopDrawerOpen || IsRightDrawerOpen || IsBottomDrawerOpen;
                var anyModalOpen =
                    (IsLeftDrawerOpen && ActualLeftDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                    (IsTopDrawerOpen && ActualTopDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                    (IsRightDrawerOpen && ActualRightDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                    (IsBottomDrawerOpen && ActualBottomDrawerOpenMode == DrawerHostOpenMode.Modal);

                IsAnyDrawerOpen = anyOpen;
                IsAnyModalDrawerOpen = anyModalOpen;

                ApplyKeyboardIsolation(anyModalOpen);

                AnimateOrSyncDrawer(Dock.Left, IsLeftDrawerOpen, useTransitions: false);
                AnimateOrSyncDrawer(Dock.Top, IsTopDrawerOpen, useTransitions: false);
                AnimateOrSyncDrawer(Dock.Right, IsRightDrawerOpen, useTransitions: false);
                AnimateOrSyncDrawer(Dock.Bottom, IsBottomDrawerOpen, useTransitions: false);
                SyncOverlay();
                UpdateVisualStates(useTransitions: false);
            }
            finally
            {
                _syncingDrawersImmediate = false;
            }
        }

        private void SyncOverlay()
        {
            if (_templateContentCoverElement is null)
                return;

            var showOverlay = IsAnyModalDrawerOpen;

            _templateContentCoverElement.BeginAnimation(OpacityProperty, null);
            _templateContentCoverElement.Opacity = showOverlay ? 1d : 0d;
            _templateContentCoverElement.IsHitTestVisible = showOverlay;
            _templateContentCoverElement.Visibility = showOverlay ? Visibility.Visible : Visibility.Hidden;
        }

        private void AnimateOrSyncDrawer(Dock dock, bool isOpen, bool useTransitions)
        {
            var drawer = GetDrawerElement(dock);
            var transform = GetDrawerTransform(dock);
            var shadow = GetDrawerShadowElement(dock);
            var surface = GetDrawerSurfaceElement(dock);

            if (drawer is null || transform is null)
            {
                _drawerOpenPending[(int)dock] = false;
                _drawerClosePending[(int)dock] = false;
                return;
            }

            var dockIndex = (int)dock;
            var token = ++_drawerAnimationTokens[dockIndex];
            var mode = GetEffectiveOpenMode(dock);
            var axisProp = dock is Dock.Left or Dock.Right
                ? TranslateTransform.XProperty
                : TranslateTransform.YProperty;

            if (!useTransitions)
            {
                _isDrawerAnimating[dockIndex] = false;
                SetDrawerInteractionState(drawer, isOpen);

                if (isOpen)
                {
                    ClearDrawerAnimationsToOpen(drawer, transform, shadow);
                    if (surface is not null)
                        surface.Visibility = Visibility.Visible;
                    if (shadow is not null)
                        shadow.Opacity = mode == DrawerHostOpenMode.Modal ? 1d : 0d;
                    RaiseDrawerOpenedIfPending(dock);
                }
                else
                {
                    FinalizeDrawerClosed(dock, drawer, transform, shadow, surface);
                }

                return;
            }

            if (isOpen)
            {
                var wasMidAnimation = _isDrawerAnimating[dockIndex];
                SetDrawerInteractionState(drawer, isOpen: true);

                if (surface is not null)
                    surface.Visibility = Visibility.Visible;

                var fullDuration = MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, GetSafeTimeSpan(OpenDuration, _defaultOpenTimeSpan));
                if (fullDuration <= TimeSpan.Zero)
                {
                    _isDrawerAnimating[dockIndex] = false;
                    ClearDrawerAnimationsToOpen(drawer, transform, shadow);
                    if (shadow is not null)
                        shadow.Opacity = mode == DrawerHostOpenMode.Modal ? 1d : 0d;
                    CompleteDrawerOpenFocus(dock);
                    RaiseDrawerOpenedIfPending(dock);
                    return;
                }

                // The panel is always in the visual tree, so its size is already known without UpdateLayout().
                // The fallback only fires if DrawerContent was replaced dynamically in the same tick of code.
                var size = GetDrawerAxisSize(drawer, dock);
                if (!drawer.IsMeasureValid || size <= 0d)
                {
                    drawer.UpdateLayout();
                    size = GetDrawerAxisSize(drawer, dock);
                    _lastMeasuredAxisSizes[dockIndex] = size;
                }

                if (size <= 0d)
                {
                    _isDrawerAnimating[dockIndex] = false;
                    ClearDrawerAnimationsToOpen(drawer, transform, shadow);
                    if (shadow is not null)
                        shadow.Opacity = mode == DrawerHostOpenMode.Modal ? 1d : 0d;
                    CompleteDrawerOpenFocus(dock);
                    RaiseDrawerOpenedIfPending(dock);
                    return;
                }

                if (mode == DrawerHostOpenMode.Modal)
                {
                    drawer.Margin = new Thickness(0);
                    drawer.BeginAnimation(MarginProperty, null);

                    var closedOffset = GetClosedOffset(dock, size);
                    var startOffset = wasMidAnimation ? GetTransformOffset(transform, dock) : closedOffset;
                    var totalDistance = Math.Abs(closedOffset);
                    var remainingRatio = totalDistance > 0d
                        ? Math.Min(1d, Math.Abs(startOffset) / totalDistance)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    _isDrawerAnimating[dockIndex] = true;
                    SetTransformOffset(transform, dock, 0d);

                    var slideOpen = new DoubleAnimation
                    {
                        From = startOffset,
                        To = 0d,
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    slideOpen.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || !IsDrawerOpen(dock))
                            return;

                        _isDrawerAnimating[dockIndex] = false;
                        SetTransformOffset(transform, dock, 0d);
                        transform.BeginAnimation(axisProp, null);
                        CompleteDrawerOpenFocus(dock);
                        RaiseDrawerOpenedIfPending(dock);
                    };
                    transform.BeginAnimation(axisProp, slideOpen);

                    if (shadow is not null)
                    {
                        var startShadowOpacity = shadow.Opacity;
                        var shadowDuration = TimeSpan.FromTicks(Math.Min(effectiveDuration.Ticks, MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Fast, _shadowFadeTimeSpan).Ticks));
                        shadow.Opacity = 1d;

                        if (startShadowOpacity < 0.99d && shadowDuration > TimeSpan.Zero)
                        {
                            var shadowIn = new DoubleAnimation
                            {
                                From = startShadowOpacity,
                                To = 1d,
                                Duration = shadowDuration,
                                EasingFunction = _slideEasing
                            };
                            shadowIn.Completed += (_, _) =>
                            {
                                if (token != _drawerAnimationTokens[dockIndex] || !IsDrawerOpen(dock))
                                    return;

                                shadow.Opacity = 1d;
                                shadow.BeginAnimation(OpacityProperty, null);
                            };
                            shadow.BeginAnimation(OpacityProperty, shadowIn);
                        }
                        else
                        {
                            shadow.BeginAnimation(OpacityProperty, null);
                        }
                    }
                }
                else
                {
                    ResetTransformToZero(transform);

                    var closedMargin = GetClosedMargin(dock, size);
                    var startMargin = wasMidAnimation ? drawer.Margin : closedMargin;
                    var remainingRatio = size > 0d
                        ? Math.Min(1d, GetMarginMagnitude(dock, startMargin) / size)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    if (shadow is not null)
                    {
                        shadow.Opacity = 0d;
                        shadow.BeginAnimation(OpacityProperty, null);
                    }

                    _isDrawerAnimating[dockIndex] = true;
                    drawer.Margin = new Thickness(0);

                    var marginOpen = new ThicknessAnimation
                    {
                        From = startMargin,
                        To = new Thickness(0),
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    marginOpen.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || !IsDrawerOpen(dock))
                            return;

                        _isDrawerAnimating[dockIndex] = false;
                        drawer.Margin = new Thickness(0);
                        drawer.BeginAnimation(MarginProperty, null);
                        RaiseDrawerOpenedIfPending(dock);
                    };
                    drawer.BeginAnimation(MarginProperty, marginOpen);
                }
            }
            else
            {
                SetDrawerInteractionState(drawer, isOpen: false);

                var fullDuration = MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, GetSafeTimeSpan(CloseDuration, _defaultCloseTimeSpan));
                var size = GetDrawerAxisSize(drawer, dock);

                if (fullDuration <= TimeSpan.Zero || size <= 0d)
                {
                    FinalizeDrawerClosed(dock, drawer, transform, shadow, surface);
                    return;
                }

                if (mode == DrawerHostOpenMode.Modal)
                {
                    var targetOffset = GetClosedOffset(dock, size);
                    var currentOffset = GetTransformOffset(transform, dock);
                    var totalDistance = Math.Abs(targetOffset);
                    var remainingDistance = Math.Abs(targetOffset - currentOffset);
                    var remainingRatio = totalDistance > 0d
                        ? Math.Min(1d, remainingDistance / totalDistance)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    _isDrawerAnimating[dockIndex] = true;

                    var slideClose = new DoubleAnimation
                    {
                        From = currentOffset,
                        To = targetOffset,
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    slideClose.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || IsDrawerOpen(dock))
                            return;

                        FinalizeDrawerClosed(dock, drawer, transform, shadow, surface);
                    };
                    transform.BeginAnimation(axisProp, slideClose);

                    // The shadow stays static (1.0) during the slide and fades only in the last 40 ms at the very edge
                    if (shadow is not null && shadow.Opacity > 0d)
                    {
                        var fadeDuration = TimeSpan.FromTicks(Math.Min(effectiveDuration.Ticks, MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Fast, _shadowFadeTimeSpan).Ticks));
                        var beginTime = effectiveDuration > fadeDuration ? effectiveDuration - fadeDuration : TimeSpan.Zero;

                        shadow.BeginAnimation(OpacityProperty, new DoubleAnimation
                        {
                            To = 0d,
                            BeginTime = beginTime,
                            Duration = fadeDuration,
                            EasingFunction = _slideEasing
                        });
                    }
                }
                else
                {
                    var targetMargin = GetClosedMargin(dock, size);
                    var currentMargin = drawer.Margin;
                    var traveled = GetMarginMagnitude(dock, currentMargin);
                    var remainingRatio = size > 0d
                        ? Math.Min(1d, Math.Max(0d, size - traveled) / size)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    _isDrawerAnimating[dockIndex] = true;

                    var marginClose = new ThicknessAnimation
                    {
                        From = currentMargin,
                        To = targetMargin,
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    marginClose.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || IsDrawerOpen(dock))
                            return;

                        FinalizeDrawerClosed(dock, drawer, transform, shadow, surface);
                    };
                    drawer.BeginAnimation(MarginProperty, marginClose);
                }
            }
        }

        private void FinalizeDrawerClosed(
            Dock dock,
            FrameworkElement drawer,
            TranslateTransform transform,
            FrameworkElement? shadow,
            UIElement? surface)
        {
            var dockIndex = (int)dock;
            _isDrawerAnimating[dockIndex] = false;

            var latestSize = GetDrawerAxisSize(drawer, dock);
            ParkDrawerClosedImmediate(dock, latestSize);

            if (surface is not null)
                surface.Visibility = Visibility.Hidden;

            if (shadow is not null)
            {
                shadow.Opacity = 0d;
                shadow.BeginAnimation(OpacityProperty, null);
            }

            RaiseDrawerClosedIfPending(dock);
        }

        // Raises DrawerOpened/DrawerClosed exactly once per completed transition
        // (round-15 F15-CMP-01): the DP callback records the pending flag, the completion
        // points raise it, and the immediate re-sync on template apply / open-mode change
        // (SyncAllDrawersImmediate) consumes the flag without raising, so re-syncs never
        // fabricate transitions that did not happen. A superseded animation never reaches
        // a completion point (token check), so it fires neither event.
        private void RaiseDrawerOpenedIfPending(Dock dock)
        {
            var dockIndex = (int)dock;
            if (!_drawerOpenPending[dockIndex])
                return;

            _drawerOpenPending[dockIndex] = false;
            if (_syncingDrawersImmediate)
                return;

            GuardDrawerEventRaise(() => OnDrawerOpened(new DrawerOpenedEventArgs(dock, DrawerOpenedEvent)));
        }

        private void RaiseDrawerClosedIfPending(Dock dock)
        {
            var dockIndex = (int)dock;
            if (!_drawerClosePending[dockIndex])
                return;

            _drawerClosePending[dockIndex] = false;
            if (_syncingDrawersImmediate)
                return;

            GuardDrawerEventRaise(() => OnDrawerClosed(new DrawerClosedEventArgs(dock, DrawerClosedEvent)));
        }

        // Fault isolation (round-15 F15-CMP-02), mirroring DialogHost: a throwing
        // Opened/Closed handler is traced and cannot strand the host state.
        private static void GuardDrawerEventRaise(Action raise)
        {
            try
            {
                raise();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a DrawerHost event handler threw: {ex}");
            }
        }

        private void ParkDrawerClosedImmediate(Dock dock, double size)
        {
            var drawer = GetDrawerElement(dock);
            var transform = GetDrawerTransform(dock);
            if (drawer is null || transform is null)
                return;

            var mode = GetEffectiveOpenMode(dock);

            if (size <= 0d)
            {
                ResetTransformToZero(transform);
                drawer.Margin = new Thickness(0);
                drawer.BeginAnimation(MarginProperty, null);
                return;
            }

            if (mode == DrawerHostOpenMode.Modal)
            {
                drawer.Margin = new Thickness(0);
                drawer.BeginAnimation(MarginProperty, null);

                SetTransformOffset(transform, dock, GetClosedOffset(dock, size));
                transform.BeginAnimation(TranslateTransform.XProperty, null);
                transform.BeginAnimation(TranslateTransform.YProperty, null);
            }
            else
            {
                ResetTransformToZero(transform);

                drawer.Margin = GetClosedMargin(dock, size);
                drawer.BeginAnimation(MarginProperty, null);
            }
        }

        private static void ClearDrawerAnimationsToOpen(
            FrameworkElement drawer,
            TranslateTransform transform,
            FrameworkElement? shadow)
        {
            ResetTransformToZero(transform);

            drawer.Margin = new Thickness(0);
            drawer.BeginAnimation(MarginProperty, null);

            shadow?.BeginAnimation(OpacityProperty, null);
        }

        private static void ResetTransformToZero(TranslateTransform transform)
        {
            transform.X = 0d;
            transform.Y = 0d;
            transform.BeginAnimation(TranslateTransform.XProperty, null);
            transform.BeginAnimation(TranslateTransform.YProperty, null);
        }

        private static void SetDrawerInteractionState(FrameworkElement drawer, bool isOpen)
        {
            drawer.IsHitTestVisible = isOpen;
            drawer.Focusable = isOpen;
        }

        private static double GetDrawerAxisSize(FrameworkElement drawer, Dock dock)
            => dock is Dock.Left or Dock.Right ? drawer.ActualWidth : drawer.ActualHeight;

        private static double GetTransformOffset(TranslateTransform transform, Dock dock)
            => dock is Dock.Left or Dock.Right ? transform.X : transform.Y;

        private static void SetTransformOffset(TranslateTransform transform, Dock dock, double offset)
        {
            if (dock is Dock.Left or Dock.Right)
            {
                transform.X = offset;
                transform.Y = 0d;
            }
            else
            {
                transform.X = 0d;
                transform.Y = offset;
            }
        }

        private static double GetMarginMagnitude(Dock dock, Thickness margin) => dock switch
        {
            Dock.Left => Math.Abs(margin.Left),
            Dock.Top => Math.Abs(margin.Top),
            Dock.Right => Math.Abs(margin.Right),
            Dock.Bottom => Math.Abs(margin.Bottom),
            _ => 0d
        };

        #endregion Animation engine (GPU TranslateTransform for Modal / Layout Margin for Standard)

    }
}
