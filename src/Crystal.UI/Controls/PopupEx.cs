using System.Runtime.InteropServices;
using System.Security;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a popup that keeps its window on top of the window it belongs to and can refresh its position on demand.</summary>
    public class PopupEx : Popup
    {
        /// <summary>Identifies the <c>CloseOnMouseLeftButtonDown</c> dependency property.</summary>
        public static readonly DependencyProperty CloseOnMouseLeftButtonDownProperty =
            DependencyProperty.Register(
                nameof(CloseOnMouseLeftButtonDown),
                typeof(bool),
                typeof(PopupEx),
                new PropertyMetadata(false));

        /// <summary>Identifies the <c>AllowTopMost</c> dependency property.</summary>
        public static readonly DependencyProperty AllowTopMostProperty =
            DependencyProperty.Register(
                nameof(AllowTopMost),
                typeof(bool),
                typeof(PopupEx),
                new PropertyMetadata(true));

        private Window? _hostWindow;
        private FrameworkElement? _trackedTarget;
        private bool? _appliedTopMost;

        private static readonly IntPtr HWND_TOPMOST = new(-1);
        private static readonly IntPtr HWND_NOTOPMOST = new(-2);
        private const uint GW_HWNDPREV = 3;

        /// <summary>Gets or sets a value indicating whether the popup closes when the left mouse button is pressed while it is open; disabled by default.</summary>
        public bool CloseOnMouseLeftButtonDown
        {
            get => (bool)GetValue(CloseOnMouseLeftButtonDownProperty);
            set => SetValue(CloseOnMouseLeftButtonDownProperty, value);
        }

        /// <summary>Gets or sets a value indicating whether the popup window is kept above the window that owns it; enabled by default.</summary>
        public bool AllowTopMost
        {
            get => (bool)GetValue(AllowTopMostProperty);
            set => SetValue(AllowTopMostProperty, value);
        }

        /// <summary>Initializes a new instance of the <c>PopupEx</c> class and subscribes it to the lifetime events of the popup.</summary>
        public PopupEx()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            Opened += OnOpened;
            Closed += OnClosed;
        }

        /// <summary>Forces the open popup to re-evaluate its position by nudging its horizontal offset and restoring it.</summary>
        public void RefreshPosition()
        {
            if (!IsOpen)
                return;

            var offset = HorizontalOffset;
            SetCurrentValue(HorizontalOffsetProperty, offset + 1d);
            SetCurrentValue(HorizontalOffsetProperty, offset);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DetachHostSubscriptions();

            var target = PlacementTarget as FrameworkElement ?? Parent as FrameworkElement;
            if (target is null)
                return;

            _trackedTarget = target;
            _trackedTarget.SizeChanged += OnHostSizeOrLocationChanged;

            _hostWindow = Window.GetWindow(target);
            if (_hostWindow is null)
                return;

            _hostWindow.LocationChanged += OnHostSizeOrLocationChanged;
            _hostWindow.SizeChanged += OnHostSizeOrLocationChanged;
            _hostWindow.StateChanged += OnHostWindowStateChanged;
            _hostWindow.Activated += OnHostWindowActivated;
            _hostWindow.Deactivated += OnHostWindowDeactivated;
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            DetachHostSubscriptions();
            _appliedTopMost = null;
        }

        private void DetachHostSubscriptions()
        {
            if (_trackedTarget is not null)
            {
                _trackedTarget.SizeChanged -= OnHostSizeOrLocationChanged;
                _trackedTarget = null;
            }

            if (_hostWindow is not null)
            {
                _hostWindow.LocationChanged -= OnHostSizeOrLocationChanged;
                _hostWindow.SizeChanged -= OnHostSizeOrLocationChanged;
                _hostWindow.StateChanged -= OnHostWindowStateChanged;
                _hostWindow.Activated -= OnHostWindowActivated;
                _hostWindow.Deactivated -= OnHostWindowDeactivated;
                _hostWindow = null;
            }
        }

        private void OnOpened(object? sender, EventArgs e)
        {
            _appliedTopMost = null;
            SetTopmostState(_hostWindow is null or { IsActive: true } or { Topmost: true });
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            _appliedTopMost = null;
        }

        private void OnHostWindowActivated(object? sender, EventArgs e)
            => SetTopmostState(true);

        private void OnHostWindowDeactivated(object? sender, EventArgs e)
            => SetTopmostState(_hostWindow?.Topmost ?? false);

        private void OnHostSizeOrLocationChanged(object? sender, EventArgs e)
            => RefreshPosition();

        private void OnHostWindowStateChanged(object? sender, EventArgs e)
        {
            if (_hostWindow is null || _hostWindow.WindowState == WindowState.Minimized)
                return;

            var holder = (PlacementTarget as FrameworkElement)?.DataContext as AdornedElementPlaceholder;
            if (holder?.AdornedElement is null)
                return;

            SetCurrentValue(PopupAnimationProperty, PopupAnimation.None);
            SetCurrentValue(IsOpenProperty, false);

            var errorTemplate = holder.AdornedElement.GetValue(Validation.ErrorTemplateProperty);
            holder.AdornedElement.SetValue(Validation.ErrorTemplateProperty, null);
            holder.AdornedElement.SetValue(Validation.ErrorTemplateProperty, errorTemplate);
        }

        private void SetTopmostState(bool isTop)
        {
            isTop &= AllowTopMost;
            if (_appliedTopMost == isTop)
                return;

            if (Child is null || PresentationSource.FromVisual(Child) is not HwndSource { Handle: var hwnd } || hwnd == IntPtr.Zero)
                return;

            if (isTop)
            {
                SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP.TOPMOST);
            }
            else
            {
                SetWindowPos(hwnd, HWND_NOTOPMOST, 0, 0, 0, 0, SWP.TOPMOST);

                // If focus moved to an external window (Alt+Tab), keep the popup right above our window but behind the active foreign window
                if (_hostWindow is { IsActive: false } host)
                {
                    var hostHwnd = new WindowInteropHelper(host).Handle;
                    if (hostHwnd != IntPtr.Zero)
                    {
                        var prevHwnd = GetWindow(hostHwnd, GW_HWNDPREV);
                        if (prevHwnd != IntPtr.Zero && prevHwnd != hwnd)
                            SetWindowPos(hwnd, prevHwnd, 0, 0, 0, 0, SWP.TOPMOST);
                    }
                }
            }

            _appliedTopMost = isTop;
        }

        /// <summary>Closes the popup when <c>CloseOnMouseLeftButtonDown</c> is set and the left mouse button is pressed.</summary>
        /// <param name="e">The event data that describes the mouse button press.</param>
        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (CloseOnMouseLeftButtonDown)
                SetCurrentValue(IsOpenProperty, false);

            base.OnPreviewMouseLeftButtonDown(e);
        }

        [Flags]
        private enum SWP : uint
        {
            NOSIZE = 0x0001,
            NOMOVE = 0x0002,
            NOREDRAW = 0x0008,
            NOACTIVATE = 0x0010,
            NOOWNERZORDER = 0x0200,
            NOSENDCHANGING = 0x0400,
            TOPMOST = NOACTIVATE | NOOWNERZORDER | NOSIZE | NOMOVE | NOREDRAW | NOSENDCHANGING
        }

        [SecurityCritical]
        [DllImport("user32.dll", EntryPoint = "SetWindowPos", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, SWP uFlags);

        [SecurityCritical]
        [DllImport("user32.dll", EntryPoint = "GetWindow", SetLastError = true)]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);
    }
}