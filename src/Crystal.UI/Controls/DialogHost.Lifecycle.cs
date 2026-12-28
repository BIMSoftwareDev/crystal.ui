using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a host that shows dialogs in a popup layer above its content.</summary>
    public partial class DialogHost : ContentControl
    {
        #region Lifecycle & State Transitions

        /// <summary>Attaches the handlers of the popup, the content cover and the dialog content to the parts of the applied template and starts the transition of the current dialog state.</summary>
        public override void OnApplyTemplate()
        {
            if (_contentCoverGrid is not null)
            {
                _contentCoverGrid.MouseLeftButtonDown -= OnContentCoverMouseLeftButtonDown;
                _contentCoverGrid.MouseLeftButtonUp -= OnContentCoverMouseLeftButtonUp;
            }

            if (_popup is not null)
            {
                _popup.Closed -= OnPopupClosed;
            }

            if (_popupContentControl is not null)
            {
                _popupContentControl.IsVisibleChanged -= OnPopupTargetIsVisibleChanged;
                _popupContentControl.KeyDown -= OnDialogKeyDown;
            }

            _popup = GetTemplateChild(PopupPartName) as Popup;
            _popupContentControl = GetTemplateChild(PopupContentPartName) as ContentControl;
            _contentCoverGrid = GetTemplateChild(ContentCoverGridName) as Grid;

            if (_contentCoverGrid is not null)
            {
                _contentCoverGrid.MouseLeftButtonDown += OnContentCoverMouseLeftButtonDown;
                _contentCoverGrid.MouseLeftButtonUp += OnContentCoverMouseLeftButtonUp;
            }

            if (_popup is not null)
            {
                _popup.Closed += OnPopupClosed;
            }

            if (_popupContentControl is not null)
            {
                _popupContentControl.KeyDown += OnDialogKeyDown;
            }

            VisualStateManager.GoToState(this, GetStateName(), useTransitions: false);

            if (IsOpen)
            {
                // Template reapplied while open (round-15 F15-CMP-17): the pending focus
                // move targeted the old popup parts, so schedule it for the new ones,
                // mirroring HandleOpened.
                Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(FocusPopup));
            }

            base.OnApplyTemplate();
        }

        private static void OnIsOpenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var host = (DialogHost)d;
            if (host._suppressIsOpenCallback)
                return;

            VisualStateManager.GoToState(host, host.GetStateName(), host.AreTransitionsEnabled);

            if (host.IsOpen)
            {
                host.HandleOpened();
            }
            else if (host._isInternalCloseDispatching)
            {
                // Reentrant IsOpen=false while InternalClose is dispatching the closing
                // handlers (round-15 F15-CMP-10): ignore the set (revert under the
                // suppression flag so no new session is created) and let the outer
                // dispatch decide by veto; HandleClosed must not complete the Show
                // task with a parameter from an undecided close.
                System.Diagnostics.Trace.TraceWarning("Crystal.UI: IsOpen=false was set while DialogHost was dispatching DialogClosing; the set is ignored so the veto stays authoritative.");
                host._suppressIsOpenCallback = true;
                try
                {
                    host.SetCurrentValue(IsOpenProperty, BooleanBoxes.TrueBox);
                }
                finally
                {
                    host._suppressIsOpenCallback = false;
                }
            }
            else
            {
                host.HandleClosed();
            }
        }

        // Invokes each opened handler under its own guard: one throwing handler neither
        // skips the remaining handlers nor escapes as an unhandled DP-callback crash.
        // Returns the first failure, already traced.
        private Exception? InvokeOpenedHandlers(DialogOpenedEventArgs openedArgs)
        {
            Exception? failure = null;
            void Guard(Action invoke)
            {
                try
                {
                    invoke();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    failure ??= ex;
                }
            }

            Guard(() => OnDialogOpened(openedArgs));
            Guard(() => _attachedDialogOpenedEventHandler?.Invoke(this, openedArgs));
            Guard(() => DialogOpenedCallback?.Invoke(this, openedArgs));
            Guard(() => _asyncShowOpenedEventHandler?.Invoke(this, openedArgs));
            return failure;
        }

        private void HandleOpened()
        {
            _openGeneration++;
            CurrentSession = new DialogSession(this);

            var window = Window.GetWindow(this);
            AttachWindowClosedHook(window);

            if (!IsRestoreFocusDisabled)
            {
                _restoreFocusDialogClose = window is not null ? FocusManager.GetFocusedElement(window) : null;
                if (_restoreFocusDialogClose is DependencyObject d &&
                    GetRestoreFocusElement(d) is { } focusOverride)
                {
                    _restoreFocusDialogClose = focusOverride;
                }
            }

            var openedArgs = new DialogOpenedEventArgs(CurrentSession, DialogOpenedEvent, this);
            var openedFailure = InvokeOpenedHandlers(openedArgs);
            if (openedFailure is not null)
            {
                // A throwing opened handler must not strand a half-open dialog (round-12
                // F12-CMP-09): fault the Show task with the handler exception, then close
                // through the normal path so session/focus cleanup runs exactly once.
                _dialogTaskCompletionSource?.TrySetException(openedFailure);
                if (IsOpen)
                {
                    SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
                }

                return;
            }

            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(FocusPopup));
        }

        // Round-19 F19-A11Y-03: focus returns only to an element that is still
        // visible, enabled and focusable at dispatch time; a removed, hidden or
        // disabled element falls back to the host instead of a bare Focus() call
        // on a dead element. Round-20 F20-CMP-04 / F20-A11Y-03: the predicate and
        // fallback now live in the shared FocusRestoreHelper, also used by DrawerHost.
        private bool TryRestoreFocus(object elementToRestore)
            => FocusRestoreHelper.TryRestoreFocus(elementToRestore, this);

        private void HandleClosed()
        {
            var openGeneration = _openGeneration;
            _isCoverMouseDown = false;
            DetachWindowClosedHook();

            // Round-20 F20-CMP-10: unsubscribe the target actually subscribed (which
            // may be _popup.Child in a partless template), not only the content part.
            if (_focusPopupTarget is not null)
            {
                DetachFocusPopupTarget(_focusPopupTarget);
            }
            else if (_popupContentControl is not null)
            {
                _popupContentControl.IsVisibleChanged -= OnPopupTargetIsVisibleChanged;
            }

            var asyncClosedHandler = _asyncShowClosedEventHandler;
            var attachedClosedHandler = _attachedDialogClosedEventHandler;

            _asyncShowOpenedEventHandler = null;
            _asyncShowClosingEventHandler = null;
            _asyncShowClosedEventHandler = null;
            _attachedDialogOpenedEventHandler = null;
            _attachedDialogClosingEventHandler = null;
            _attachedDialogClosedEventHandler = null;

            // Each closed handler is isolated (round-13 F13-CMP-02, the F12-CMP-09 residual):
            // a throwing closed handler is traced and cannot strand the session clearing or
            // the Show-task completion below, which run unconditionally in the finally.
            void Guard(Action invoke)
            {
                try
                {
                    invoke();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                }
            }

            object? closeParameter = null;
            try
            {
                if (CurrentSession is { } session)
                {
                    if (!session.IsEnded)
                    {
                        session.IsEnded = true;
                    }

                    var closedArgs = new DialogClosedEventArgs(session, DialogClosedEvent, this);
                    Guard(() => OnDialogClosed(closedArgs));
                    Guard(() => attachedClosedHandler?.Invoke(this, closedArgs));
                    Guard(() => DialogClosedCallback?.Invoke(this, closedArgs));
                    Guard(() => asyncClosedHandler?.Invoke(this, closedArgs));

                    closeParameter = session.CloseParameter;
                }
            }
            finally
            {
                CurrentSession = null;
            }

            // If transitions are disabled or the Popup is already closed — release the content reference immediately
            if (_popup is null || !_popup.IsOpen)
            {
                ReleaseDynamicDialogContent();
            }

            var tcs = _dialogTaskCompletionSource;
            _dialogTaskCompletionSource = null;
            tcs?.TrySetResult(closeParameter);

            var elementToRestore = _restoreFocusDialogClose;
            _restoreFocusDialogClose = null;

            if (!IsRestoreFocusDisabled && elementToRestore is not null)
            {
                // Round-21 F21-ARCH-01: the closed handlers above already ran; one may
                // have reopened a dialog (HandleOpened bumped the generation). The queued
                // restore must then not steal focus out of the new dialog.
                Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
                {
                    if (openGeneration == _openGeneration && !IsOpen)
                    {
                        TryRestoreFocus(elementToRestore);
                    }
                }));
            }

            CommandManager.InvalidateRequerySuggested();
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            if (!IsOpen)
            {
                ReleaseDynamicDialogContent();
            }
        }

        private void ReleaseDynamicDialogContent()
        {
            if (_clearDynamicContentOnPopupClosed)
            {
                _clearDynamicContentOnPopupClosed = false;
                if (BindingOperations.GetBindingExpression(this, DialogContentProperty) is null)
                {
                    DialogContent = null;
                }
            }

            if (_clearCommandDataContextOnPopupClosed && _popupContentControl is not null)
            {
                _clearCommandDataContextOnPopupClosed = false;
                _popupContentControl.ClearValue(DataContextProperty);
            }
        }

        private void AttachWindowClosedHook(Window? window)
        {
            DetachWindowClosedHook();
            if (window is not null)
            {
                _subscribedWindow = window;
                _subscribedWindow.Closed += OnHostWindowClosed;
            }
        }

        private void DetachWindowClosedHook()
        {
            if (_subscribedWindow is not null)
            {
                _subscribedWindow.Closed -= OnHostWindowClosed;
                _subscribedWindow = null;
            }
        }

        private void OnHostWindowClosed(object? sender, EventArgs e)
        {
            DetachWindowClosedHook();
            if (IsOpen)
            {
                if (CurrentSession is { } session)
                {
                    session.IsEnded = true;
                }

                SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
            }
        }

        internal void AssertTargetableContent()
        {
            if (BindingOperations.GetBindingExpression(this, DialogContentProperty) is not null)
            {
                throw new InvalidOperationException(
                    $"Content cannot be passed dynamically when {nameof(DialogContent)} already has an active Binding.");
            }
        }

        internal void InternalClose(object? parameter)
        {
            // Reentrant close while a close is already being dispatched (round-15
            // F15-CMP-10, e.g. a closing handler calling session.Close() to
            // cooperate): the outer dispatch owns the outcome, so this only records
            // the newest result (round-18 F18-CMP-07) instead of closing nested.
            if (_isInternalCloseDispatching)
            {
                // Latest wins (round-18 F18-CMP-07): a handler cooperatively calling
                // session.Close(other) during dispatch handed its result to the
                // awaiter; the cancelled-close cleanup below still clears it if a
                // later handler vetoes. A parameterless cooperative Close(null) has
                // no opinion and keeps the outer result (round-15 contract).
                if (parameter is not null && CurrentSession is { } activeSession)
                    activeSession.CloseParameter = parameter;

                System.Diagnostics.Trace.TraceWarning("Crystal.UI: a reentrant DialogHost close was ignored while DialogClosing was being dispatched.");
                return;
            }

            var currentSession = CurrentSession
                ?? throw new InvalidOperationException($"{nameof(DialogHost)} does not have an active session.");

            currentSession.CloseParameter = parameter;
            // IsEnded stays false while the closing handlers run (F15-CMP-10): a handler
            // must still be able to call session.Close()/UpdateContent() to cooperate,
            // and the session reports ended only once the close is committed below.
            _isInternalCloseDispatching = true;

            var closingArgs = new DialogClosingEventArgs(currentSession, DialogClosingEvent, this);

            // Each handler is isolated (round-12 F12-CMP-09): a throwing closing handler is
            // traced and cannot veto by exception or strand an ended-but-open session; the
            // remaining handlers still run, and an explicit IsCancelled from any of them
            // still keeps the dialog open.
            void Guard(Action invoke)
            {
                try
                {
                    invoke();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                }
            }

            try
            {
                Guard(() => OnDialogClosing(closingArgs));
                Guard(() => _attachedDialogClosingEventHandler?.Invoke(this, closingArgs));
                Guard(() => DialogClosingCallback?.Invoke(this, closingArgs));
                Guard(() => _asyncShowClosingEventHandler?.Invoke(this, closingArgs));
            }
            finally
            {
                _isInternalCloseDispatching = false;
            }

            if (closingArgs.IsCancelled)
            {
                // The pending parameter belonged to this cancelled close only (round-14
                // F14-CMP-02): clear it so a later close that bypasses InternalClose
                // (IsOpen=false, host window closed) cannot complete the Show task with
                // a result from a close that never happened. IsEnded was never set.
                currentSession.CloseParameter = null;
                return;
            }

            // The close is committed: only now does the session report ended.
            currentSession.IsEnded = true;
            SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
        }

        internal void FocusPopup()
        {
            if (!IsOpen)
            {
                return;
            }

            var target = _popupContentControl as UIElement ?? _popup?.Child;
            if (target is null)
            {
                return;
            }

            CommandManager.InvalidateRequerySuggested();

            if (target.IsVisible)
            {
                if (_focusPopupTarget is not null && !ReferenceEquals(_focusPopupTarget, target))
                {
                    DetachFocusPopupTarget(_focusPopupTarget);
                }

                MoveFocusInto(target);
            }
            else
            {
                // Round-20 F20-CMP-10: remember the subscribed target so HandleClosed
                // unsubscribes exactly it; a _popup.Child target (partless template)
                // is not covered by the _popupContentControl unsubscribe.
                if (_focusPopupTarget is not null && !ReferenceEquals(_focusPopupTarget, target))
                {
                    DetachFocusPopupTarget(_focusPopupTarget);
                }

                _focusPopupTarget = target;
                target.IsVisibleChanged -= OnPopupTargetIsVisibleChanged;
                target.IsVisibleChanged += OnPopupTargetIsVisibleChanged;
            }
        }

        private void DetachFocusPopupTarget(UIElement target)
        {
            target.IsVisibleChanged -= OnPopupTargetIsVisibleChanged;

            if (ReferenceEquals(_focusPopupTarget, target))
            {
                _focusPopupTarget = null;
            }
        }

        private void OnPopupTargetIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // Round-20 F20-CMP-10: stay subscribed until focus actually lands. The
            // Input-priority recheck in MoveFocusInto can still find the target
            // invisible; unsubscribing here (the old flow) lost focus for the whole
            // dialog lifetime after a visible->collapsed->visible toggle.
            if (sender is UIElement target && e.NewValue is true && IsOpen)
            {
                MoveFocusInto(target);
            }
        }

        private void MoveFocusInto(UIElement target)
        {
            target.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (!IsOpen)
                {
                    DetachFocusPopupTarget(target);
                    return;
                }

                if (!target.IsVisible)
                {
                    return;
                }

                var moved = target.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)) || target.Focus();
                if (moved)
                {
                    DetachFocusPopupTarget(target);
                }

                CommandManager.InvalidateRequerySuggested();
            }));
        }

        #endregion Lifecycle & State Transitions
    }
}
