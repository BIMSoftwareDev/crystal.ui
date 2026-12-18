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

            base.OnApplyTemplate();
        }

        private static void OnIsOpenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var host = (DialogHost)d;
            VisualStateManager.GoToState(host, host.GetStateName(), host.AreTransitionsEnabled);

            if (host.IsOpen)
            {
                host.HandleOpened();
            }
            else
            {
                host.HandleClosed();
            }
        }

        private void HandleOpened()
        {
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
            OnDialogOpened(openedArgs);
            _attachedDialogOpenedEventHandler?.Invoke(this, openedArgs);
            DialogOpenedCallback?.Invoke(this, openedArgs);
            _asyncShowOpenedEventHandler?.Invoke(this, openedArgs);

            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(FocusPopup));
        }

        private void HandleClosed()
        {
            _isCoverMouseDown = false;
            DetachWindowClosedHook();

            if (_popupContentControl is not null)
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

            object? closeParameter = null;
            if (CurrentSession is { } session)
            {
                if (!session.IsEnded)
                {
                    session.IsEnded = true;
                }

                var closedArgs = new DialogClosedEventArgs(session, DialogClosedEvent, this);
                OnDialogClosed(closedArgs);
                attachedClosedHandler?.Invoke(this, closedArgs);
                DialogClosedCallback?.Invoke(this, closedArgs);
                asyncClosedHandler?.Invoke(this, closedArgs);

                closeParameter = session.CloseParameter;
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
                Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() => elementToRestore.Focus()));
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
            var currentSession = CurrentSession
                ?? throw new InvalidOperationException($"{nameof(DialogHost)} does not have an active session.");

            currentSession.CloseParameter = parameter;
            currentSession.IsEnded = true;

            var closingArgs = new DialogClosingEventArgs(currentSession, DialogClosingEvent, this);
            OnDialogClosing(closingArgs);
            _attachedDialogClosingEventHandler?.Invoke(this, closingArgs);
            DialogClosingCallback?.Invoke(this, closingArgs);
            _asyncShowClosingEventHandler?.Invoke(this, closingArgs);

            if (closingArgs.IsCancelled)
            {
                currentSession.IsEnded = false;
                return;
            }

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
                MoveFocusInto(target);
            }
            else
            {
                target.IsVisibleChanged -= OnPopupTargetIsVisibleChanged;
                target.IsVisibleChanged += OnPopupTargetIsVisibleChanged;
            }
        }

        private void OnPopupTargetIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is UIElement target && e.NewValue is true)
            {
                target.IsVisibleChanged -= OnPopupTargetIsVisibleChanged;
                if (IsOpen)
                {
                    MoveFocusInto(target);
                }
            }
        }

        private static void MoveFocusInto(UIElement target)
        {
            target.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (!target.IsVisible)
                {
                    return;
                }

                if (!target.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)))
                {
                    target.Focus();
                }

                CommandManager.InvalidateRequerySuggested();
            }));
        }

        #endregion Lifecycle & State Transitions
    }
}
