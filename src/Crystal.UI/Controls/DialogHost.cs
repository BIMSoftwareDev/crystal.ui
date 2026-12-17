using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public enum DialogHostOpenDialogCommandDataContextSource
    {
        SenderElement,
        DialogHostInstance,
        None
    }

    [TemplatePart(Name = PopupPartName, Type = typeof(Popup))]
    [TemplatePart(Name = PopupContentPartName, Type = typeof(ContentControl))]
    [TemplatePart(Name = ContentCoverGridName, Type = typeof(Grid))]
    [TemplateVisualState(GroupName = PopupStatesGroupName, Name = OpenStateName)]
    [TemplateVisualState(GroupName = PopupStatesGroupName, Name = ClosedStateName)]
    public partial class DialogHost : ContentControl
    {
        public const string DefaultIdentifier = "MainDialogHost";
        public const string PopupStatesGroupName = "PopupStates";
        public const string PopupPartName = "PART_Popup";
        public const string PopupContentPartName = "PART_PopupContentElement";
        public const string ContentCoverGridName = "PART_ContentCoverGrid";
        public const string OpenStateName = "Open";
        public const string ClosedStateName = "Closed";

        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private static readonly object _loadedInstancesLock = new();
        private static readonly HashSet<WeakReference<DialogHost>> _loadedInstances = [];

        private Popup? _popup;
        private ContentControl? _popupContentControl;
        private Grid? _contentCoverGrid;
        private Window? _subscribedWindow;

        private TaskCompletionSource<object?>? _dialogTaskCompletionSource;
        private DialogOpenedEventHandler? _asyncShowOpenedEventHandler;
        private DialogClosingEventHandler? _asyncShowClosingEventHandler;
        private DialogClosedEventHandler? _asyncShowClosedEventHandler;

        private DialogOpenedEventHandler? _attachedDialogOpenedEventHandler;
        private DialogClosingEventHandler? _attachedDialogClosingEventHandler;
        private DialogClosedEventHandler? _attachedDialogClosedEventHandler;

        private IInputElement? _restoreFocusDialogClose;
        private bool _clearDynamicContentOnPopupClosed;
        private bool _clearCommandDataContextOnPopupClosed;
        private bool _isCoverMouseDown;

        public static readonly RoutedCommand OpenDialogCommand = new(nameof(OpenDialogCommand), typeof(DialogHost));
        public static readonly RoutedCommand CloseDialogCommand = new(nameof(CloseDialogCommand), typeof(DialogHost));

        static DialogHost()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DialogHost),
                new FrameworkPropertyMetadata(typeof(DialogHost)));

            CommandManager.RegisterClassCommandBinding(
                typeof(DialogHost),
                new CommandBinding(OpenDialogCommand, OnOpenDialogExecuted));

            CommandManager.RegisterClassCommandBinding(
                typeof(DialogHost),
                new CommandBinding(CloseDialogCommand, OnCloseDialogExecuted, OnCloseDialogCanExecute));
        }

        public DialogHost()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }


        #region Events & Attached Callbacks

        public static readonly RoutedEvent DialogOpenedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogOpened),
                RoutingStrategy.Bubble,
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost));

        public event DialogOpenedEventHandler DialogOpened
        {
            add => AddHandler(DialogOpenedEvent, value);
            remove => RemoveHandler(DialogOpenedEvent, value);
        }

        public static readonly DependencyProperty DialogOpenedAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogOpenedAttached",
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetDialogOpenedAttached(DependencyObject element, DialogOpenedEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogOpenedAttachedProperty, value);
        }

        public static DialogOpenedEventHandler? GetDialogOpenedAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogOpenedEventHandler?)element.GetValue(DialogOpenedAttachedProperty);
        }

        public static readonly DependencyProperty DialogOpenedCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogOpenedCallback),
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DialogOpenedEventHandler? DialogOpenedCallback
        {
            get => (DialogOpenedEventHandler?)GetValue(DialogOpenedCallbackProperty);
            set => SetValue(DialogOpenedCallbackProperty, value);
        }

        protected virtual void OnDialogOpened(DialogOpenedEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DialogClosingEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogClosing),
                RoutingStrategy.Bubble,
                typeof(DialogClosingEventHandler),
                typeof(DialogHost));

        public event DialogClosingEventHandler DialogClosing
        {
            add => AddHandler(DialogClosingEvent, value);
            remove => RemoveHandler(DialogClosingEvent, value);
        }

        public static readonly DependencyProperty DialogClosingAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogClosingAttached",
                typeof(DialogClosingEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetDialogClosingAttached(DependencyObject element, DialogClosingEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogClosingAttachedProperty, value);
        }

        public static DialogClosingEventHandler? GetDialogClosingAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogClosingEventHandler?)element.GetValue(DialogClosingAttachedProperty);
        }

        public static readonly DependencyProperty DialogClosingCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogClosingCallback),
                typeof(DialogClosingEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DialogClosingEventHandler? DialogClosingCallback
        {
            get => (DialogClosingEventHandler?)GetValue(DialogClosingCallbackProperty);
            set => SetValue(DialogClosingCallbackProperty, value);
        }

        protected virtual void OnDialogClosing(DialogClosingEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DialogClosedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogClosed),
                RoutingStrategy.Bubble,
                typeof(DialogClosedEventHandler),
                typeof(DialogHost));

        public event DialogClosedEventHandler DialogClosed
        {
            add => AddHandler(DialogClosedEvent, value);
            remove => RemoveHandler(DialogClosedEvent, value);
        }

        public static readonly DependencyProperty DialogClosedAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogClosedAttached",
                typeof(DialogClosedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetDialogClosedAttached(DependencyObject element, DialogClosedEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogClosedAttachedProperty, value);
        }

        public static DialogClosedEventHandler? GetDialogClosedAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogClosedEventHandler?)element.GetValue(DialogClosedAttachedProperty);
        }

        public static readonly DependencyProperty DialogClosedCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogClosedCallback),
                typeof(DialogClosedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DialogClosedEventHandler? DialogClosedCallback
        {
            get => (DialogClosedEventHandler?)GetValue(DialogClosedCallbackProperty);
            set => SetValue(DialogClosedCallbackProperty, value);
        }

        protected virtual void OnDialogClosed(DialogClosedEventArgs eventArgs) => RaiseEvent(eventArgs);

        #endregion Events & Attached Callbacks


        #region Lifecycle & State Transitions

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

            // Если переходы отключены или Popup уже закрыт — освобождаем ссылку на контент сразу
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