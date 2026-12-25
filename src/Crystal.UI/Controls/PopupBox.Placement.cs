using System.ComponentModel;
using Crystal.UI.Theming;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// Lightweight popup surface with a shadow, a cancelled-state anchor and a content area;
    /// this part places the popup next to its target, aware of the DPI scale and the shadow margin.
    /// </summary>
    public partial class PopupBox : ContentControl
    {
        #region Placement Calculation (DPI & Shadow-Margin Aware)

        private CustomPopupPlacement[] GetPopupPlacement(Size popupSize, Size targetSize, Point _)
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            var scaleX = dpi.DpiScaleX;
            var scaleY = dpi.DpiScaleY;

            var childMargin = (_popup?.Child as FrameworkElement)?.Margin ?? default;
            var marginLeft = childMargin.Left * scaleX;
            var marginRight = childMargin.Right * scaleX;
            var marginTop = childMargin.Top * scaleY;
            var marginBottom = childMargin.Bottom * scaleY;

            var manualOffsetX = PopupHorizontalOffset * scaleX;
            var manualOffsetY = PopupVerticalOffset * scaleY;
            var sideGapX = SideOffset * scaleX;
            var sideGapY = SideOffset * scaleY;

            var primary = CalculatePlacement(
                PlacementMode, popupSize, targetSize,
                marginLeft, marginRight, marginTop, marginBottom,
                sideGapX, sideGapY, manualOffsetX, manualOffsetY);

            _popupPointFromLastRequest = primary.Point;

            if (!AllowFlipping)
                return [primary];

            var flippedMode = GetOppositePlacement(PlacementMode);
            var fallback = CalculatePlacement(
                flippedMode, popupSize, targetSize,
                marginLeft, marginRight, marginTop, marginBottom,
                sideGapX, sideGapY, manualOffsetX, manualOffsetY);

            return [primary, fallback];
        }

        private CustomPopupPlacement CalculatePlacement(
            PopupBoxPlacementMode mode,
            Size popupSize,
            Size targetSize,
            double marginLeft,
            double marginRight,
            double marginTop,
            double marginBottom,
            double sideGapX,
            double sideGapY,
            double manualOffsetX,
            double manualOffsetY)
        {
            var cardWidth = Math.Max(0d, popupSize.Width - marginLeft - marginRight);
            var cardHeight = Math.Max(0d, popupSize.Height - marginTop - marginBottom);
            var isRtl = FlowDirection == FlowDirection.RightToLeft;

            double cardX;
            double cardY;
            PopupPrimaryAxis axis;

            switch (mode)
            {
                case PopupBoxPlacementMode.BottomAndAlignLeftEdges:
                    cardX = isRtl ? -cardWidth : 0d;
                    cardY = targetSize.Height + sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.BottomAndAlignRightEdges:
                    cardX = isRtl ? -targetSize.Width : targetSize.Width - cardWidth;
                    cardY = targetSize.Height + sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.BottomAndAlignCentres:
                    cardX = isRtl
                        ? (-targetSize.Width - cardWidth) * 0.5d
                        : (targetSize.Width - cardWidth) * 0.5d;
                    cardY = targetSize.Height + sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.TopAndAlignLeftEdges:
                    cardX = isRtl ? -cardWidth : 0d;
                    cardY = -cardHeight - sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.TopAndAlignRightEdges:
                    cardX = isRtl ? -targetSize.Width : targetSize.Width - cardWidth;
                    cardY = -cardHeight - sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.TopAndAlignCentres:
                    cardX = isRtl
                        ? (-targetSize.Width - cardWidth) * 0.5d
                        : (targetSize.Width - cardWidth) * 0.5d;
                    cardY = -cardHeight - sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.LeftAndAlignTopEdges:
                    cardX = isRtl ? 0d + sideGapX : -cardWidth - sideGapX;
                    cardY = 0d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.LeftAndAlignBottomEdges:
                    cardX = isRtl ? 0d + sideGapX : -cardWidth - sideGapX;
                    cardY = targetSize.Height - cardHeight;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.LeftAndAlignMiddles:
                    cardX = isRtl ? 0d + sideGapX : -cardWidth - sideGapX;
                    cardY = (targetSize.Height - cardHeight) * 0.5d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.RightAndAlignTopEdges:
                    cardX = isRtl ? -targetSize.Width - cardWidth - sideGapX : targetSize.Width + sideGapX;
                    cardY = 0d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.RightAndAlignBottomEdges:
                    cardX = isRtl ? -targetSize.Width - cardWidth - sideGapX : targetSize.Width + sideGapX;
                    cardY = targetSize.Height - cardHeight;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.RightAndAlignMiddles:
                    cardX = isRtl ? -targetSize.Width - cardWidth - sideGapX : targetSize.Width + sideGapX;
                    cardY = (targetSize.Height - cardHeight) * 0.5d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
            }

            var popupX = cardX - (isRtl ? marginRight : marginLeft) + (isRtl ? -manualOffsetX : manualOffsetX);
            var popupY = cardY - marginTop + manualOffsetY;

            return new CustomPopupPlacement(new Point(popupX, popupY), axis);
        }

        private static PopupBoxPlacementMode GetOppositePlacement(PopupBoxPlacementMode mode) => mode switch
        {
            PopupBoxPlacementMode.BottomAndAlignLeftEdges => PopupBoxPlacementMode.TopAndAlignLeftEdges,
            PopupBoxPlacementMode.BottomAndAlignRightEdges => PopupBoxPlacementMode.TopAndAlignRightEdges,
            PopupBoxPlacementMode.BottomAndAlignCentres => PopupBoxPlacementMode.TopAndAlignCentres,
            PopupBoxPlacementMode.TopAndAlignLeftEdges => PopupBoxPlacementMode.BottomAndAlignLeftEdges,
            PopupBoxPlacementMode.TopAndAlignRightEdges => PopupBoxPlacementMode.BottomAndAlignRightEdges,
            PopupBoxPlacementMode.TopAndAlignCentres => PopupBoxPlacementMode.BottomAndAlignCentres,
            PopupBoxPlacementMode.LeftAndAlignTopEdges => PopupBoxPlacementMode.RightAndAlignTopEdges,
            PopupBoxPlacementMode.LeftAndAlignBottomEdges => PopupBoxPlacementMode.RightAndAlignBottomEdges,
            PopupBoxPlacementMode.LeftAndAlignMiddles => PopupBoxPlacementMode.RightAndAlignMiddles,
            PopupBoxPlacementMode.RightAndAlignTopEdges => PopupBoxPlacementMode.LeftAndAlignTopEdges,
            PopupBoxPlacementMode.RightAndAlignBottomEdges => PopupBoxPlacementMode.LeftAndAlignBottomEdges,
            PopupBoxPlacementMode.RightAndAlignMiddles => PopupBoxPlacementMode.LeftAndAlignMiddles,
            _ => mode
        };

        #endregion Placement Calculation (DPI & Shadow-Margin Aware)

        #region FAB Unfurl Animation

        private void AnimateChildrenIn(bool reverse)
        {
            if (_popupContentControl is null || !SystemParameters.ClientAreaAnimation)
                return;

            var controls = EnumerateDescendantButtons(_popupContentControl).ToList();
            if (controls.Count == 0)
                return;

            double translateCoordinateFrom;
            if (PlacementMode is PopupBoxPlacementMode.TopAndAlignCentres
                    or PopupBoxPlacementMode.TopAndAlignLeftEdges
                    or PopupBoxPlacementMode.TopAndAlignRightEdges
                    or PopupBoxPlacementMode.LeftAndAlignBottomEdges
                    or PopupBoxPlacementMode.RightAndAlignBottomEdges
                || (UnfurlOrientation == Orientation.Horizontal
                    && PlacementMode is PopupBoxPlacementMode.LeftAndAlignBottomEdges
                        or PopupBoxPlacementMode.LeftAndAlignMiddles
                        or PopupBoxPlacementMode.LeftAndAlignTopEdges))
            {
                controls.Reverse();
                translateCoordinateFrom = 80d;
            }
            else
            {
                translateCoordinateFrom = -80d;
            }

            var translateCoordinatePath = UnfurlOrientation == Orientation.Horizontal
                ? "(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.X)"
                : "(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.Y)";

            var absoluteZeroKeyTime = KeyTime.FromPercent(0.0);

            for (var index = 0; index < controls.Count; index++)
            {
                var uiElement = controls[index];
                // Reduced motion: placement key times collapse to instant (F10-A11Y-07).
                var reduced = MotionDurations.GetReducedAware(this, CrystalThemeKeys.Motion.Normal, TimeSpan.FromMilliseconds(200)) == TimeSpan.Zero;
                var deferredStart = reduced ? 0 : index * 20;
                var deferredEnd = reduced ? 0 : deferredStart + 200.0;

                var deferredStartKeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(deferredStart));
                var deferredEndKeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(deferredEnd));

                var elementTranslateCoordinateFrom = translateCoordinateFrom * (index + 1);
                var translateTransform = new TranslateTransform(
                    UnfurlOrientation == Orientation.Vertical ? 0 : elementTranslateCoordinateFrom,
                    UnfurlOrientation == Orientation.Vertical ? elementTranslateCoordinateFrom : 0);

                var transformGroup = new TransformGroup();
                transformGroup.Children.Add(new ScaleTransform(0, 0));
                transformGroup.Children.Add(translateTransform);

                uiElement.SetCurrentValue(RenderTransformOriginProperty, new Point(0.5, 0.5));
                // The part's RenderTransform is owned by this control and replaces any template-authored transform (round-15 F15-CMP-18).
                uiElement.RenderTransform = transformGroup;

                var opacityAnimation = new DoubleAnimationUsingKeyFrames();
                opacityAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, absoluteZeroKeyTime, _sharedSineEase));
                opacityAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredStartKeyTime, _sharedSineEase));
                opacityAnimation.KeyFrames.Add(new EasingDoubleKeyFrame((double)uiElement.GetAnimationBaseValue(OpacityProperty), deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(opacityAnimation, new PropertyPath(nameof(Opacity)));
                Storyboard.SetTarget(opacityAnimation, uiElement);

                var scaleXAnimation = new DoubleAnimationUsingKeyFrames();
                scaleXAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, absoluteZeroKeyTime, _sharedSineEase));
                scaleXAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredStartKeyTime, _sharedSineEase));
                scaleXAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(1, deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(scaleXAnimation, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)"));
                Storyboard.SetTarget(scaleXAnimation, uiElement);

                var scaleYAnimation = new DoubleAnimationUsingKeyFrames();
                scaleYAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, absoluteZeroKeyTime, _sharedSineEase));
                scaleYAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredStartKeyTime, _sharedSineEase));
                scaleYAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(1, deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(scaleYAnimation, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)"));
                Storyboard.SetTarget(scaleYAnimation, uiElement);

                var translateCoordinateAnimation = new DoubleAnimationUsingKeyFrames();
                translateCoordinateAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(elementTranslateCoordinateFrom, absoluteZeroKeyTime, _sharedSineEase));
                translateCoordinateAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(elementTranslateCoordinateFrom, deferredStartKeyTime, _sharedSineEase));
                translateCoordinateAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(translateCoordinateAnimation, new PropertyPath(translateCoordinatePath));
                Storyboard.SetTarget(translateCoordinateAnimation, uiElement);

                var storyboard = new Storyboard();
                storyboard.Children.Add(opacityAnimation);
                storyboard.Children.Add(scaleXAnimation);
                storyboard.Children.Add(scaleYAnimation);
                storyboard.Children.Add(translateCoordinateAnimation);

                if (reverse)
                {
                    storyboard.AutoReverse = true;
                    storyboard.Begin();
                    storyboard.Seek(TimeSpan.FromMilliseconds(deferredEnd));
                    storyboard.Resume();
                }
                else
                {
                    storyboard.Begin();
                }
            }
        }

        private static IEnumerable<ButtonBase> EnumerateDescendantButtons(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is ButtonBase button)
                {
                    yield return button;
                }
                else
                {
                    foreach (var nested in EnumerateDescendantButtons(child))
                        yield return nested;
                }
            }
        }

        private static SineEase CreateFrozenSineEase()
        {
            var ease = new SineEase();
            ease.Freeze();
            return ease;
        }

        #endregion FAB Unfurl Animation

    }
}
