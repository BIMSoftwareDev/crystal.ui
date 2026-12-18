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
    public partial class PopupBox : ContentControl
    {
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
        /// Automatically flip the popup to the opposite side when there is not enough room at the screen edge.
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
        /// Distance from the popup surface to the trigger button along the opening direction (the shadcn sideOffset equivalent).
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
        /// Enables the cascading button animation for the Floating FAB Speed-Dial mode.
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

    }
}
