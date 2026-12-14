using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    public enum PopupBoxPlacementMode
    {
        BottomAndAlignLeftEdges,
        BottomAndAlignRightEdges,
        BottomAndAlignCentres,
        TopAndAlignLeftEdges,
        TopAndAlignRightEdges,
        TopAndAlignCentres,
        LeftAndAlignTopEdges,
        LeftAndAlignBottomEdges,
        LeftAndAlignMiddles,
        RightAndAlignTopEdges,
        RightAndAlignBottomEdges,
        RightAndAlignMiddles,
    }

    public enum PopupBoxPopupMode
    {
        Click,
        MouseOver,
        MouseOverEager
    }

    [TemplatePart(Name = PopupPartName, Type = typeof(PopupEx))]
    [TemplatePart(Name = PopupContentControlPartName, Type = typeof(ContentControl))]
    [TemplatePart(Name = TogglePartName, Type = typeof(ToggleButton))]
    [TemplateVisualState(GroupName = "PopupStates", Name = PopupIsOpenStateName)]
    [TemplateVisualState(GroupName = "PopupStates", Name = PopupIsClosedStateName)]
    [ContentProperty(nameof(PopupContent))]
    public class PopupBox : ContentControl
    {
        public const string PopupPartName = "PART_Popup";
        public const string TogglePartName = "PART_Toggle";
        public const string PopupContentControlPartName = "PART_PopupContentControl";
        public const string PopupIsOpenStateName = "IsOpen";
        public const string PopupIsClosedStateName = "IsClosed";

        public static readonly RoutedCommand ClosePopupCommand = new(nameof(ClosePopupCommand), typeof(PopupBox));

        private static readonly SineEase _sharedSineEase = CreateFrozenSineEase();

        private PopupEx? _popup;
        private ContentControl? _popupContentControl;
        private ToggleButton? _toggleButton;
        private Point _popupPointFromLastRequest;
        private Point _lastRelativePosition;
        private bool _isLayoutUpdatedSubscribed;

        static PopupBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(typeof(PopupBox)));
            ToolTipService.IsEnabledProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(null, CoerceToolTipIsEnabled));

            CommandManager.RegisterClassCommandBinding(
                typeof(PopupBox),
                new CommandBinding(ClosePopupCommand, OnClosePopupCommandExecuted));

            EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
            EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseButtonDown), true);
        }

        public PopupBox()
        {
            Unloaded += OnUnloaded;
        }

        #region Toggle Properties

        public static readonly DependencyProperty ToggleContentProperty =
            DependencyProperty.Register(nameof(ToggleContent), typeof(object), typeof(PopupBox), new PropertyMetadata(null));

        public object? ToggleContent
        {
            get => GetValue(ToggleContentProperty);
            set => SetValue(ToggleContentProperty, value);
        }

        public static readonly DependencyProperty ToggleContentTemplateProperty =
            DependencyProperty.Register(nameof(ToggleContentTemplate), typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata(null));

        public DataTemplate? ToggleContentTemplate
        {
            get => (DataTemplate?)GetValue(ToggleContentTemplateProperty);
            set => SetValue(ToggleContentTemplateProperty, value);
        }

        public static readonly DependencyProperty ToggleCheckedContentProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContent), typeof(object), typeof(PopupBox), new PropertyMetadata(null));

        public object? ToggleCheckedContent
        {
            get => GetValue(ToggleCheckedContentProperty);
            set => SetValue(ToggleCheckedContentProperty, value);
        }

        public static readonly DependencyProperty ToggleCheckedContentTemplateProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContentTemplate), typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata(null));

        public DataTemplate? ToggleCheckedContentTemplate
        {
            get => (DataTemplate?)GetValue(ToggleCheckedContentTemplateProperty);
            set => SetValue(ToggleCheckedContentTemplateProperty, value);
        }

        public static readonly DependencyProperty ToggleCheckedContentCommandProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContentCommand), typeof(ICommand), typeof(PopupBox), new PropertyMetadata(null));

        public ICommand? ToggleCheckedContentCommand
        {
            get => (ICommand?)GetValue(ToggleCheckedContentCommandProperty);
            set => SetValue(ToggleCheckedContentCommandProperty, value);
        }

        public static readonly DependencyProperty ToggleCheckedContentCommandParameterProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContentCommandParameter), typeof(object), typeof(PopupBox), new PropertyMetadata(null));

        public object? ToggleCheckedContentCommandParameter
        {
            get => GetValue(ToggleCheckedContentCommandParameterProperty);
            set => SetValue(ToggleCheckedContentCommandParameterProperty, value);
        }

        public static readonly DependencyProperty ToggleStyleProperty =
            DependencyProperty.Register(nameof(ToggleStyle), typeof(Style), typeof(PopupBox), new PropertyMetadata(null));

        public Style? ToggleStyle
        {
            get => (Style?)GetValue(ToggleStyleProperty);
            set => SetValue(ToggleStyleProperty, value);
        }

        #endregion Toggle Properties

        #region Popup Content & Appearance Properties

        public static readonly DependencyProperty PopupContentProperty =
            DependencyProperty.Register(nameof(PopupContent), typeof(object), typeof(PopupBox), new PropertyMetadata(null));

        public object? PopupContent
        {
            get => GetValue(PopupContentProperty);
            set => SetValue(PopupContentProperty, value);
        }

        public static readonly DependencyProperty PopupContentTemplateProperty =
            DependencyProperty.Register(nameof(PopupContentTemplate), typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata(null));

        public DataTemplate? PopupContentTemplate
        {
            get => (DataTemplate?)GetValue(PopupContentTemplateProperty);
            set => SetValue(PopupContentTemplateProperty, value);
        }

        public static readonly DependencyProperty PopupBackgroundProperty =
            DependencyProperty.Register(nameof(PopupBackground), typeof(Brush), typeof(PopupBox), new PropertyMetadata(null));

        public Brush? PopupBackground
        {
            get => (Brush?)GetValue(PopupBackgroundProperty);
            set => SetValue(PopupBackgroundProperty, value);
        }

        public static readonly DependencyProperty PopupBorderBrushProperty =
            DependencyProperty.Register(nameof(PopupBorderBrush), typeof(Brush), typeof(PopupBox), new PropertyMetadata(null));

        public Brush? PopupBorderBrush
        {
            get => (Brush?)GetValue(PopupBorderBrushProperty);
            set => SetValue(PopupBorderBrushProperty, value);
        }

        public static readonly DependencyProperty PopupBorderThicknessProperty =
            DependencyProperty.Register(nameof(PopupBorderThickness), typeof(Thickness), typeof(PopupBox), new PropertyMetadata(new Thickness(1d)));

        public Thickness PopupBorderThickness
        {
            get => (Thickness)GetValue(PopupBorderThicknessProperty);
            set => SetValue(PopupBorderThicknessProperty, value);
        }

        public static readonly DependencyProperty PopupForegroundProperty =
            DependencyProperty.Register(nameof(PopupForeground), typeof(Brush), typeof(PopupBox), new PropertyMetadata(null));

        public Brush? PopupForeground
        {
            get => (Brush?)GetValue(PopupForegroundProperty);
            set => SetValue(PopupForegroundProperty, value);
        }

        public static readonly DependencyProperty PopupUniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(PopupUniformCornerRadius),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(0d),
                IsValidCornerRadius);

        public double PopupUniformCornerRadius
        {
            get => (double)GetValue(PopupUniformCornerRadiusProperty);
            set => SetValue(PopupUniformCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty PopupElevationProperty =
            DependencyProperty.Register(nameof(PopupElevation), typeof(Elevation), typeof(PopupBox), new PropertyMetadata(Elevation.None, OnPlacementPropertyChanged));

        public Elevation PopupElevation
        {
            get => (Elevation)GetValue(PopupElevationProperty);
            set => SetValue(PopupElevationProperty, value);
        }

        #endregion Popup Content & Appearance Properties

        #region Behavior & Placement Properties

        public static readonly DependencyProperty IsPopupOpenProperty =
            DependencyProperty.Register(
                nameof(IsPopupOpen),
                typeof(bool),
                typeof(PopupBox),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsPopupOpenChanged));

        public bool IsPopupOpen
        {
            get => (bool)GetValue(IsPopupOpenProperty);
            set => SetValue(IsPopupOpenProperty, value);
        }

        public static readonly DependencyProperty StaysOpenProperty =
            DependencyProperty.Register(nameof(StaysOpen), typeof(bool), typeof(PopupBox), new PropertyMetadata(false));

        public bool StaysOpen
        {
            get => (bool)GetValue(StaysOpenProperty);
            set => SetValue(StaysOpenProperty, value);
        }

        public static readonly DependencyProperty PlacementModeProperty =
            DependencyProperty.Register(
                nameof(PlacementMode),
                typeof(PopupBoxPlacementMode),
                typeof(PopupBox),
                new PropertyMetadata(PopupBoxPlacementMode.BottomAndAlignLeftEdges, OnPlacementPropertyChanged));

        public PopupBoxPlacementMode PlacementMode
        {
            get => (PopupBoxPlacementMode)GetValue(PlacementModeProperty);
            set => SetValue(PlacementModeProperty, value);
        }

        public static readonly DependencyProperty AllowFlippingProperty =
            DependencyProperty.Register(
                nameof(AllowFlipping),
                typeof(bool),
                typeof(PopupBox),
                new PropertyMetadata(true, OnPlacementPropertyChanged));

        /// <summary>
        /// Автоматически перекидывать попап на противоположную сторону, если у края экрана не хватает места.
        /// </summary>
        public bool AllowFlipping
        {
            get => (bool)GetValue(AllowFlippingProperty);
            set => SetValue(AllowFlippingProperty, value);
        }

        public static readonly DependencyProperty SideOffsetProperty =
            DependencyProperty.Register(
                nameof(SideOffset),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(4d, OnPlacementPropertyChanged));

        /// <summary>
        /// Отступ поверхности попапа от кнопки-триггера вдоль направления открытия (аналог sideOffset в shadcn).
        /// </summary>
        public double SideOffset
        {
            get => (double)GetValue(SideOffsetProperty);
            set => SetValue(SideOffsetProperty, value);
        }

        public static readonly DependencyProperty PopupHorizontalOffsetProperty =
            DependencyProperty.Register(
                nameof(PopupHorizontalOffset),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(0d, OnPlacementPropertyChanged));

        public double PopupHorizontalOffset
        {
            get => (double)GetValue(PopupHorizontalOffsetProperty);
            set => SetValue(PopupHorizontalOffsetProperty, value);
        }

        public static readonly DependencyProperty PopupVerticalOffsetProperty =
            DependencyProperty.Register(
                nameof(PopupVerticalOffset),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(0d, OnPlacementPropertyChanged));

        public double PopupVerticalOffset
        {
            get => (double)GetValue(PopupVerticalOffsetProperty);
            set => SetValue(PopupVerticalOffsetProperty, value);
        }

        public static readonly DependencyProperty PopupModeProperty =
            DependencyProperty.Register(
                nameof(PopupMode),
                typeof(PopupBoxPopupMode),
                typeof(PopupBox),
                new PropertyMetadata(PopupBoxPopupMode.Click, OnPopupModeChanged));

        public PopupBoxPopupMode PopupMode
        {
            get => (PopupBoxPopupMode)GetValue(PopupModeProperty);
            set => SetValue(PopupModeProperty, value);
        }

        public static readonly DependencyProperty IsUnfurlAnimationEnabledProperty =
            DependencyProperty.Register(nameof(IsUnfurlAnimationEnabled), typeof(bool), typeof(PopupBox), new PropertyMetadata(false));

        /// <summary>
        /// Включает каскадную анимацию кнопок для режима Floating FAB Speed-Dial.
        /// </summary>
        public bool IsUnfurlAnimationEnabled
        {
            get => (bool)GetValue(IsUnfurlAnimationEnabledProperty);
            set => SetValue(IsUnfurlAnimationEnabledProperty, value);
        }

        public static readonly DependencyProperty UnfurlOrientationProperty =
            DependencyProperty.Register(nameof(UnfurlOrientation), typeof(Orientation), typeof(PopupBox), new PropertyMetadata(Orientation.Vertical));

        public Orientation UnfurlOrientation
        {
            get => (Orientation)GetValue(UnfurlOrientationProperty);
            set => SetValue(UnfurlOrientationProperty, value);
        }

        #endregion Behavior & Placement Properties

        #region Routed Events

        public static readonly RoutedEvent ToggleCheckedContentClickEvent =
            EventManager.RegisterRoutedEvent(nameof(ToggleCheckedContentClick), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PopupBox));

        [Category("Behavior")]
        public event RoutedEventHandler ToggleCheckedContentClick
        {
            add => AddHandler(ToggleCheckedContentClickEvent, value);
            remove => RemoveHandler(ToggleCheckedContentClickEvent, value);
        }

        public static readonly RoutedEvent OpenedEvent =
            EventManager.RegisterRoutedEvent(nameof(Opened), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PopupBox));

        [Category("Behavior")]
        public event RoutedEventHandler Opened
        {
            add => AddHandler(OpenedEvent, value);
            remove => RemoveHandler(OpenedEvent, value);
        }

        public static readonly RoutedEvent ClosedEvent =
            EventManager.RegisterRoutedEvent(nameof(Closed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PopupBox));

        [Category("Behavior")]
        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        #endregion Routed Events

        public CustomPopupPlacementCallback PopupPlacementMethod => GetPopupPlacement;

        public override void OnApplyTemplate()
        {
            if (_toggleButton is not null)
                _toggleButton.PreviewMouseLeftButtonUp -= ToggleButtonOnPreviewMouseLeftButtonUp;

            if (_popup is not null)
                _popup.PreviewKeyDown -= PopupOnPreviewKeyDown;

            base.OnApplyTemplate();

            _popup = GetTemplateChild(PopupPartName) as PopupEx;
            _popupContentControl = GetTemplateChild(PopupContentControlPartName) as ContentControl;
            _toggleButton = GetTemplateChild(TogglePartName) as ToggleButton;

            if (_popup is not null)
            {
                _popup.CommandBindings.Clear();
                _popup.CommandBindings.Add(new CommandBinding(ClosePopupCommand, OnClosePopupCommandExecuted));
                _popup.PreviewKeyDown += PopupOnPreviewKeyDown;
            }

            if (_toggleButton is not null)
                _toggleButton.PreviewMouseLeftButtonUp += ToggleButtonOnPreviewMouseLeftButtonUp;

            VisualStateManager.GoToState(this, IsPopupOpen ? PopupIsOpenStateName : PopupIsClosedStateName, false);
        }

        protected override AutomationPeer OnCreateAutomationPeer() => new PopupBoxAutomationPeer(this);

        public void Close()
        {
            if (IsPopupOpen)
                SetCurrentValue(IsPopupOpenProperty, false);
        }

        protected virtual void OnToggleCheckedContentClick()
            => RaiseEvent(new RoutedEventArgs(ToggleCheckedContentClickEvent, this));

        protected virtual void OnOpened()
            => RaiseEvent(new RoutedEventArgs(OpenedEvent, this));

        protected virtual void OnClosed()
            => RaiseEvent(new RoutedEventArgs(ClosedEvent, this));

        private static void OnIsPopupOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var popupBox = (PopupBox)d;
            var isOpen = (bool)e.NewValue;

            popupBox.CoerceValue(ToolTipService.IsEnabledProperty);
            popupBox.UpdateLayoutUpdatedSubscription();

            if (popupBox.PopupMode == PopupBoxPopupMode.Click)
            {
                if (isOpen)
                {
                    Mouse.Capture(popupBox, CaptureMode.SubTree);
                }
                else if (ReferenceEquals(Mouse.Captured, popupBox))
                {
                    Mouse.Capture(null);
                }
            }

            if (popupBox.IsUnfurlAnimationEnabled)
                popupBox.AnimateChildrenIn(!isOpen);

            if (isOpen)
                popupBox._popup?.RefreshPosition();

            VisualStateManager.GoToState(popupBox, isOpen ? PopupIsOpenStateName : PopupIsClosedStateName, true);

            if (UIElementAutomationPeer.FromElement(popupBox) is PopupBoxAutomationPeer peer)
                peer.RaiseExpandCollapseAutomationEvent(!isOpen, isOpen);

            if (isOpen)
                popupBox.OnOpened();
            else
                popupBox.OnClosed();
        }

        private static void OnPlacementPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((PopupBox)d)._popup?.RefreshPosition();

        private static void OnPopupModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((PopupBox)d).UpdateLayoutUpdatedSubscription();

        private static void OnClosePopupCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is PopupBox popupBox)
            {
                popupBox.CloseAndRestoreFocus();
                e.Handled = true;
            }
            else if (sender is PopupEx { TemplatedParent: PopupBox owner })
            {
                owner.CloseAndRestoreFocus();
                e.Handled = true;
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            SetLayoutUpdatedSubscription(false);
            if (ReferenceEquals(Mouse.Captured, this))
                Mouse.Capture(null);
        }

        private void UpdateLayoutUpdatedSubscription()
        {
            var shouldSubscribe = IsPopupOpen
                && IsLoaded
                && PopupMode is PopupBoxPopupMode.MouseOver or PopupBoxPopupMode.MouseOverEager;

            SetLayoutUpdatedSubscription(shouldSubscribe);
        }

        private void SetLayoutUpdatedSubscription(bool subscribe)
        {
            if (_isLayoutUpdatedSubscribed == subscribe)
                return;

            if (subscribe)
                LayoutUpdated += OnLayoutUpdated;
            else
                LayoutUpdated -= OnLayoutUpdated;

            _isLayoutUpdatedSubscribed = subscribe;
        }

        private void OnLayoutUpdated(object? sender, EventArgs e)
        {
            if (_popupContentControl is null || _popup is null || !IsPopupOpen)
                return;

            var relativePosition = _popupContentControl.TranslatePoint(default, this);
            if (relativePosition != _lastRelativePosition)
            {
                _popup.RefreshPosition();
                _lastRelativePosition = _popupContentControl.TranslatePoint(default, this);
            }
        }

        #region Keyboard & Focus

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
            if (e.Handled)
                return;

            if (e.Key == Key.Escape && IsPopupOpen)
            {
                CloseAndRestoreFocus();
                e.Handled = true;
            }
            else if ((e.Key == Key.F4 || (e.Key == Key.System && e.SystemKey is Key.Down or Key.Up)) && IsEnabled)
            {
                SetCurrentValue(IsPopupOpenProperty, !IsPopupOpen);
                e.Handled = true;
            }
        }

        private void PopupOnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && IsPopupOpen)
            {
                CloseAndRestoreFocus();
                e.Handled = true;
            }
        }

        private void CloseAndRestoreFocus()
        {
            var restoreFocus = IsKeyboardFocusWithin || (_popup?.IsKeyboardFocusWithin ?? false);
            Close();

            if (restoreFocus && _toggleButton is { Focusable: true, IsEnabled: true })
                _toggleButton.Focus();
        }

        protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnIsKeyboardFocusWithinChanged(e);

            if (IsPopupOpen && !IsKeyboardFocusWithin && !StaysOpen)
            {
                // Не закрываем, если фокус перешёл внутрь самого визуального дерева открытого попапа
                if (_popup?.IsKeyboardFocusWithin == true)
                    return;

                Close();
            }
        }

        #endregion Keyboard & Focus

        #region Mouse Hover & Click

        protected override void OnMouseEnter(MouseEventArgs e)
        {
            if (IsEnabled && IsLoaded
                && PopupMode is PopupBoxPopupMode.MouseOverEager or PopupBoxPopupMode.MouseOver)
            {
                if (_popupContentControl is not null && PresentationSource.FromVisual(_popupContentControl) is not null)
                {
                    var popupScreenPoint = _popupContentControl.PointToScreen(default);
                    popupScreenPoint.Offset(-_popupContentControl.Margin.Left, -_popupContentControl.Margin.Top);
                    var expectedPopupScreenPoint = PointToScreen(_popupPointFromLastRequest);

                    if (Math.Abs(popupScreenPoint.X - expectedPopupScreenPoint.X) > ActualWidth / 3d
                        || Math.Abs(popupScreenPoint.Y - expectedPopupScreenPoint.Y) > ActualHeight / 3d)
                    {
                        base.OnMouseEnter(e);
                        return;
                    }
                }

                SetCurrentValue(IsPopupOpenProperty, true);
            }

            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            if (PopupMode is PopupBoxPopupMode.MouseOverEager or PopupBoxPopupMode.MouseOver)
                Close();

            base.OnMouseLeave(e);
        }

        private void ToggleButtonOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (PopupMode == PopupBoxPopupMode.Click || !IsPopupOpen)
                return;

            if (ToggleCheckedContent is not null)
            {
                OnToggleCheckedContentClick();

                if (ToggleCheckedContentCommand?.CanExecute(ToggleCheckedContentCommandParameter) == true)
                    ToggleCheckedContentCommand.Execute(ToggleCheckedContentCommandParameter);
            }

            Close();
            if (ReferenceEquals(Mouse.Captured, this))
                Mouse.Capture(null);

            e.Handled = true;
        }

        #endregion Mouse Hover & Click

        #region Placement Calculation (DPI & Shadow-Margin Aware)

        private CustomPopupPlacement[] GetPopupPlacement(Size popupSize, Size targetSize, Point _)
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            var scaleX = dpi.DpiScaleX;
            var scaleY = dpi.DpiScaleY;

            var childMargin = (_popup?.Child as FrameworkElement)?.Margin ?? default;
            var marginLeft = childMargin.Left * scaleX;
            var marginRight = childMargin.Right * scaleX;
            var marginTop = childMargin.Top * scaleY;
            var marginBottom = childMargin.Bottom * scaleY;

            var manualOffsetX = PopupHorizontalOffset * scaleX;
            var manualOffsetY = PopupVerticalOffset * scaleY;
            var sideGapX = SideOffset * scaleX;
            var sideGapY = SideOffset * scaleY;

            var primary = CalculatePlacement(
                PlacementMode, popupSize, targetSize,
                marginLeft, marginRight, marginTop, marginBottom,
                sideGapX, sideGapY, manualOffsetX, manualOffsetY);

            _popupPointFromLastRequest = primary.Point;

            if (!AllowFlipping)
                return [primary];

            var flippedMode = GetOppositePlacement(PlacementMode);
            var fallback = CalculatePlacement(
                flippedMode, popupSize, targetSize,
                marginLeft, marginRight, marginTop, marginBottom,
                sideGapX, sideGapY, manualOffsetX, manualOffsetY);

            return [primary, fallback];
        }

        private CustomPopupPlacement CalculatePlacement(
            PopupBoxPlacementMode mode,
            Size popupSize,
            Size targetSize,
            double marginLeft,
            double marginRight,
            double marginTop,
            double marginBottom,
            double sideGapX,
            double sideGapY,
            double manualOffsetX,
            double manualOffsetY)
        {
            var cardWidth = Math.Max(0d, popupSize.Width - marginLeft - marginRight);
            var cardHeight = Math.Max(0d, popupSize.Height - marginTop - marginBottom);
            var isRtl = FlowDirection == FlowDirection.RightToLeft;

            double cardX;
            double cardY;
            PopupPrimaryAxis axis;

            switch (mode)
            {
                case PopupBoxPlacementMode.BottomAndAlignLeftEdges:
                    cardX = isRtl ? -cardWidth : 0d;
                    cardY = targetSize.Height + sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.BottomAndAlignRightEdges:
                    cardX = isRtl ? -targetSize.Width : targetSize.Width - cardWidth;
                    cardY = targetSize.Height + sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.BottomAndAlignCentres:
                    cardX = isRtl
                        ? (-targetSize.Width - cardWidth) * 0.5d
                        : (targetSize.Width - cardWidth) * 0.5d;
                    cardY = targetSize.Height + sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.TopAndAlignLeftEdges:
                    cardX = isRtl ? -cardWidth : 0d;
                    cardY = -cardHeight - sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.TopAndAlignRightEdges:
                    cardX = isRtl ? -targetSize.Width : targetSize.Width - cardWidth;
                    cardY = -cardHeight - sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.TopAndAlignCentres:
                    cardX = isRtl
                        ? (-targetSize.Width - cardWidth) * 0.5d
                        : (targetSize.Width - cardWidth) * 0.5d;
                    cardY = -cardHeight - sideGapY;
                    axis = PopupPrimaryAxis.Horizontal;
                    break;

                case PopupBoxPlacementMode.LeftAndAlignTopEdges:
                    cardX = isRtl ? 0d + sideGapX : -cardWidth - sideGapX;
                    cardY = 0d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.LeftAndAlignBottomEdges:
                    cardX = isRtl ? 0d + sideGapX : -cardWidth - sideGapX;
                    cardY = targetSize.Height - cardHeight;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.LeftAndAlignMiddles:
                    cardX = isRtl ? 0d + sideGapX : -cardWidth - sideGapX;
                    cardY = (targetSize.Height - cardHeight) * 0.5d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.RightAndAlignTopEdges:
                    cardX = isRtl ? -targetSize.Width - cardWidth - sideGapX : targetSize.Width + sideGapX;
                    cardY = 0d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.RightAndAlignBottomEdges:
                    cardX = isRtl ? -targetSize.Width - cardWidth - sideGapX : targetSize.Width + sideGapX;
                    cardY = targetSize.Height - cardHeight;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                case PopupBoxPlacementMode.RightAndAlignMiddles:
                    cardX = isRtl ? -targetSize.Width - cardWidth - sideGapX : targetSize.Width + sideGapX;
                    cardY = (targetSize.Height - cardHeight) * 0.5d;
                    axis = PopupPrimaryAxis.Vertical;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
            }

            var popupX = cardX - (isRtl ? marginRight : marginLeft) + (isRtl ? -manualOffsetX : manualOffsetX);
            var popupY = cardY - marginTop + manualOffsetY;

            return new CustomPopupPlacement(new Point(popupX, popupY), axis);
        }

        private static PopupBoxPlacementMode GetOppositePlacement(PopupBoxPlacementMode mode) => mode switch
        {
            PopupBoxPlacementMode.BottomAndAlignLeftEdges => PopupBoxPlacementMode.TopAndAlignLeftEdges,
            PopupBoxPlacementMode.BottomAndAlignRightEdges => PopupBoxPlacementMode.TopAndAlignRightEdges,
            PopupBoxPlacementMode.BottomAndAlignCentres => PopupBoxPlacementMode.TopAndAlignCentres,
            PopupBoxPlacementMode.TopAndAlignLeftEdges => PopupBoxPlacementMode.BottomAndAlignLeftEdges,
            PopupBoxPlacementMode.TopAndAlignRightEdges => PopupBoxPlacementMode.BottomAndAlignRightEdges,
            PopupBoxPlacementMode.TopAndAlignCentres => PopupBoxPlacementMode.BottomAndAlignCentres,
            PopupBoxPlacementMode.LeftAndAlignTopEdges => PopupBoxPlacementMode.RightAndAlignTopEdges,
            PopupBoxPlacementMode.LeftAndAlignBottomEdges => PopupBoxPlacementMode.RightAndAlignBottomEdges,
            PopupBoxPlacementMode.LeftAndAlignMiddles => PopupBoxPlacementMode.RightAndAlignMiddles,
            PopupBoxPlacementMode.RightAndAlignTopEdges => PopupBoxPlacementMode.LeftAndAlignTopEdges,
            PopupBoxPlacementMode.RightAndAlignBottomEdges => PopupBoxPlacementMode.LeftAndAlignBottomEdges,
            PopupBoxPlacementMode.RightAndAlignMiddles => PopupBoxPlacementMode.LeftAndAlignMiddles,
            _ => mode
        };

        #endregion Placement Calculation (DPI & Shadow-Margin Aware)

        #region FAB Unfurl Animation

        private void AnimateChildrenIn(bool reverse)
        {
            if (_popupContentControl is null || !SystemParameters.ClientAreaAnimation)
                return;

            var controls = EnumerateDescendantButtons(_popupContentControl).ToList();
            if (controls.Count == 0)
                return;

            double translateCoordinateFrom;
            if (PlacementMode is PopupBoxPlacementMode.TopAndAlignCentres
                    or PopupBoxPlacementMode.TopAndAlignLeftEdges
                    or PopupBoxPlacementMode.TopAndAlignRightEdges
                    or PopupBoxPlacementMode.LeftAndAlignBottomEdges
                    or PopupBoxPlacementMode.RightAndAlignBottomEdges
                || (UnfurlOrientation == Orientation.Horizontal
                    && PlacementMode is PopupBoxPlacementMode.LeftAndAlignBottomEdges
                        or PopupBoxPlacementMode.LeftAndAlignMiddles
                        or PopupBoxPlacementMode.LeftAndAlignTopEdges))
            {
                controls.Reverse();
                translateCoordinateFrom = 80d;
            }
            else
            {
                translateCoordinateFrom = -80d;
            }

            var translateCoordinatePath = UnfurlOrientation == Orientation.Horizontal
                ? "(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.X)"
                : "(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.Y)";

            var absoluteZeroKeyTime = KeyTime.FromPercent(0.0);

            for (var index = 0; index < controls.Count; index++)
            {
                var uiElement = controls[index];
                var deferredStart = index * 20;
                var deferredEnd = deferredStart + 200.0;

                var deferredStartKeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(deferredStart));
                var deferredEndKeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(deferredEnd));

                var elementTranslateCoordinateFrom = translateCoordinateFrom * (index + 1);
                var translateTransform = new TranslateTransform(
                    UnfurlOrientation == Orientation.Vertical ? 0 : elementTranslateCoordinateFrom,
                    UnfurlOrientation == Orientation.Vertical ? elementTranslateCoordinateFrom : 0);

                var transformGroup = new TransformGroup();
                transformGroup.Children.Add(new ScaleTransform(0, 0));
                transformGroup.Children.Add(translateTransform);

                uiElement.SetCurrentValue(RenderTransformOriginProperty, new Point(0.5, 0.5));
                uiElement.RenderTransform = transformGroup;

                var opacityAnimation = new DoubleAnimationUsingKeyFrames();
                opacityAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, absoluteZeroKeyTime, _sharedSineEase));
                opacityAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredStartKeyTime, _sharedSineEase));
                opacityAnimation.KeyFrames.Add(new EasingDoubleKeyFrame((double)uiElement.GetAnimationBaseValue(OpacityProperty), deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(opacityAnimation, new PropertyPath(nameof(Opacity)));
                Storyboard.SetTarget(opacityAnimation, uiElement);

                var scaleXAnimation = new DoubleAnimationUsingKeyFrames();
                scaleXAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, absoluteZeroKeyTime, _sharedSineEase));
                scaleXAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredStartKeyTime, _sharedSineEase));
                scaleXAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(1, deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(scaleXAnimation, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)"));
                Storyboard.SetTarget(scaleXAnimation, uiElement);

                var scaleYAnimation = new DoubleAnimationUsingKeyFrames();
                scaleYAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, absoluteZeroKeyTime, _sharedSineEase));
                scaleYAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredStartKeyTime, _sharedSineEase));
                scaleYAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(1, deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(scaleYAnimation, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)"));
                Storyboard.SetTarget(scaleYAnimation, uiElement);

                var translateCoordinateAnimation = new DoubleAnimationUsingKeyFrames();
                translateCoordinateAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(elementTranslateCoordinateFrom, absoluteZeroKeyTime, _sharedSineEase));
                translateCoordinateAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(elementTranslateCoordinateFrom, deferredStartKeyTime, _sharedSineEase));
                translateCoordinateAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(0, deferredEndKeyTime, _sharedSineEase));
                Storyboard.SetTargetProperty(translateCoordinateAnimation, new PropertyPath(translateCoordinatePath));
                Storyboard.SetTarget(translateCoordinateAnimation, uiElement);

                var storyboard = new Storyboard();
                storyboard.Children.Add(opacityAnimation);
                storyboard.Children.Add(scaleXAnimation);
                storyboard.Children.Add(scaleYAnimation);
                storyboard.Children.Add(translateCoordinateAnimation);

                if (reverse)
                {
                    storyboard.AutoReverse = true;
                    storyboard.Begin();
                    storyboard.Seek(TimeSpan.FromMilliseconds(deferredEnd));
                    storyboard.Resume();
                }
                else
                {
                    storyboard.Begin();
                }
            }
        }

        private static IEnumerable<ButtonBase> EnumerateDescendantButtons(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is ButtonBase button)
                {
                    yield return button;
                }
                else
                {
                    foreach (var nested in EnumerateDescendantButtons(child))
                        yield return nested;
                }
            }
        }

        private static SineEase CreateFrozenSineEase()
        {
            var ease = new SineEase();
            ease.Freeze();
            return ease;
        }

        #endregion FAB Unfurl Animation

        #region Mouse Capture & Outside Click Handling

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr GetCapture();

        private static object CoerceToolTipIsEnabled(DependencyObject d, object value)
            => ((PopupBox)d).IsPopupOpen ? false : value;

        private static bool IsValidCornerRadius(object value)
            => value is double d && d >= 0d && !double.IsPositiveInfinity(d);

        private static void OnLostMouseCapture(object sender, MouseEventArgs e)
        {
            if (sender is not PopupBox popupBox || !popupBox.IsPopupOpen || ReferenceEquals(Mouse.Captured, popupBox))
                return;

            var captured = Mouse.Captured as DependencyObject;

            if (ReferenceEquals(e.OriginalSource, popupBox))
            {
                if (captured is null || !popupBox.IsElementInsidePopupOrSelf(captured))
                    popupBox.Close();

                return;
            }

            if (popupBox.IsElementInsidePopupOrSelf(e.OriginalSource as DependencyObject))
            {
                // Дочерний элемент внутри попапа отпустил захват — возвращаем SubTree-захват на PopupBox
                if (popupBox.IsPopupOpen && captured is null && GetCapture() == IntPtr.Zero)
                {
                    Mouse.Capture(popupBox, CaptureMode.SubTree);
                    e.Handled = true;
                }
            }
            else if (popupBox.StaysOpen && popupBox.IsPopupOpen)
            {
                if (captured is null && GetCapture() == IntPtr.Zero)
                {
                    Mouse.Capture(popupBox, CaptureMode.SubTree);
                    e.Handled = true;
                }
            }
            else
            {
                popupBox.Close();
            }
        }

        private static void OnMouseButtonDown(object sender, MouseButtonEventArgs e)
        {
            var popupBox = (PopupBox)sender;

            // Клик мимо попапа при активном SubTree-захвате: OriginalSource равен самому PopupBox
            if (ReferenceEquals(Mouse.Captured, popupBox) && ReferenceEquals(e.OriginalSource, popupBox))
            {
                popupBox.Close();
                e.Handled = true;
                return;
            }

            // Не перехватываем клики внутри контента попапа (чтобы работали TextBox, CheckBox, ScrollBar и т.д.)
            if (popupBox._popup?.Child is { } popupChild && IsVisualDescendantOf(e.OriginalSource as DependencyObject, popupChild))
                return;

            if (!popupBox.IsKeyboardFocusWithin && popupBox.Focusable)
                popupBox.Focus();
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (IsPopupOpen && !StaysOpen && _popup?.Child is { } popupChild)
            {
                var source = e.OriginalSource as DependencyObject;

                // Закрываем меню только при клике по команде/кнопке внутри попапа (игнорируя скроллбары и пустые отступы)
                if (IsVisualDescendantOf(source, popupChild)
                    && !IsInsideScrollBarOrThumb(source)
                    && FindVisualAncestor<ButtonBase>(source) is not null)
                {
                    Close();
                    e.Handled = true;
                    return;
                }
            }

            base.OnMouseLeftButtonUp(e);
        }

        private bool IsElementInsidePopupOrSelf(DependencyObject? element)
        {
            if (element is null)
                return false;

            if (IsVisualDescendantOf(element, this))
                return true;

            return _popup?.Child is { } popupChild && IsVisualDescendantOf(element, popupChild);
        }

        private static bool IsInsideScrollBarOrThumb(DependencyObject? element)
            => FindVisualAncestor<ScrollBar>(element) is not null || FindVisualAncestor<Thumb>(element) is not null;

        private static T? FindVisualAncestor<T>(DependencyObject? current) where T : DependencyObject
        {
            while (current is not null)
            {
                if (current is T match)
                    return match;

                current = current is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        private static bool IsVisualDescendantOf(DependencyObject? node, DependencyObject? ancestor)
        {
            if (node is null || ancestor is null)
                return false;

            var current = node;
            while (current is not null)
            {
                if (ReferenceEquals(current, ancestor))
                    return true;

                current = current is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        #endregion Mouse Capture & Outside Click Handling
    }

    public class PopupBoxAutomationPeer(PopupBox owner) : FrameworkElementAutomationPeer(owner), IExpandCollapseProvider
    {
        private PopupBox PopupBoxOwner => (PopupBox)Owner;

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.MenuItem;

        protected override string GetClassNameCore() => nameof(PopupBox);

        public override object? GetPattern(PatternInterface patternInterface)
            => patternInterface == PatternInterface.ExpandCollapse ? this : base.GetPattern(patternInterface);

        public ExpandCollapseState ExpandCollapseState
            => PopupBoxOwner.IsPopupOpen ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;

        public void Expand()
        {
            if (!IsEnabled())
                throw new ElementNotEnabledException();

            PopupBoxOwner.SetCurrentValue(PopupBox.IsPopupOpenProperty, true);
        }

        public void Collapse()
        {
            if (!IsEnabled())
                throw new ElementNotEnabledException();

            PopupBoxOwner.Close();
        }

        internal void RaiseExpandCollapseAutomationEvent(bool oldValue, bool newValue)
        {
            RaisePropertyChangedEvent(
                ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
                oldValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed,
                newValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed);
        }
    }
}