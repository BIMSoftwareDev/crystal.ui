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
        /// Если задан Target — изменяет размер целевого элемента; иначе изменяет размер родительского Window.
        /// </summary>
        Auto,

        /// <summary>
        /// Изменяет размер родительского Window через системный цикл WM_SYSCOMMAND (SC_SIZE).
        /// </summary>
        Window,

        /// <summary>
        /// Изменяет размер элемента, указанного в ResizeGripAssist.Target (FrameworkElement или Popup).
        /// </summary>
        Element,

        /// <summary>
        /// Чисто декоративный индикатор без обработки мыши (для встраивания внутрь Thumb / GridSplitter).
        /// </summary>
        VisualOnly
    }

    public static class ResizeGripAssist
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

        #region Appearance & Layout Properties

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(ResizeGripVariant),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripVariant.Dots));

        public static ResizeGripVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, ResizeGripVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ResizeGripSize),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripSize.Md));

        public static ResizeGripSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, ResizeGripSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty CornerProperty =
            DependencyProperty.RegisterAttached(
                "Corner",
                typeof(ResizeGripCorner),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripCorner.BottomRight));

        public static ResizeGripCorner GetCorner(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripCorner)element.GetValue(CornerProperty);
        }

        public static void SetCorner(DependencyObject element, ResizeGripCorner value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerProperty, value);
        }

        public static readonly DependencyProperty HoverForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverForeground",
                typeof(Brush),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        public static Brush? GetHoverForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverForegroundProperty);
        }

        public static void SetHoverForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverForegroundProperty, value);
        }

        public static readonly DependencyProperty ActiveForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ActiveForeground",
                typeof(Brush),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        public static Brush? GetActiveForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ActiveForegroundProperty);
        }

        public static void SetActiveForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ActiveForegroundProperty, value);
        }

        #endregion Appearance & Layout Properties

        #region Behavior & Target Properties

        public static readonly DependencyProperty ModeProperty =
            DependencyProperty.RegisterAttached(
                "Mode",
                typeof(ResizeGripMode),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripMode.Auto));

        public static ResizeGripMode GetMode(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripMode)element.GetValue(ModeProperty);
        }

        public static void SetMode(DependencyObject element, ResizeGripMode value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ModeProperty, value);
        }

        public static readonly DependencyProperty DirectionProperty =
            DependencyProperty.RegisterAttached(
                "Direction",
                typeof(ResizeGripDirection),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripDirection.Both));

        public static ResizeGripDirection GetDirection(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripDirection)element.GetValue(DirectionProperty);
        }

        public static void SetDirection(DependencyObject element, ResizeGripDirection value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DirectionProperty, value);
        }

        /// <summary>
        /// Целевой элемент для изменения размеров (например, многострочный TextBox, Card, Border или Popup).
        /// </summary>
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.RegisterAttached(
                "Target",
                typeof(FrameworkElement),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        public static FrameworkElement? GetTarget(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FrameworkElement?)element.GetValue(TargetProperty);
        }

        public static void SetTarget(DependencyObject element, FrameworkElement? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TargetProperty, value);
        }

        /// <summary>
        /// Автоматически скрывает ResizeGrip, когда родительское Window развёрнуто (Maximized)
        /// или не поддерживает изменение размера (NoResize / CanMinimize).
        /// </summary>
        public static readonly DependencyProperty AutoHideInWindowProperty =
            DependencyProperty.RegisterAttached(
                "AutoHideInWindow",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox, OnAutoHideInWindowChanged));

        public static bool GetAutoHideInWindow(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AutoHideInWindowProperty);
        }

        public static void SetAutoHideInWindow(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AutoHideInWindowProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyProperty IsWindowResizeSuppressedInternalProperty =
            DependencyProperty.RegisterAttached(
                "IsWindowResizeSuppressedInternal",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox, OnIsWindowResizeSuppressedInternalChanged));

        private static readonly DependencyPropertyKey IsWindowResizeSuppressedPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsWindowResizeSuppressed",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsWindowResizeSuppressedProperty =
            IsWindowResizeSuppressedPropertyKey.DependencyProperty;

        public static bool GetIsWindowResizeSuppressed(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsWindowResizeSuppressedProperty);
        }

        private static void OnIsWindowResizeSuppressedInternalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            d.SetValue(IsWindowResizeSuppressedPropertyKey, BooleanBoxes.Box(e.NewValue is true));
        }

        private static void OnAutoHideInWindowChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not FrameworkElement element)
            {
                return;
            }

            if (e.NewValue is true)
            {
                var windowSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Window), 1);
                var multiBinding = new MultiBinding
                {
                    Converter = _windowResizeSuppressionConverter
                };
                multiBinding.Bindings.Add(new Binding(nameof(Window.WindowState))
                {
                    RelativeSource = windowSource,
                    FallbackValue = WindowState.Normal
                });
                multiBinding.Bindings.Add(new Binding(nameof(Window.ResizeMode))
                {
                    RelativeSource = windowSource,
                    FallbackValue = ResizeMode.CanResize
                });

                BindingOperations.SetBinding(element, IsWindowResizeSuppressedInternalProperty, multiBinding);
            }
            else
            {
                BindingOperations.ClearBinding(element, IsWindowResizeSuppressedInternalProperty);
                element.SetValue(IsWindowResizeSuppressedPropertyKey, BooleanBoxes.FalseBox);
            }
        }

        private static readonly DependencyPropertyKey IsDraggingPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsDragging",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsDraggingProperty =
            IsDraggingPropertyKey.DependencyProperty;

        public static bool GetIsDragging(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsDraggingProperty);
        }

        private static readonly DependencyProperty ActiveDragSessionProperty =
            DependencyProperty.RegisterAttached(
                "ActiveDragSession",
                typeof(ElementDragSession),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        #endregion Behavior & Target Properties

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

        #region Helpers & Interop

        private sealed class ElementDragSession
        {
            private readonly ResizeGrip _grip;
            private readonly UIElement? _rootVisual;
            private readonly KeyEventHandler _keyDownHandler;
            private readonly RoutedEventHandler _unloadedHandler;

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

            public FrameworkElement Target { get; }
            public Point StartScreenPoint { get; }
            public double OriginalExplicitWidth { get; }
            public double OriginalExplicitHeight { get; }
            public double StartActualWidth { get; }
            public double StartActualHeight { get; }
            public ResizeGripDirection Direction { get; }
            public double HorizontalSign { get; }
            public double VerticalSign { get; }

            public void AttachHandlers()
            {
                _rootVisual?.AddHandler(UIElement.PreviewKeyDownEvent, _keyDownHandler, handledEventsToo: false);
                _grip.Unloaded += _unloadedHandler;
            }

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