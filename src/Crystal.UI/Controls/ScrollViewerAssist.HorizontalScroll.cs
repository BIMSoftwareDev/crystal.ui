using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties and helpers that tune the scroll bars of a <c>ScrollViewer</c>.
    /// </summary>
    public static partial class ScrollViewerAssist
    {
        #region SupportHorizontalScroll (Shift + Wheel & Win32 WM_MOUSEHWHEEL)

        private static readonly DependencyProperty _registeredHwndSourceProperty =
            DependencyProperty.RegisterAttached(
                "_registeredHwndSource",
                typeof(HwndSource),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Whether the scroll viewer also scrolls horizontally with Shift plus the mouse wheel and with the horizontal wheel of the mouse. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty SupportHorizontalScrollProperty =
            DependencyProperty.RegisterAttached(
                "SupportHorizontalScroll",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false, OnSupportHorizontalScrollChanged));

        /// <summary>
        /// Sets the value of the <c>SupportHorizontalScroll</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSupportHorizontalScroll(DependencyObject element, bool value)
            => element.SetValue(SupportHorizontalScrollProperty, value);

        /// <summary>
        /// Gets the value of the <c>SupportHorizontalScroll</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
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
            lock (_hwndHookRefCountsLock)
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
        }

        private static void ReleaseHwndSourceRef(HwndSource source)
        {
            lock (_hwndHookRefCountsLock)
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
        }

        private static void OnHwndSourceDisposed(object? sender, EventArgs e)
        {
            if (sender is HwndSource source)
            {
                lock (_hwndHookRefCountsLock)
                {
                    _hwndHookRefCounts.Remove(source);
                    source.Disposed -= OnHwndSourceDisposed;
                }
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
    }
}
