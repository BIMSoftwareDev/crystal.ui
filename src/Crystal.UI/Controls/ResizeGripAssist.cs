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
    /// Look of the handle drawn by a <c>ResizeGrip</c>.
    /// </summary>
    public enum ResizeGripVariant
    {
        /// <summary>
        /// A diagonal group of dots.
        /// </summary>
        Dots,
        /// <summary>
        /// A diagonal group of lines.
        /// </summary>
        Lines,
        /// <summary>
        /// A single corner bracket in the outer corner.
        /// </summary>
        Corner
    }

    /// <summary>
    /// Size of the handle drawn by a <c>ResizeGrip</c>.
    /// </summary>
    public enum ResizeGripSize
    {
        /// <summary>
        /// Small size.
        /// </summary>
        Sm,
        /// <summary>
        /// Medium (default) size.
        /// </summary>
        Md,
        /// <summary>
        /// Large size.
        /// </summary>
        Lg
    }

    /// <summary>
    /// Corner of the element in which the grip is drawn and from which the resize starts.
    /// </summary>
    public enum ResizeGripCorner
    {
        /// <summary>
        /// Bottom-right corner.
        /// </summary>
        BottomRight,
        /// <summary>
        /// Bottom-left corner.
        /// </summary>
        BottomLeft,
        /// <summary>
        /// Top-right corner.
        /// </summary>
        TopRight,
        /// <summary>
        /// Top-left corner.
        /// </summary>
        TopLeft
    }

    /// <summary>
    /// Directions in which a resize grip can change the size of its target.
    /// </summary>
    public enum ResizeGripDirection
    {
        /// <summary>
        /// Horizontally and vertically.
        /// </summary>
        Both,
        /// <summary>
        /// Horizontally only.
        /// </summary>
        Horizontal,
        /// <summary>
        /// Vertically only.
        /// </summary>
        Vertical
    }

    /// <summary>
    /// How a resize grip reacts to the mouse and which element it resizes.
    /// </summary>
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

    /// <summary>
    /// Attached properties and mouse handling that let a <c>ResizeGrip</c> resize its parent window or a target element.
    /// </summary>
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