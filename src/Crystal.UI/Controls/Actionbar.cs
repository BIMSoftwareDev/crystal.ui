using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    [TemplatePart(Name = RootPartName, Type = typeof(UIElement))]
    public class Actionbar : ItemsControl
    {
        public const string RootPartName = "PART_Root";
        public const double DefaultUniformCornerRadius = 8.4;

        private const double _slideOffsetPixels = 16.0;
        private static readonly TimeSpan _openDuration = TimeSpan.FromMilliseconds(220);
        private static readonly TimeSpan _closeDuration = TimeSpan.FromMilliseconds(150);

        public static readonly RoutedCommand DismissActionbarCommand = new(nameof(DismissActionbarCommand), typeof(Actionbar));

        private static readonly CubicEase _easeOut = CreateFrozenEase(EasingMode.EaseOut);
        private static readonly CubicEase _easeIn = CreateFrozenEase(EasingMode.EaseIn);

        private UIElement? _rootElement;
        private TranslateTransform? _slideTransform;
        private Window? _hostWindow;
        private int _animationVersion;
        private bool _suppressTemplateStateSync;
        private bool _isClosingAnimationRunning;
        private bool _statusUpdatePending;

        static Actionbar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(typeof(Actionbar)));

            FocusableProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(false));

            IsTabStopProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(false));

            KeyboardNavigation.TabNavigationProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(KeyboardNavigationMode.Once));

            KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(
                typeof(Actionbar),
                new FrameworkPropertyMetadata(KeyboardNavigationMode.Cycle));

            CommandManager.RegisterClassCommandBinding(
                typeof(Actionbar),
                new CommandBinding(DismissActionbarCommand, OnDismissCommandExecuted, OnCanExecuteDismissCommand));
        }

        public Actionbar()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        #region IsOpen, Animation & Escape Behavior

        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(
                nameof(IsOpen),
                typeof(bool),
                typeof(Actionbar),
                new FrameworkPropertyMetadata(
                    true,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsOpenChanged));

        /// <summary>
        /// Управляет плавным появлением и скрытием всплывающей панели действий.
        /// </summary>
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(true, OnIsAnimationEnabledChanged));

        /// <summary>
        /// Включает или отключает анимацию появления и скрытия панели действий.
        /// </summary>
        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, value);
        }

        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(true, OnCloseOnEscapeChanged));

        /// <summary>
        /// Автоматически вызывать сброс/закрытие по клавише Escape в родительском окне, если фокус не занят попапом или редактированием ячейки.
        /// </summary>
        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, value);
        }

        #endregion IsOpen, Animation & Escape Behavior

        #region Selection Counter & Header

        public static readonly DependencyProperty SelectionCountProperty =
            DependencyProperty.Register(
                nameof(SelectionCount),
                typeof(int),
                typeof(Actionbar),
                new PropertyMetadata(0, OnStatusPropertiesChanged));

        public int SelectionCount
        {
            get => (int)GetValue(SelectionCountProperty);
            set => SetValue(SelectionCountProperty, value);
        }

        public static readonly DependencyProperty SelectionStringFormatProperty =
            DependencyProperty.Register(
                nameof(SelectionStringFormat),
                typeof(string),
                typeof(Actionbar),
                new PropertyMetadata(CrystalStrings.ActionbarSelectionFormat, OnStatusPropertiesChanged));

        public string? SelectionStringFormat
        {
            get => (string?)GetValue(SelectionStringFormatProperty);
            set => SetValue(SelectionStringFormatProperty, value);
        }

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(null, OnHeaderChanged));

        /// <summary>
        /// Произвольный контент слева от команд (переопределяет текстовый счётчик SelectionCount, если задан).
        /// </summary>
        [Bindable(true)]
        [Category("Content")]
        public object? Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplate),
                typeof(DataTemplate),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public DataTemplate? HeaderTemplate
        {
            get => (DataTemplate?)GetValue(HeaderTemplateProperty);
            set => SetValue(HeaderTemplateProperty, value);
        }

        private static readonly DependencyPropertyKey _formattedSelectionTextPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(FormattedSelectionText),
                typeof(string),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public static readonly DependencyProperty FormattedSelectionTextProperty =
            _formattedSelectionTextPropertyKey.DependencyProperty;

        [Browsable(false)]
        public string? FormattedSelectionText
        {
            get => (string?)GetValue(FormattedSelectionTextProperty);
            private set => SetValue(_formattedSelectionTextPropertyKey, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHeader),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasHeaderProperty = _hasHeaderPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasHeader
        {
            get => (bool)GetValue(HasHeaderProperty);
            private set => SetValue(_hasHeaderPropertyKey, value);
        }

        private static readonly DependencyPropertyKey _hasSelectionTextPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasSelectionText),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasSelectionTextProperty = _hasSelectionTextPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasSelectionText
        {
            get => (bool)GetValue(HasSelectionTextProperty);
            private set => SetValue(_hasSelectionTextPropertyKey, value);
        }

        private static readonly DependencyPropertyKey _hasStatusSectionPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasStatusSection),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasStatusSectionProperty = _hasStatusSectionPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasStatusSection
        {
            get => (bool)GetValue(HasStatusSectionProperty);
            private set => SetValue(_hasStatusSectionPropertyKey, value);
        }

        #endregion Selection Counter & Header

        #region Close / Clear Selection Button

        public static readonly DependencyProperty ShowCloseButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false, OnStatusPropertiesChanged));

        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, value);
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.Register(
                nameof(CloseCommand),
                typeof(ICommand),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public ICommand? CloseCommand
        {
            get => (ICommand?)GetValue(CloseCommandProperty);
            set => SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty CloseCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CloseCommandParameter),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public object? CloseCommandParameter
        {
            get => GetValue(CloseCommandParameterProperty);
            set => SetValue(CloseCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseButtonToolTipProperty =
            DependencyProperty.Register(
                nameof(CloseButtonToolTip),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(CrystalStrings.ActionbarCloseButtonToolTip));

        public object? CloseButtonToolTip
        {
            get => GetValue(CloseButtonToolTipProperty);
            set => SetValue(CloseButtonToolTipProperty, value);
        }

        #endregion Close / Clear Selection Button

        #region UniformCornerRadius

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(Actionbar),
                new FrameworkPropertyMetadata(DefaultUniformCornerRadius),
                IsValidCornerRadius);

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        #endregion UniformCornerRadius

        #region Routed Events

        public static readonly RoutedEvent OpenedEvent =
            EventManager.RegisterRoutedEvent(nameof(Opened), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        public event RoutedEventHandler Opened
        {
            add => AddHandler(OpenedEvent, value);
            remove => RemoveHandler(OpenedEvent, value);
        }

        public static readonly RoutedEvent ClosedEvent =
            EventManager.RegisterRoutedEvent(nameof(Closed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        public static readonly RoutedEvent DismissedEvent =
            EventManager.RegisterRoutedEvent(nameof(Dismissed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        /// <summary>
        /// Вызывается при нажатии кнопки сброса (×) или клавиши Escape.
        /// </summary>
        public event RoutedEventHandler Dismissed
        {
            add => AddHandler(DismissedEvent, value);
            remove => RemoveHandler(DismissedEvent, value);
        }

        #endregion Routed Events

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _rootElement = GetTemplateChild(RootPartName) as UIElement;
            if (_rootElement is not null)
            {
                _slideTransform = new TranslateTransform(0d, 0d);
                _rootElement.RenderTransform = _slideTransform;
                _rootElement.RenderTransformOrigin = new Point(0.5, 0.5);
            }

            UpdateStatusState();

            if (!_suppressTemplateStateSync)
            {
                ApplyOpenVisualState(IsOpen, animate: false);
            }
        }

        public void Dismiss()
        {
            if (CloseCommand is { } command && command.CanExecute(CloseCommandParameter))
                command.Execute(CloseCommandParameter);

            RaiseEvent(new RoutedEventArgs(DismissedEvent, this));

            if (!IsOpen)
                return;

            var binding = BindingOperations.GetBinding(this, IsOpenProperty);
            if (CloseCommand is null || binding is null || binding.Mode is BindingMode.TwoWay or BindingMode.Default)
                SetCurrentValue(IsOpenProperty, false);
        }

        protected override AutomationPeer OnCreateAutomationPeer() => new ActionbarAutomationPeer(this);

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var bar = (Actionbar)d;
            var isOpen = (bool)e.NewValue;

            bar.UpdateWindowKeySubscription();
            bar.ApplyOpenVisualState(isOpen, animate: bar.IsLoaded);
            bar.RaiseEvent(new RoutedEventArgs(isOpen ? OpenedEvent : ClosedEvent, bar));
        }

        private static void OnIsAnimationEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Actionbar bar && !(bool)e.NewValue && bar.IsLoaded)
            {
                bar.ApplyOpenVisualState(bar.IsOpen, animate: false);
            }
        }

        private static void OnCloseOnEscapeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((Actionbar)d).UpdateWindowKeySubscription();

        private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var bar = (Actionbar)d;

            if (e.OldValue is not null)
                bar.RemoveLogicalChild(e.OldValue);

            if (e.NewValue is not null && (e.NewValue is not DependencyObject depObj || LogicalTreeHelper.GetParent(depObj) is null))
                bar.AddLogicalChild(e.NewValue);

            bar.HasHeader = e.NewValue is not null;
            bar.UpdateStatusState();
        }

        private static void OnStatusPropertiesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((Actionbar)d).OnStatusInputsChanged();

        private void OnStatusInputsChanged()
        {
            // При одновременном сбросе SelectionCount = 0 и IsOpen = false в ViewModel
            // откладываем очистку счётчика до DataBind, чтобы панель не сжималась перед закрытием.
            if (IsLoaded && IsOpen && SelectionCount <= 0 && !string.IsNullOrEmpty(FormattedSelectionText))
            {
                if (!_statusUpdatePending)
                {
                    _statusUpdatePending = true;
                    Dispatcher.BeginInvoke(
                        DispatcherPriority.DataBind,
                        new Action(() =>
                        {
                            _statusUpdatePending = false;
                            UpdateStatusState();
                        }));
                }

                return;
            }

            UpdateStatusState();
        }

        private void UpdateStatusState()
        {
            if (_isClosingAnimationRunning && SelectionCount <= 0 && !HasHeader)
                return;

            string? formattedText = null;
            if (SelectionCount > 0)
            {
                var format = SelectionStringFormat;
                formattedText = string.IsNullOrEmpty(format)
                    ? SelectionCount.ToString(CultureInfo.CurrentCulture)
                    : string.Format(CultureInfo.CurrentCulture, format, SelectionCount);
            }

            FormattedSelectionText = formattedText;
            HasSelectionText = !HasHeader && !string.IsNullOrEmpty(formattedText);
            HasStatusSection = ShowCloseButton || HasHeader || HasSelectionText;
        }

        private void ApplyOpenVisualState(bool isOpen, bool animate)
        {
            var version = ++_animationVersion;
            _isClosingAnimationRunning = false;
            SetCurrentValue(IsHitTestVisibleProperty, isOpen);

            var shouldAnimate = animate && IsAnimationEnabled;
            var hiddenOffsetY = VerticalAlignment == VerticalAlignment.Top ? -_slideOffsetPixels : _slideOffsetPixels;

            if (!isOpen)
            {
                if (!shouldAnimate || Visibility != Visibility.Visible || _rootElement is null || _slideTransform is null || _rootElement.Opacity <= 0.001)
                {
                    if (_rootElement is not null && _slideTransform is not null)
                    {
                        _rootElement.BeginAnimation(OpacityProperty, null);
                        _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                        _rootElement.Opacity = 0d;
                        _slideTransform.Y = hiddenOffsetY;
                        _rootElement.Visibility = Visibility.Collapsed;
                    }

                    SetCurrentValue(VisibilityProperty, Visibility.Collapsed);
                    UpdateStatusState();
                    return;
                }

                _isClosingAnimationRunning = true;

                var closeDuration = new Duration(_closeDuration);
                var opacityCloseAnim = new DoubleAnimation(0d, closeDuration) { EasingFunction = _easeIn };
                var slideCloseAnim = new DoubleAnimation(hiddenOffsetY, closeDuration) { EasingFunction = _easeIn };

                opacityCloseAnim.Completed += (_, _) =>
                {
                    if (_animationVersion != version || IsOpen)
                        return;

                    _isClosingAnimationRunning = false;

                    if (_rootElement is not null && _slideTransform is not null)
                    {
                        _rootElement.BeginAnimation(OpacityProperty, null);
                        _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                        _rootElement.Opacity = 0d;
                        _slideTransform.Y = hiddenOffsetY;
                        _rootElement.Visibility = Visibility.Collapsed;
                    }

                    SetCurrentValue(VisibilityProperty, Visibility.Collapsed);
                    UpdateStatusState();
                };

                _rootElement.BeginAnimation(OpacityProperty, opacityCloseAnim, HandoffBehavior.SnapshotAndReplace);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, slideCloseAnim, HandoffBehavior.SnapshotAndReplace);
                return;
            }

            UpdateStatusState();

            var wasCollapsed = Visibility != Visibility.Visible;
            if (wasCollapsed)
            {
                SetCurrentValue(VisibilityProperty, Visibility.Visible);
            }

            if (_rootElement is null || _slideTransform is null)
            {
                _suppressTemplateStateSync = true;
                try
                {
                    ApplyTemplate();
                }
                finally
                {
                    _suppressTemplateStateSync = false;
                }
            }

            if (_rootElement is null || _slideTransform is null)
                return;

            if (!shouldAnimate)
            {
                _rootElement.BeginAnimation(OpacityProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _rootElement.Visibility = Visibility.Visible;
                _rootElement.Opacity = 1d;
                _slideTransform.Y = 0d;
                return;
            }

            var startFromHidden = wasCollapsed || _rootElement.Visibility != Visibility.Visible;
            _rootElement.Visibility = Visibility.Visible;

            if (startFromHidden)
            {
                _rootElement.BeginAnimation(OpacityProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _rootElement.Opacity = 0d;
                _slideTransform.Y = hiddenOffsetY;

                Dispatcher.BeginInvoke(
                    DispatcherPriority.Loaded,
                    new Action(() =>
                    {
                        if (_animationVersion != version || !IsOpen || _rootElement is null || _slideTransform is null)
                            return;

                        StartOpenAnimation(version, fromOpacity: 0d, fromY: hiddenOffsetY);
                    }));
            }
            else
            {
                StartOpenAnimation(version, fromOpacity: null, fromY: null);
            }
        }

        private void StartOpenAnimation(int version, double? fromOpacity, double? fromY)
        {
            if (_rootElement is null || _slideTransform is null)
                return;

            var openDuration = new Duration(_openDuration);
            var opacityOpenAnim = new DoubleAnimation(1d, openDuration) { EasingFunction = _easeOut };
            var slideOpenAnim = new DoubleAnimation(0d, openDuration) { EasingFunction = _easeOut };

            if (fromOpacity.HasValue)
                opacityOpenAnim.From = fromOpacity.Value;

            if (fromY.HasValue)
                slideOpenAnim.From = fromY.Value;

            opacityOpenAnim.Completed += (_, _) =>
            {
                if (_animationVersion != version || !IsOpen || _rootElement is null || _slideTransform is null)
                    return;

                _rootElement.BeginAnimation(OpacityProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _rootElement.Opacity = 1d;
                _slideTransform.Y = 0d;
            };

            _rootElement.BeginAnimation(OpacityProperty, opacityOpenAnim, HandoffBehavior.SnapshotAndReplace);
            _slideTransform.BeginAnimation(TranslateTransform.YProperty, slideOpenAnim, HandoffBehavior.SnapshotAndReplace);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
            => UpdateWindowKeySubscription();

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            DetachWindowKeySubscription();

            if (!IsOpen && _isClosingAnimationRunning)
            {
                ApplyOpenVisualState(false, animate: false);
            }
        }

        private void UpdateWindowKeySubscription()
        {
            DetachWindowKeySubscription();

            if (!IsLoaded || !IsOpen || !CloseOnEscape)
                return;

            _hostWindow = Window.GetWindow(this);
            if (_hostWindow is not null)
                _hostWindow.KeyDown += HostWindowOnKeyDown;
        }

        private void DetachWindowKeySubscription()
        {
            if (_hostWindow is not null)
            {
                _hostWindow.KeyDown -= HostWindowOnKeyDown;
                _hostWindow = null;
            }
        }

        private void HostWindowOnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Handled || e.Key != Key.Escape || !IsOpen || !IsEnabled || !IsVisible)
                return;

            if (_hostWindow is CrystalWindow { IsModalActive: true })
                return;

            if (IsFocusInPopupOrEditingCell())
                return;

            Dismiss();
            e.Handled = true;
        }

        private bool IsFocusInPopupOrEditingCell()
        {
            if (Keyboard.FocusedElement is not DependencyObject focused)
                return false;

            var focusedVisual = focused as Visual ?? FindVisualAncestor(focused);
            if (focusedVisual is not null && _hostWindow is not null)
            {
                var focusedSource = PresentationSource.FromVisual(focusedVisual);
                var windowSource = PresentationSource.FromVisual(_hostWindow);

                if (focusedSource is not null && windowSource is not null && !ReferenceEquals(focusedSource, windowSource))
                    return true;
            }

            for (DependencyObject? current = focusedVisual; current is not null; current = VisualTreeHelper.GetParent(current))
            {
                if (current is DataGridCell { IsEditing: true })
                    return true;
            }

            return false;
        }

        private static Visual? FindVisualAncestor(DependencyObject element)
        {
            var current = element;
            while (current is not null and not Visual)
            {
                current = LogicalTreeHelper.GetParent(current);
            }

            return current as Visual;
        }

        private static void OnCanExecuteDismissCommand(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is Actionbar { CloseCommand: { } cmd } bar)
                e.CanExecute = cmd.CanExecute(bar.CloseCommandParameter);
            else
                e.CanExecute = true;
        }

        private static void OnDismissCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is Actionbar bar)
            {
                bar.Dismiss();
                e.Handled = true;
            }
        }

        private static bool IsValidCornerRadius(object value)
            => value is double d and >= 0d && !double.IsPositiveInfinity(d);

        private static CubicEase CreateFrozenEase(EasingMode mode)
        {
            var ease = new CubicEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }
    }

    public class ActionbarAutomationPeer(Actionbar owner) : FrameworkElementAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ToolBar;

        protected override string GetClassNameCore() => nameof(Actionbar);
    }
}