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

    public static class ScrollViewerAssist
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

        #region Placement

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(ScrollBarPlacement),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(ScrollBarPlacement.Overlay));

        public static void SetPlacement(DependencyObject element, ScrollBarPlacement value)
            => element.SetValue(PlacementProperty, value);

        public static ScrollBarPlacement GetPlacement(DependencyObject element)
            => (ScrollBarPlacement)element.GetValue(PlacementProperty);

        #endregion Placement

        #region IsCompact

        public static readonly DependencyProperty IsCompactProperty =
            DependencyProperty.RegisterAttached(
                "IsCompact",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static void SetIsCompact(DependencyObject element, bool value)
            => element.SetValue(IsCompactProperty, value);

        public static bool GetIsCompact(DependencyObject element)
            => (bool)element.GetValue(IsCompactProperty);

        #endregion IsCompact

        #region IsAutoHideEnabled

        public static readonly DependencyProperty IsAutoHideEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsAutoHideEnabled",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static void SetIsAutoHideEnabled(DependencyObject element, bool value)
            => element.SetValue(IsAutoHideEnabledProperty, value);

        public static bool GetIsAutoHideEnabled(DependencyObject element)
            => (bool)element.GetValue(IsAutoHideEnabledProperty);

        #endregion IsAutoHideEnabled

        #region CornerRectangleVisibility

        public static readonly DependencyProperty CornerRectangleVisibilityProperty =
            DependencyProperty.RegisterAttached(
                "CornerRectangleVisibility",
                typeof(Visibility),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(Visibility.Collapsed));

        public static void SetCornerRectangleVisibility(DependencyObject element, Visibility value)
            => element.SetValue(CornerRectangleVisibilityProperty, value);

        public static Visibility GetCornerRectangleVisibility(DependencyObject element)
            => (Visibility)element.GetValue(CornerRectangleVisibilityProperty);

        #endregion CornerRectangleVisibility

        #region IgnorePadding

        public static readonly DependencyProperty IgnorePaddingProperty =
            DependencyProperty.RegisterAttached(
                "IgnorePadding",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static void SetIgnorePadding(DependencyObject element, bool value)
            => element.SetValue(IgnorePaddingProperty, value);

        public static bool GetIgnorePadding(DependencyObject element)
            => (bool)element.GetValue(IgnorePaddingProperty);

        #endregion IgnorePadding

        #region ShowSeparators & CanScrollUp / CanScrollDown

        public static readonly DependencyProperty ShowSeparatorsProperty =
            DependencyProperty.RegisterAttached(
                "ShowSeparators",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false, OnShowSeparatorsChanged));

        public static void SetShowSeparators(DependencyObject element, bool value)
            => element.SetValue(ShowSeparatorsProperty, value);

        public static bool GetShowSeparators(DependencyObject element)
            => (bool)element.GetValue(ShowSeparatorsProperty);

        private static readonly DependencyPropertyKey _canScrollUpPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "CanScrollUp",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CanScrollUpProperty = _canScrollUpPropertyKey.DependencyProperty;

        public static bool GetCanScrollUp(DependencyObject element)
            => (bool)element.GetValue(CanScrollUpProperty);

        private static readonly DependencyPropertyKey _canScrollDownPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "CanScrollDown",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CanScrollDownProperty = _canScrollDownPropertyKey.DependencyProperty;

        public static bool GetCanScrollDown(DependencyObject element)
            => (bool)element.GetValue(CanScrollDownProperty);

        private static void OnShowSeparatorsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ScrollViewer sv)
                return;

            sv.Loaded -= OnSeparatorScrollViewerLoaded;
            sv.ScrollChanged -= OnSeparatorScrollChanged;

            if ((bool)e.NewValue)
            {
                sv.Loaded += OnSeparatorScrollViewerLoaded;
                sv.ScrollChanged += OnSeparatorScrollChanged;
                if (sv.IsLoaded)
                    UpdateSeparatorStates(sv);
            }
            else
            {
                sv.SetValue(_canScrollUpPropertyKey, false);
                sv.SetValue(_canScrollDownPropertyKey, false);
            }
        }

        private static void OnSeparatorScrollViewerLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is ScrollViewer sv)
                UpdateSeparatorStates(sv);
        }

        private static void OnSeparatorScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (sender is ScrollViewer sv)
                UpdateSeparatorStates(sv);
        }

        private static void UpdateSeparatorStates(ScrollViewer sv)
        {
            var canUp = sv.ScrollableHeight > _offsetEpsilon && sv.VerticalOffset > _offsetEpsilon;
            var canDown = sv.ScrollableHeight > _offsetEpsilon && sv.VerticalOffset < (sv.ScrollableHeight - _offsetEpsilon);

            if (GetCanScrollUp(sv) != canUp)
                sv.SetValue(_canScrollUpPropertyKey, canUp);

            if (GetCanScrollDown(sv) != canDown)
                sv.SetValue(_canScrollDownPropertyKey, canDown);
        }

        #endregion ShowSeparators & CanScrollUp / CanScrollDown

        #region SyncHorizontalOffset & SyncVerticalOffset

        public static readonly DependencyProperty SyncHorizontalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SyncHorizontalOffset",
                typeof(double),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(0d, OnSyncHorizontalOffsetChanged));

        public static void SetSyncHorizontalOffset(DependencyObject element, double value)
            => element.SetValue(SyncHorizontalOffsetProperty, value);

        public static double GetSyncHorizontalOffset(DependencyObject element)
            => (double)element.GetValue(SyncHorizontalOffsetProperty);

        private static void OnSyncHorizontalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer scrollViewer)
                scrollViewer.ScrollToHorizontalOffset((double)e.NewValue);
        }

        public static readonly DependencyProperty SyncVerticalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SyncVerticalOffset",
                typeof(double),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(0d, OnSyncVerticalOffsetChanged));

        public static void SetSyncVerticalOffset(DependencyObject element, double value)
            => element.SetValue(SyncVerticalOffsetProperty, value);

        public static double GetSyncVerticalOffset(DependencyObject element)
            => (double)element.GetValue(SyncVerticalOffsetProperty);

        private static void OnSyncVerticalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer scrollViewer)
                scrollViewer.ScrollToVerticalOffset((double)e.NewValue);
        }

        #endregion SyncHorizontalOffset & SyncVerticalOffset

        #region SupportHorizontalScroll (Shift + Wheel & Win32 WM_MOUSEHWHEEL)

        private static readonly DependencyProperty _registeredHwndSourceProperty =
            DependencyProperty.RegisterAttached(
                "_registeredHwndSource",
                typeof(HwndSource),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(null));

        public static readonly DependencyProperty SupportHorizontalScrollProperty =
            DependencyProperty.RegisterAttached(
                "SupportHorizontalScroll",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false, OnSupportHorizontalScrollChanged));

        public static void SetSupportHorizontalScroll(DependencyObject element, bool value)
            => element.SetValue(SupportHorizontalScrollProperty, value);

        public static bool GetSupportHorizontalScroll(DependencyObject element)
            => (bool)element.GetValue(SupportHorizontalScrollProperty);

        private static void OnSupportHorizontalScrollChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ScrollViewer sv)
                return;

            sv.Loaded -= OnHorizontalScrollLoaded;
            sv.Unloaded -= OnHorizontalScrollUnloaded;
            sv.PreviewMouseWheel -= OnPreviewMouseWheelHorizontal;

            if ((bool)e.NewValue)
            {
                sv.Loaded += OnHorizontalScrollLoaded;
                sv.Unloaded += OnHorizontalScrollUnloaded;
                sv.PreviewMouseWheel += OnPreviewMouseWheelHorizontal;

                if (sv.IsLoaded)
                    AttachHwndHook(sv);
            }
            else
            {
                DetachHwndHook(sv);
            }
        }

        private static void OnHorizontalScrollLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is ScrollViewer sv && GetSupportHorizontalScroll(sv))
                AttachHwndHook(sv);
        }

        private static void OnHorizontalScrollUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is ScrollViewer sv)
                DetachHwndHook(sv);
        }

        private static void AttachHwndHook(ScrollViewer sv)
        {
            var newSource = PresentationSource.FromVisual(sv) as HwndSource;
            var oldSource = sv.GetValue(_registeredHwndSourceProperty) as HwndSource;

            if (ReferenceEquals(oldSource, newSource))
                return;

            if (oldSource is not null)
                ReleaseHwndSourceRef(oldSource);

            sv.SetValue(_registeredHwndSourceProperty, newSource);

            if (newSource is not null && !newSource.IsDisposed)
                AddHwndSourceRef(newSource);
        }

        private static void DetachHwndHook(ScrollViewer sv)
        {
            if (sv.GetValue(_registeredHwndSourceProperty) is HwndSource oldSource)
            {
                sv.ClearValue(_registeredHwndSourceProperty);
                ReleaseHwndSourceRef(oldSource);
            }
        }

        private static void AddHwndSourceRef(HwndSource source)
        {
            if (_hwndHookRefCounts.TryGetValue(source, out var count))
            {
                _hwndHookRefCounts[source] = count + 1;
            }
            else
            {
                _hwndHookRefCounts[source] = 1;
                source.AddHook(_sharedMouseHWheelHook);
                source.Disposed += OnHwndSourceDisposed;
            }
        }

        private static void ReleaseHwndSourceRef(HwndSource source)
        {
            if (!_hwndHookRefCounts.TryGetValue(source, out var count))
                return;

            if (count <= 1)
            {
                _hwndHookRefCounts.Remove(source);
                source.Disposed -= OnHwndSourceDisposed;
                if (!source.IsDisposed)
                    source.RemoveHook(_sharedMouseHWheelHook);
            }
            else
            {
                _hwndHookRefCounts[source] = count - 1;
            }
        }

        private static void OnHwndSourceDisposed(object? sender, EventArgs e)
        {
            if (sender is HwndSource source)
            {
                _hwndHookRefCounts.Remove(source);
                source.Disposed -= OnHwndSourceDisposed;
            }
        }

        private static IntPtr OnWindowMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg != _wmMousehwheel || handled)
                return IntPtr.Zero;

            int tilt = (short)((wParam.ToInt64() >> 16) & 0xFFFF);
            if (tilt == 0)
                return IntPtr.Zero;

            var source = HwndSource.FromHwnd(hwnd);
            if (source?.RootVisual is null)
                return IntPtr.Zero;

            var hitElement = Mouse.DirectlyOver as DependencyObject;
            if (hitElement is null && source.RootVisual is IInputElement rootInput && source.RootVisual is Visual rootVisual)
            {
                hitElement = VisualTreeHelper.HitTest(rootVisual, Mouse.GetPosition(rootInput))?.VisualHit;
            }

            var target = FindHorizontalScrollTarget(hitElement, tilt, source);
            if (target is null)
                return IntPtr.Zero;

            ScrollHorizontally(target, tilt);
            handled = true;
            return new IntPtr(1);
        }

        private static void OnPreviewMouseWheelHorizontal(object sender, MouseWheelEventArgs e)
        {
            if (e.Handled || e.Delta == 0 || Keyboard.Modifiers != ModifierKeys.Shift)
                return;

            if (sender is not ScrollViewer sv || !sv.IsEnabled || !GetSupportHorizontalScroll(sv))
                return;

            double horizontalDelta = -e.Delta;

            if (e.OriginalSource is DependencyObject origin && HasNestedHorizontalScrollTarget(origin, sv, horizontalDelta))
                return;

            if (CanScrollHorizontally(sv, horizontalDelta))
            {
                ScrollHorizontally(sv, horizontalDelta);
                e.Handled = true;
            }
            else if (sv.ScrollableWidth > 0d)
            {
                e.Handled = true;
            }
        }

        private static bool HasNestedHorizontalScrollTarget(DependencyObject origin, ScrollViewer outer, double horizontalDelta)
        {
            var current = origin;
            while (current is not null && !ReferenceEquals(current, outer))
            {
                if (current is ScrollViewer nested &&
                    nested.IsEnabled &&
                    GetSupportHorizontalScroll(nested) &&
                    CanScrollHorizontally(nested, horizontalDelta))
                {
                    return true;
                }

                current = GetParent(current);
            }

            return false;
        }

        private static ScrollViewer? FindHorizontalScrollTarget(DependencyObject? current, double horizontalDelta, PresentationSource? requiredSource)
        {
            while (current is not null)
            {
                if (current is ScrollViewer sv &&
                    sv.IsEnabled &&
                    GetSupportHorizontalScroll(sv) &&
                    (requiredSource is null || ReferenceEquals(PresentationSource.FromVisual(sv), requiredSource)) &&
                    CanScrollHorizontally(sv, horizontalDelta))
                {
                    return sv;
                }

                current = GetParent(current);
            }

            return null;
        }

        private static bool CanScrollHorizontally(ScrollViewer sv, double horizontalDelta)
        {
            if (sv.ScrollableWidth <= 0d)
                return false;

            return horizontalDelta > 0d
                ? sv.HorizontalOffset < (sv.ScrollableWidth - 0.1d)
                : sv.HorizontalOffset > 0.1d;
        }

        private static void ScrollHorizontally(ScrollViewer sv, double horizontalDelta)
        {
            var wheelLines = Math.Max(1, SystemParameters.WheelScrollLines);

            if (sv.CanContentScroll && VirtualizingPanel.GetScrollUnit(sv) == ScrollUnit.Item)
            {
                var steps = Math.Max(1, (int)Math.Round(Math.Abs(horizontalDelta) / 120d * wheelLines));
                for (var i = 0; i < steps; i++)
                {
                    if (horizontalDelta > 0d)
                        sv.LineRight();
                    else
                        sv.LineLeft();
                }

                return;
            }

            var pixelDelta = (horizontalDelta / 120d) * (wheelLines * _defaultPixelLineDelta);
            var nextOffset = Clamp(sv.HorizontalOffset + pixelDelta, 0d, sv.ScrollableWidth);
            sv.ScrollToHorizontalOffset(nextOffset);
        }

        #endregion SupportHorizontalScroll (Shift + Wheel & Win32 WM_MOUSEHWHEEL)

        #region OverscrollBehavior & BubbleVerticalScroll

        private static readonly RoutedEventHandler _bubbleMouseWheelHandler = OnScrollViewerMouseWheelBubble;

        [ThreadStatic]
        private static ScrollViewer? _activeWheelTarget;

        [ThreadStatic]
        private static bool _activeTargetCouldScroll;

        public static readonly DependencyProperty OverscrollBehaviorProperty =
            DependencyProperty.RegisterAttached(
                "OverscrollBehavior",
                typeof(OverscrollBehavior),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(OverscrollBehavior.None, OnWheelChainingChanged));

        public static void SetOverscrollBehavior(DependencyObject element, OverscrollBehavior value)
            => element.SetValue(OverscrollBehaviorProperty, value);

        public static OverscrollBehavior GetOverscrollBehavior(DependencyObject element)
            => (OverscrollBehavior)element.GetValue(OverscrollBehaviorProperty);

        public static readonly DependencyProperty BubbleVerticalScrollProperty =
            DependencyProperty.RegisterAttached(
                "BubbleVerticalScroll",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false, OnWheelChainingChanged));

        public static void SetBubbleVerticalScroll(DependencyObject element, bool value)
            => element.SetValue(BubbleVerticalScrollProperty, value);

        public static bool GetBubbleVerticalScroll(DependencyObject element)
            => (bool)element.GetValue(BubbleVerticalScrollProperty);

        private static void OnWheelChainingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ScrollViewer sv)
                return;

            sv.RemoveHandler(UIElement.MouseWheelEvent, _bubbleMouseWheelHandler);

            if (GetBubbleVerticalScroll(sv) || GetOverscrollBehavior(sv) != OverscrollBehavior.None)
            {
                sv.AddHandler(UIElement.MouseWheelEvent, _bubbleMouseWheelHandler, handledEventsToo: true);
            }
        }

        private static void OnScrollViewerClassMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta == 0 || sender is not ScrollViewer sv)
                return;

            if (!GetBubbleVerticalScroll(sv) && GetOverscrollBehavior(sv) == OverscrollBehavior.None)
                return;

            _activeWheelTarget = sv;
            _activeTargetCouldScroll = CanScrollVertically(sv, e.Delta);
        }

        private static void OnScrollViewerMouseWheelBubble(object sender, RoutedEventArgs e)
        {
            if (sender is not ScrollViewer sv || e is not MouseWheelEventArgs wheelArgs || wheelArgs.Delta == 0)
                return;

            var wasUnhandledBeforeThisViewer = ReferenceEquals(_activeWheelTarget, sv);
            var couldScrollBefore = _activeTargetCouldScroll;

            if (wasUnhandledBeforeThisViewer)
            {
                _activeWheelTarget = null;
                _activeTargetCouldScroll = false;
            }

            if (!wasUnhandledBeforeThisViewer || !wheelArgs.Handled)
                return;

            if (Keyboard.Modifiers == ModifierKeys.Shift && GetSupportHorizontalScroll(sv))
                return;

            var chainAtBoundary = GetBubbleVerticalScroll(sv) || GetOverscrollBehavior(sv) == OverscrollBehavior.Auto;

            if (chainAtBoundary)
            {
                if (couldScrollBefore || CanScrollVertically(sv, wheelArgs.Delta))
                    return;

                wheelArgs.Handled = false;
            }
            else if (GetOverscrollBehavior(sv) == OverscrollBehavior.Contain)
            {
                if (sv.ScrollableHeight > 0.1d)
                    return;

                wheelArgs.Handled = false;
            }
        }

        private static bool CanScrollVertically(ScrollViewer sv, int wheelDelta)
        {
            if (sv.ScrollableHeight <= 0d)
                return false;

            return wheelDelta > 0
                ? sv.VerticalOffset > 0.1d
                : sv.VerticalOffset < (sv.ScrollableHeight - 0.1d);
        }

        #endregion OverscrollBehavior & BubbleVerticalScroll

        #region Helpers

        private static UIElement? FindParentUIElement(DependencyObject element)
        {
            var current = GetParent(element);
            while (current is not null)
            {
                if (current is UIElement uiElement)
                    return uiElement;

                current = GetParent(current);
            }

            return null;
        }

        private static DependencyObject? GetParent(DependencyObject? element)
        {
            if (element is null)
                return null;

            if (element is Visual || element is Visual3D)
                return VisualTreeHelper.GetParent(element) ?? LogicalTreeHelper.GetParent(element);

            return LogicalTreeHelper.GetParent(element);
        }

        private static double Clamp(double value, double min, double max)
            => value < min ? min : (value > max ? max : value);

        #endregion Helpers
    }
}