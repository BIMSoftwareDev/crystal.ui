using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>DrawerHost part that keeps the open state of the drawers up to date and handles z-order and focus changes.</summary>
    public partial class DrawerHost : ContentControl
    {
        #region State, Z-Index and focus change handling

        private static void OnOpenModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var host = (DrawerHost)d;
            host.HandleOpenModeUpdated();
        }

        private static void OnDrawerSpecificOpenModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var host = (DrawerHost)d;
            host.HandleOpenModeUpdated();
        }

        private void HandleOpenModeUpdated()
        {
            UpdateActualOpenModes();
            RefreshZIndexes();
            SyncAllDrawersImmediate();
        }

        private void UpdateActualOpenModes()
        {
            ActualLeftDrawerOpenMode = GetEffectiveOpenMode(Dock.Left);
            ActualTopDrawerOpenMode = GetEffectiveOpenMode(Dock.Top);
            ActualRightDrawerOpenMode = GetEffectiveOpenMode(Dock.Right);
            ActualBottomDrawerOpenMode = GetEffectiveOpenMode(Dock.Bottom);
        }

        private static void IsTopDrawerOpenPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => OnIsDrawerOpenChanged((DrawerHost)d, e, Dock.Top);

        private static void IsLeftDrawerOpenPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => OnIsDrawerOpenChanged((DrawerHost)d, e, Dock.Left);

        private static void IsRightDrawerOpenPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => OnIsDrawerOpenChanged((DrawerHost)d, e, Dock.Right);

        private static void IsBottomDrawerOpenPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => OnIsDrawerOpenChanged((DrawerHost)d, e, Dock.Bottom);

        private static void OnIsDrawerOpenChanged(DrawerHost host, DependencyPropertyChangedEventArgs e, Dock dock)
        {
            if (host._suppressOpenStateCallback)
                return;

            var isOpening = (bool)e.NewValue;
            var wasModalOpenBefore = host.IsAnyModalDrawerOpen;

            if (!isOpening)
            {
                var closingArgs = new DrawerClosingEventArgs(dock, DrawerClosingEvent);
                // Fault isolation (round-15 F15-CMP-02): a throwing closing handler is
                // traced and cannot veto by exception or strand the aggregate/visual
                // sync below (the WPF DP value is already committed at this point).
                try
                {
                    host.OnDrawerClosing(closingArgs);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a DrawerClosing handler threw: {ex}");
                }

                if (closingArgs.IsCancelled)
                {
                    host._suppressOpenStateCallback = true;
                    try
                    {
                        host.SetCurrentValue(e.Property, e.OldValue);
                    }
                    finally
                    {
                        host._suppressOpenStateCallback = false;
                    }
                    return;
                }
            }

            if (isOpening && !host._lockZIndexes)
                host.BringDrawerToFront(dock);

            var useTransitions = host.ShouldUseTransitions();

            // F15-CMP-01: record the pending transition before animating so the completion
            // points inside AnimateOrSyncDrawer raise Opened/Closed exactly once when the
            // transition finishes (immediately or at animation end), never synchronously here.
            var dockIndex = (int)dock;
            host._drawerOpenPending[dockIndex] = isOpening;
            host._drawerClosePending[dockIndex] = !isOpening;

            host.UpdateAggregateFlagsAndModalIsolation(wasModalOpenBefore, isOpening ? dock : null, useTransitions);
            host.AnimateOrSyncDrawer(dock, isOpening, useTransitions);
            host.SyncOverlay();
            host.UpdateVisualStates(useTransitions);
        }

        private void UpdateAggregateFlagsAndModalIsolation(bool wasModalOpenBefore, Dock? newlyOpenedDock, bool useTransitions)
        {
            var anyOpen = IsLeftDrawerOpen || IsTopDrawerOpen || IsRightDrawerOpen || IsBottomDrawerOpen;
            var anyModalOpen =
                (IsLeftDrawerOpen && ActualLeftDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                (IsTopDrawerOpen && ActualTopDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                (IsRightDrawerOpen && ActualRightDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                (IsBottomDrawerOpen && ActualBottomDrawerOpenMode == DrawerHostOpenMode.Modal);

            if (!wasModalOpenBefore && anyModalOpen && IsLoaded && Keyboard.FocusedElement is { } currentFocus)
                _restoreFocusElement = new WeakReference<IInputElement>(currentFocus);

            IsAnyDrawerOpen = anyOpen;
            IsAnyModalDrawerOpen = anyModalOpen;

            ApplyKeyboardIsolation(anyModalOpen);

            if (newlyOpenedDock is { } openedDock && GetEffectiveOpenMode(openedDock) == DrawerHostOpenMode.Modal)
            {
                if (useTransitions)
                {
                    // Lightweight focus on the container itself, without walking child controls (so Escape works from ms 0 without freezing the animation)
                    FocusDrawerContainerOnly(openedDock);
                }
                else
                {
                    FocusDrawerContainerAndFirstElement(openedDock);
                }
            }
            else if (wasModalOpenBefore && !anyModalOpen)
            {
                RestorePreviousFocus();
            }
            else if (anyModalOpen && newlyOpenedDock is null && TryGetTopmostOpenDrawer(modalOnly: true, out var remainingModal))
            {
                FocusDrawerContainerAndFirstElement(remainingModal);
            }
        }

        private void ApplyKeyboardIsolation(bool isolateModal)
        {
            var bgMode = isolateModal ? KeyboardNavigationMode.None : KeyboardNavigationMode.Continue;

            if (_mainContentElement is not null)
            {
                KeyboardNavigation.SetTabNavigation(_mainContentElement, bgMode);
                KeyboardNavigation.SetControlTabNavigation(_mainContentElement, bgMode);
                KeyboardNavigation.SetDirectionalNavigation(_mainContentElement, bgMode);
            }

            ConfigureDrawerKeyboardNavigation(_leftDrawerElement, IsLeftDrawerOpen, ActualLeftDrawerOpenMode, isolateModal);
            ConfigureDrawerKeyboardNavigation(_topDrawerElement, IsTopDrawerOpen, ActualTopDrawerOpenMode, isolateModal);
            ConfigureDrawerKeyboardNavigation(_rightDrawerElement, IsRightDrawerOpen, ActualRightDrawerOpenMode, isolateModal);
            ConfigureDrawerKeyboardNavigation(_bottomDrawerElement, IsBottomDrawerOpen, ActualBottomDrawerOpenMode, isolateModal);
        }

        private static void ConfigureDrawerKeyboardNavigation(
            FrameworkElement? drawer,
            bool isDrawerOpen,
            DrawerHostOpenMode mode,
            bool anyModalOpen)
        {
            if (drawer is null)
                return;

            // Closed panels stay in the visual tree, so their navigation is strictly None
            KeyboardNavigationMode navMode;
            if (!isDrawerOpen)
            {
                navMode = KeyboardNavigationMode.None;
            }
            else if (mode == DrawerHostOpenMode.Modal)
            {
                navMode = KeyboardNavigationMode.Cycle;
            }
            else
            {
                navMode = anyModalOpen ? KeyboardNavigationMode.None : KeyboardNavigationMode.Continue;
            }

            KeyboardNavigation.SetTabNavigation(drawer, navMode);
            KeyboardNavigation.SetControlTabNavigation(drawer, navMode);
            KeyboardNavigation.SetDirectionalNavigation(drawer, navMode);
        }

        private void FocusDrawerContainerOnly(Dock dock)
        {
            if (!IsLoaded)
                return;

            var drawer = GetDrawerElement(dock);
            if (drawer is not null && !drawer.IsKeyboardFocusWithin)
            {
                // Round-21 F21-CMP-09: the focus-in entry paths revalidate with the
                // same visible/enabled/focusable contract as the restore path
                // (FocusRestoreHelper) instead of a bare Focus() on a drawer the
                // view-model may have disabled or hidden while it slid in.
                FocusRestoreHelper.TryRestoreFocus(drawer, this);
            }
        }

        private void CompleteDrawerOpenFocus(Dock dock)
        {
            if (!IsLoaded || !IsDrawerOpen(dock) || GetEffectiveOpenMode(dock) != DrawerHostOpenMode.Modal)
                return;

            var drawer = GetDrawerElement(dock);
            if (drawer is null)
                return;

            // If the user did not click a specific field while it slid in — move focus to the first control
            if (!drawer.IsKeyboardFocusWithin || ReferenceEquals(Keyboard.FocusedElement, drawer))
            {
                // Round-21 F21-CMP-09: revalidate at completion time; a drawer root
                // disabled or hidden while opening must not swallow the focus move.
                if (drawer.IsVisible && drawer.IsEnabled)
                {
                    if (!drawer.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)))
                        FocusRestoreHelper.TryRestoreFocus(drawer, this);
                }
                else
                {
                    FocusRestoreHelper.TryRestoreFocus(drawer, this);
                }
            }
        }

        private void FocusDrawerContainerAndFirstElement(Dock dock)
        {
            if (!IsLoaded)
                return;

            var drawer = GetDrawerElement(dock);
            if (drawer is null)
                return;

            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (!IsDrawerOpen(dock))
                    return;

                if (!drawer.IsKeyboardFocusWithin)
                {
                    // Round-21 F21-CMP-09: revalidate visible/enabled at dispatch
                    // time (see CompleteDrawerOpenFocus).
                    if (drawer.IsVisible && drawer.IsEnabled)
                    {
                        if (!drawer.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)))
                            FocusRestoreHelper.TryRestoreFocus(drawer, this);
                    }
                    else
                    {
                        FocusRestoreHelper.TryRestoreFocus(drawer, this);
                    }
                }
            }));
        }

        private void RestorePreviousFocus()
        {
            if (_restoreFocusElement is null)
                return;

            var targetRef = _restoreFocusElement;
            _restoreFocusElement = null;

            if (targetRef.TryGetTarget(out var element) && element is UIElement)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
                {
                    // Round-20 F20-CMP-04 / F20-A11Y-03: revalidate visible, enabled and
                    // focusable at dispatch time (a DrawerClosed handler may have
                    // disabled, hidden or removed the opener meanwhile) and fall back
                    // to this host instead of stranding keyboard focus on a dead element.
                    if (!IsAnyModalDrawerOpen)
                        FocusRestoreHelper.TryRestoreFocus(element, this);
                }));
            }
        }

        private void BringDrawerToFront(Dock dock)
        {
            var idx = Array.IndexOf(_dockOrder, dock);
            if (idx < 0 || idx == 3)
                return;

            for (var i = idx; i < 3; i++)
                _dockOrder[i] = _dockOrder[i + 1];

            _dockOrder[3] = dock;
            RefreshZIndexes();
        }

        private void RefreshZIndexes()
        {
            for (var i = 0; i < _dockOrder.Length; i++)
            {
                var dock = _dockOrder[i];
                var baseZ = GetEffectiveOpenMode(dock) == DrawerHostOpenMode.Modal
                    ? _modalBaseZIndex
                    : _standardBaseZIndex;

                var zIndex = baseZ + i;
                switch (dock)
                {
                    case Dock.Left:
                        LeftDrawerZIndex = zIndex;
                        break;

                    case Dock.Top:
                        TopDrawerZIndex = zIndex;
                        break;

                    case Dock.Right:
                        RightDrawerZIndex = zIndex;
                        break;

                    case Dock.Bottom:
                        BottomDrawerZIndex = zIndex;
                        break;
                }
            }
        }

        private bool TryGetTopmostOpenDrawer(bool modalOnly, out Dock result)
        {
            for (var i = _dockOrder.Length - 1; i >= 0; i--)
            {
                var candidate = _dockOrder[i];
                if (!IsDrawerOpen(candidate))
                    continue;

                if (modalOnly && GetEffectiveOpenMode(candidate) != DrawerHostOpenMode.Modal)
                    continue;

                result = candidate;
                return true;
            }

            result = default;
            return false;
        }

        #endregion State, Z-Index and focus change handling
    }
}
