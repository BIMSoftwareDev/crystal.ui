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
    public class DialogHost : ContentControl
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

        #region Dependency Properties

        public static readonly DependencyProperty IdentifierProperty =
            DependencyProperty.Register(
                nameof(Identifier),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? Identifier
        {
            get => GetValue(IdentifierProperty);
            set => SetValue(IdentifierProperty, value);
        }

        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(
                nameof(IsOpen),
                typeof(bool),
                typeof(DialogHost),
                new FrameworkPropertyMetadata(
                    BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsOpenPropertyChanged));

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(PlacementMode),
                typeof(DialogHost),
                new PropertyMetadata(PlacementMode.Center));

        public PlacementMode Placement
        {
            get => (PlacementMode)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(DialogHost),
                new PropertyMetadata(default(CornerRadius)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DialogContentProperty =
            DependencyProperty.Register(
                nameof(DialogContent),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? DialogContent
        {
            get => GetValue(DialogContentProperty);
            set => SetValue(DialogContentProperty, value);
        }

        public static readonly DependencyProperty DialogContentUniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(DialogContentUniformCornerRadius),
                typeof(double),
                typeof(DialogHost),
                new PropertyMetadata(12.0));

        public double DialogContentUniformCornerRadius
        {
            get => (double)GetValue(DialogContentUniformCornerRadiusProperty);
            set => SetValue(DialogContentUniformCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DialogContentTemplateProperty =
            DependencyProperty.Register(
                nameof(DialogContentTemplate),
                typeof(DataTemplate),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DataTemplate? DialogContentTemplate
        {
            get => (DataTemplate?)GetValue(DialogContentTemplateProperty);
            set => SetValue(DialogContentTemplateProperty, value);
        }

        public static readonly DependencyProperty DialogContentTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(DialogContentTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DataTemplateSelector? DialogContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(DialogContentTemplateSelectorProperty);
            set => SetValue(DialogContentTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty DialogContentStringFormatProperty =
            DependencyProperty.Register(
                nameof(DialogContentStringFormat),
                typeof(string),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public string? DialogContentStringFormat
        {
            get => (string?)GetValue(DialogContentStringFormatProperty);
            set => SetValue(DialogContentStringFormatProperty, value);
        }

        public static readonly DependencyProperty DialogMarginProperty =
            DependencyProperty.Register(
                nameof(DialogMargin),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(16d)));

        public Thickness DialogMargin
        {
            get => (Thickness)GetValue(DialogMarginProperty);
            set => SetValue(DialogMarginProperty, value);
        }

        public static readonly DependencyProperty DialogPaddingProperty =
            DependencyProperty.Register(
                nameof(DialogPadding),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(0.0)));

        public Thickness DialogPadding
        {
            get => (Thickness)GetValue(DialogPaddingProperty);
            set => SetValue(DialogPaddingProperty, value);
        }

        public static readonly DependencyProperty OpenDialogCommandDataContextSourceProperty =
            DependencyProperty.Register(
                nameof(OpenDialogCommandDataContextSource),
                typeof(DialogHostOpenDialogCommandDataContextSource),
                typeof(DialogHost),
                new PropertyMetadata(DialogHostOpenDialogCommandDataContextSource.SenderElement));

        public DialogHostOpenDialogCommandDataContextSource OpenDialogCommandDataContextSource
        {
            get => (DialogHostOpenDialogCommandDataContextSource)GetValue(OpenDialogCommandDataContextSourceProperty);
            set => SetValue(OpenDialogCommandDataContextSourceProperty, value);
        }

        public static readonly DependencyProperty CloseOnClickAwayProperty =
            DependencyProperty.Register(
                nameof(CloseOnClickAway),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool CloseOnClickAway
        {
            get => (bool)GetValue(CloseOnClickAwayProperty);
            set => SetValue(CloseOnClickAwayProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseOnClickAwayParameterProperty =
            DependencyProperty.Register(
                nameof(CloseOnClickAwayParameter),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? CloseOnClickAwayParameter
        {
            get => GetValue(CloseOnClickAwayParameterProperty);
            set => SetValue(CloseOnClickAwayParameterProperty, value);
        }

        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseOnEscapeParameterProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscapeParameter),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? CloseOnEscapeParameter
        {
            get => GetValue(CloseOnEscapeParameterProperty);
            set => SetValue(CloseOnEscapeParameterProperty, value);
        }

        public static readonly DependencyProperty AreTransitionsEnabledProperty =
            DependencyProperty.Register(
                nameof(AreTransitionsEnabled),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool AreTransitionsEnabled
        {
            get => (bool)GetValue(AreTransitionsEnabledProperty);
            set => SetValue(AreTransitionsEnabledProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty PopupStyleProperty =
            DependencyProperty.Register(
                nameof(PopupStyle),
                typeof(Style),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Style? PopupStyle
        {
            get => (Style?)GetValue(PopupStyleProperty);
            set => SetValue(PopupStyleProperty, value);
        }

        public static readonly DependencyProperty OverlayBackgroundProperty =
            DependencyProperty.Register(
                nameof(OverlayBackground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(Brushes.Black));

        public Brush? OverlayBackground
        {
            get => (Brush?)GetValue(OverlayBackgroundProperty);
            set => SetValue(OverlayBackgroundProperty, value);
        }

        public static readonly DependencyProperty OverlayOpacityProperty =
            DependencyProperty.Register(
                nameof(OverlayOpacity),
                typeof(double),
                typeof(DialogHost),
                new PropertyMetadata(0.5));

        public double OverlayOpacity
        {
            get => (double)GetValue(OverlayOpacityProperty);
            set => SetValue(OverlayOpacityProperty, value);
        }

        public static readonly DependencyProperty DialogBackgroundProperty =
            DependencyProperty.Register(
                nameof(DialogBackground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Brush? DialogBackground
        {
            get => (Brush?)GetValue(DialogBackgroundProperty);
            set => SetValue(DialogBackgroundProperty, value);
        }

        public static readonly DependencyProperty DialogForegroundProperty =
            DependencyProperty.Register(
                nameof(DialogForeground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Brush? DialogForeground
        {
            get => (Brush?)GetValue(DialogForegroundProperty);
            set => SetValue(DialogForegroundProperty, value);
        }

        public static readonly DependencyProperty DialogBorderBrushProperty =
            DependencyProperty.Register(
                nameof(DialogBorderBrush),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Brush? DialogBorderBrush
        {
            get => (Brush?)GetValue(DialogBorderBrushProperty);
            set => SetValue(DialogBorderBrushProperty, value);
        }

        public static readonly DependencyProperty DialogBorderThicknessProperty =
            DependencyProperty.Register(
                nameof(DialogBorderThickness),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(1.0)));

        public Thickness DialogBorderThickness
        {
            get => (Thickness)GetValue(DialogBorderThicknessProperty);
            set => SetValue(DialogBorderThicknessProperty, value);
        }

        public DialogSession? CurrentSession { get; private set; }

        #endregion Dependency Properties

        #region RestoreFocus

        public static readonly DependencyProperty RestoreFocusElementProperty =
            DependencyProperty.RegisterAttached(
                "RestoreFocusElement",
                typeof(IInputElement),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetRestoreFocusElement(DependencyObject element, IInputElement? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RestoreFocusElementProperty, value);
        }

        public static IInputElement? GetRestoreFocusElement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (IInputElement?)element.GetValue(RestoreFocusElementProperty);
        }

        public static readonly DependencyProperty IsRestoreFocusDisabledProperty =
            DependencyProperty.Register(
                nameof(IsRestoreFocusDisabled),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool IsRestoreFocusDisabled
        {
            get => (bool)GetValue(IsRestoreFocusDisabledProperty);
            set => SetValue(IsRestoreFocusDisabledProperty, BooleanBoxes.Box(value));
        }

        #endregion RestoreFocus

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

        #region Static Show / Close API

        public static Task<object?> Show(object content)
            => Show(content, null, null, null, null, CancellationToken.None);

        public static Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler)
            => Show(content, null, openedEventHandler, null, null, CancellationToken.None);

        public static Task<object?> Show(object content, DialogClosingEventHandler? closingEventHandler)
            => Show(content, null, null, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler, closedEventHandler, CancellationToken.None);

        public static Task<object?> Show(object content, object? dialogIdentifier)
            => Show(content, dialogIdentifier, null, null, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, null, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, dialogIdentifier, null, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler,
            CancellationToken cancellationToken = default)
        {
            if (content is null) throw new ArgumentNullException(nameof(content));

            var host = GetInstance(dialogIdentifier);
            if (host.CheckAccess())
            {
                return host.ShowInternalAsync(content, openedEventHandler, closingEventHandler, closedEventHandler, cancellationToken);
            }

            return host.Dispatcher
                .InvokeAsync(() => host.ShowInternalAsync(content, openedEventHandler, closingEventHandler, closedEventHandler, cancellationToken))
                .Task
                .Unwrap();
        }

        public static void Close(object? dialogIdentifier)
            => Close(dialogIdentifier, null);

        public static void Close(object? dialogIdentifier, object? parameter)
        {
            var host = GetInstance(dialogIdentifier);
            if (!host.CheckAccess())
            {
                host.Dispatcher.Invoke(() => CloseOnDispatcher(host, parameter));
                return;
            }

            CloseOnDispatcher(host, parameter);
        }

        private static void CloseOnDispatcher(DialogHost host, object? parameter)
        {
            if (host.CurrentSession is { IsEnded: false } currentSession)
            {
                currentSession.Close(parameter);
                return;
            }

            throw new InvalidOperationException("DialogHost is not open.");
        }

        public static DialogSession? GetDialogSession(object? dialogIdentifier)
        {
            var host = GetInstance(dialogIdentifier);
            return host.CheckAccess()
                ? host.CurrentSession
                : host.Dispatcher.Invoke(() => host.CurrentSession);
        }

        public static bool IsDialogOpen(object? dialogIdentifier)
            => GetDialogSession(dialogIdentifier)?.IsEnded == false;

        private static DialogHost GetInstance(object? dialogIdentifier)
        {
            List<DialogHost> aliveHosts;
            lock (_loadedInstancesLock)
            {
                if (_loadedInstances.Count == 0)
                {
                    throw new InvalidOperationException("No loaded DialogHost instances.");
                }

                aliveHosts = new List<DialogHost>(_loadedInstances.Count);
                _loadedInstances.RemoveWhere(weakRef =>
                {
                    if (weakRef.TryGetTarget(out var target))
                    {
                        aliveHosts.Add(target);
                        return false;
                    }

                    return true;
                });
            }

            if (aliveHosts.Count == 0)
            {
                throw new InvalidOperationException("No loaded DialogHost instances.");
            }

            var exactMatches = MatchHosts(aliveHosts, dialogIdentifier);

            // Если вызван Show без идентификатора, а единственный/главный хост помечен DefaultIdentifier — поддерживаем и его
            if (exactMatches.Count == 0 && dialogIdentifier is null)
            {
                exactMatches = MatchHosts(aliveHosts, DefaultIdentifier);
                if (exactMatches.Count == 0 && aliveHosts.Count == 1)
                {
                    return aliveHosts[0];
                }
            }

            if (exactMatches.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No loaded DialogHost has an {nameof(Identifier)} matching '{dialogIdentifier}'.");
            }

            if (exactMatches.Count > 1)
            {
                throw new InvalidOperationException(
                    "Multiple viable DialogHosts found. Specify a unique Identifier on each DialogHost.");
            }

            return exactMatches[0];
        }

        private static List<DialogHost> MatchHosts(List<DialogHost> hosts, object? expectedIdentifier)
        {
            var matches = new List<DialogHost>(1);
            foreach (var host in hosts)
            {
                var actualIdentifier = host.CheckAccess()
                    ? host.Identifier
                    : host.Dispatcher.Invoke(() => host.Identifier);

                if (Equals(expectedIdentifier, actualIdentifier))
                {
                    matches.Add(host);
                }
            }

            return matches;
        }

        internal async Task<object?> ShowInternalAsync(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler,
            CancellationToken cancellationToken)
        {
            if (IsOpen)
            {
                throw new InvalidOperationException("DialogHost is already open.");
            }

            cancellationToken.ThrowIfCancellationRequested();
            AssertTargetableContent();

            var tcs = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
            _dialogTaskCompletionSource = tcs;

            DialogContent = content;
            _clearDynamicContentOnPopupClosed = true;

            _asyncShowOpenedEventHandler = openedEventHandler;
            _asyncShowClosingEventHandler = closingEventHandler;
            _asyncShowClosedEventHandler = closedEventHandler;

            SetCurrentValue(IsOpenProperty, BooleanBoxes.TrueBox);

            using (cancellationToken.Register(
                       state =>
                       {
                           var owner = (DialogHost)state!;
                           owner.Dispatcher.BeginInvoke(new Action(() =>
                           {
                               if (ReferenceEquals(owner._dialogTaskCompletionSource, tcs) && owner.IsOpen)
                               {
                                   owner.SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
                                   tcs.TrySetCanceled(cancellationToken);
                               }
                           }));
                       },
                       this))
            {
                return await tcs.Task.ConfigureAwait(true);
            }
        }

        #endregion Static Show / Close API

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

        #region Input & Commands

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            TryHandleEscapeKey(e);
        }

        private void OnDialogKeyDown(object sender, KeyEventArgs e)
            => TryHandleEscapeKey(e);

        private void TryHandleEscapeKey(KeyEventArgs e)
        {
            if (!e.Handled &&
                e.Key == Key.Escape &&
                CloseOnEscape &&
                CurrentSession is { IsEnded: false })
            {
                InternalClose(CloseOnEscapeParameter);
                e.Handled = true;
            }
        }

        private void OnContentCoverMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isCoverMouseDown = true;
        }

        private void OnContentCoverMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var wasMouseDownOnCover = _isCoverMouseDown;
            _isCoverMouseDown = false;

            if (wasMouseDownOnCover && CloseOnClickAway && CurrentSession is { IsEnded: false })
            {
                InternalClose(CloseOnClickAwayParameter);
                e.Handled = true;
            }
        }

        private static void OnOpenDialogExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled || sender is not DialogHost host)
            {
                return;
            }

            if (e.OriginalSource is DependencyObject sourceObj)
            {
                host._attachedDialogOpenedEventHandler = GetDialogOpenedAttached(sourceObj);
                host._attachedDialogClosingEventHandler = GetDialogClosingAttached(sourceObj);
                host._attachedDialogClosedEventHandler = GetDialogClosedAttached(sourceObj);
            }

            if (e.Parameter is not null)
            {
                host.AssertTargetableContent();

                if (host._popupContentControl is not null)
                {
                    host._popupContentControl.DataContext = host.OpenDialogCommandDataContextSource switch
                    {
                        DialogHostOpenDialogCommandDataContextSource.SenderElement =>
                            (e.OriginalSource as FrameworkElement)?.DataContext ??
                            (e.OriginalSource as FrameworkContentElement)?.DataContext,
                        DialogHostOpenDialogCommandDataContextSource.DialogHostInstance => host.DataContext,
                        DialogHostOpenDialogCommandDataContextSource.None => null,
                        _ => throw new ArgumentOutOfRangeException()
                    };
                    host._clearCommandDataContextOnPopupClosed = true;
                }

                host.DialogContent = e.Parameter;
                host._clearDynamicContentOnPopupClosed = true;
            }

            host.SetCurrentValue(IsOpenProperty, BooleanBoxes.TrueBox);
            e.Handled = true;
        }

        private static void OnCloseDialogCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is DialogHost { CurrentSession.IsEnded: false };
            e.Handled = true;
        }

        private static void OnCloseDialogExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled || sender is not DialogHost { CurrentSession.IsEnded: false } host)
            {
                return;
            }

            host.InternalClose(e.Parameter);
            e.Handled = true;
        }

        protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
        {
            if (Window.GetWindow(this) is { IsActive: false } window &&
                window.OwnedWindows.OfType<Window>().All(x => !x.IsActive))
            {
                window.Activate();
            }

            base.OnPreviewMouseDown(e);
        }

        private string GetStateName() => IsOpen ? OpenStateName : ClosedStateName;

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            lock (_loadedInstancesLock)
            {
                var alreadyRegistered = false;
                _loadedInstances.RemoveWhere(weakRef =>
                {
                    if (!weakRef.TryGetTarget(out var target))
                    {
                        return true;
                    }

                    if (ReferenceEquals(target, this))
                    {
                        alreadyRegistered = true;
                    }

                    return false;
                });

                if (!alreadyRegistered)
                {
                    _loadedInstances.Add(new WeakReference<DialogHost>(this));
                }
            }

            if (IsOpen && _popup is { IsOpen: false } popup)
            {
                popup.IsOpen = true;
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            lock (_loadedInstancesLock)
            {
                _loadedInstances.RemoveWhere(weakRef =>
                    !weakRef.TryGetTarget(out var target) || ReferenceEquals(target, this));
            }
        }

        #endregion Input & Commands
    }
}