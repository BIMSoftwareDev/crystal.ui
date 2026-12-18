using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties and mouse handling that let a <c>ResizeGrip</c> resize its parent window or a target element, including the drag session.
    /// </summary>
    public static partial class ResizeGripAssist
    {
        #region Mouse & Resize Handling

        private static void OnResizeGripMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.Handled || e.ChangedButton != MouseButton.Left || sender is not ResizeGrip { IsEnabled: true } grip)
            {
                return;
            }

            var mode = GetMode(grip);
            if (mode == ResizeGripMode.VisualOnly)
            {
                return;
            }

            var target = GetTarget(grip);
            if (mode == ResizeGripMode.Element || (mode == ResizeGripMode.Auto && target is not null))
            {
                if (target is not null && TryStartElementResize(grip, target, e))
                {
                    e.Handled = true;
                }

                return;
            }

            if (mode is ResizeGripMode.Window or ResizeGripMode.Auto)
            {
                if (TryStartNativeWindowResize(grip))
                {
                    e.Handled = true;
                }
            }
        }

        private static bool TryStartNativeWindowResize(ResizeGrip grip)
        {
            var window = Window.GetWindow(grip);
            if (window is null ||
                window.WindowState != WindowState.Normal ||
                window.ResizeMode is ResizeMode.NoResize or ResizeMode.CanMinimize)
            {
                return false;
            }

            var hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd == IntPtr.Zero)
            {
                return false;
            }

            var wmsz = GetWin32ResizeDirection(grip, window);
            if (wmsz == 0)
            {
                return false;
            }

            grip.SetValue(IsDraggingPropertyKey, BooleanBoxes.TrueBox);
            try
            {
                Mouse.Capture(null);
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(
                    hwnd,
                    NativeMethods.WM_SYSCOMMAND,
                    new IntPtr(NativeMethods.SC_SIZE + wmsz),
                    IntPtr.Zero);
            }
            finally
            {
                grip.SetValue(IsDraggingPropertyKey, BooleanBoxes.FalseBox);
            }

            return true;
        }

        private static int GetWin32ResizeDirection(ResizeGrip grip, Window window)
        {
            var corner = GetCorner(grip);
            var direction = GetDirection(grip);
            var invertHorizontal = grip.FlowDirection != window.FlowDirection;

            var isRight = corner is ResizeGripCorner.BottomRight or ResizeGripCorner.TopRight;
            if (invertHorizontal)
            {
                isRight = !isRight;
            }

            var isBottom = corner is ResizeGripCorner.BottomRight or ResizeGripCorner.BottomLeft;

            return direction switch
            {
                ResizeGripDirection.Horizontal => isRight ? NativeMethods.WMSZ_RIGHT : NativeMethods.WMSZ_LEFT,
                ResizeGripDirection.Vertical => isBottom ? NativeMethods.WMSZ_BOTTOM : NativeMethods.WMSZ_TOP,
                _ => (isBottom, isRight) switch
                {
                    (true, true) => NativeMethods.WMSZ_BOTTOMRIGHT,
                    (true, false) => NativeMethods.WMSZ_BOTTOMLEFT,
                    (false, true) => NativeMethods.WMSZ_TOPRIGHT,
                    (false, false) => NativeMethods.WMSZ_TOPLEFT
                }
            };
        }

        private static bool TryStartElementResize(ResizeGrip grip, FrameworkElement target, MouseButtonEventArgs e)
        {
            if (PresentationSource.FromVisual(grip) is not PresentationSource source || source.RootVisual is null)
            {
                return false;
            }

            var startScreenPoint = grip.PointToScreen(e.GetPosition(grip));
            if (!grip.CaptureMouse())
            {
                return false;
            }

            var corner = GetCorner(grip);
            var isLogicalRight = corner is ResizeGripCorner.BottomRight or ResizeGripCorner.TopRight;
            var isScreenRight = grip.FlowDirection == FlowDirection.RightToLeft ? !isLogicalRight : isLogicalRight;
            var isBottom = corner is ResizeGripCorner.BottomRight or ResizeGripCorner.BottomLeft;

            var session = new ElementDragSession(
                grip,
                target,
                source.RootVisual as UIElement,
                startScreenPoint,
                target.Width,
                target.Height,
                GetEffectiveActualWidth(target),
                GetEffectiveActualHeight(target),
                GetDirection(grip),
                horizontalSign: isScreenRight ? 1.0 : -1.0,
                verticalSign: isBottom ? 1.0 : -1.0);

            session.AttachHandlers();
            grip.SetValue(ActiveDragSessionProperty, session);
            grip.SetValue(IsDraggingPropertyKey, BooleanBoxes.TrueBox);
            return true;
        }

        private static void OnResizeGripMouseMove(object sender, MouseEventArgs e)
        {
            if (sender is not ResizeGrip grip ||
                grip.GetValue(ActiveDragSessionProperty) is not ElementDragSession session)
            {
                return;
            }

            if (e.LeftButton != MouseButtonState.Pressed)
            {
                EndElementResize(grip, cancel: false);
                return;
            }

            if (PresentationSource.FromVisual(grip) is not PresentationSource source || source.RootVisual is null)
            {
                EndElementResize(grip, cancel: false);
                return;
            }

            var currentScreenPoint = grip.PointToScreen(e.GetPosition(grip));
            var screenDelta = currentScreenPoint - session.StartScreenPoint;
            var transformFromDevice = source.CompositionTarget?.TransformFromDevice ?? Matrix.Identity;
            var dipDelta = transformFromDevice.Transform(screenDelta);

            var target = session.Target;

            if (session.Direction is ResizeGripDirection.Both or ResizeGripDirection.Horizontal)
            {
                GetWidthBounds(target, grip.ActualWidth, out var minWidth, out var maxWidth);
                var nextWidth = Clamp(session.StartActualWidth + dipDelta.X * session.HorizontalSign, minWidth, maxWidth);
                target.Width = nextWidth;
            }

            if (session.Direction is ResizeGripDirection.Both or ResizeGripDirection.Vertical)
            {
                GetHeightBounds(target, grip.ActualHeight, out var minHeight, out var maxHeight);
                var nextHeight = Clamp(session.StartActualHeight + dipDelta.Y * session.VerticalSign, minHeight, maxHeight);
                target.Height = nextHeight;
            }

            e.Handled = true;
        }

        private static void OnResizeGripMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is ResizeGrip grip && grip.GetValue(ActiveDragSessionProperty) is not null)
            {
                EndElementResize(grip, cancel: false);
                e.Handled = true;
            }
        }

        private static void OnResizeGripLostMouseCapture(object sender, MouseEventArgs e)
        {
            if (sender is ResizeGrip grip && grip.GetValue(ActiveDragSessionProperty) is not null)
            {
                EndElementResize(grip, cancel: false);
            }
        }

        internal static void EndElementResize(ResizeGrip grip, bool cancel)
        {
            if (grip.GetValue(ActiveDragSessionProperty) is not ElementDragSession session)
            {
                return;
            }

            grip.ClearValue(ActiveDragSessionProperty);
            session.DetachHandlers();

            if (cancel)
            {
                session.Target.Width = session.OriginalExplicitWidth;
                session.Target.Height = session.OriginalExplicitHeight;
            }

            grip.SetValue(IsDraggingPropertyKey, BooleanBoxes.FalseBox);

            if (ReferenceEquals(Mouse.Captured, grip))
            {
                grip.ReleaseMouseCapture();
            }
        }

        private static double GetEffectiveActualWidth(FrameworkElement target)
        {
            if (target is Popup popup)
            {
                if (!double.IsNaN(popup.Width) && popup.Width > 0.0)
                {
                    return popup.Width;
                }

                if (popup.Child is FrameworkElement child && child.ActualWidth > 0.0)
                {
                    return child.ActualWidth;
                }
            }

            return target.ActualWidth;
        }

        private static double GetEffectiveActualHeight(FrameworkElement target)
        {
            if (target is Popup popup)
            {
                if (!double.IsNaN(popup.Height) && popup.Height > 0.0)
                {
                    return popup.Height;
                }

                if (popup.Child is FrameworkElement child && child.ActualHeight > 0.0)
                {
                    return child.ActualHeight;
                }
            }

            return target.ActualHeight;
        }

        private static void GetWidthBounds(FrameworkElement target, double gripWidth, out double min, out double max)
        {
            var floor = gripWidth > 0.0 && !double.IsNaN(gripWidth) ? gripWidth : _minimumFallbackSize;
            min = Math.Max(floor, target.MinWidth);
            max = target.MaxWidth;

            if (target is Popup { Child: FrameworkElement child })
            {
                min = Math.Max(min, child.MinWidth);
                max = Math.Min(max, child.MaxWidth);
            }

            if (max < min)
            {
                max = min;
            }
        }

        private static void GetHeightBounds(FrameworkElement target, double gripHeight, out double min, out double max)
        {
            var floor = gripHeight > 0.0 && !double.IsNaN(gripHeight) ? gripHeight : _minimumFallbackSize;
            min = Math.Max(floor, target.MinHeight);
            max = target.MaxHeight;

            if (target is Popup { Child: FrameworkElement child })
            {
                min = Math.Max(min, child.MinHeight);
                max = Math.Min(max, child.MaxHeight);
            }

            if (max < min)
            {
                max = min;
            }
        }

        private static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        #endregion Mouse & Resize Handling
    }
}
