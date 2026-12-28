using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>DrawerHost part that declares the template part and visual state names, the drawer commands and the constructor.</summary>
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
        /// <summary>Name of the visual state group that says whether any drawer is open.</summary>
        public const string TemplateAllDrawersGroupName = "AllDrawers";
        /// <summary>Visual state of that group when all drawers are closed.</summary>
        public const string TemplateAllDrawersAllClosedStateName = "AllClosed";
        /// <summary>Visual state of that group when at least one drawer is open.</summary>
        public const string TemplateAllDrawersAnyOpenStateName = "AnyOpen";
        /// <summary>Name of the visual state group of the left drawer.</summary>
        public const string TemplateLeftDrawerGroupName = "LeftDrawer";
        /// <summary>Visual state of the left drawer when it is closed.</summary>
        public const string TemplateLeftClosedStateName = "LeftDrawerClosed";
        /// <summary>Visual state of the left drawer when it is open.</summary>
        public const string TemplateLeftOpenStateName = "LeftDrawerOpen";
        /// <summary>Name of the visual state group of the top drawer.</summary>
        public const string TemplateTopDrawerGroupName = "TopDrawer";
        /// <summary>Visual state of the top drawer when it is closed.</summary>
        public const string TemplateTopClosedStateName = "TopDrawerClosed";
        /// <summary>Visual state of the top drawer when it is open.</summary>
        public const string TemplateTopOpenStateName = "TopDrawerOpen";
        /// <summary>Name of the visual state group of the right drawer.</summary>
        public const string TemplateRightDrawerGroupName = "RightDrawer";
        /// <summary>Visual state of the right drawer when it is closed.</summary>
        public const string TemplateRightClosedStateName = "RightDrawerClosed";
        /// <summary>Visual state of the right drawer when it is open.</summary>
        public const string TemplateRightOpenStateName = "RightDrawerOpen";
        /// <summary>Name of the visual state group of the bottom drawer.</summary>
        public const string TemplateBottomDrawerGroupName = "BottomDrawer";
        /// <summary>Visual state of the bottom drawer when it is closed.</summary>
        public const string TemplateBottomClosedStateName = "BottomDrawerClosed";
        /// <summary>Visual state of the bottom drawer when it is open.</summary>
        public const string TemplateBottomOpenStateName = "BottomDrawerOpen";

        /// <summary>Name of the template part that dims the content behind a modal drawer.</summary>
        public const string TemplateContentCoverPartName = "PART_ContentCover";
        /// <summary>Name of the template part that holds the main content of the host.</summary>
        public const string TemplateMainContentPartName = "PART_MainContent";
        /// <summary>Name of the template part that hosts the left drawer.</summary>
        public const string TemplateLeftDrawerPartName = "PART_LeftDrawer";
        /// <summary>Name of the template part that hosts the top drawer.</summary>
        public const string TemplateTopDrawerPartName = "PART_TopDrawer";
        /// <summary>Name of the template part that hosts the right drawer.</summary>
        public const string TemplateRightDrawerPartName = "PART_RightDrawer";
        /// <summary>Name of the template part that hosts the bottom drawer.</summary>
        public const string TemplateBottomDrawerPartName = "PART_BottomDrawer";
        /// <summary>Name of the template part that draws the shadow of the left drawer.</summary>
        public const string TemplateLeftDrawerShadowPartName = "PART_LeftDrawerShadow";
        /// <summary>Name of the template part that draws the shadow of the top drawer.</summary>
        public const string TemplateTopDrawerShadowPartName = "PART_TopDrawerShadow";
        /// <summary>Name of the template part that draws the shadow of the right drawer.</summary>
        public const string TemplateRightDrawerShadowPartName = "PART_RightDrawerShadow";
        /// <summary>Name of the template part that draws the shadow of the bottom drawer.</summary>
        public const string TemplateBottomDrawerShadowPartName = "PART_BottomDrawerShadow";
        /// <summary>Name of the template part that is the visible surface of the left drawer.</summary>
        public const string TemplateLeftDrawerSurfacePartName = "PART_LeftDrawerSurface";
        /// <summary>Name of the template part that is the visible surface of the top drawer.</summary>
        public const string TemplateTopDrawerSurfacePartName = "PART_TopDrawerSurface";
        /// <summary>Name of the template part that is the visible surface of the right drawer.</summary>
        public const string TemplateRightDrawerSurfacePartName = "PART_RightDrawerSurface";
        /// <summary>Name of the template part that is the visible surface of the bottom drawer.</summary>
        public const string TemplateBottomDrawerSurfacePartName = "PART_BottomDrawerSurface";

        private const int _standardBaseZIndex = 1;
        private const int _modalBaseZIndex = 11;
        private const double _modalClosedClearance = 2d;

        private static readonly TimeSpan _defaultOpenTimeSpan = TimeSpan.FromMilliseconds(300);
        private static readonly TimeSpan _defaultCloseTimeSpan = TimeSpan.FromMilliseconds(250);
        private static readonly TimeSpan _shadowFadeTimeSpan = TimeSpan.FromMilliseconds(40);
        private static readonly IEasingFunction _slideEasing = CreateSineEase(EasingMode.EaseOut);

        /// <summary>The routed command that opens the drawer named by its parameter, or all drawers when the parameter is <c>null</c>.</summary>
        public static readonly RoutedCommand OpenDrawerCommand = new(nameof(OpenDrawerCommand), typeof(DrawerHost));
        /// <summary>The routed command that closes the drawer named by its parameter, or all drawers when the parameter is <c>null</c>.</summary>
        public static readonly RoutedCommand CloseDrawerCommand = new(nameof(CloseDrawerCommand), typeof(DrawerHost));
        /// <summary>The routed command that toggles the drawer named by its parameter, or all drawers when the parameter is <c>null</c>.</summary>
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
        // Completion bookkeeping for the routed events (round-15 F15-CMP-01): an event is
        // raised only when its transition actually completes, exactly once per transition.
        private readonly bool[] _drawerOpenPending = new bool[4];
        private readonly bool[] _drawerClosePending = new bool[4];
        private bool _syncingDrawersImmediate;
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

        /// <summary>Initializes a new instance of the <c>DrawerHost</c> class and binds the drawer commands.</summary>
        public DrawerHost()
        {
            CommandBindings.Add(new CommandBinding(OpenDrawerCommand, OpenDrawerHandler));
            CommandBindings.Add(new CommandBinding(CloseDrawerCommand, CloseDrawerHandler));
            CommandBindings.Add(new CommandBinding(ToggleDrawerCommand, ToggleDrawerHandler));

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        // Round-21 F21-ARCH-04: advancing every dock token on unload invalidates
        // completions captured before detach, so DrawerOpened/DrawerClosed cannot
        // fire on a detached host; the Loaded-time sync settles state on reload.
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            for (var i = 0; i < _drawerAnimationTokens.Length; i++)
                _drawerAnimationTokens[i]++;
        }

    }
}