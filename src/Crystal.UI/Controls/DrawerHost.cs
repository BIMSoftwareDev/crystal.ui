using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    [TemplateVisualState(GroupName = TemplateAllDrawersGroupName, Name = TemplateAllDrawersAllClosedStateName)]
    [TemplateVisualState(GroupName = TemplateAllDrawersGroupName, Name = TemplateAllDrawersAnyOpenStateName)]
    [TemplateVisualState(GroupName = TemplateLeftDrawerGroupName, Name = TemplateLeftClosedStateName)]
    [TemplateVisualState(GroupName = TemplateLeftDrawerGroupName, Name = TemplateLeftOpenStateName)]
    [TemplateVisualState(GroupName = TemplateTopDrawerGroupName, Name = TemplateTopClosedStateName)]
    [TemplateVisualState(GroupName = TemplateTopDrawerGroupName, Name = TemplateTopOpenStateName)]
    [TemplateVisualState(GroupName = TemplateRightDrawerGroupName, Name = TemplateRightClosedStateName)]
    [TemplateVisualState(GroupName = TemplateRightDrawerGroupName, Name = TemplateRightOpenStateName)]
    [TemplateVisualState(GroupName = TemplateBottomDrawerGroupName, Name = TemplateBottomClosedStateName)]
    [TemplateVisualState(GroupName = TemplateBottomDrawerGroupName, Name = TemplateBottomOpenStateName)]
    [TemplatePart(Name = TemplateContentCoverPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateMainContentPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateLeftDrawerPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateTopDrawerPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateRightDrawerPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateBottomDrawerPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateLeftDrawerShadowPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateTopDrawerShadowPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateRightDrawerShadowPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateBottomDrawerShadowPartName, Type = typeof(FrameworkElement))]
    [TemplatePart(Name = TemplateLeftDrawerSurfacePartName, Type = typeof(UIElement))]
    [TemplatePart(Name = TemplateTopDrawerSurfacePartName, Type = typeof(UIElement))]
    [TemplatePart(Name = TemplateRightDrawerSurfacePartName, Type = typeof(UIElement))]
    [TemplatePart(Name = TemplateBottomDrawerSurfacePartName, Type = typeof(UIElement))]
    public partial class DrawerHost : ContentControl
    {
        public const string TemplateAllDrawersGroupName = "AllDrawers";
        public const string TemplateAllDrawersAllClosedStateName = "AllClosed";
        public const string TemplateAllDrawersAnyOpenStateName = "AnyOpen";
        public const string TemplateLeftDrawerGroupName = "LeftDrawer";
        public const string TemplateLeftClosedStateName = "LeftDrawerClosed";
        public const string TemplateLeftOpenStateName = "LeftDrawerOpen";
        public const string TemplateTopDrawerGroupName = "TopDrawer";
        public const string TemplateTopClosedStateName = "TopDrawerClosed";
        public const string TemplateTopOpenStateName = "TopDrawerOpen";
        public const string TemplateRightDrawerGroupName = "RightDrawer";
        public const string TemplateRightClosedStateName = "RightDrawerClosed";
        public const string TemplateRightOpenStateName = "RightDrawerOpen";
        public const string TemplateBottomDrawerGroupName = "BottomDrawer";
        public const string TemplateBottomClosedStateName = "BottomDrawerClosed";
        public const string TemplateBottomOpenStateName = "BottomDrawerOpen";

        public const string TemplateContentCoverPartName = "PART_ContentCover";
        public const string TemplateMainContentPartName = "PART_MainContent";
        public const string TemplateLeftDrawerPartName = "PART_LeftDrawer";
        public const string TemplateTopDrawerPartName = "PART_TopDrawer";
        public const string TemplateRightDrawerPartName = "PART_RightDrawer";
        public const string TemplateBottomDrawerPartName = "PART_BottomDrawer";
        public const string TemplateLeftDrawerShadowPartName = "PART_LeftDrawerShadow";
        public const string TemplateTopDrawerShadowPartName = "PART_TopDrawerShadow";
        public const string TemplateRightDrawerShadowPartName = "PART_RightDrawerShadow";
        public const string TemplateBottomDrawerShadowPartName = "PART_BottomDrawerShadow";
        public const string TemplateLeftDrawerSurfacePartName = "PART_LeftDrawerSurface";
        public const string TemplateTopDrawerSurfacePartName = "PART_TopDrawerSurface";
        public const string TemplateRightDrawerSurfacePartName = "PART_RightDrawerSurface";
        public const string TemplateBottomDrawerSurfacePartName = "PART_BottomDrawerSurface";

        private const int _standardBaseZIndex = 1;
        private const int _modalBaseZIndex = 11;
        private const double _modalClosedClearance = 2d;

        private static readonly TimeSpan _defaultOpenTimeSpan = TimeSpan.FromMilliseconds(300);
        private static readonly TimeSpan _defaultCloseTimeSpan = TimeSpan.FromMilliseconds(250);
        private static readonly TimeSpan _shadowFadeTimeSpan = TimeSpan.FromMilliseconds(40);
        private static readonly IEasingFunction _slideEasing = CreateSineEase(EasingMode.EaseOut);

        public static readonly RoutedCommand OpenDrawerCommand = new(nameof(OpenDrawerCommand), typeof(DrawerHost));
        public static readonly RoutedCommand CloseDrawerCommand = new(nameof(CloseDrawerCommand), typeof(DrawerHost));
        public static readonly RoutedCommand ToggleDrawerCommand = new(nameof(ToggleDrawerCommand), typeof(DrawerHost));

        private FrameworkElement? _templateContentCoverElement;
        private FrameworkElement? _mainContentElement;
        private FrameworkElement? _leftDrawerElement;
        private FrameworkElement? _topDrawerElement;
        private FrameworkElement? _rightDrawerElement;
        private FrameworkElement? _bottomDrawerElement;

        private FrameworkElement? _leftDrawerShadowElement;
        private FrameworkElement? _topDrawerShadowElement;
        private FrameworkElement? _rightDrawerShadowElement;
        private FrameworkElement? _bottomDrawerShadowElement;

        private UIElement? _leftDrawerSurfaceElement;
        private UIElement? _topDrawerSurfaceElement;
        private UIElement? _rightDrawerSurfaceElement;
        private UIElement? _bottomDrawerSurfaceElement;

        private TranslateTransform? _leftDrawerTransform;
        private TranslateTransform? _topDrawerTransform;
        private TranslateTransform? _rightDrawerTransform;
        private TranslateTransform? _bottomDrawerTransform;

        private readonly Dock[] _dockOrder = [Dock.Right, Dock.Left, Dock.Bottom, Dock.Top];
        private readonly int[] _drawerAnimationTokens = new int[4];
        private readonly bool[] _isDrawerAnimating = new bool[4];
        private readonly double[] _lastMeasuredAxisSizes = new double[4];

        private bool _lockZIndexes;
        private bool _suppressOpenStateCallback;
        private bool _isCoverMouseDown;
        private WeakReference<IInputElement>? _restoreFocusElement;

        #region Общие свойства DrawerHost

        public static readonly DependencyProperty OverlayBackgroundProperty =
            DependencyProperty.Register(
                nameof(OverlayBackground),
                typeof(Brush),
                typeof(DrawerHost),
                new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty OpenModeProperty =
            DependencyProperty.Register(
                nameof(OpenMode),
                typeof(DrawerHostOpenMode),
                typeof(DrawerHost),
                new PropertyMetadata(DrawerHostOpenMode.Modal, OnOpenModeChanged));

        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(true));

        public static readonly DependencyProperty OpenDurationProperty =
            DependencyProperty.Register(
                nameof(OpenDuration),
                typeof(Duration),
                typeof(DrawerHost),
                new PropertyMetadata(new Duration(_defaultOpenTimeSpan)));

        public static readonly DependencyProperty CloseDurationProperty =
            DependencyProperty.Register(
                nameof(CloseDuration),
                typeof(Duration),
                typeof(DrawerHost),
                new PropertyMetadata(new Duration(_defaultCloseTimeSpan)));

        private static readonly DependencyPropertyKey _isAnyDrawerOpenPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsAnyDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(false));

        public static readonly DependencyProperty IsAnyDrawerOpenProperty =
            _isAnyDrawerOpenPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _isAnyModalDrawerOpenPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsAnyModalDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new PropertyMetadata(false));

        public static readonly DependencyProperty IsAnyModalDrawerOpenProperty =
            _isAnyModalDrawerOpenPropertyKey.DependencyProperty;

        public Brush? OverlayBackground
        {
            get => (Brush?)GetValue(OverlayBackgroundProperty);
            set => SetValue(OverlayBackgroundProperty, value);
        }

        public DrawerHostOpenMode OpenMode
        {
            get => (DrawerHostOpenMode)GetValue(OpenModeProperty);
            set => SetValue(OpenModeProperty, value);
        }

        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, value);
        }

        public Duration OpenDuration
        {
            get => (Duration)GetValue(OpenDurationProperty);
            set => SetValue(OpenDurationProperty, value);
        }

        public Duration CloseDuration
        {
            get => (Duration)GetValue(CloseDurationProperty);
            set => SetValue(CloseDurationProperty, value);
        }

        public bool IsAnyDrawerOpen
        {
            get => (bool)GetValue(IsAnyDrawerOpenProperty);
            private set => SetValue(_isAnyDrawerOpenPropertyKey, value);
        }

        public bool IsAnyModalDrawerOpen
        {
            get => (bool)GetValue(IsAnyModalDrawerOpenProperty);
            private set => SetValue(_isAnyModalDrawerOpenPropertyKey, value);
        }

        #endregion Общие свойства DrawerHost

        static DrawerHost()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(typeof(DrawerHost)));
        }

        public DrawerHost()
        {
            CommandBindings.Add(new CommandBinding(OpenDrawerCommand, OpenDrawerHandler));
            CommandBindings.Add(new CommandBinding(CloseDrawerCommand, CloseDrawerHandler));
            CommandBindings.Add(new CommandBinding(ToggleDrawerCommand, ToggleDrawerHandler));

            Loaded += OnLoaded;
        }


        #region События (Opened / Closing / Closed)

        public static readonly RoutedEvent DrawerOpenedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerOpened),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerOpenedEventArgs>),
                typeof(DrawerHost));

        public event EventHandler<DrawerOpenedEventArgs> DrawerOpened
        {
            add => AddHandler(DrawerOpenedEvent, value);
            remove => RemoveHandler(DrawerOpenedEvent, value);
        }

        protected virtual void OnDrawerOpened(DrawerOpenedEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DrawerClosingEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerClosing),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerClosingEventArgs>),
                typeof(DrawerHost));

        public event EventHandler<DrawerClosingEventArgs> DrawerClosing
        {
            add => AddHandler(DrawerClosingEvent, value);
            remove => RemoveHandler(DrawerClosingEvent, value);
        }

        protected virtual void OnDrawerClosing(DrawerClosingEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DrawerClosedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerClosed),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerClosedEventArgs>),
                typeof(DrawerHost));

        public event EventHandler<DrawerClosedEventArgs> DrawerClosed
        {
            add => AddHandler(DrawerClosedEvent, value);
            remove => RemoveHandler(DrawerClosedEvent, value);
        }

        protected virtual void OnDrawerClosed(DrawerClosedEventArgs eventArgs) => RaiseEvent(eventArgs);

        #endregion События (Opened / Closing / Closed)

        #region Публичные методы управления

        public bool IsDrawerOpen(Dock dock) => dock switch
        {
            Dock.Left => IsLeftDrawerOpen,
            Dock.Top => IsTopDrawerOpen,
            Dock.Right => IsRightDrawerOpen,
            Dock.Bottom => IsBottomDrawerOpen,
            _ => throw new ArgumentOutOfRangeException(nameof(dock), dock, null)
        };

        public DrawerHostOpenMode GetEffectiveOpenMode(Dock dock)
        {
            var specific = dock switch
            {
                Dock.Left => LeftDrawerOpenMode,
                Dock.Top => TopDrawerOpenMode,
                Dock.Right => RightDrawerOpenMode,
                Dock.Bottom => BottomDrawerOpenMode,
                _ => throw new ArgumentOutOfRangeException(nameof(dock), dock, null)
            };

            return (specific ?? OpenMode) == DrawerHostOpenMode.Standard
                ? DrawerHostOpenMode.Standard
                : DrawerHostOpenMode.Modal;
        }

        public void OpenDrawer(Dock dock) => SetDrawerOpen(dock, true);

        public void CloseDrawer(Dock dock) => SetDrawerOpen(dock, false);

        public void ToggleDrawer(Dock dock) => SetDrawerOpen(dock, !IsDrawerOpen(dock));

        public void CloseAllDrawers() => SetAllDrawersOpen(false);

        #endregion Публичные методы управления

        #region Жизненный цикл шаблона и обработка ввода

        public override void OnApplyTemplate()
        {
            if (_templateContentCoverElement is not null)
            {
                _templateContentCoverElement.MouseLeftButtonDown -= OnContentCoverMouseLeftButtonDown;
                _templateContentCoverElement.MouseLeftButtonUp -= OnContentCoverMouseLeftButtonUp;
                _templateContentCoverElement.MouseLeave -= OnContentCoverMouseLeave;
            }

            WireDrawer(_leftDrawerElement, unwire: true);
            WireDrawer(_topDrawerElement, unwire: true);
            WireDrawer(_rightDrawerElement, unwire: true);
            WireDrawer(_bottomDrawerElement, unwire: true);

            Array.Clear(_lastMeasuredAxisSizes, 0, _lastMeasuredAxisSizes.Length);
            Array.Clear(_isDrawerAnimating, 0, _isDrawerAnimating.Length);

            base.OnApplyTemplate();

            _templateContentCoverElement = GetTemplateChild(TemplateContentCoverPartName) as FrameworkElement;
            if (_templateContentCoverElement is not null)
            {
                _templateContentCoverElement.MouseLeftButtonDown += OnContentCoverMouseLeftButtonDown;
                _templateContentCoverElement.MouseLeftButtonUp += OnContentCoverMouseLeftButtonUp;
                _templateContentCoverElement.MouseLeave += OnContentCoverMouseLeave;
            }

            _mainContentElement = GetTemplateChild(TemplateMainContentPartName) as FrameworkElement;

            _leftDrawerElement = WireDrawer(GetTemplateChild(TemplateLeftDrawerPartName) as FrameworkElement, unwire: false);
            _topDrawerElement = WireDrawer(GetTemplateChild(TemplateTopDrawerPartName) as FrameworkElement, unwire: false);
            _rightDrawerElement = WireDrawer(GetTemplateChild(TemplateRightDrawerPartName) as FrameworkElement, unwire: false);
            _bottomDrawerElement = WireDrawer(GetTemplateChild(TemplateBottomDrawerPartName) as FrameworkElement, unwire: false);

            _leftDrawerShadowElement = GetTemplateChild(TemplateLeftDrawerShadowPartName) as FrameworkElement;
            _topDrawerShadowElement = GetTemplateChild(TemplateTopDrawerShadowPartName) as FrameworkElement;
            _rightDrawerShadowElement = GetTemplateChild(TemplateRightDrawerShadowPartName) as FrameworkElement;
            _bottomDrawerShadowElement = GetTemplateChild(TemplateBottomDrawerShadowPartName) as FrameworkElement;

            _leftDrawerSurfaceElement = GetTemplateChild(TemplateLeftDrawerSurfacePartName) as UIElement;
            _topDrawerSurfaceElement = GetTemplateChild(TemplateTopDrawerSurfacePartName) as UIElement;
            _rightDrawerSurfaceElement = GetTemplateChild(TemplateRightDrawerSurfacePartName) as UIElement;
            _bottomDrawerSurfaceElement = GetTemplateChild(TemplateBottomDrawerSurfacePartName) as UIElement;

            _leftDrawerTransform = EnsureTranslateTransform(_leftDrawerElement);
            _topDrawerTransform = EnsureTranslateTransform(_topDrawerElement);
            _rightDrawerTransform = EnsureTranslateTransform(_rightDrawerElement);
            _bottomDrawerTransform = EnsureTranslateTransform(_bottomDrawerElement);

            UpdateActualOpenModes();
            RefreshZIndexes();
            SyncAllDrawersImmediate();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (IsAnyModalDrawerOpen && TryGetTopmostOpenDrawer(modalOnly: true, out var topModal))
                FocusDrawerContainerAndFirstElement(topModal);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Handled || e.Key != Key.Escape || !CloseOnEscape)
                return;

            // Закрываем верхнюю открытую Modal-панель (bubbling гарантирует, что открытые внутри ComboBox/Popup закроются первыми)
            if (TryGetTopmostOpenDrawer(modalOnly: true, out var topModalDock))
            {
                SetDrawerOpen(topModalDock, false);
                e.Handled = true;
            }
        }

        private FrameworkElement? WireDrawer(FrameworkElement? drawerElement, bool unwire)
        {
            if (drawerElement is null)
                return null;

            if (unwire)
            {
                drawerElement.GotFocus -= OnDrawerElementGotFocus;
                drawerElement.PreviewMouseDown -= OnDrawerElementPreviewMouseDown;
                drawerElement.SizeChanged -= OnDrawerElementSizeChanged;
                return drawerElement;
            }

            drawerElement.GotFocus += OnDrawerElementGotFocus;
            drawerElement.PreviewMouseDown += OnDrawerElementPreviewMouseDown;
            drawerElement.SizeChanged += OnDrawerElementSizeChanged;
            return drawerElement;
        }

        private void OnDrawerElementSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!TryGetDockFromElement(sender, out var dock))
                return;

            var axisSize = dock is Dock.Left or Dock.Right ? e.NewSize.Width : e.NewSize.Height;
            var dockIndex = (int)dock;

            if (Math.Abs(axisSize - _lastMeasuredAxisSizes[dockIndex]) < 0.01d)
                return;

            _lastMeasuredAxisSizes[dockIndex] = axisSize;

            // Автоматически паркуем закрытую панель за пределы экрана при первичной разметке и ресайзе окна/контента
            if (!IsDrawerOpen(dock) && !_isDrawerAnimating[dockIndex])
                ParkDrawerClosedImmediate(dock, axisSize);
        }

        private bool TryGetDockFromElement(object sender, out Dock dock)
        {
            if (ReferenceEquals(sender, _leftDrawerElement))
            {
                dock = Dock.Left;
                return true;
            }

            if (ReferenceEquals(sender, _topDrawerElement))
            {
                dock = Dock.Top;
                return true;
            }

            if (ReferenceEquals(sender, _rightDrawerElement))
            {
                dock = Dock.Right;
                return true;
            }

            if (ReferenceEquals(sender, _bottomDrawerElement))
            {
                dock = Dock.Bottom;
                return true;
            }

            dock = default;
            return false;
        }

        private static TranslateTransform? EnsureTranslateTransform(FrameworkElement? element)
        {
            if (element is null)
                return null;

            if (element.RenderTransform is TranslateTransform existing && !existing.IsFrozen)
                return existing;

            var transform = new TranslateTransform();
            element.RenderTransform = transform;
            return transform;
        }

        private void OnDrawerElementPreviewMouseDown(object sender, MouseButtonEventArgs e) => ReactToFocus(sender);

        private void OnDrawerElementGotFocus(object sender, RoutedEventArgs e) => ReactToFocus(sender);

        private void ReactToFocus(object sender)
        {
            if (TryGetDockFromElement(sender, out var dock))
                BringDrawerToFront(dock);
        }

        private void OnContentCoverMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isCoverMouseDown = true;
            e.Handled = true;
        }

        private void OnContentCoverMouseLeave(object sender, MouseEventArgs e)
        {
            _isCoverMouseDown = false;
        }

        private void OnContentCoverMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isCoverMouseDown)
                return;

            _isCoverMouseDown = false;
            e.Handled = true;

            try
            {
                _lockZIndexes = true;

                if (IsLeftDrawerOpen && LeftDrawerCloseOnClickAway && ActualLeftDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsLeftDrawerOpenProperty, false);

                if (IsRightDrawerOpen && RightDrawerCloseOnClickAway && ActualRightDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsRightDrawerOpenProperty, false);

                if (IsTopDrawerOpen && TopDrawerCloseOnClickAway && ActualTopDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsTopDrawerOpenProperty, false);

                if (IsBottomDrawerOpen && BottomDrawerCloseOnClickAway && ActualBottomDrawerOpenMode == DrawerHostOpenMode.Modal)
                    SetCurrentValue(IsBottomDrawerOpenProperty, false);
            }
            finally
            {
                _lockZIndexes = false;
            }
        }

        #endregion Жизненный цикл шаблона и обработка ввода

        #region Обработка изменений состояний, Z-Index и фокуса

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
                host.OnDrawerClosing(closingArgs);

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

            host.UpdateAggregateFlagsAndModalIsolation(wasModalOpenBefore, isOpening ? dock : null, useTransitions);
            host.AnimateOrSyncDrawer(dock, isOpening, useTransitions);
            host.SyncOverlay();
            host.UpdateVisualStates(useTransitions);

            if (isOpening)
                host.OnDrawerOpened(new DrawerOpenedEventArgs(dock, DrawerOpenedEvent));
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
                    // Лёгкий фокус на сам контейнер без обхода дочерних контролов (чтобы Escape работал с 0-й мс без фриза анимации)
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

            // Закрытые панели остаются в визуальном дереве, поэтому для них навигация строго None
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
                drawer.Focus();
        }

        private void CompleteDrawerOpenFocus(Dock dock)
        {
            if (!IsLoaded || !IsDrawerOpen(dock) || GetEffectiveOpenMode(dock) != DrawerHostOpenMode.Modal)
                return;

            var drawer = GetDrawerElement(dock);
            if (drawer is null)
                return;

            // Если пользователь сам не кликнул по конкретному полю во время выезда — переводим фокус на первый контрол
            if (!drawer.IsKeyboardFocusWithin || ReferenceEquals(Keyboard.FocusedElement, drawer))
            {
                if (!drawer.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)))
                    drawer.Focus();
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
                    if (!drawer.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)))
                        drawer.Focus();
                }
            }));
        }

        private void RestorePreviousFocus()
        {
            if (_restoreFocusElement is null)
                return;

            var targetRef = _restoreFocusElement;
            _restoreFocusElement = null;

            if (targetRef.TryGetTarget(out var element) && element is UIElement uiElement && uiElement.IsVisible && uiElement.IsEnabled)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
                {
                    if (!IsAnyModalDrawerOpen)
                        Keyboard.Focus(element);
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

        #endregion Обработка изменений состояний, Z-Index и фокуса


        #region Обработчики команд

        private void OpenDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
                SetDrawerOpen(dock, true);
            else if (e.Parameter is null)
                SetAllDrawersOpen(true);

            e.Handled = true;
        }

        private void CloseDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
                SetDrawerOpen(dock, false);
            else if (e.Parameter is null)
                SetAllDrawersOpen(false);

            e.Handled = true;
        }

        private void ToggleDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
                SetDrawerOpen(dock, !IsDrawerOpen(dock));
            else if (e.Parameter is null)
                SetAllDrawersOpen(!IsAnyDrawerOpen);

            e.Handled = true;
        }

        private void SetDrawerOpen(Dock dock, bool value)
        {
            var property = dock switch
            {
                Dock.Left => IsLeftDrawerOpenProperty,
                Dock.Top => IsTopDrawerOpenProperty,
                Dock.Right => IsRightDrawerOpenProperty,
                Dock.Bottom => IsBottomDrawerOpenProperty,
                _ => throw new ArgumentOutOfRangeException(nameof(dock), dock, null)
            };

            SetCurrentValue(property, value);
        }

        private void SetAllDrawersOpen(bool value)
        {
            try
            {
                _lockZIndexes = true;
                SetCurrentValue(IsLeftDrawerOpenProperty, value);
                SetCurrentValue(IsTopDrawerOpenProperty, value);
                SetCurrentValue(IsRightDrawerOpenProperty, value);
                SetCurrentValue(IsBottomDrawerOpenProperty, value);
            }
            finally
            {
                _lockZIndexes = false;
                if (value)
                    RefreshZIndexes();
            }
        }

        private static bool TryResolveDock(object? parameter, out Dock dock)
        {
            if (parameter is Dock directDock)
            {
                dock = directDock;
                return true;
            }

            if (parameter is string dockText && Enum.TryParse(dockText, ignoreCase: true, out dock))
                return true;

            dock = default;
            return false;
        }

        #endregion Обработчики команд
    }
}