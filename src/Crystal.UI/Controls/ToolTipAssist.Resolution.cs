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
    /// <summary>
    /// Attached properties and helpers that control how the tool tips of an element are shown.
    /// </summary>
    public static partial class ToolTipAssist
    {
        #region Property Resolution & Helpers

        private static ToolTipPlacement ResolvePlacement(ToolTip toolTip)
        {
            var local = GetPlacement(toolTip);
            if (local != ToolTipPlacement.Auto)
                return local;

            if (toolTip.PlacementTarget is DependencyObject target)
            {
                var fromTarget = GetPlacement(target);
                if (fromTarget != ToolTipPlacement.Auto)
                    return fromTarget;
            }

            return ToolTipPlacement.Top;
        }

        private static ToolTipAlignment ResolveAlignment(ToolTip toolTip)
        {
            var local = GetAlignment(toolTip);
            if (local != ToolTipAlignment.Auto)
                return local;

            if (toolTip.PlacementTarget is DependencyObject target)
            {
                var fromTarget = GetAlignment(target);
                if (fromTarget != ToolTipAlignment.Auto)
                    return fromTarget;
            }

            return ToolTipAlignment.Center;
        }

        private static double ResolveSideOffset(ToolTip toolTip)
        {
            var local = GetSideOffset(toolTip);
            if (!double.IsNaN(local) && !double.IsInfinity(local))
                return local;

            if (toolTip.PlacementTarget is DependencyObject target)
            {
                var fromTarget = GetSideOffset(target);
                if (!double.IsNaN(fromTarget) && !double.IsInfinity(fromTarget))
                    return fromTarget;
            }

            return DefaultSideOffset;
        }

        private static bool ResolveIsAnimationEnabled(ToolTip toolTip)
        {
            if (!GetIsAnimationEnabled(toolTip))
                return false;

            return toolTip.PlacementTarget is not DependencyObject target || GetIsAnimationEnabled(target);
        }

        private static bool ResolveIsInteractive(ToolTip toolTip)
        {
            if (GetIsInteractive(toolTip))
                return true;

            return toolTip.PlacementTarget is DependencyObject target && GetIsInteractive(target);
        }

        private static TimeSpan ResolveOpenAnimationDuration(ToolTip toolTip)
        {
            // Round-21 F21-DSGN-01: a zeroed Fast token (reduced motion) is a resolved
            // zero, not an unresolved resource; only an absent token falls back. The
            // Lifecycle GetReducedAware wrap stays as defense in depth (now idempotent).
            return TryResolveThemeDuration(toolTip) ?? _fallbackOpenDuration;
        }

        private static TimeSpan ResolveCloseAnimationDuration(ToolTip toolTip)
        {
            var resolved = TryResolveThemeDuration(toolTip);
            if (resolved is null)
            {
                return _fallbackCloseDuration;
            }

            if (resolved.Value <= TimeSpan.Zero)
            {
                // Round-21 F21-DSGN-01: a zeroed token (reduced motion) resolves to zero.
                return TimeSpan.Zero;
            }

            // Per the shadcn / Material guidelines the closing animation is always a bit faster than the opening one (~70%)
            return TimeSpan.FromMilliseconds(Math.Max(60.0, resolved.Value.TotalMilliseconds * 0.7));
        }

        private static TimeSpan? TryResolveThemeDuration(ToolTip toolTip)
        {
            var resource = toolTip.TryFindResource(CrystalThemeKeys.Motion.Fast);
            return resource switch
            {
                Duration { HasTimeSpan: true } duration => duration.TimeSpan,
                // Round-21 F21-DSGN-01: distinguishes an absent token (null, the caller
                // falls back) from a present zeroed token (TimeSpan.Zero, reduced motion).
                Duration => null,
                TimeSpan timeSpan => timeSpan,
                _ => null
            };
        }

        private static ToolTipPlacement ResolveActualSide(ToolTip toolTip)
        {
            var preferred = toolTip.Placement switch
            {
                PlacementMode.Bottom => ToolTipPlacement.Bottom,
                PlacementMode.Left => ToolTipPlacement.Left,
                PlacementMode.Right => ToolTipPlacement.Right,
                PlacementMode.Top => ToolTipPlacement.Top,
                _ => ResolvePlacement(toolTip)
            };

            if (toolTip.PlacementTarget is not UIElement target || !target.IsVisible)
                return preferred;

            if (PresentationSource.FromVisual(toolTip) is null || PresentationSource.FromVisual(target) is null)
                return preferred;

            try
            {
                var toolTipCenter = toolTip.PointToScreen(new Point(toolTip.ActualWidth * 0.5, toolTip.ActualHeight * 0.5));
                var targetCenter = target.PointToScreen(new Point(target.RenderSize.Width * 0.5, target.RenderSize.Height * 0.5));

                if (preferred is ToolTipPlacement.Left or ToolTipPlacement.Right)
                    return toolTipCenter.X >= targetCenter.X ? ToolTipPlacement.Right : ToolTipPlacement.Left;

                return toolTipCenter.Y >= targetCenter.Y ? ToolTipPlacement.Bottom : ToolTipPlacement.Top;
            }
            catch (InvalidOperationException)
            {
                return preferred;
            }
        }

        private static DpiScale GetEffectiveDpi(ToolTip toolTip)
        {
            if (toolTip.PlacementTarget is Visual targetVisual)
                return VisualTreeHelper.GetDpi(targetVisual);

            return VisualTreeHelper.GetDpi(toolTip);
        }

        private static void SetPopupClickThrough(ToolTip toolTip, bool clickThrough)
        {
            if (PresentationSource.FromVisual(toolTip) is not HwndSource hwndSource || hwndSource.IsDisposed)
                return;

            var hwnd = hwndSource.Handle;
            if (hwnd == IntPtr.Zero)
                return;

            var exStyle = GetWindowLong(hwnd, _gwlExstyle);
            var nextStyle = clickThrough
                ? (exStyle | _wsExTransparent)
                : (exStyle & ~_wsExTransparent);

            if (nextStyle != exStyle)
                _ = SetWindowLong(hwnd, _gwlExstyle, nextStyle);
        }

        [DllImport("user32.dll", EntryPoint = "GetWindowLong", SetLastError = false)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = false)]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        #endregion Property Resolution & Helpers

    }
}
