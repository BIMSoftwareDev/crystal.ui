using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Vertical scrolling behavior of nested ScrollViewers.
    /// </summary>
    public enum OverscrollBehavior
    {
        /// <summary>
        /// Full isolation: the mouse wheel is never passed to the parent (even when ScrollableHeight is 0).
        /// </summary>
        None,

        /// <summary>
        /// Default mode: when there is its own vertical scroll (ScrollableHeight > 0), the scroll is locked inside
        /// and does NOT move the parent at the boundaries; when there is no vertical scroll (ScrollableHeight is 0), the wheel passes to the parent.
        /// </summary>
        Contain,

        /// <summary>
        /// Cascading scrolling: on reaching the top or bottom edge, the scroll is passed to the parent.
        /// </summary>
        Auto
    }

    /// <summary>
    /// Placement mode of the scrollbars relative to the content.
    /// </summary>
    public enum ScrollBarPlacement
    {
        /// <summary>
        /// The scrollbars overlay the content area.
        /// </summary>
        Overlay,

        /// <summary>
        /// The scrollbars sit in a separate column/row beside the content.
        /// </summary>
        Docked
    }

    /// <summary>Provides attached properties for the scrolling behavior of a scroll viewer, its scrollbars and the way the mouse wheel moves nested scroll viewers.</summary>
    public static partial class ScrollViewerAssist
    {
        static ScrollViewerAssist()
        {
            EventManager.RegisterClassHandler(
                typeof(ScrollViewer),
                UIElement.MouseWheelEvent,
                new MouseWheelEventHandler(OnScrollViewerClassMouseWheel),
                handledEventsToo: false);
        }

        private const int _wmMousehwheel = 0x020E;
        private const double _offsetEpsilon = 0.5d;
        private const double _defaultPixelLineDelta = 16d;

        private static readonly Dictionary<HwndSource, int> _hwndHookRefCounts = new();

        // Guards _hwndHookRefCounts (round-16 F16-ARCH-11): attach/detach/dispose may
        // arrive on more than one dispatcher in multi-window hosts, and an unlocked
        // Dictionary mutation can corrupt silently.
        private static readonly object _hwndHookRefCountsLock = new();

        private static readonly HwndSourceHook _sharedMouseHWheelHook = OnWindowMessage;


    }
}