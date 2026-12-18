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
    /// Attached properties and helpers that let a <c>ResizeGrip</c> resize a target from its window or from a layout panel.
    /// </summary>
    public static partial class ResizeGripAssist
    {
        #region Helpers & Interop

        private sealed class ElementDragSession
        {
            private readonly ResizeGrip _grip;
            private readonly UIElement? _rootVisual;
            private readonly KeyEventHandler _keyDownHandler;
            private readonly RoutedEventHandler _unloadedHandler;

            /// <summary>
            /// Starts a resize session for the given grip: remembers the target, its size and the pointer position the resize began at.
            /// </summary>
            public ElementDragSession(
                ResizeGrip grip,
                FrameworkElement target,
                UIElement? rootVisual,
                Point startScreenPoint,
                double originalExplicitWidth,
                double originalExplicitHeight,
                double startActualWidth,
                double startActualHeight,
                ResizeGripDirection direction,
                double horizontalSign,
                double verticalSign)
            {
                _grip = grip;
                Target = target;
                _rootVisual = rootVisual;
                StartScreenPoint = startScreenPoint;
                OriginalExplicitWidth = originalExplicitWidth;
                OriginalExplicitHeight = originalExplicitHeight;
                StartActualWidth = startActualWidth;
                StartActualHeight = startActualHeight;
                Direction = direction;
                HorizontalSign = horizontalSign;
                VerticalSign = verticalSign;

                _keyDownHandler = OnRootPreviewKeyDown;
                _unloadedHandler = OnGripUnloaded;
            }

            /// <summary>
            /// Element the resize applies to.
            /// </summary>
            public FrameworkElement Target { get; }
            /// <summary>
            /// Screen point at which the drag started, in device-independent pixels.
            /// </summary>
            public Point StartScreenPoint { get; }
            /// <summary>
            /// Explicit width of the target before the resize began, or <c>NaN</c> when it was measured.
            /// </summary>
            public double OriginalExplicitWidth { get; }
            /// <summary>
            /// Explicit height of the target before the resize began, or <c>NaN</c> when it was measured.
            /// </summary>
            public double OriginalExplicitHeight { get; }
            /// <summary>
            /// Width the target had when the resize began.
            /// </summary>
            public double StartActualWidth { get; }
            /// <summary>
            /// Height the target had when the resize began.
            /// </summary>
            public double StartActualHeight { get; }
            /// <summary>
            /// Direction the grip resizes in, which decides the edges that move.
            /// </summary>
            public ResizeGripDirection Direction { get; }
            /// <summary>
            /// Sign applied to the horizontal delta: positive when dragging right grows the target, negative when it shrinks it.
            /// </summary>
            public double HorizontalSign { get; }
            /// <summary>
            /// Sign applied to the vertical delta: positive when dragging down grows the target, negative when it shrinks it.
            /// </summary>
            public double VerticalSign { get; }

            /// <summary>
            /// Hooks the keyboard handler of the root visual and the unload handler of the grip.
            /// </summary>
            public void AttachHandlers()
            {
                _rootVisual?.AddHandler(UIElement.PreviewKeyDownEvent, _keyDownHandler, handledEventsToo: false);
                _grip.Unloaded += _unloadedHandler;
            }

            /// <summary>
            /// Removes the handlers added by <c>AttachHandlers</c>.
            /// </summary>
            public void DetachHandlers()
            {
                _rootVisual?.RemoveHandler(UIElement.PreviewKeyDownEvent, _keyDownHandler);
                _grip.Unloaded -= _unloadedHandler;
            }

            private void OnRootPreviewKeyDown(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Escape)
                {
                    EndElementResize(_grip, cancel: true);
                    e.Handled = true;
                }
            }

            private void OnGripUnloaded(object sender, RoutedEventArgs e)
            {
                EndElementResize(_grip, cancel: false);
            }
        }

        private sealed class WindowStateAndResizeModeMultiConverter : IMultiValueConverter
        {
            /// <summary>
            /// Returns whether the grip should be shown for the given window state, resize mode and resize direction.
            /// </summary>
            public object Convert(object[]? values, Type targetType, object? parameter, CultureInfo culture)
            {
                if (values is null || values.Length < 2)
                {
                    return BooleanBoxes.FalseBox;
                }

                if (values[0] is WindowState state && state != WindowState.Normal)
                {
                    return BooleanBoxes.TrueBox;
                }

                if (values[1] is ResizeMode mode && mode is ResizeMode.NoResize or ResizeMode.CanMinimize)
                {
                    return BooleanBoxes.TrueBox;
                }

                return BooleanBoxes.FalseBox;
            }

            /// <summary>
            /// Converts back is not supported; the conversion is one way.
            /// </summary>
            public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
                => throw new NotSupportedException();
        }

        private static class NativeMethods
        {
            internal const int WM_SYSCOMMAND = 0x0112;
            internal const int SC_SIZE = 0xF000;

            internal const int WMSZ_LEFT = 1;
            internal const int WMSZ_RIGHT = 2;
            internal const int WMSZ_TOP = 3;
            internal const int WMSZ_TOPLEFT = 4;
            internal const int WMSZ_TOPRIGHT = 5;
            internal const int WMSZ_BOTTOM = 6;
            internal const int WMSZ_BOTTOMLEFT = 7;
            internal const int WMSZ_BOTTOMRIGHT = 8;

            [DllImport("user32.dll", ExactSpelling = true)]
            internal static extern bool ReleaseCapture();

            [DllImport("user32.dll", CharSet = CharSet.Auto)]
            internal static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        }

        #endregion Helpers & Interop
    }
}
