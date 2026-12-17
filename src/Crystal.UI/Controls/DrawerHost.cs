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


    }
}