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
    public class DrawerHost : ContentControl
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

        #region Top Drawer

        private static readonly DependencyPropertyKey _topDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(TopDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 3));

        public static readonly DependencyProperty TopDrawerZIndexProperty = _topDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualTopDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualTopDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualTopDrawerOpenModeProperty = _actualTopDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty TopDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(TopDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty TopDrawerContentProperty =
            DependencyProperty.Register(nameof(TopDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty TopDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(TopDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty TopDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(TopDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty TopDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(TopDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty TopDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(TopDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty TopDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(TopDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty TopDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(TopDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsTopDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsTopDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsTopDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty TopDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(TopDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty TopDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(TopDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? TopDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(TopDrawerOpenModeProperty);
            set => SetValue(TopDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualTopDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualTopDrawerOpenModeProperty);
            private set => SetValue(_actualTopDrawerOpenModePropertyKey, value);
        }

        public object? TopDrawerContent
        {
            get => GetValue(TopDrawerContentProperty);
            set => SetValue(TopDrawerContentProperty, value);
        }

        public DataTemplate? TopDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(TopDrawerContentTemplateProperty);
            set => SetValue(TopDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? TopDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(TopDrawerContentTemplateSelectorProperty);
            set => SetValue(TopDrawerContentTemplateSelectorProperty, value);
        }

        public string? TopDrawerContentStringFormat
        {
            get => (string?)GetValue(TopDrawerContentStringFormatProperty);
            set => SetValue(TopDrawerContentStringFormatProperty, value);
        }

        public Brush? TopDrawerBackground
        {
            get => (Brush?)GetValue(TopDrawerBackgroundProperty);
            set => SetValue(TopDrawerBackgroundProperty, value);
        }

        public Brush? TopDrawerBorderBrush
        {
            get => (Brush?)GetValue(TopDrawerBorderBrushProperty);
            set => SetValue(TopDrawerBorderBrushProperty, value);
        }

        public Thickness TopDrawerBorderThickness
        {
            get => (Thickness)GetValue(TopDrawerBorderThicknessProperty);
            set => SetValue(TopDrawerBorderThicknessProperty, value);
        }

        public bool IsTopDrawerOpen
        {
            get => (bool)GetValue(IsTopDrawerOpenProperty);
            set => SetValue(IsTopDrawerOpenProperty, value);
        }

        public int TopDrawerZIndex
        {
            get => (int)GetValue(TopDrawerZIndexProperty);
            private set => SetValue(_topDrawerZIndexPropertyKey, value);
        }

        public bool TopDrawerCloseOnClickAway
        {
            get => (bool)GetValue(TopDrawerCloseOnClickAwayProperty);
            set => SetValue(TopDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius TopDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(TopDrawerCornerRadiusProperty);
            set => SetValue(TopDrawerCornerRadiusProperty, value);
        }

        #endregion Top Drawer

        #region Left Drawer

        private static readonly DependencyPropertyKey _leftDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(LeftDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 1));

        public static readonly DependencyProperty LeftDrawerZIndexProperty = _leftDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualLeftDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualLeftDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualLeftDrawerOpenModeProperty = _actualLeftDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty LeftDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(LeftDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty LeftDrawerContentProperty =
            DependencyProperty.Register(nameof(LeftDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty LeftDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty LeftDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty LeftDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty LeftDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(LeftDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty LeftDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(LeftDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty LeftDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(LeftDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsLeftDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsLeftDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsLeftDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty LeftDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(LeftDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty LeftDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(LeftDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? LeftDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(LeftDrawerOpenModeProperty);
            set => SetValue(LeftDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualLeftDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualLeftDrawerOpenModeProperty);
            private set => SetValue(_actualLeftDrawerOpenModePropertyKey, value);
        }

        public object? LeftDrawerContent
        {
            get => GetValue(LeftDrawerContentProperty);
            set => SetValue(LeftDrawerContentProperty, value);
        }

        public DataTemplate? LeftDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(LeftDrawerContentTemplateProperty);
            set => SetValue(LeftDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? LeftDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(LeftDrawerContentTemplateSelectorProperty);
            set => SetValue(LeftDrawerContentTemplateSelectorProperty, value);
        }

        public string? LeftDrawerContentStringFormat
        {
            get => (string?)GetValue(LeftDrawerContentStringFormatProperty);
            set => SetValue(LeftDrawerContentStringFormatProperty, value);
        }

        public Brush? LeftDrawerBackground
        {
            get => (Brush?)GetValue(LeftDrawerBackgroundProperty);
            set => SetValue(LeftDrawerBackgroundProperty, value);
        }

        public Brush? LeftDrawerBorderBrush
        {
            get => (Brush?)GetValue(LeftDrawerBorderBrushProperty);
            set => SetValue(LeftDrawerBorderBrushProperty, value);
        }

        public Thickness LeftDrawerBorderThickness
        {
            get => (Thickness)GetValue(LeftDrawerBorderThicknessProperty);
            set => SetValue(LeftDrawerBorderThicknessProperty, value);
        }

        public bool IsLeftDrawerOpen
        {
            get => (bool)GetValue(IsLeftDrawerOpenProperty);
            set => SetValue(IsLeftDrawerOpenProperty, value);
        }

        public int LeftDrawerZIndex
        {
            get => (int)GetValue(LeftDrawerZIndexProperty);
            private set => SetValue(_leftDrawerZIndexPropertyKey, value);
        }

        public bool LeftDrawerCloseOnClickAway
        {
            get => (bool)GetValue(LeftDrawerCloseOnClickAwayProperty);
            set => SetValue(LeftDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius LeftDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(LeftDrawerCornerRadiusProperty);
            set => SetValue(LeftDrawerCornerRadiusProperty, value);
        }

        #endregion Left Drawer

        #region Right Drawer

        private static readonly DependencyPropertyKey _rightDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(RightDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex));

        public static readonly DependencyProperty RightDrawerZIndexProperty = _rightDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualRightDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualRightDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualRightDrawerOpenModeProperty = _actualRightDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty RightDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(RightDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty RightDrawerContentProperty =
            DependencyProperty.Register(nameof(RightDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty RightDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(RightDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty RightDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(RightDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty RightDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(RightDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty RightDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(RightDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty RightDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(RightDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty RightDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(RightDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsRightDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsRightDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsRightDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty RightDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(RightDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty RightDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(RightDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? RightDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(RightDrawerOpenModeProperty);
            set => SetValue(RightDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualRightDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualRightDrawerOpenModeProperty);
            private set => SetValue(_actualRightDrawerOpenModePropertyKey, value);
        }

        public object? RightDrawerContent
        {
            get => GetValue(RightDrawerContentProperty);
            set => SetValue(RightDrawerContentProperty, value);
        }

        public DataTemplate? RightDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(RightDrawerContentTemplateProperty);
            set => SetValue(RightDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? RightDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(RightDrawerContentTemplateSelectorProperty);
            set => SetValue(RightDrawerContentTemplateSelectorProperty, value);
        }

        public string? RightDrawerContentStringFormat
        {
            get => (string?)GetValue(RightDrawerContentStringFormatProperty);
            set => SetValue(RightDrawerContentStringFormatProperty, value);
        }

        public Brush? RightDrawerBackground
        {
            get => (Brush?)GetValue(RightDrawerBackgroundProperty);
            set => SetValue(RightDrawerBackgroundProperty, value);
        }

        public Brush? RightDrawerBorderBrush
        {
            get => (Brush?)GetValue(RightDrawerBorderBrushProperty);
            set => SetValue(RightDrawerBorderBrushProperty, value);
        }

        public Thickness RightDrawerBorderThickness
        {
            get => (Thickness)GetValue(RightDrawerBorderThicknessProperty);
            set => SetValue(RightDrawerBorderThicknessProperty, value);
        }

        public bool IsRightDrawerOpen
        {
            get => (bool)GetValue(IsRightDrawerOpenProperty);
            set => SetValue(IsRightDrawerOpenProperty, value);
        }

        public int RightDrawerZIndex
        {
            get => (int)GetValue(RightDrawerZIndexProperty);
            private set => SetValue(_rightDrawerZIndexPropertyKey, value);
        }

        public bool RightDrawerCloseOnClickAway
        {
            get => (bool)GetValue(RightDrawerCloseOnClickAwayProperty);
            set => SetValue(RightDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius RightDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(RightDrawerCornerRadiusProperty);
            set => SetValue(RightDrawerCornerRadiusProperty, value);
        }

        #endregion Right Drawer

        #region Bottom Drawer

        private static readonly DependencyPropertyKey _bottomDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(BottomDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 2));

        public static readonly DependencyProperty BottomDrawerZIndexProperty = _bottomDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualBottomDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualBottomDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualBottomDrawerOpenModeProperty = _actualBottomDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty BottomDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(BottomDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty BottomDrawerContentProperty =
            DependencyProperty.Register(nameof(BottomDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty BottomDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty BottomDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty BottomDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty BottomDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(BottomDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty BottomDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(BottomDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty BottomDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(BottomDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsBottomDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsBottomDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsBottomDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty BottomDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(BottomDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty BottomDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(BottomDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? BottomDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(BottomDrawerOpenModeProperty);
            set => SetValue(BottomDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualBottomDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualBottomDrawerOpenModeProperty);
            private set => SetValue(_actualBottomDrawerOpenModePropertyKey, value);
        }

        public object? BottomDrawerContent
        {
            get => GetValue(BottomDrawerContentProperty);
            set => SetValue(BottomDrawerContentProperty, value);
        }

        public DataTemplate? BottomDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(BottomDrawerContentTemplateProperty);
            set => SetValue(BottomDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? BottomDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(BottomDrawerContentTemplateSelectorProperty);
            set => SetValue(BottomDrawerContentTemplateSelectorProperty, value);
        }

        public string? BottomDrawerContentStringFormat
        {
            get => (string?)GetValue(BottomDrawerContentStringFormatProperty);
            set => SetValue(BottomDrawerContentStringFormatProperty, value);
        }

        public Brush? BottomDrawerBackground
        {
            get => (Brush?)GetValue(BottomDrawerBackgroundProperty);
            set => SetValue(BottomDrawerBackgroundProperty, value);
        }

        public Brush? BottomDrawerBorderBrush
        {
            get => (Brush?)GetValue(BottomDrawerBorderBrushProperty);
            set => SetValue(BottomDrawerBorderBrushProperty, value);
        }

        public Thickness BottomDrawerBorderThickness
        {
            get => (Thickness)GetValue(BottomDrawerBorderThicknessProperty);
            set => SetValue(BottomDrawerBorderThicknessProperty, value);
        }

        public bool IsBottomDrawerOpen
        {
            get => (bool)GetValue(IsBottomDrawerOpenProperty);
            set => SetValue(IsBottomDrawerOpenProperty, value);
        }

        public int BottomDrawerZIndex
        {
            get => (int)GetValue(BottomDrawerZIndexProperty);
            private set => SetValue(_bottomDrawerZIndexPropertyKey, value);
        }

        public bool BottomDrawerCloseOnClickAway
        {
            get => (bool)GetValue(BottomDrawerCloseOnClickAwayProperty);
            set => SetValue(BottomDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius BottomDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(BottomDrawerCornerRadiusProperty);
            set => SetValue(BottomDrawerCornerRadiusProperty, value);
        }

        #endregion Bottom Drawer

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

        #region Движок анимаций (GPU TranslateTransform для Modal / Layout Margin для Standard)

        private bool ShouldUseTransitions()
            => IsLoaded && IsVisible && !TransitionAssist.GetDisableTransitions(this);

        private void SyncAllDrawersImmediate()
        {
            var anyOpen = IsLeftDrawerOpen || IsTopDrawerOpen || IsRightDrawerOpen || IsBottomDrawerOpen;
            var anyModalOpen =
                (IsLeftDrawerOpen && ActualLeftDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                (IsTopDrawerOpen && ActualTopDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                (IsRightDrawerOpen && ActualRightDrawerOpenMode == DrawerHostOpenMode.Modal) ||
                (IsBottomDrawerOpen && ActualBottomDrawerOpenMode == DrawerHostOpenMode.Modal);

            IsAnyDrawerOpen = anyOpen;
            IsAnyModalDrawerOpen = anyModalOpen;

            ApplyKeyboardIsolation(anyModalOpen);

            AnimateOrSyncDrawer(Dock.Left, IsLeftDrawerOpen, useTransitions: false);
            AnimateOrSyncDrawer(Dock.Top, IsTopDrawerOpen, useTransitions: false);
            AnimateOrSyncDrawer(Dock.Right, IsRightDrawerOpen, useTransitions: false);
            AnimateOrSyncDrawer(Dock.Bottom, IsBottomDrawerOpen, useTransitions: false);
            SyncOverlay();
            UpdateVisualStates(useTransitions: false);
        }

        private void SyncOverlay()
        {
            if (_templateContentCoverElement is null)
                return;

            var showOverlay = IsAnyModalDrawerOpen;

            _templateContentCoverElement.BeginAnimation(OpacityProperty, null);
            _templateContentCoverElement.Opacity = showOverlay ? 1d : 0d;
            _templateContentCoverElement.IsHitTestVisible = showOverlay;
            _templateContentCoverElement.Visibility = showOverlay ? Visibility.Visible : Visibility.Hidden;
        }

        private void AnimateOrSyncDrawer(Dock dock, bool isOpen, bool useTransitions)
        {
            var drawer = GetDrawerElement(dock);
            var transform = GetDrawerTransform(dock);
            var shadow = GetDrawerShadowElement(dock);
            var surface = GetDrawerSurfaceElement(dock);

            if (drawer is null || transform is null)
                return;

            var dockIndex = (int)dock;
            var token = ++_drawerAnimationTokens[dockIndex];
            var mode = GetEffectiveOpenMode(dock);
            var axisProp = dock is Dock.Left or Dock.Right
                ? TranslateTransform.XProperty
                : TranslateTransform.YProperty;

            if (!useTransitions)
            {
                _isDrawerAnimating[dockIndex] = false;
                SetDrawerInteractionState(drawer, isOpen);

                if (isOpen)
                {
                    ClearDrawerAnimationsToOpen(drawer, transform, shadow);
                    if (surface is not null)
                        surface.Visibility = Visibility.Visible;
                    if (shadow is not null)
                        shadow.Opacity = mode == DrawerHostOpenMode.Modal ? 1d : 0d;
                }
                else
                {
                    var currentSize = GetDrawerAxisSize(drawer, dock);
                    ParkDrawerClosedImmediate(dock, currentSize);
                    if (surface is not null)
                        surface.Visibility = Visibility.Hidden;
                    if (shadow is not null)
                        shadow.Opacity = 0d;
                }

                return;
            }

            if (isOpen)
            {
                var wasMidAnimation = _isDrawerAnimating[dockIndex];
                SetDrawerInteractionState(drawer, isOpen: true);

                if (surface is not null)
                    surface.Visibility = Visibility.Visible;

                var fullDuration = GetSafeTimeSpan(OpenDuration, _defaultOpenTimeSpan);
                if (fullDuration <= TimeSpan.Zero)
                {
                    _isDrawerAnimating[dockIndex] = false;
                    ClearDrawerAnimationsToOpen(drawer, transform, shadow);
                    if (shadow is not null)
                        shadow.Opacity = mode == DrawerHostOpenMode.Modal ? 1d : 0d;
                    CompleteDrawerOpenFocus(dock);
                    return;
                }

                // Панель всегда в визуальном дереве, поэтому size уже известен без UpdateLayout().
                // Fallback срабатывает только если DrawerContent динамически заменили в том же тике кода.
                var size = GetDrawerAxisSize(drawer, dock);
                if (!drawer.IsMeasureValid || size <= 0d)
                {
                    drawer.UpdateLayout();
                    size = GetDrawerAxisSize(drawer, dock);
                    _lastMeasuredAxisSizes[dockIndex] = size;
                }

                if (size <= 0d)
                {
                    _isDrawerAnimating[dockIndex] = false;
                    ClearDrawerAnimationsToOpen(drawer, transform, shadow);
                    if (shadow is not null)
                        shadow.Opacity = mode == DrawerHostOpenMode.Modal ? 1d : 0d;
                    CompleteDrawerOpenFocus(dock);
                    return;
                }

                if (mode == DrawerHostOpenMode.Modal)
                {
                    drawer.Margin = new Thickness(0);
                    drawer.BeginAnimation(MarginProperty, null);

                    var closedOffset = GetClosedOffset(dock, size);
                    var startOffset = wasMidAnimation ? GetTransformOffset(transform, dock) : closedOffset;
                    var totalDistance = Math.Abs(closedOffset);
                    var remainingRatio = totalDistance > 0d
                        ? Math.Min(1d, Math.Abs(startOffset) / totalDistance)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    _isDrawerAnimating[dockIndex] = true;
                    SetTransformOffset(transform, dock, 0d);

                    var slideOpen = new DoubleAnimation
                    {
                        From = startOffset,
                        To = 0d,
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    slideOpen.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || !IsDrawerOpen(dock))
                            return;

                        _isDrawerAnimating[dockIndex] = false;
                        SetTransformOffset(transform, dock, 0d);
                        transform.BeginAnimation(axisProp, null);
                        CompleteDrawerOpenFocus(dock);
                    };
                    transform.BeginAnimation(axisProp, slideOpen);

                    if (shadow is not null)
                    {
                        var startShadowOpacity = shadow.Opacity;
                        var shadowDuration = TimeSpan.FromTicks(Math.Min(effectiveDuration.Ticks, _shadowFadeTimeSpan.Ticks));
                        shadow.Opacity = 1d;

                        if (startShadowOpacity < 0.99d && shadowDuration > TimeSpan.Zero)
                        {
                            var shadowIn = new DoubleAnimation
                            {
                                From = startShadowOpacity,
                                To = 1d,
                                Duration = shadowDuration,
                                EasingFunction = _slideEasing
                            };
                            shadowIn.Completed += (_, _) =>
                            {
                                if (token != _drawerAnimationTokens[dockIndex] || !IsDrawerOpen(dock))
                                    return;

                                shadow.Opacity = 1d;
                                shadow.BeginAnimation(OpacityProperty, null);
                            };
                            shadow.BeginAnimation(OpacityProperty, shadowIn);
                        }
                        else
                        {
                            shadow.BeginAnimation(OpacityProperty, null);
                        }
                    }
                }
                else
                {
                    ResetTransformToZero(transform);

                    var closedMargin = GetClosedMargin(dock, size);
                    var startMargin = wasMidAnimation ? drawer.Margin : closedMargin;
                    var remainingRatio = size > 0d
                        ? Math.Min(1d, GetMarginMagnitude(dock, startMargin) / size)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    if (shadow is not null)
                    {
                        shadow.Opacity = 0d;
                        shadow.BeginAnimation(OpacityProperty, null);
                    }

                    _isDrawerAnimating[dockIndex] = true;
                    drawer.Margin = new Thickness(0);

                    var marginOpen = new ThicknessAnimation
                    {
                        From = startMargin,
                        To = new Thickness(0),
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    marginOpen.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || !IsDrawerOpen(dock))
                            return;

                        _isDrawerAnimating[dockIndex] = false;
                        drawer.Margin = new Thickness(0);
                        drawer.BeginAnimation(MarginProperty, null);
                    };
                    drawer.BeginAnimation(MarginProperty, marginOpen);
                }
            }
            else
            {
                SetDrawerInteractionState(drawer, isOpen: false);

                var fullDuration = GetSafeTimeSpan(CloseDuration, _defaultCloseTimeSpan);
                var size = GetDrawerAxisSize(drawer, dock);

                if (fullDuration <= TimeSpan.Zero || size <= 0d)
                {
                    FinalizeDrawerClosed(dock, drawer, transform, shadow, surface);
                    return;
                }

                if (mode == DrawerHostOpenMode.Modal)
                {
                    var targetOffset = GetClosedOffset(dock, size);
                    var currentOffset = GetTransformOffset(transform, dock);
                    var totalDistance = Math.Abs(targetOffset);
                    var remainingDistance = Math.Abs(targetOffset - currentOffset);
                    var remainingRatio = totalDistance > 0d
                        ? Math.Min(1d, remainingDistance / totalDistance)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    _isDrawerAnimating[dockIndex] = true;

                    var slideClose = new DoubleAnimation
                    {
                        From = currentOffset,
                        To = targetOffset,
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    slideClose.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || IsDrawerOpen(dock))
                            return;

                        FinalizeDrawerClosed(dock, drawer, transform, shadow, surface);
                    };
                    transform.BeginAnimation(axisProp, slideClose);

                    // Тень остаётся статичной (1.0) во время скольжения и гаснет только в последние 40 мс у самого края
                    if (shadow is not null && shadow.Opacity > 0d)
                    {
                        var fadeDuration = TimeSpan.FromTicks(Math.Min(effectiveDuration.Ticks, _shadowFadeTimeSpan.Ticks));
                        var beginTime = effectiveDuration > fadeDuration ? effectiveDuration - fadeDuration : TimeSpan.Zero;

                        shadow.BeginAnimation(OpacityProperty, new DoubleAnimation
                        {
                            To = 0d,
                            BeginTime = beginTime,
                            Duration = fadeDuration,
                            EasingFunction = _slideEasing
                        });
                    }
                }
                else
                {
                    var targetMargin = GetClosedMargin(dock, size);
                    var currentMargin = drawer.Margin;
                    var traveled = GetMarginMagnitude(dock, currentMargin);
                    var remainingRatio = size > 0d
                        ? Math.Min(1d, Math.Max(0d, size - traveled) / size)
                        : 1d;
                    var effectiveDuration = TimeSpan.FromTicks((long)(fullDuration.Ticks * Math.Max(0.25d, remainingRatio)));

                    _isDrawerAnimating[dockIndex] = true;

                    var marginClose = new ThicknessAnimation
                    {
                        From = currentMargin,
                        To = targetMargin,
                        Duration = effectiveDuration,
                        EasingFunction = _slideEasing
                    };
                    marginClose.Completed += (_, _) =>
                    {
                        if (token != _drawerAnimationTokens[dockIndex] || IsDrawerOpen(dock))
                            return;

                        FinalizeDrawerClosed(dock, drawer, transform, shadow, surface);
                    };
                    drawer.BeginAnimation(MarginProperty, marginClose);
                }
            }
        }

        private void FinalizeDrawerClosed(
            Dock dock,
            FrameworkElement drawer,
            TranslateTransform transform,
            FrameworkElement? shadow,
            UIElement? surface)
        {
            var dockIndex = (int)dock;
            _isDrawerAnimating[dockIndex] = false;

            var latestSize = GetDrawerAxisSize(drawer, dock);
            ParkDrawerClosedImmediate(dock, latestSize);

            if (surface is not null)
                surface.Visibility = Visibility.Hidden;

            if (shadow is not null)
            {
                shadow.Opacity = 0d;
                shadow.BeginAnimation(OpacityProperty, null);
            }

            OnDrawerClosed(new DrawerClosedEventArgs(dock, DrawerClosedEvent));
        }

        private void ParkDrawerClosedImmediate(Dock dock, double size)
        {
            var drawer = GetDrawerElement(dock);
            var transform = GetDrawerTransform(dock);
            if (drawer is null || transform is null)
                return;

            var mode = GetEffectiveOpenMode(dock);

            if (size <= 0d)
            {
                ResetTransformToZero(transform);
                drawer.Margin = new Thickness(0);
                drawer.BeginAnimation(MarginProperty, null);
                return;
            }

            if (mode == DrawerHostOpenMode.Modal)
            {
                drawer.Margin = new Thickness(0);
                drawer.BeginAnimation(MarginProperty, null);

                SetTransformOffset(transform, dock, GetClosedOffset(dock, size));
                transform.BeginAnimation(TranslateTransform.XProperty, null);
                transform.BeginAnimation(TranslateTransform.YProperty, null);
            }
            else
            {
                ResetTransformToZero(transform);

                drawer.Margin = GetClosedMargin(dock, size);
                drawer.BeginAnimation(MarginProperty, null);
            }
        }

        private static void ClearDrawerAnimationsToOpen(
            FrameworkElement drawer,
            TranslateTransform transform,
            FrameworkElement? shadow)
        {
            ResetTransformToZero(transform);

            drawer.Margin = new Thickness(0);
            drawer.BeginAnimation(MarginProperty, null);

            shadow?.BeginAnimation(OpacityProperty, null);
        }

        private static void ResetTransformToZero(TranslateTransform transform)
        {
            transform.X = 0d;
            transform.Y = 0d;
            transform.BeginAnimation(TranslateTransform.XProperty, null);
            transform.BeginAnimation(TranslateTransform.YProperty, null);
        }

        private static void SetDrawerInteractionState(FrameworkElement drawer, bool isOpen)
        {
            drawer.IsHitTestVisible = isOpen;
            drawer.Focusable = isOpen;
        }

        private static double GetDrawerAxisSize(FrameworkElement drawer, Dock dock)
            => dock is Dock.Left or Dock.Right ? drawer.ActualWidth : drawer.ActualHeight;

        private static double GetTransformOffset(TranslateTransform transform, Dock dock)
            => dock is Dock.Left or Dock.Right ? transform.X : transform.Y;

        private static void SetTransformOffset(TranslateTransform transform, Dock dock, double offset)
        {
            if (dock is Dock.Left or Dock.Right)
            {
                transform.X = offset;
                transform.Y = 0d;
            }
            else
            {
                transform.X = 0d;
                transform.Y = offset;
            }
        }

        private static double GetMarginMagnitude(Dock dock, Thickness margin) => dock switch
        {
            Dock.Left => Math.Abs(margin.Left),
            Dock.Top => Math.Abs(margin.Top),
            Dock.Right => Math.Abs(margin.Right),
            Dock.Bottom => Math.Abs(margin.Bottom),
            _ => 0d
        };

        private void UpdateVisualStates(bool useTransitions)
        {
            VisualStateManager.GoToState(
                this,
                IsAnyDrawerOpen ? TemplateAllDrawersAnyOpenStateName : TemplateAllDrawersAllClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsLeftDrawerOpen ? TemplateLeftOpenStateName : TemplateLeftClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsTopDrawerOpen ? TemplateTopOpenStateName : TemplateTopClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsRightDrawerOpen ? TemplateRightOpenStateName : TemplateRightClosedStateName,
                useTransitions);

            VisualStateManager.GoToState(
                this,
                IsBottomDrawerOpen ? TemplateBottomOpenStateName : TemplateBottomClosedStateName,
                useTransitions);
        }

        private FrameworkElement? GetDrawerElement(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerElement,
            Dock.Top => _topDrawerElement,
            Dock.Right => _rightDrawerElement,
            Dock.Bottom => _bottomDrawerElement,
            _ => null
        };

        private TranslateTransform? GetDrawerTransform(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerTransform,
            Dock.Top => _topDrawerTransform,
            Dock.Right => _rightDrawerTransform,
            Dock.Bottom => _bottomDrawerTransform,
            _ => null
        };

        private FrameworkElement? GetDrawerShadowElement(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerShadowElement,
            Dock.Top => _topDrawerShadowElement,
            Dock.Right => _rightDrawerShadowElement,
            Dock.Bottom => _bottomDrawerShadowElement,
            _ => null
        };

        private UIElement? GetDrawerSurfaceElement(Dock dock) => dock switch
        {
            Dock.Left => _leftDrawerSurfaceElement,
            Dock.Top => _topDrawerSurfaceElement,
            Dock.Right => _rightDrawerSurfaceElement,
            Dock.Bottom => _bottomDrawerSurfaceElement,
            _ => null
        };

        private static double GetClosedOffset(Dock dock, double size)
        {
            var distance = size + _modalClosedClearance;
            return dock is Dock.Left or Dock.Top ? -distance : distance;
        }

        private static Thickness GetClosedMargin(Dock dock, double size) => dock switch
        {
            Dock.Top => new Thickness(0, -size, 0, 0),
            Dock.Bottom => new Thickness(0, 0, 0, -size),
            Dock.Right => new Thickness(0, 0, -size, 0),
            _ => new Thickness(-size, 0, 0, 0)
        };

        private static TimeSpan GetSafeTimeSpan(Duration duration, TimeSpan fallback)
            => duration.HasTimeSpan ? duration.TimeSpan : fallback;

        private static SineEase CreateSineEase(EasingMode mode)
        {
            var ease = new SineEase { EasingMode = mode };
            ease.Freeze();
            return ease;
        }

        #endregion Движок анимаций (GPU TranslateTransform для Modal / Layout Margin для Standard)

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