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
    public enum ResizeGripVariant
    {
        Dots,
        Lines,
        Corner
    }

    public enum ResizeGripSize
    {
        Sm,
        Md,
        Lg
    }

    public enum ResizeGripCorner
    {
        BottomRight,
        BottomLeft,
        TopRight,
        TopLeft
    }

    public enum ResizeGripDirection
    {
        Both,
        Horizontal,
        Vertical
    }

    public enum ResizeGripMode
    {
        /// <summary>
        /// When Target is set — resizes the target element; otherwise resizes the parent Window.
        /// </summary>
        Auto,

        /// <summary>
        /// Resizes the parent Window through the system WM_SYSCOMMAND (SC_SIZE) cycle.
        /// </summary>
        Window,

        /// <summary>
        /// Resizes the element named by ResizeGripAssist.Target (a FrameworkElement or a Popup).
        /// </summary>
        Element,

        /// <summary>
        /// Purely decorative indicator with no mouse handling (for embedding inside a Thumb / GridSplitter).
        /// </summary>
        VisualOnly
    }

    public static partial class ResizeGripAssist
    {
        private const double _minimumFallbackSize = 16.0;

        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private static readonly IMultiValueConverter _windowResizeSuppressionConverter = new WindowStateAndResizeModeMultiConverter();

        static ResizeGripAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(ResizeGrip),
                UIElement.MouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnResizeGripMouseLeftButtonDown));

            EventManager.RegisterClassHandler(
                typeof(ResizeGrip),
                UIElement.MouseMoveEvent,
                new MouseEventHandler(OnResizeGripMouseMove));

            EventManager.RegisterClassHandler(
                typeof(ResizeGrip),
                UIElement.MouseLeftButtonUpEvent,
                new MouseButtonEventHandler(OnResizeGripMouseLeftButtonUp));

            EventManager.RegisterClassHandler(
                typeof(ResizeGrip),
                UIElement.LostMouseCaptureEvent,
                new MouseEventHandler(OnResizeGripLostMouseCapture));
        }


    }
}