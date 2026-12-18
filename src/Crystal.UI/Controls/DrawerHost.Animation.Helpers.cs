using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Control that hosts drawers at the edges of its area and drives their open and closed visual states.
    /// </summary>
    public partial class DrawerHost
    {
        private void UpdateVisualStates(bool useTransitions)
        {
            VisualStateManager.GoToState(
                this,
                IsAnyDrawerOpen ? TemplateAllDrawersAnyOpenStateName : TemplateAllDrawersAllClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsLeftDrawerOpen ? TemplateLeftOpenStateName : TemplateLeftClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsTopDrawerOpen ? TemplateTopOpenStateName : TemplateTopClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsRightDrawerOpen ? TemplateRightOpenStateName : TemplateRightClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsBottomDrawerOpen ? TemplateBottomOpenStateName : TemplateBottomClosedStateName,
                useTransitions);
        }

        private FrameworkElement? GetDrawerElement(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerElement,
            Dock.Top => _topDrawerElement,
            Dock.Right => _rightDrawerElement,
            Dock.Bottom => _bottomDrawerElement,
            _ => null
        };

        private TranslateTransform? GetDrawerTransform(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerTransform,
            Dock.Top => _topDrawerTransform,
            Dock.Right => _rightDrawerTransform,
            Dock.Bottom => _bottomDrawerTransform,
            _ => null
        };

        private FrameworkElement? GetDrawerShadowElement(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerShadowElement,
            Dock.Top => _topDrawerShadowElement,
            Dock.Right => _rightDrawerShadowElement,
            Dock.Bottom => _bottomDrawerShadowElement,
            _ => null
        };

        private UIElement? GetDrawerSurfaceElement(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerSurfaceElement,
            Dock.Top => _topDrawerSurfaceElement,
            Dock.Right => _rightDrawerSurfaceElement,
            Dock.Bottom => _bottomDrawerSurfaceElement,
            _ => null
        };

        private static double GetClosedOffset(Dock dock, double size)
        {
            var distance = size + _modalClosedClearance;
            return dock is Dock.Left or Dock.Top ? -distance : distance;
        }

        private static Thickness GetClosedMargin(Dock dock, double size) => dock switch
        {
            Dock.Top => new Thickness(0, -size, 0, 0),
            Dock.Bottom => new Thickness(0, 0, 0, -size),
            Dock.Right => new Thickness(0, 0, -size, 0),
            _ => new Thickness(-size, 0, 0, 0)
        };

        private static TimeSpan GetSafeTimeSpan(Duration duration, TimeSpan fallback)
            => duration.HasTimeSpan ? duration.TimeSpan : fallback;

        private static SineEase CreateSineEase(EasingMode mode)
        {
            var ease = new SineEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }
    }
}
