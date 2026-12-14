using System.Collections;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shell;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    [TemplatePart(Name = _partSnackbar, Type = typeof(Snackbar))]
    [TemplatePart(Name = _partBanner, Type = typeof(Banner))]
    [TemplatePart(Name = _partDialogHost, Type = typeof(DialogHost))]
    public partial class CrystalWindow : Window, IModalHost
    {
        private const string _partSnackbar = "PART_Snackbar";
        private const string _partBanner = "PART_Banner";
        private const string _partDialogHost = "PART_DialogHost";
        private const double _defaultResizeBorder = 8d;

        private readonly SnackbarMessageQueue _snackbarQueue = new();
        private Snackbar? _snackbar;
        private Banner? _banner;
        private Action? _bannerClosedCallback;
        private int _modalDepth;
        private volatile bool _isClosed;

        static CrystalWindow()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalWindow),
                new FrameworkPropertyMetadata(typeof(CrystalWindow)));
        }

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
            //SetCurrentValue(SnackbarsProperty, new Snackbars());
            SetCurrentValue(DialogHostsProperty, new DialogHosts());
            SetCurrentValue(DialogIdentifierProperty, Guid.NewGuid().ToString("N"));

            CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, (_, _) => OnCloseCommand()));
            CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, (_, _) => SystemCommands.MinimizeWindow(this), CanMinimize));
            CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, (_, _) => SystemCommands.MaximizeWindow(this), CanResize));
            CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand, (_, _) => SystemCommands.RestoreWindow(this), CanResize));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _snackbar = AttachSnackbar(_snackbar);
            _banner = AttachBanner(_banner);

            SyncWindowChrome();
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == ResizeModeProperty)
                SyncWindowChrome();
        }

        protected override void OnClosed(EventArgs e)
        {
            _isClosed = true;
            _bannerClosedCallback = null;

            if (_banner is not null)
            {
                _banner.Closed -= OnPartBannerClosed;
                _banner = null;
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

        public static readonly DependencyProperty IsModalActiveProperty = _isModalActivePropertyKey.DependencyProperty;

        public bool IsModalActive => (bool)GetValue(IsModalActiveProperty);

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

            public void Dispose()
            {
                Interlocked.Exchange(ref _owner, null)?.ExitModal();
            }
        }

        public bool? ShowNestedWindow(Window nestedWindow) => CrystalDialogs.ShowModal(nestedWindow, this);

        #endregion Modal

        #region Snackbar

        public SnackbarMessageQueue SnackbarQueue => _snackbarQueue;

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

        public void DismissCurrentSnackbar()
        {
            if (!_isClosed)
                _snackbarQueue.DismissCurrent();
        }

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

        public void ShowBanner(
            object content,
            BannerColor color = BannerColor.Info,
            Action<CrystalWindowBannerOptions>? configure = null)
        {
            if (content is null)
                throw new ArgumentNullException(nameof(content));

            ShowBannerCore(header: null, content, color, configure);
        }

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

        public void ShowBanner(Action<CrystalWindowBannerOptions> configure)
        {
            if (configure is null)
                throw new ArgumentNullException(nameof(configure));

            ShowBannerCore(header: null, content: null, BannerColor.Info, configure);
        }

        public void CloseBanner()
        {
            if (_isClosed)
                return;

            VerifyAccess();

            if (_banner is { IsOpen: true })
                _banner.Close();
            else
                SetCurrentValue(IsBannerOpenProperty, BooleanBoxes.FalseBox);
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

            configure?.Invoke(options);

            _bannerClosedCallback = options.OnClosed;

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
            callback?.Invoke();
        }

        #endregion Banner

        #region Logical tree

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