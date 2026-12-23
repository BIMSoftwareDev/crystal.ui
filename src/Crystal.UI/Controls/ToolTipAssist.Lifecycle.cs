using Crystal.UI.Theming;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;


namespace Crystal.UI.Controls
{
    /// <summary>Provides attached properties that adjust the appearance, placement and animation of tooltips.</summary>
    public static partial class ToolTipAssist
    {
        #region Placement & Animation Lifecycle

        private static void OnIsManagedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ToolTip toolTip)
                return;

            toolTip.Opened -= _openedHandler;
            toolTip.Closed -= _closedHandler;

            if ((bool)e.NewValue)
            {
                if (toolTip.ReadLocalValue(ToolTip.CustomPopupPlacementCallbackProperty) == DependencyProperty.UnsetValue)
                {
                    toolTip.SetCurrentValue(
                        ToolTip.CustomPopupPlacementCallbackProperty,
                        CreatePlacementCallback(toolTip));
                }

                toolTip.Opened += _openedHandler;
                toolTip.Closed += _closedHandler;
            }
        }

        private static CustomPopupPlacementCallback CreatePlacementCallback(ToolTip toolTip)
        {
            var weakToolTip = new WeakReference<ToolTip>(toolTip);
            return (popupSize, targetSize, _) =>
                weakToolTip.TryGetTarget(out var current)
                    ? CalculatePlacement(current, popupSize, targetSize)
                    : [];
        }

        private static CustomPopupPlacement[] CalculatePlacement(
            ToolTip toolTip,
            Size popupSize,
            Size targetSize)
        {
            var dpi = GetEffectiveDpi(toolTip);
            var bleedX = _shadowBleed * dpi.DpiScaleX;
            var bleedY = _shadowBleed * dpi.DpiScaleY;

            var side = ResolvePlacement(toolTip);
            var align = ResolveAlignment(toolTip);
            var sideOffset = ResolveSideOffset(toolTip);

            var offsetX = sideOffset * dpi.DpiScaleX;
            var offsetY = sideOffset * dpi.DpiScaleY;

            var alignedX = align switch
            {
                ToolTipAlignment.Start => -bleedX,
                ToolTipAlignment.End => targetSize.Width - popupSize.Width + bleedX,
                _ => (targetSize.Width - popupSize.Width) * 0.5
            };

            var alignedY = align switch
            {
                ToolTipAlignment.Start => -bleedY,
                ToolTipAlignment.End => targetSize.Height - popupSize.Height + bleedY,
                _ => (targetSize.Height - popupSize.Height) * 0.5
            };

            var topY = -popupSize.Height + bleedY - offsetY;
            var bottomY = targetSize.Height - bleedY + offsetY;
            var leftX = -popupSize.Width + bleedX - offsetX;
            var rightX = targetSize.Width - bleedX + offsetX;

            var top = new CustomPopupPlacement(new Point(alignedX, topY), PopupPrimaryAxis.Horizontal);
            var bottom = new CustomPopupPlacement(new Point(alignedX, bottomY), PopupPrimaryAxis.Horizontal);
            var left = new CustomPopupPlacement(new Point(leftX, alignedY), PopupPrimaryAxis.Vertical);
            var right = new CustomPopupPlacement(new Point(rightX, alignedY), PopupPrimaryAxis.Vertical);

            return side switch
            {
                ToolTipPlacement.Bottom => [bottom, top],
                ToolTipPlacement.Left => [left, right],
                ToolTipPlacement.Right => [right, left],
                _ => [top, bottom]
            };
        }

        private static void OnOwnerToolTipOpening(object sender, ToolTipEventArgs e)
        {
            if (sender is not DependencyObject owner)
                return;

            // If the previous ToolTip instance for this element is still playing its closing animation —
            // cancel the close and reuse, or force-close, the old one.
            if (owner.GetValue(_activeToolTipProperty) is WeakReference<ToolTip> weakOld &&
                weakOld.TryGetTarget(out var activeToolTip))
            {
                var nextVersion = (int)owner.GetValue(_closingVersionProperty) + 1;
                owner.SetValue(_closingVersionProperty, nextVersion);

                var currentContent = ToolTipService.GetToolTip(owner);
                if (ReferenceEquals(currentContent, activeToolTip))
                {
                    if ((bool)activeToolTip.GetValue(_isClosingAnimatingProperty))
                    {
                        activeToolTip.SetValue(_isClosingAnimatingProperty, false);
                        if (activeToolTip.IsOpen)
                        {
                            // Already open (the close was intercepted) — just start the opening animation again
                            PlayOpenAnimation(activeToolTip);
                            e.Handled = true;
                            return;
                        }
                    }
                }
                else if (activeToolTip.IsOpen)
                {
                    // For a short form (ToolTip="String") PopupControlService creates a new ToolTip instance,
                    // so the old instance must be closed immediately.
                    activeToolTip.SetValue(_isClosingAnimatingProperty, false);
                    activeToolTip.SetCurrentValue(ToolTip.IsOpenProperty, false);
                }
            }
        }

        private static void OnToolTipOpened(object sender, RoutedEventArgs e)
        {
            if (sender is not ToolTip toolTip)
                return;

            toolTip.SetValue(_isClosingAnimatingProperty, false);

            if (toolTip.PlacementTarget is DependencyObject owner)
            {
                var nextVersion = (int)owner.GetValue(_closingVersionProperty) + 1;
                owner.SetValue(_closingVersionProperty, nextVersion);
                owner.SetValue(_activeToolTipProperty, new WeakReference<ToolTip>(toolTip));
            }

            SetPopupClickThrough(toolTip, clickThrough: !ResolveIsInteractive(toolTip));
            PlayOpenAnimation(toolTip);
        }

        private static void PlayOpenAnimation(ToolTip toolTip)
        {
            if (toolTip.Template is null)
                return;

            // Make sure the template's visual tree exists before looking up PART_AnimatedRoot
            toolTip.ApplyTemplate();

            if (toolTip.Template.FindName("PART_AnimatedRoot", toolTip) is not FrameworkElement animatedRoot)
                return;

            var scale = toolTip.Template.FindName("PART_ScaleTransform", toolTip) as ScaleTransform;
            var translate = toolTip.Template.FindName("PART_TranslateTransform", toolTip) as TranslateTransform;

            var duration = ResolveOpenAnimationDuration(toolTip);
            if (!ResolveIsAnimationEnabled(toolTip) || duration <= TimeSpan.Zero)
            {
                ClearAnimations(animatedRoot, scale, translate);
                return;
            }

            var actualSide = ResolveActualSide(toolTip);
            var (origin, startX, startY) = GetSlideVector(actualSide);

            animatedRoot.RenderTransformOrigin = origin;

            var animDuration = new Duration(MotionDurations.GetReducedAware(toolTip, CrystalThemeKeys.Motion.Fast, duration));

            // Reset previous animations and pin the start state before launching
            animatedRoot.BeginAnimation(UIElement.OpacityProperty, null);
            animatedRoot.Opacity = 0.0;

            var opacityAnim = new DoubleAnimation(0.0, 1.0, animDuration)
            {
                EasingFunction = _easeOut,
                FillBehavior = FillBehavior.HoldEnd
            };
            animatedRoot.BeginAnimation(UIElement.OpacityProperty, opacityAnim);

            if (scale is not null && !scale.IsFrozen)
            {
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                scale.ScaleX = _initialScale;
                scale.ScaleY = _initialScale;

                var scaleAnim = new DoubleAnimation(_initialScale, 1.0, animDuration)
                {
                    EasingFunction = _easeOut,
                    FillBehavior = FillBehavior.HoldEnd
                };
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }

            if (translate is not null && !translate.IsFrozen)
            {
                translate.BeginAnimation(TranslateTransform.XProperty, null);
                translate.BeginAnimation(TranslateTransform.YProperty, null);
                translate.X = startX;
                translate.Y = startY;

                if (Math.Abs(startX) > double.Epsilon)
                {
                    var moveX = new DoubleAnimation(startX, 0.0, animDuration)
                    {
                        EasingFunction = _easeOut,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.XProperty, moveX);
                }
                else if (Math.Abs(startY) > double.Epsilon)
                {
                    var moveY = new DoubleAnimation(startY, 0.0, animDuration)
                    {
                        EasingFunction = _easeOut,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.YProperty, moveY);
                }
            }
        }

        private static void OnOwnerToolTipClosing(object sender, ToolTipEventArgs e)
        {
            if (e.Handled || sender is not DependencyObject owner)
                return;

            var toolTip = ToolTipService.GetToolTip(owner) as ToolTip;
            if (toolTip is null &&
                owner.GetValue(_activeToolTipProperty) is WeakReference<ToolTip> weakRef)
            {
                weakRef.TryGetTarget(out toolTip);
            }

            if (toolTip is null || !GetIsManaged(toolTip) || !toolTip.IsOpen || toolTip.Template is null)
                return;

            // If already closing — do not restart
            if ((bool)toolTip.GetValue(_isClosingAnimatingProperty))
            {
                e.Handled = true;
                return;
            }

            var duration = ResolveCloseAnimationDuration(toolTip);
            if (!ResolveIsAnimationEnabled(toolTip) || duration <= TimeSpan.Zero)
                return;

            toolTip.ApplyTemplate();

            if (toolTip.Template.FindName("PART_AnimatedRoot", toolTip) is not FrameworkElement animatedRoot)
                return;

            var scale = toolTip.Template.FindName("PART_ScaleTransform", toolTip) as ScaleTransform;
            var translate = toolTip.Template.FindName("PART_TranslateTransform", toolTip) as TranslateTransform;

            // Intercept the instant close from PopupControlService so the disappearing animation can play
            e.Handled = true;
            toolTip.SetValue(_isClosingAnimatingProperty, true);

            var version = (int)owner.GetValue(_closingVersionProperty) + 1;
            owner.SetValue(_closingVersionProperty, version);

            var actualSide = ResolveActualSide(toolTip);
            var (origin, endX, endY) = GetSlideVector(actualSide);
            animatedRoot.RenderTransformOrigin = origin;

            var animDuration = new Duration(MotionDurations.GetReducedAware(toolTip, CrystalThemeKeys.Motion.Fast, duration));

            var opacityAnim = new DoubleAnimation(animatedRoot.Opacity, 0.0, animDuration)
            {
                EasingFunction = _easeIn,
                FillBehavior = FillBehavior.HoldEnd
            };

            opacityAnim.Completed += (_, _) =>
            {
                if ((int)owner.GetValue(_closingVersionProperty) != version)
                    return;

                if (!(bool)toolTip.GetValue(_isClosingAnimatingProperty))
                    return;

                toolTip.SetValue(_isClosingAnimatingProperty, false);
                toolTip.SetCurrentValue(ToolTip.IsOpenProperty, false);
            };

            animatedRoot.BeginAnimation(UIElement.OpacityProperty, opacityAnim);

            if (scale is not null && !scale.IsFrozen)
            {
                var scaleXAnim = new DoubleAnimation(scale.ScaleX, _initialScale, animDuration)
                {
                    EasingFunction = _easeIn,
                    FillBehavior = FillBehavior.HoldEnd
                };
                var scaleYAnim = new DoubleAnimation(scale.ScaleY, _initialScale, animDuration)
                {
                    EasingFunction = _easeIn,
                    FillBehavior = FillBehavior.HoldEnd
                };
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleXAnim);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleYAnim);
            }

            if (translate is not null && !translate.IsFrozen)
            {
                if (Math.Abs(endX) > double.Epsilon)
                {
                    var moveX = new DoubleAnimation(translate.X, endX, animDuration)
                    {
                        EasingFunction = _easeIn,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.XProperty, moveX);
                }
                else if (Math.Abs(endY) > double.Epsilon)
                {
                    var moveY = new DoubleAnimation(translate.Y, endY, animDuration)
                    {
                        EasingFunction = _easeIn,
                        FillBehavior = FillBehavior.HoldEnd
                    };
                    translate.BeginAnimation(TranslateTransform.YProperty, moveY);
                }
            }
        }

        private static void OnToolTipClosed(object sender, RoutedEventArgs e)
        {
            if (sender is not ToolTip toolTip)
                return;

            toolTip.SetValue(_isClosingAnimatingProperty, false);

            if (toolTip.Template is null)
                return;

            if (toolTip.Template.FindName("PART_AnimatedRoot", toolTip) is FrameworkElement animatedRoot)
            {
                var scale = toolTip.Template.FindName("PART_ScaleTransform", toolTip) as ScaleTransform;
                var translate = toolTip.Template.FindName("PART_TranslateTransform", toolTip) as TranslateTransform;
                ClearAnimations(animatedRoot, scale, translate);
            }
        }

        private static (Point Origin, double OffsetX, double OffsetY) GetSlideVector(ToolTipPlacement actualSide)
        {
            return actualSide switch
            {
                ToolTipPlacement.Bottom => (new Point(0.5, 0.0), 0.0, -_slideDistance),
                ToolTipPlacement.Left => (new Point(1.0, 0.5), _slideDistance, 0.0),
                ToolTipPlacement.Right => (new Point(0.0, 0.5), -_slideDistance, 0.0),
                _ => (new Point(0.5, 1.0), 0.0, _slideDistance)
            };
        }

        private static void ClearAnimations(
            FrameworkElement animatedRoot,
            ScaleTransform? scale,
            TranslateTransform? translate)
        {
            animatedRoot.BeginAnimation(UIElement.OpacityProperty, null);
            animatedRoot.Opacity = 1.0;

            if (scale is not null && !scale.IsFrozen)
            {
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                scale.ScaleX = 1.0;
                scale.ScaleY = 1.0;
            }

            if (translate is not null && !translate.IsFrozen)
            {
                translate.BeginAnimation(TranslateTransform.XProperty, null);
                translate.BeginAnimation(TranslateTransform.YProperty, null);
                translate.X = 0.0;
                translate.Y = 0.0;
            }
        }

        #endregion Placement & Animation Lifecycle

    }
}
