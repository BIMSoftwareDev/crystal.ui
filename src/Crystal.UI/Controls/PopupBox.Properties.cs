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
    /// <summary>
    /// Content control that shows its popup content anchored to a toggle button, in a click or mouse-over popup mode.
    /// </summary>
    public partial class PopupBox : ContentControl
    {
        #region Toggle Properties

        /// <summary>Identifies the <c>ToggleContent</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleContentProperty =
            DependencyProperty.Register(nameof(ToggleContent), typeof(object), typeof(PopupBox), new PropertyMetadata(null, OnToggleContentChanged));

        /// <summary>Content of the toggle button while the popup is closed.</summary>
        public object? ToggleContent
        {
            get => GetValue(ToggleContentProperty);
            set => SetValue(ToggleContentProperty, value);
        }

        /// <summary>Identifies the <c>ToggleContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleContentTemplateProperty =
            DependencyProperty.Register(nameof(ToggleContentTemplate), typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata(null, OnToggleContentChanged));

        /// <summary>Template that renders the <c>ToggleContent</c> of the toggle button.</summary>
        public DataTemplate? ToggleContentTemplate
        {
            get => (DataTemplate?)GetValue(ToggleContentTemplateProperty);
            set => SetValue(ToggleContentTemplateProperty, value);
        }

        /// <summary>Identifies the <c>ToggleCheckedContent</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleCheckedContentProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContent), typeof(object), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Content of the toggle button while the popup is open.</summary>
        public object? ToggleCheckedContent
        {
            get => GetValue(ToggleCheckedContentProperty);
            set => SetValue(ToggleCheckedContentProperty, value);
        }

        /// <summary>Identifies the <c>ToggleCheckedContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleCheckedContentTemplateProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContentTemplate), typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Template that renders the <c>ToggleCheckedContent</c> of the toggle button.</summary>
        public DataTemplate? ToggleCheckedContentTemplate
        {
            get => (DataTemplate?)GetValue(ToggleCheckedContentTemplateProperty);
            set => SetValue(ToggleCheckedContentTemplateProperty, value);
        }

        /// <summary>Identifies the <c>ToggleCheckedContentCommand</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleCheckedContentCommandProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContentCommand), typeof(ICommand), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Command executed when the toggle button is clicked while the popup is open; <c>ToggleCheckedContentCommandParameter</c> is passed as its argument.</summary>
        public ICommand? ToggleCheckedContentCommand
        {
            get => (ICommand?)GetValue(ToggleCheckedContentCommandProperty);
            set => SetValue(ToggleCheckedContentCommandProperty, value);
        }

        /// <summary>Identifies the <c>ToggleCheckedContentCommandParameter</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleCheckedContentCommandParameterProperty =
            DependencyProperty.Register(nameof(ToggleCheckedContentCommandParameter), typeof(object), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Parameter passed to <c>ToggleCheckedContentCommand</c> when the toggle is clicked while the popup is open.</summary>
        public object? ToggleCheckedContentCommandParameter
        {
            get => GetValue(ToggleCheckedContentCommandParameterProperty);
            set => SetValue(ToggleCheckedContentCommandParameterProperty, value);
        }

        /// <summary>Identifies the <c>ToggleStyle</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleStyleProperty =
            DependencyProperty.Register(nameof(ToggleStyle), typeof(Style), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Style of the toggle button that opens and closes the popup.</summary>
        public Style? ToggleStyle
        {
            get => (Style?)GetValue(ToggleStyleProperty);
            set => SetValue(ToggleStyleProperty, value);
        }

        /// <summary>Identifies the <c>ToggleAutomationName</c> dependency property.</summary>
        public static readonly DependencyProperty ToggleAutomationNameProperty =
            DependencyProperty.Register(nameof(ToggleAutomationName), typeof(string), typeof(PopupBox), new PropertyMetadata(null, OnToggleAutomationNameChanged));

        /// <summary>
        /// Automation name of the toggle button. When null or empty, the toggle falls back to
        /// the localized default name (see <c>CrystalStrings.PopupBoxMoreActions</c>), so an
        /// icon-only toggle is never unnamed.
        /// </summary>
        public string? ToggleAutomationName
        {
            get => (string?)GetValue(ToggleAutomationNameProperty);
            set => SetValue(ToggleAutomationNameProperty, value);
        }

        #endregion Toggle Properties

        #region Popup Content & Appearance Properties

        /// <summary>Identifies the <c>PopupContent</c> dependency property.</summary>
        public static readonly DependencyProperty PopupContentProperty =
            DependencyProperty.Register(nameof(PopupContent), typeof(object), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Content shown inside the popup.</summary>
        public object? PopupContent
        {
            get => GetValue(PopupContentProperty);
            set => SetValue(PopupContentProperty, value);
        }

        /// <summary>Identifies the <c>PopupContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty PopupContentTemplateProperty =
            DependencyProperty.Register(nameof(PopupContentTemplate), typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Template that renders the <c>PopupContent</c>.</summary>
        public DataTemplate? PopupContentTemplate
        {
            get => (DataTemplate?)GetValue(PopupContentTemplateProperty);
            set => SetValue(PopupContentTemplateProperty, value);
        }

        /// <summary>Identifies the <c>PopupBackground</c> dependency property.</summary>
        public static readonly DependencyProperty PopupBackgroundProperty =
            DependencyProperty.Register(nameof(PopupBackground), typeof(Brush), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Background brush of the popup surface.</summary>
        public Brush? PopupBackground
        {
            get => (Brush?)GetValue(PopupBackgroundProperty);
            set => SetValue(PopupBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>PopupBorderBrush</c> dependency property.</summary>
        public static readonly DependencyProperty PopupBorderBrushProperty =
            DependencyProperty.Register(nameof(PopupBorderBrush), typeof(Brush), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Brush of the border around the popup surface.</summary>
        public Brush? PopupBorderBrush
        {
            get => (Brush?)GetValue(PopupBorderBrushProperty);
            set => SetValue(PopupBorderBrushProperty, value);
        }

        /// <summary>Identifies the <c>PopupBorderThickness</c> dependency property.</summary>
        public static readonly DependencyProperty PopupBorderThicknessProperty =
            DependencyProperty.Register(nameof(PopupBorderThickness), typeof(Thickness), typeof(PopupBox), new PropertyMetadata(new Thickness(1d)));

        /// <summary>Thickness of the border around the popup surface; one unit by default.</summary>
        public Thickness PopupBorderThickness
        {
            get => (Thickness)GetValue(PopupBorderThicknessProperty);
            set => SetValue(PopupBorderThicknessProperty, value);
        }

        /// <summary>Identifies the <c>PopupForeground</c> dependency property.</summary>
        public static readonly DependencyProperty PopupForegroundProperty =
            DependencyProperty.Register(nameof(PopupForeground), typeof(Brush), typeof(PopupBox), new PropertyMetadata(null));

        /// <summary>Foreground brush of the popup surface.</summary>
        public Brush? PopupForeground
        {
            get => (Brush?)GetValue(PopupForegroundProperty);
            set => SetValue(PopupForegroundProperty, value);
        }

        /// <summary>Identifies the <c>PopupUniformCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty PopupUniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(PopupUniformCornerRadius),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(0d),
                IsValidCornerRadius);

        /// <summary>Corner radius applied to all four corners of the popup surface.</summary>
        public double PopupUniformCornerRadius
        {
            get => (double)GetValue(PopupUniformCornerRadiusProperty);
            set => SetValue(PopupUniformCornerRadiusProperty, value);
        }

        /// <summary>Identifies the <c>PopupElevation</c> dependency property.</summary>
        public static readonly DependencyProperty PopupElevationProperty =
            DependencyProperty.Register(nameof(PopupElevation), typeof(Elevation), typeof(PopupBox), new PropertyMetadata(Elevation.None, OnPlacementPropertyChanged));

        /// <summary>Elevation shadow of the popup surface; <c>None</c> by default.</summary>
        public Elevation PopupElevation
        {
            get => (Elevation)GetValue(PopupElevationProperty);
            set => SetValue(PopupElevationProperty, value);
        }

        #endregion Popup Content & Appearance Properties

        #region Behavior & Placement Properties

        /// <summary>Identifies the <c>IsPopupOpen</c> dependency property.</summary>
        public static readonly DependencyProperty IsPopupOpenProperty =
            DependencyProperty.Register(
                nameof(IsPopupOpen),
                typeof(bool),
                typeof(PopupBox),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsPopupOpenChanged));

        /// <summary>Whether the popup is open; binds two-way by default.</summary>
        public bool IsPopupOpen
        {
            get => (bool)GetValue(IsPopupOpenProperty);
            set => SetValue(IsPopupOpenProperty, value);
        }

        /// <summary>Identifies the <c>StaysOpen</c> dependency property.</summary>
        public static readonly DependencyProperty StaysOpenProperty =
            DependencyProperty.Register(nameof(StaysOpen), typeof(bool), typeof(PopupBox), new PropertyMetadata(false));

        /// <summary>Whether the popup stays open when the pointer or the keyboard focus leaves the control; off by default.</summary>
        public bool StaysOpen
        {
            get => (bool)GetValue(StaysOpenProperty);
            set => SetValue(StaysOpenProperty, value);
        }

        /// <summary>Identifies the <c>PlacementMode</c> dependency property.</summary>
        public static readonly DependencyProperty PlacementModeProperty =
            DependencyProperty.Register(
                nameof(PlacementMode),
                typeof(PopupBoxPlacementMode),
                typeof(PopupBox),
                new PropertyMetadata(PopupBoxPlacementMode.BottomAndAlignLeftEdges, OnPlacementPropertyChanged));

        /// <summary>Placement of the popup relative to the toggle button; below the toggle with the left edges aligned by default.</summary>
        public PopupBoxPlacementMode PlacementMode
        {
            get => (PopupBoxPlacementMode)GetValue(PlacementModeProperty);
            set => SetValue(PlacementModeProperty, value);
        }

        /// <summary>Identifies the <c>AllowFlipping</c> dependency property.</summary>
        public static readonly DependencyProperty AllowFlippingProperty =
            DependencyProperty.Register(
                nameof(AllowFlipping),
                typeof(bool),
                typeof(PopupBox),
                new PropertyMetadata(true, OnPlacementPropertyChanged));

        /// <summary>
        /// Automatically flip the popup to the opposite side when there is not enough room at the screen edge.
        /// </summary>
        public bool AllowFlipping
        {
            get => (bool)GetValue(AllowFlippingProperty);
            set => SetValue(AllowFlippingProperty, value);
        }

        // Round-25 F25-CMP-01: placement offsets are multiplied raw into popup
        // geometry; negative offsets are legal, non-finite ones reject at set time.
        private static bool IsValidFiniteDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v);
        }
        /// <summary>Identifies the <c>SideOffset</c> dependency property.</summary>
        public static readonly DependencyProperty SideOffsetProperty =
            DependencyProperty.Register(
                nameof(SideOffset),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(4d, OnPlacementPropertyChanged),
                IsValidFiniteDouble);

        /// <summary>
        /// Distance from the popup surface to the trigger button along the opening direction (the shadcn sideOffset equivalent).
        /// </summary>
        public double SideOffset
        {
            get => (double)GetValue(SideOffsetProperty);
            set => SetValue(SideOffsetProperty, value);
        }

        /// <summary>Identifies the <c>PopupHorizontalOffset</c> dependency property.</summary>
        public static readonly DependencyProperty PopupHorizontalOffsetProperty =
            DependencyProperty.Register(
                nameof(PopupHorizontalOffset),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(0d, OnPlacementPropertyChanged),
                IsValidFiniteDouble);

        /// <summary>Horizontal offset of the popup added to the placement computed from <c>PlacementMode</c>.</summary>
        public double PopupHorizontalOffset
        {
            get => (double)GetValue(PopupHorizontalOffsetProperty);
            set => SetValue(PopupHorizontalOffsetProperty, value);
        }

        /// <summary>Identifies the <c>PopupVerticalOffset</c> dependency property.</summary>
        public static readonly DependencyProperty PopupVerticalOffsetProperty =
            DependencyProperty.Register(
                nameof(PopupVerticalOffset),
                typeof(double),
                typeof(PopupBox),
                new PropertyMetadata(0d, OnPlacementPropertyChanged),
                IsValidFiniteDouble);

        /// <summary>Vertical offset of the popup added to the placement computed from <c>PlacementMode</c>.</summary>
        public double PopupVerticalOffset
        {
            get => (double)GetValue(PopupVerticalOffsetProperty);
            set => SetValue(PopupVerticalOffsetProperty, value);
        }

        /// <summary>Identifies the <c>PopupMode</c> dependency property.</summary>
        public static readonly DependencyProperty PopupModeProperty =
            DependencyProperty.Register(
                nameof(PopupMode),
                typeof(PopupBoxPopupMode),
                typeof(PopupBox),
                new PropertyMetadata(PopupBoxPopupMode.Click, OnPopupModeChanged));

        /// <summary>How the popup is opened and closed: by a click on the toggle, or by the pointer entering the control; click by default.</summary>
        public PopupBoxPopupMode PopupMode
        {
            get => (PopupBoxPopupMode)GetValue(PopupModeProperty);
            set => SetValue(PopupModeProperty, value);
        }

        /// <summary>Identifies the <c>IsUnfurlAnimationEnabled</c> dependency property.</summary>
        public static readonly DependencyProperty IsUnfurlAnimationEnabledProperty =
            DependencyProperty.Register(nameof(IsUnfurlAnimationEnabled), typeof(bool), typeof(PopupBox), new PropertyMetadata(false));

        /// <summary>
        /// Enables the cascading button animation for the Floating FAB Speed-Dial mode.
        /// </summary>
        public bool IsUnfurlAnimationEnabled
        {
            get => (bool)GetValue(IsUnfurlAnimationEnabledProperty);
            set => SetValue(IsUnfurlAnimationEnabledProperty, value);
        }

        /// <summary>Identifies the <c>UnfurlOrientation</c> dependency property.</summary>
        public static readonly DependencyProperty UnfurlOrientationProperty =
            DependencyProperty.Register(nameof(UnfurlOrientation), typeof(Orientation), typeof(PopupBox), new PropertyMetadata(Orientation.Vertical));

        /// <summary>Direction the cascade of buttons of the speed-dial mode unfolds in; vertical by default.</summary>
        public Orientation UnfurlOrientation
        {
            get => (Orientation)GetValue(UnfurlOrientationProperty);
            set => SetValue(UnfurlOrientationProperty, value);
        }

        #endregion Behavior & Placement Properties

        #region Routed Events

        /// <summary>Identifies the <c>ToggleCheckedContentClick</c> routed event.</summary>
        public static readonly RoutedEvent ToggleCheckedContentClickEvent =
            EventManager.RegisterRoutedEvent(nameof(ToggleCheckedContentClick), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PopupBox));

        /// <summary>Occurs when the toggle button is clicked while the popup is open.</summary>
        [Category("Behavior")]
        public event RoutedEventHandler ToggleCheckedContentClick
        {
            add => AddHandler(ToggleCheckedContentClickEvent, value);
            remove => RemoveHandler(ToggleCheckedContentClickEvent, value);
        }

        /// <summary>Identifies the <c>Opened</c> routed event.</summary>
        public static readonly RoutedEvent OpenedEvent =
            EventManager.RegisterRoutedEvent(nameof(Opened), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PopupBox));

        /// <summary>Occurs when the popup opens.</summary>
        [Category("Behavior")]
        public event RoutedEventHandler Opened
        {
            add => AddHandler(OpenedEvent, value);
            remove => RemoveHandler(OpenedEvent, value);
        }

        /// <summary>Identifies the <c>Closed</c> routed event.</summary>
        public static readonly RoutedEvent ClosedEvent =
            EventManager.RegisterRoutedEvent(nameof(Closed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PopupBox));

        /// <summary>Occurs when the popup closes.</summary>
        [Category("Behavior")]
        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        #endregion Routed Events

    }
}
