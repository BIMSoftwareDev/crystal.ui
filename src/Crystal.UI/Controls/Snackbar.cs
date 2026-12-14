using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    [ContentProperty(nameof(Message))]
    [TemplatePart(Name = ToastHostPartName, Type = typeof(FrameworkElement))]
    public class Snackbar : Control
    {
        public const string ToastHostPartName = "PART_ToastHost";

        private const double _defaultSlideOffset = 36.0;
        private const double _horizontalMultiplier = 1.45;
        private const double _centerSlideFactor = 0.6;

        private static readonly CubicEase _defaultSlideEnterEase = CreateFrozenCubicEase(EasingMode.EaseOut);
        private static readonly SineEase _defaultSlideExitEase = CreateFrozenSineEase(EasingMode.EaseIn);
        private static readonly SineEase _defaultOpacityEase = CreateFrozenSineEase(EasingMode.EaseInOut);

        public static readonly RoutedUICommand CloseCommand =
            new("Close Snackbar", nameof(CloseCommand), typeof(Snackbar));

        private FrameworkElement? _toastHost;
        private TranslateTransform? _slideTransform;
        private ScaleTransform? _scaleTransform;
        private SnackbarMessage? _deactivatingMessage;
        private Action? _messageQueueCleanup;
        private int _animationGeneration;
        private bool _isDeactivating;

        static Snackbar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Snackbar),
                new FrameworkPropertyMetadata(typeof(Snackbar)));

            CommandManager.RegisterClassCommandBinding(
                typeof(Snackbar),
                new CommandBinding(CloseCommand, OnCloseCommandExecuted, OnCloseCommandCanExecute));
        }

        public Snackbar()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            IsVisibleChanged += OnIsVisibleChanged;
        }

        #region Message & MessageQueue

        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(SnackbarMessage),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public SnackbarMessage? Message
        {
            get => (SnackbarMessage?)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        public static readonly DependencyProperty MessageQueueProperty =
            DependencyProperty.Register(
                nameof(MessageQueue),
                typeof(SnackbarMessageQueue),
                typeof(Snackbar),
                new PropertyMetadata(null, OnMessageQueueChanged),
                ValidateMessageQueueValue);

        public SnackbarMessageQueue? MessageQueue
        {
            get => (SnackbarMessageQueue?)GetValue(MessageQueueProperty);
            set => SetValue(MessageQueueProperty, value);
        }

        private static bool ValidateMessageQueueValue(object? value)
        {
            return value is null ||
                   (value is SnackbarMessageQueue queue && queue.Dispatcher == Dispatcher.CurrentDispatcher);
        }

        private static void OnMessageQueueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var snackbar = (Snackbar)d;
            snackbar.DetachFromQueue();

            if (snackbar.IsLoaded && e.NewValue is SnackbarMessageQueue queue)
            {
                snackbar.AttachToQueue(queue);
            }
        }

        #endregion Message & MessageQueue

        #region IsActive & Events

        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(
                nameof(IsActive),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false, OnIsActivePropertyChanged));

        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }

        public static readonly RoutedEvent IsActiveChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(IsActiveChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<bool>),
                typeof(Snackbar));

        public event RoutedPropertyChangedEventHandler<bool> IsActiveChanged
        {
            add => AddHandler(IsActiveChangedEvent, value);
            remove => RemoveHandler(IsActiveChangedEvent, value);
        }

        public static readonly RoutedEvent DeactivateStoryboardCompletedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DeactivateStoryboardCompleted),
                RoutingStrategy.Bubble,
                typeof(SnackbarMessageEventHandler),
                typeof(Snackbar));

        public event SnackbarMessageEventHandler DeactivateStoryboardCompleted
        {
            add => AddHandler(DeactivateStoryboardCompletedEvent, value);
            remove => RemoveHandler(DeactivateStoryboardCompletedEvent, value);
        }

        #endregion IsActive & Events

        #region Kind, Appearance, Placement, SlideDirection & Geometry

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(SnackbarKind),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarKind.Default));

        public SnackbarKind Kind
        {
            get => (SnackbarKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public static readonly DependencyProperty AppearanceProperty =
            DependencyProperty.Register(
                nameof(Appearance),
                typeof(SnackbarAppearance),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarAppearance.Surface));

        public SnackbarAppearance Appearance
        {
            get => (SnackbarAppearance)GetValue(AppearanceProperty);
            set => SetValue(AppearanceProperty, value);
        }

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(SnackbarPlacement),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarPlacement.BottomCenter));

        public SnackbarPlacement Placement
        {
            get => (SnackbarPlacement)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        public static readonly DependencyProperty SlideDirectionProperty =
            DependencyProperty.Register(
                nameof(SlideDirection),
                typeof(SnackbarSlideDirection),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarSlideDirection.Auto));

        public SnackbarSlideDirection SlideDirection
        {
            get => (SnackbarSlideDirection)GetValue(SlideDirectionProperty);
            set => SetValue(SlideDirectionProperty, value);
        }

        /// <summary>
        /// Дистанция скольжения в пикселях при проявлении/растворении (по умолчанию 36).
        /// Если задать <see cref="double.NaN"/>, карточка выезжает на полную собственную ширину/высоту из-за края.
        /// Если задать 0 — работает только чистый плавный Opacity без сдвига.
        /// </summary>
        public static readonly DependencyProperty SlideOffsetProperty =
            DependencyProperty.Register(
                nameof(SlideOffset),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(_defaultSlideOffset));

        public double SlideOffset
        {
            get => (double)GetValue(SlideOffsetProperty);
            set => SetValue(SlideOffsetProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(Snackbar),
                new PropertyMetadata(new CornerRadius(8)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty MaxToastWidthProperty =
            DependencyProperty.Register(
                nameof(MaxToastWidth),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(420d));

        public double MaxToastWidth
        {
            get => (double)GetValue(MaxToastWidthProperty);
            set => SetValue(MaxToastWidthProperty, value);
        }

        public static readonly DependencyProperty MinToastWidthProperty =
            DependencyProperty.Register(
                nameof(MinToastWidth),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(280d));

        public double MinToastWidth
        {
            get => (double)GetValue(MinToastWidthProperty);
            set => SetValue(MinToastWidthProperty, value);
        }

        #endregion Kind, Appearance, Placement, SlideDirection & Geometry

        #region Buttons, Icons & Behavior

        public static readonly DependencyProperty ActionButtonStyleProperty =
            DependencyProperty.Register(
                nameof(ActionButtonStyle),
                typeof(Style),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public Style? ActionButtonStyle
        {
            get => (Style?)GetValue(ActionButtonStyleProperty);
            set => SetValue(ActionButtonStyleProperty, value);
        }

        public static readonly DependencyProperty ActionButtonPlacementProperty =
            DependencyProperty.Register(
                nameof(ActionButtonPlacement),
                typeof(SnackbarActionButtonPlacementMode),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarActionButtonPlacementMode.Auto));

        public SnackbarActionButtonPlacementMode ActionButtonPlacement
        {
            get => (SnackbarActionButtonPlacementMode)GetValue(ActionButtonPlacementProperty);
            set => SetValue(ActionButtonPlacementProperty, value);
        }

        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.Register(
                nameof(IsClosable),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false));

        public bool IsClosable
        {
            get => (bool)GetValue(IsClosableProperty);
            set => SetValue(IsClosableProperty, value);
        }

        public static readonly DependencyProperty CloseButtonCommandProperty =
            DependencyProperty.Register(
                nameof(CloseButtonCommand),
                typeof(ICommand),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public ICommand? CloseButtonCommand
        {
            get => (ICommand?)GetValue(CloseButtonCommandProperty);
            set => SetValue(CloseButtonCommandProperty, value);
        }

        public static readonly DependencyProperty CloseButtonCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CloseButtonCommandParameter),
                typeof(object),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public object? CloseButtonCommandParameter
        {
            get => GetValue(CloseButtonCommandParameterProperty);
            set => SetValue(CloseButtonCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseButtonStyleProperty =
            DependencyProperty.Register(
                nameof(CloseButtonStyle),
                typeof(Style),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public Style? CloseButtonStyle
        {
            get => (Style?)GetValue(CloseButtonStyleProperty);
            set => SetValue(CloseButtonStyleProperty, value);
        }

        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(true));

        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, value);
        }

        public static readonly DependencyProperty FadeBackgroundProperty =
            DependencyProperty.Register(
                nameof(FadeBackground),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false));

        public bool FadeBackground
        {
            get => (bool)GetValue(FadeBackgroundProperty);
            set => SetValue(FadeBackgroundProperty, value);
        }

        #endregion Buttons, Icons & Behavior

        #region Animation Settings (Durations & Easing)

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(true));

        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, value);
        }

        public static readonly DependencyProperty ActivateDurationProperty =
            DependencyProperty.Register(
                nameof(ActivateDuration),
                typeof(TimeSpan),
                typeof(Snackbar),
                new PropertyMetadata(TimeSpan.FromMilliseconds(250)));

        public TimeSpan ActivateDuration
        {
            get => (TimeSpan)GetValue(ActivateDurationProperty);
            set => SetValue(ActivateDurationProperty, value);
        }

        public static readonly DependencyProperty DeactivateDurationProperty =
            DependencyProperty.Register(
                nameof(DeactivateDuration),
                typeof(TimeSpan),
                typeof(Snackbar),
                new PropertyMetadata(TimeSpan.FromMilliseconds(250)));

        public TimeSpan DeactivateDuration
        {
            get => (TimeSpan)GetValue(DeactivateDurationProperty);
            set => SetValue(DeactivateDurationProperty, value);
        }

        public static readonly DependencyProperty ActivateEasingProperty =
            DependencyProperty.Register(
                nameof(ActivateEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public IEasingFunction? ActivateEasing
        {
            get => (IEasingFunction?)GetValue(ActivateEasingProperty);
            set => SetValue(ActivateEasingProperty, value);
        }

        public static readonly DependencyProperty DeactivateEasingProperty =
            DependencyProperty.Register(
                nameof(DeactivateEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public IEasingFunction? DeactivateEasing
        {
            get => (IEasingFunction?)GetValue(DeactivateEasingProperty);
            set => SetValue(DeactivateEasingProperty, value);
        }

        public static readonly DependencyProperty OpacityEasingProperty =
            DependencyProperty.Register(
                nameof(OpacityEasing),
                typeof(IEasingFunction),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public IEasingFunction? OpacityEasing
        {
            get => (IEasingFunction?)GetValue(OpacityEasingProperty);
            set => SetValue(OpacityEasingProperty, value);
        }

        #endregion Animation Settings (Durations & Easing)

        public override void OnApplyTemplate()
        {
            ++_animationGeneration;
            _isDeactivating = false;
            base.OnApplyTemplate();

            _toastHost = GetTemplateChild(ToastHostPartName) as FrameworkElement;

            if (_toastHost is not null)
            {
                _scaleTransform = new ScaleTransform(1.0, 1.0);
                _slideTransform = new TranslateTransform(0.0, 0.0);

                var group = new TransformGroup();
                group.Children.Add(_scaleTransform);
                group.Children.Add(_slideTransform);

                _toastHost.RenderTransformOrigin = new Point(0.5, 0.5);
                _toastHost.RenderTransform = group;

                if (IsActive)
                {
                    var designMode = DesignerProperties.GetIsInDesignMode(this);
                    ApplyVisualState(active: true, animate: !designMode);
                }
                else
                {
                    ApplyVisualState(active: false, animate: false);
                }
            }
            else
            {
                _scaleTransform = null;
                _slideTransform = null;
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (MessageQueue is { } queue)
            {
                AttachToQueue(queue);
                queue.NotifySnackbarStateChanged();
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            ++_animationGeneration;
            _isDeactivating = false;
            DetachFromQueue();
        }

        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
                MessageQueue?.NotifySnackbarStateChanged();
        }

        private void AttachToQueue(SnackbarMessageQueue queue)
        {
            if (_messageQueueCleanup is not null)
                return;

            _messageQueueCleanup = queue.Pair(this);
        }

        private void DetachFromQueue()
        {
            _messageQueueCleanup?.Invoke();
            _messageQueueCleanup = null;
        }

        private static void OnCloseCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is not Snackbar snackbar)
            {
                e.CanExecute = false;
                return;
            }

            if (snackbar.CloseButtonCommand is { } cmd)
            {
                e.CanExecute = cmd.CanExecute(snackbar.CloseButtonCommandParameter);
                return;
            }

            e.CanExecute = snackbar.IsActive;
        }

        private static void OnCloseCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not Snackbar snackbar)
                return;

            if (snackbar.CloseButtonCommand is { } cmd)
            {
                if (cmd.CanExecute(snackbar.CloseButtonCommandParameter))
                    cmd.Execute(snackbar.CloseButtonCommandParameter);
                return;
            }

            if (snackbar.MessageQueue is { } queue && queue.IsShowingOn(snackbar))
            {
                queue.DismissCurrent();
            }
            else
            {
                snackbar.SetCurrentValue(IsActiveProperty, false);
            }
        }

        private static void OnIsActivePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var snackbar = (Snackbar)d;
            var oldValue = (bool)e.OldValue;
            var newValue = (bool)e.NewValue;

            var designMode = DesignerProperties.GetIsInDesignMode(snackbar);
            snackbar.ApplyVisualState(newValue, animate: !designMode);
            snackbar.RaiseEvent(new RoutedPropertyChangedEventArgs<bool>(oldValue, newValue, IsActiveChangedEvent));
        }

        private void ApplyVisualState(bool active, bool animate)
        {
            var generation = ++_animationGeneration;

            if (_toastHost is null || _slideTransform is null || _scaleTransform is null)
                return;

            var useAnimations = animate && IsAnimationEnabled;

            if (active)
            {
                var wasMidExit = _isDeactivating &&
                                 _toastHost.Visibility == Visibility.Visible &&
                                 _toastHost.Opacity > 0.01;

                _isDeactivating = false;
                _deactivatingMessage = null;
                _toastHost.Visibility = Visibility.Visible;

                if (!useAnimations || ActivateDuration <= TimeSpan.Zero)
                {
                    ClearTransformAnimations();
                    _toastHost.BeginAnimation(OpacityProperty, null);
                    _toastHost.Opacity = 1.0;
                    return;
                }

                if (wasMidExit)
                {
                    var slideEase = ActivateEasing ?? _defaultSlideEnterEase;
                    var fadeEase = OpacityEasing ?? _defaultOpacityEase;
                    var duration = new Duration(ActivateDuration);

                    _toastHost.BeginAnimation(
                        OpacityProperty,
                        new DoubleAnimation(1.0, duration) { EasingFunction = fadeEase });

                    _slideTransform.BeginAnimation(
                        TranslateTransform.XProperty,
                        new DoubleAnimation(0.0, duration) { EasingFunction = slideEase });

                    _slideTransform.BeginAnimation(
                        TranslateTransform.YProperty,
                        new DoubleAnimation(0.0, duration) { EasingFunction = slideEase });

                    var restoreScale = new DoubleAnimation(1.0, duration) { EasingFunction = slideEase };
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, restoreScale);
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, restoreScale);
                    return;
                }

                // Фаза 1: держим Opacity = 0 на время верстки шаблона и создания буфера тени
                ClearTransformAnimations();
                _toastHost.BeginAnimation(OpacityProperty, null);
                _toastHost.Opacity = 0.0;

                // Фаза 2: стартуем синхронную пару Slide + Opacity сразу после готовности дерева
                Dispatcher.BeginInvoke(
                    DispatcherPriority.Loaded,
                    new Action(() => StartEnterAnimation(generation)));
            }
            else
            {
                _deactivatingMessage = Message;

                if (!useAnimations ||
                    DeactivateDuration <= TimeSpan.Zero ||
                    _toastHost.Visibility != Visibility.Visible ||
                    _toastHost.Opacity <= 0.01)
                {
                    FinishDeactivation();
                    return;
                }

                _isDeactivating = true;

                var slideEase = DeactivateEasing ?? _defaultSlideExitEase;
                var fadeEase = OpacityEasing ?? _defaultOpacityEase;
                var duration = new Duration(DeactivateDuration);
                var (offsetX, offsetY, useScale) = ComputeSlideVector(isExit: true);

                var exitOpacityAnim = new DoubleAnimation(0.0, duration)
                {
                    EasingFunction = fadeEase
                };
                exitOpacityAnim.Completed += (_, _) =>
                {
                    if (generation == _animationGeneration && !IsActive)
                    {
                        FinishDeactivation();
                    }
                };

                _toastHost.BeginAnimation(OpacityProperty, exitOpacityAnim);

                _slideTransform.BeginAnimation(
                    TranslateTransform.XProperty,
                    new DoubleAnimation(offsetX, duration) { EasingFunction = slideEase });

                _slideTransform.BeginAnimation(
                    TranslateTransform.YProperty,
                    new DoubleAnimation(offsetY, duration) { EasingFunction = slideEase });

                if (useScale)
                {
                    var scaleAnim = new DoubleAnimation(0.96, duration) { EasingFunction = slideEase };
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                    _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
                }
            }
        }

        private void StartEnterAnimation(int generation)
        {
            if (generation != _animationGeneration ||
                !IsActive ||
                _toastHost is null ||
                _slideTransform is null ||
                _scaleTransform is null)
            {
                return;
            }

            _toastHost.UpdateLayout();

            var slideEase = ActivateEasing ?? _defaultSlideEnterEase;
            var fadeEase = OpacityEasing ?? _defaultOpacityEase;
            var (offsetX, offsetY, useScale) = ComputeSlideVector(isExit: false);
            var duration = new Duration(ActivateDuration);

            _slideTransform.X = offsetX;
            _slideTransform.Y = offsetY;

            // Плавный Opacity 0 -> 1 на протяжении всей длительности скольжения с нулевой производной на старте
            _toastHost.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(0.0, 1.0, duration) { EasingFunction = fadeEase });

            if (Math.Abs(offsetX) > 0.01)
            {
                _slideTransform.BeginAnimation(
                    TranslateTransform.XProperty,
                    new DoubleAnimation(offsetX, 0.0, duration) { EasingFunction = slideEase });
            }

            if (Math.Abs(offsetY) > 0.01)
            {
                _slideTransform.BeginAnimation(
                    TranslateTransform.YProperty,
                    new DoubleAnimation(offsetY, 0.0, duration) { EasingFunction = slideEase });
            }

            if (useScale)
            {
                var scaleAnim = new DoubleAnimation(0.95, 1.0, duration) { EasingFunction = slideEase };
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }
        }

        private (double OffsetX, double OffsetY, bool UseScale) ComputeSlideVector(bool isExit)
        {
            var configuredOffset = SlideOffset;
            var fullEdgeSlide = double.IsNaN(configuredOffset);

            double verticalDistance;
            double horizontalDistance;

            if (fullEdgeSlide)
            {
                var width = _toastHost is { ActualWidth: > 1.0 }
                    ? _toastHost.ActualWidth
                    : (_toastHost is { DesiredSize.Width: > 1.0 } ? _toastHost.DesiredSize.Width : Math.Max(MinToastWidth, 280.0));

                var height = _toastHost is { ActualHeight: > 1.0 }
                    ? _toastHost.ActualHeight
                    : (_toastHost is { DesiredSize.Height: > 1.0 } ? _toastHost.DesiredSize.Height : 48.0);

                var pad = Padding;
                verticalDistance = height + Math.Max(pad.Top, pad.Bottom);
                horizontalDistance = width + Math.Max(pad.Left, pad.Right);
            }
            else
            {
                var baseDist = Math.Max(0.0, configuredOffset) * (isExit ? 0.75 : 1.0);
                verticalDistance = baseDist;
                horizontalDistance = baseDist * _horizontalMultiplier;
            }

            var centerDistance = (fullEdgeSlide ? _defaultSlideOffset : Math.Max(0.0, configuredOffset)) * _centerSlideFactor;
            var placement = Placement;
            var direction = SlideDirection;

            if (direction == SnackbarSlideDirection.Vertical)
            {
                return placement switch
                {
                    SnackbarPlacement.TopCenter or SnackbarPlacement.TopLeft or SnackbarPlacement.TopRight =>
                        (0.0, -verticalDistance, false),
                    SnackbarPlacement.BottomCenter or SnackbarPlacement.BottomLeft or SnackbarPlacement.BottomRight =>
                        (0.0, +verticalDistance, false),
                    _ => (0.0, -centerDistance, true)
                };
            }

            if (direction == SnackbarSlideDirection.Horizontal)
            {
                return placement switch
                {
                    SnackbarPlacement.TopLeft or SnackbarPlacement.BottomLeft =>
                        (-horizontalDistance, 0.0, false),
                    _ =>
                        (+horizontalDistance, 0.0, false)
                };
            }

            return placement switch
            {
                SnackbarPlacement.TopCenter => (0.0, -verticalDistance, false),
                SnackbarPlacement.BottomCenter => (0.0, +verticalDistance, false),
                SnackbarPlacement.TopRight or SnackbarPlacement.BottomRight => (+horizontalDistance, 0.0, false),
                SnackbarPlacement.TopLeft or SnackbarPlacement.BottomLeft => (-horizontalDistance, 0.0, false),
                _ => (0.0, -centerDistance, true)
            };
        }

        private void FinishDeactivation()
        {
            _isDeactivating = false;

            if (_toastHost is not null)
            {
                ClearTransformAnimations();
                _toastHost.BeginAnimation(OpacityProperty, null);
                _toastHost.Opacity = 0.0;
                _toastHost.Visibility = Visibility.Collapsed;
            }

            var completedMessage = _deactivatingMessage;
            _deactivatingMessage = null;
            RaiseEvent(new SnackbarMessageEventArgs(DeactivateStoryboardCompletedEvent, this, completedMessage));
        }

        private void ClearTransformAnimations()
        {
            if (_slideTransform is not null)
            {
                _slideTransform.BeginAnimation(TranslateTransform.XProperty, null);
                _slideTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _slideTransform.X = 0.0;
                _slideTransform.Y = 0.0;
            }

            if (_scaleTransform is not null)
            {
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                _scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                _scaleTransform.ScaleX = 1.0;
                _scaleTransform.ScaleY = 1.0;
            }
        }

        private static CubicEase CreateFrozenCubicEase(EasingMode mode)
        {
            var ease = new CubicEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }

        private static SineEase CreateFrozenSineEase(EasingMode mode)
        {
            var ease = new SineEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }
    }
}