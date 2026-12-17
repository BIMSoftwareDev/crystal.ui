using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Поведение вертикальной прокрутки во вложенных ScrollViewer.
    /// </summary>
    public enum OverscrollBehavior
    {
        /// <summary>
        /// Полная изоляция: колесо мыши никогда не передаётся родителю (даже если ScrollableHeight == 0).
        /// </summary>
        None,

        /// <summary>
        /// Режим по умолчанию: если есть своя вертикальная прокрутка (ScrollableHeight > 0), скролл запирается внутри
        /// и НЕ двигает родителя на границах; если вертикального скролла нет (ScrollableHeight == 0), колесо проходит к родителю.
        /// </summary>
        Contain,

        /// <summary>
        /// Каскадная прокрутка: при достижении верхнего или нижнего края скролл передаётся родителю.
        /// </summary>
        Auto
    }

    /// <summary>
    /// Режим размещения полос прокрутки относительно контента.
    /// </summary>
    public enum ScrollBarPlacement
    {
        /// <summary>
        /// Полосы прокрутки накладываются поверх области контента.
        /// </summary>
        Overlay,

        /// <summary>
        /// Полосы прокрутки располагаются в отдельных колонке/строке сбоку от контента.
        /// </summary>
        Docked
    }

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
        private static readonly HwndSourceHook _sharedMouseHWheelHook = OnWindowMessage;


    }
}