using System.Collections;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shell;
using System.Windows.Threading;
using System.Windows.Automation;
using System.Windows.Controls.Primitives;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Crystal styled window: a <c>Window</c> with its own chrome, an overlay layer for dialogs, drawers and
    /// banner messages, and a queue of snackbar messages.
    /// </summary>
    [TemplatePart(Name = _partSnackbar, Type = typeof(Snackbar))]
    [TemplatePart(Name = _partBanner, Type = typeof(Banner))]
    [TemplatePart(Name = _partDialogHost, Type = typeof(DialogHost))]
    [TemplatePart(Name = _partPinButton, Type = typeof(ToggleButton))]
    public partial class CrystalWindow : Window, IModalHost
    {
        private const string _partSnackbar = "PART_Snackbar";
        private const string _partBanner = "PART_Banner";
        private const string _partDialogHost = "PART_DialogHost";
        private const string _partPinButton = "PinButton";
        private const double _defaultResizeBorder = 8d;

        private readonly SnackbarMessageQueue _snackbarQueue = new();
        private Snackbar? _snackbar;
        private Banner? _banner;
        private ToggleButton? _pinButton;
        private Action? _bannerClosedCallback;
        private int _modalDepth;
        private volatile bool _isClosed;

        static CrystalWindow()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalWindow),
                new FrameworkPropertyMetadata(typeof(CrystalWindow)));
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalWindow</c> class: centres the window, replaces the system
        /// chrome with the Crystal one and creates the default commands, drawer host, dialog hosts and dialog identifier.
        /// </summary>
        public CrystalWindow()
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            SetCurrentValue(WindowChrome.WindowChromeProperty, new WindowChrome
            {
                CaptionHeight = HeaderHeight,
                CornerRadius = default,
                GlassFrameThickness = new Thickness(0),
                ResizeBorderThickness = GetResizeBorderThickness(ResizeMode),
                UseAeroCaptionButtons = false
            });

            SetCurrentValue(LeftCommandsProperty, new CrystalWindowCommands());
            SetCurrentValue(RightCommandsProperty, new CrystalWindowCommands());
            SetCurrentValue(InnerDrawerHostProperty, new DrawerHost());
            SetCurrentValue(DialogHostsProperty, new DialogHosts());
            SetCurrentValue(DialogIdentifierProperty, Guid.NewGuid().ToString("N"));

            CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, (_, _) => OnCloseCommand()));
            CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, (_, _) => SystemCommands.MinimizeWindow(this), CanMinimize));
            CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, (_, _) => SystemCommands.MaximizeWindow(this), CanResize));
            CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand, (_, _) => SystemCommands.RestoreWindow(this), CanResize));
        }

        /// <summary>Attaches the snackbar and banner template parts to the window state and re-applies the window chrome.</summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _snackbar = AttachSnackbar(_snackbar);
            _banner = AttachBanner(_banner);
            AttachPinButton();

            SyncWindowChrome();
        }

        private void AttachPinButton()
        {
            if (_pinButton is not null)
            {
                _pinButton.Checked -= OnPinToggleChecked;
                _pinButton.Unchecked -= OnPinToggleUnchecked;
                _pinButton = null;
            }

            _pinButton = GetTemplateChild(_partPinButton) as ToggleButton;
            if (_pinButton is not null)
            {
                _pinButton.Checked += OnPinToggleChecked;
                _pinButton.Unchecked += OnPinToggleUnchecked;
                ApplyPinAutomationName();
            }
        }

        // The pin name is stable across topmost states (Window.PinName, round-14
        // F13-UXW-06); re-reading CrystalStrings here (template apply + every toggle)
        // still picks up a runtime culture switch at the next toggle (round-11 F11-I18N-01).
        private void ApplyPinAutomationName()
        {
            if (_pinButton is null)
            {
                return;
            }

            AutomationProperties.SetName(_pinButton, CrystalStrings.WindowPinName);

            // No local ToolTip write (round-12 F12-CMP-12): the style trigger owns the
            // tooltip, so a template re-apply refreshes it instead of a stale local value
            // from a previous culture winning forever.
        }

        private void OnPinToggleChecked(object sender, RoutedEventArgs e) => ApplyPinAutomationName();

        private void OnPinToggleUnchecked(object sender, RoutedEventArgs e) => ApplyPinAutomationName();

        /// <summary>Re-applies the window chrome when the <c>ResizeMode</c> changes.</summary>
        /// <param name="e">The event data of the property change.</param>
        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == ResizeModeProperty)
                SyncWindowChrome();

            // Re-read the pin name on the Topmost flip itself (round-12 F12-CMP-12): the
            // pin/unpin wording follows the flip immediately, culture-fresh, instead of
            // waiting for the next toggle or template apply.
            if (e.Property == TopmostProperty)
                ApplyPinAutomationName();
        }

        /// <summary>Detaches the template parts, ends any modal state, disposes the snackbar queue and clears the pending banner callback.</summary>
        /// <param name="e">The event data of the close event.</param>
        protected override void OnClosed(EventArgs e)
        {
            _isClosed = true;
            _bannerClosedCallback = null;

            if (_banner is not null)
            {
                _banner.Closed -= OnPartBannerClosed;
                _banner = null;
            }

            if (_pinButton is not null)
            {
                _pinButton.Checked -= OnPinToggleChecked;
                _pinButton.Unchecked -= OnPinToggleUnchecked;
                _pinButton = null;
            }

            if (_snackbar is not null)
            {
                _snackbar.MessageQueue = null;
                _snackbar = null;
            }

            if (_modalDepth > 0)
            {
                _modalDepth = 0;
                SetValue(_isModalActivePropertyKey, BooleanBoxes.FalseBox);
            }

            _snackbarQueue.Dispose();

            base.OnClosed(e);
        }

        /// <summary>Closes the window; called by the close command of the title bar.</summary>
        protected virtual void OnCloseCommand() => SystemCommands.CloseWindow(this);

        private void CanMinimize(object sender, CanExecuteRoutedEventArgs e)
            => e.CanExecute = ResizeMode != ResizeMode.NoResize;

        private void CanResize(object sender, CanExecuteRoutedEventArgs e)
            => e.CanExecute = ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip;

        #region Modal

        private static readonly DependencyPropertyKey _isModalActivePropertyKey
            = DependencyProperty.RegisterReadOnly(
                nameof(IsModalActive),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read-only <c>IsModalActive</c> dependency property.</summary>
        public static readonly DependencyProperty IsModalActiveProperty = _isModalActivePropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether a modal dialog is currently open over this window.</summary>
        public bool IsModalActive => (bool)GetValue(IsModalActiveProperty);

        /// <summary>Enters the modal state of the window, counting nested calls, and returns a scope that leaves it again when disposed.</summary>
        public IDisposable EnterModal()
        {
            VerifyAccess();

            if (_modalDepth++ == 0)
                SetValue(_isModalActivePropertyKey, BooleanBoxes.TrueBox);

            return new ModalScope(this);
        }

        private void ExitModal()
        {
            if (_isClosed)
                return;

            if (Dispatcher.CheckAccess())
            {
                ExitModalCore();
            }
            else if (!Dispatcher.HasShutdownStarted && !Dispatcher.HasShutdownFinished)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(ExitModalCore));
            }
        }

        private void ExitModalCore()
        {
            if (!_isClosed && _modalDepth > 0 && --_modalDepth == 0)
                SetValue(_isModalActivePropertyKey, BooleanBoxes.FalseBox);
        }

        private sealed class ModalScope(CrystalWindow owner) : IDisposable
        {
            private CrystalWindow? _owner = owner;

            /// <summary>Leaves the modal state of the owning window, a single time.</summary>
            public void Dispose()
            {
                Interlocked.Exchange(ref _owner, null)?.ExitModal();
            }
        }

        /// <summary>Shows the given window as a modal dialog owned by this window and returns the dialog result.</summary>
        /// <param name="nestedWindow">The window shown as a modal dialog owned by this window.</param>
        public bool? ShowNestedWindow(Window nestedWindow) => CrystalDialogs.ShowModal(nestedWindow, this);

        #endregion Modal

        #region Snackbar

        /// <summary>Gets the queue of snackbar messages shown in this window.</summary>
        public SnackbarMessageQueue SnackbarQueue => _snackbarQueue;

        /// <summary>Enqueues a snackbar message of the given kind, configured by the given callback; does nothing once the window is closed.</summary>
        /// <param name="message">The message shown in the snackbar.</param>
        /// <param name="kind">The kind of snackbar.</param>
        /// <param name="configure">The callback that configures the snackbar options, or null for the defaults.</param>
        public void ShowSnackbar(
            object message,
            SnackbarKind kind = SnackbarKind.Default,
            Action<SnackbarOptions>? configure = null)
        {
            if (message is null)
                throw new ArgumentNullException(nameof(message));
            if (_isClosed)
                return;

            _snackbarQueue.Enqueue(message, kind, configure);
        }

        /// <summary>Dismisses the snackbar that is currently shown.</summary>
        public void DismissCurrentSnackbar()
        {
            if (!_isClosed)
                _snackbarQueue.DismissCurrent();
        }

        /// <summary>Dismisses every queued snackbar at once.</summary>
        public void CloseAllSnackbars()
        {
            if (!_isClosed)
                _snackbarQueue.Clear();
        }

        private Snackbar? AttachSnackbar(Snackbar? previous)
        {
            if (previous is not null)
                previous.MessageQueue = null;

            if (GetTemplateChild(_partSnackbar) is not Snackbar snackbar)
                return null;

            snackbar.MessageQueue = _snackbarQueue;
            return snackbar;
        }

        #endregion Snackbar

        #region Banner

        /// <summary>Shows a banner with the given content, colour and options; a <c>null</c> content is rejected.</summary>
        /// <param name="content">The content shown in the banner.</param>
        /// <param name="color">The colour variant of the banner.</param>
        /// <param name="configure">The callback that configures the banner options, or null for the defaults.</param>
        public void ShowBanner(
            object content,
            BannerColor color = BannerColor.Info,
            Action<CrystalWindowBannerOptions>? configure = null)
        {
            if (content is null)
                throw new ArgumentNullException(nameof(content));

            ShowBannerCore(header: null, content, color, configure);
        }

        /// <summary>Shows a banner with the given header, content, colour and options; a <c>null</c> content is rejected.</summary>
        /// <param name="header">The header shown above the content, or null for none.</param>
        /// <param name="content">The content shown in the banner.</param>
        /// <param name="color">The colour variant of the banner.</param>
        /// <param name="configure">The callback that configures the banner options, or null for the defaults.</param>
        public void ShowBanner(
            object? header,
            object content,
            BannerColor color = BannerColor.Info,
            Action<CrystalWindowBannerOptions>? configure = null)
        {
            if (content is null)
                throw new ArgumentNullException(nameof(content));

            ShowBannerCore(header, content, color, configure);
        }

        /// <summary>Shows a banner configured by the given callback.</summary>
        /// <param name="configure">The callback that configures the banner options.</param>
        public void ShowBanner(Action<CrystalWindowBannerOptions> configure)
        {
            if (configure is null)
                throw new ArgumentNullException(nameof(configure));

            ShowBannerCore(header: null, content: null, BannerColor.Info, configure);
        }

        /// <summary>Closes the banner currently shown, or clears the open flag when there is no banner.</summary>
        public void CloseBanner()
        {
            if (_isClosed)
                return;

            VerifyAccess();

            if (_banner is { IsOpen: true })
            {
                _banner.Close();
            }
            else
            {
                // No open banner part (round-15 F15-CMP-11): still complete an armed
                // callback exactly once instead of leaving it armed for the next banner.
                InvokeBannerClosedCallback(Interlocked.Exchange(ref _bannerClosedCallback, null));
                SetCurrentValue(IsBannerOpenProperty, BooleanBoxes.FalseBox);
            }
        }

        private void ShowBannerCore(
            object? header,
            object? content,
            BannerColor color,
            Action<CrystalWindowBannerOptions>? configure)
        {
            if (_isClosed)
                return;

            VerifyAccess();

            var options = new CrystalWindowBannerOptions
            {
                Header = header,
                Content = content,
                Color = color
            };

            // Configure runs BEFORE the previous callback completes (round-17
            // F17-CMP-05): a throwing configure propagates without touching
            // _bannerClosedCallback, so the still-displayed previous banner keeps its
            // armed completion instead of being reported closed early. On success the
            // previous callback completes (guarded invoke, round-16 F16-CMP-02) and
            // the new one arms below.
            configure?.Invoke(options);

            InvokeBannerClosedCallback(Interlocked.Exchange(ref _bannerClosedCallback, null));

            Interlocked.Exchange(ref _bannerClosedCallback, options.OnClosed);

            SetCurrentValue(BannerHeaderProperty, options.Header);
            SetCurrentValue(BannerContentProperty, options.Content);
            SetCurrentValue(BannerColorProperty, options.Color);
            SetCurrentValue(BannerVariantProperty, options.Variant);
            SetCurrentValue(BannerSizeProperty, options.Size);
            SetCurrentValue(BannerLayoutProperty, options.Layout);
            SetCurrentValue(ShowBannerIconProperty, BooleanBoxes.Box(options.ShowIcon));
            SetCurrentValue(IsBannerClosableProperty, BooleanBoxes.Box(options.IsClosable));
            SetCurrentValue(BannerActionContentProperty, options.ActionContent);
            SetCurrentValue(BannerActionContentTemplateProperty, options.ActionContentTemplate);
            SetCurrentValue(BannerCloseCommandProperty, options.CloseCommand);
            SetCurrentValue(BannerCloseCommandParameterProperty, options.CloseCommandParameter);

            ApplyBannerIconOverride(options.IconKind);

            SetCurrentValue(IsBannerOpenProperty, BooleanBoxes.TrueBox);
        }

        private PackIconKind? _pendingBannerIconKind;

        private void ApplyBannerIconOverride(PackIconKind? iconKind)
        {
            _pendingBannerIconKind = iconKind;

            if (_banner is null)
                return;

            if (iconKind.HasValue)
                _banner.SetCurrentValue(Banner.IconKindProperty, iconKind.Value);
            else
                _banner.ClearValue(Banner.IconKindProperty);
        }

        private Banner? AttachBanner(Banner? previous)
        {
            if (previous is not null)
                previous.Closed -= OnPartBannerClosed;

            if (GetTemplateChild(_partBanner) is not Banner banner)
                return null;

            banner.Closed += OnPartBannerClosed;

            if (_pendingBannerIconKind.HasValue)
                banner.SetCurrentValue(Banner.IconKindProperty, _pendingBannerIconKind.Value);

            return banner;
        }

        private void OnPartBannerClosed(object sender, RoutedEventArgs e)
        {
            var callback = Interlocked.Exchange(ref _bannerClosedCallback, null);
            InvokeBannerClosedCallback(callback);
        }

        // Banner OnClosed callbacks are consumer code running inside close paths:
        // a throwing callback is traced and must not strand IsBannerOpen or escape
        // the Closed raise on any of the three completion sites (round-16 F16-CMP-02).
        private void InvokeBannerClosedCallback(Action? callback)
        {
            if (callback is null)
            {
                return;
            }

            try
            {
                callback();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a CrystalWindow banner OnClosed callback threw: {ex}");
            }
        }

        #endregion Banner

        #region Logical tree

        /// <summary>Gets the logical children of the window: the base children plus its commands, drawer host and dialog hosts.</summary>
        protected override IEnumerator LogicalChildren => EnumerateLogicalChildren();

        private IEnumerator EnumerateLogicalChildren()
        {
            var baseChildren = base.LogicalChildren;
            while (baseChildren.MoveNext())
            {
                if (baseChildren.Current is not null)
                    yield return baseChildren.Current;
            }

            if (LeftCommands is { } left)
                yield return left;
            if (RightCommands is { } right)
                yield return right;
            if (InnerDrawerHost is { } drawer)
                yield return drawer;
            //if (Snackbars is { } snackbars)
            //    yield return snackbars;
            if (DialogHosts is { } dialogs)
                yield return dialogs;
        }

        private static void UpdateLogicalChilds(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not CrystalWindow window)
                return;

            switch (e.OldValue)
            {
                case CrystalWindowCommands oldCommands: oldCommands.ParentWindow = null; break;
                case Snackbars oldSnackbars: oldSnackbars.ParentWindow = null; break;
                case DialogHosts oldDialogHosts: oldDialogHosts.ParentWindow = null; break;
            }

            if (e.OldValue is not null)
                window.RemoveLogicalChild(e.OldValue);

            if (e.NewValue is null)
                return;

            window.AddLogicalChild(e.NewValue);

            switch (e.NewValue)
            {
                case CrystalWindowCommands commands: commands.ParentWindow = window; break;
                case Snackbars snackbars: snackbars.ParentWindow = window; break;
                case DialogHosts dialogHosts: dialogHosts.ParentWindow = window; break;
            }
        }

        #endregion Logical tree

        #region Caption & Chrome

        private static void OnHeaderHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((CrystalWindow)d).SyncWindowChrome();

        private void SyncWindowChrome()
        {
            if (WindowChrome.GetWindowChrome(this) is not { IsFrozen: false } chrome)
                return;

            chrome.CaptionHeight = Math.Max(0d, HeaderHeight);
            chrome.ResizeBorderThickness = GetResizeBorderThickness(ResizeMode);
        }

        private static Thickness GetResizeBorderThickness(ResizeMode mode)
            => mode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip
                ? new Thickness(_defaultResizeBorder)
                : new Thickness(0);

        #endregion Caption & Chrome
    }
}