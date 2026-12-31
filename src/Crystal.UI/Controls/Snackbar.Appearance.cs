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
    /// <summary>
    /// Toast notification surface: its semantic kind, appearance, placement, slide animation and the buttons around the message.
    /// </summary>
    public partial class Snackbar : Control
    {
        #region Kind, Appearance, Placement, SlideDirection & Geometry

        /// <summary>
        /// Identifies the <c>Kind</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(SnackbarKind),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarKind.Default));

        /// <summary>
        /// Semantic kind of the notification (info, success, warning, error, loading or persistent), which sets the accent color, the icon and the default lifetime.
        /// </summary>
        public SnackbarKind Kind
        {
            get => (SnackbarKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Appearance</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty AppearanceProperty =
            DependencyProperty.Register(
                nameof(Appearance),
                typeof(SnackbarAppearance),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarAppearance.Surface));

        /// <summary>
        /// Visual style of the notification surface: surface, inverted, subtle or filled. Surface by default.
        /// </summary>
        public SnackbarAppearance Appearance
        {
            get => (SnackbarAppearance)GetValue(AppearanceProperty);
            set => SetValue(AppearanceProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Placement</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(SnackbarPlacement),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarPlacement.BottomCenter));

        /// <summary>
        /// Edge or corner of the container the notification is shown at. Bottom center by default.
        /// </summary>
        public SnackbarPlacement Placement
        {
            get => (SnackbarPlacement)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        /// <summary>
        /// Identifies the <c>SlideDirection</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SlideDirectionProperty =
            DependencyProperty.Register(
                nameof(SlideDirection),
                typeof(SnackbarSlideDirection),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarSlideDirection.Auto));

        /// <summary>
        /// Axis the notification slides in and out along; <c>Auto</c> picks the axis from the placement.
        /// </summary>
        public SnackbarSlideDirection SlideDirection
        {
            get => (SnackbarSlideDirection)GetValue(SlideDirectionProperty);
            set => SetValue(SlideDirectionProperty, value);
        }

        /// <summary>
        /// Slide distance in pixels when appearing/disappearing (default 36).
        /// Set to <see cref="double.NaN"/> and the card slides in from the edge at its full own width/height.
        /// Set to 0 to get a pure smooth Opacity with no shift.
        /// </summary>
        public static readonly DependencyProperty SlideOffsetProperty =
            DependencyProperty.Register(
                nameof(SlideOffset),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(_defaultSlideOffset),
                IsValidFiniteOrNaN);

        /// <summary>
        /// Slide distance, in device-independent pixels, the notification travels while appearing; <c>NaN</c> slides it in at its full size and 0 keeps only the fade.
        /// </summary>
        public double SlideOffset
        {
            get => (double)GetValue(SlideOffsetProperty);
            set => SetValue(SlideOffsetProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(Snackbar),
                new PropertyMetadata(new CornerRadius(8)));

        /// <summary>
        /// Corner radius of the notification surface. 8 by default.
        /// </summary>
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        /// <summary>
        /// Identifies the <c>MaxToastWidth</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MaxToastWidthProperty =
            DependencyProperty.Register(
                nameof(MaxToastWidth),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(420d, null, CoerceMaxToastWidth),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Largest width of the notification, in device-independent pixels. 420 by default.
        /// Reconciled with <see cref="MinToastWidth"/> at set time (round-22 F22-CMP-04): setting Max below Min raises Max to Min.
        /// </summary>
        public double MaxToastWidth
        {
            get => (double)GetValue(MaxToastWidthProperty);
            set => SetValue(MaxToastWidthProperty, value);
        }

        /// <summary>
        /// Identifies the <c>MinToastWidth</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MinToastWidthProperty =
            DependencyProperty.Register(
                nameof(MinToastWidth),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(280d, null, CoerceMinToastWidth),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Smallest width of the notification, in device-independent pixels. 280 by default.
        /// Reconciled with <see cref="MaxToastWidth"/> at set time (round-22 F22-CMP-04): setting Min above Max clamps Min to Max.
        /// </summary>
        public double MinToastWidth
        {
            get => (double)GetValue(MinToastWidthProperty);
            set => SetValue(MinToastWidthProperty, value);
        }
        // Round-21 F21-CMP-08: negative/non-finite toast widths bound into
        // MinWidth/MaxWidth failed inside the binding; rejected at set time now.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        // Round-25 F25-CMP-01: NaN stays the documented full-edge-slide sentinel
        // and finite (including negative, clamped by the consumer) distances are
        // legal; only infinities reject at set time.
        private static bool IsValidFiniteOrNaN(object value)
        {
            var v = (double)value;
            return double.IsNaN(v) || !double.IsInfinity(v);
        }

        // Round-22 F22-CMP-04: reconcile the pair at set time instead of letting
        // layout resolve Min > Max by silent precedence. The bound set second
        // yields inward: Min clamps down to Max, Max raises up to Min.
        private static object CoerceMinToastWidth(DependencyObject d, object baseValue)
            => Math.Min((double)baseValue, (double)d.GetValue(MaxToastWidthProperty));

        private static object CoerceMaxToastWidth(DependencyObject d, object baseValue)
            => Math.Max((double)baseValue, (double)d.GetValue(MinToastWidthProperty));

        #endregion Kind, Appearance, Placement, SlideDirection & Geometry
        #region Buttons, Icons & Behavior

        /// <summary>
        /// Identifies the <c>ActionButtonStyle</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ActionButtonStyleProperty =
            DependencyProperty.Register(
                nameof(ActionButtonStyle),
                typeof(Style),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>
        /// Style applied to the action button of the notification; the theme button style when <c>null</c>.
        /// </summary>
        public Style? ActionButtonStyle
        {
            get => (Style?)GetValue(ActionButtonStyleProperty);
            set => SetValue(ActionButtonStyleProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ActionButtonPlacement</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ActionButtonPlacementProperty =
            DependencyProperty.Register(
                nameof(ActionButtonPlacement),
                typeof(SnackbarActionButtonPlacementMode),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarActionButtonPlacementMode.Auto));

        /// <summary>
        /// Where the action button sits: next to the text or below it; <c>Auto</c> decides from the available width.
        /// </summary>
        public SnackbarActionButtonPlacementMode ActionButtonPlacement
        {
            get => (SnackbarActionButtonPlacementMode)GetValue(ActionButtonPlacementProperty);
            set => SetValue(ActionButtonPlacementProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsClosable</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.Register(
                nameof(IsClosable),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false));

        /// <summary>
        /// Whether the notification shows a close (dismiss) button. <c>false</c> by default.
        /// </summary>
        public bool IsClosable
        {
            get => (bool)GetValue(IsClosableProperty);
            set => SetValue(IsClosableProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CloseButtonCommand</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CloseButtonCommandProperty =
            DependencyProperty.Register(
                nameof(CloseButtonCommand),
                typeof(ICommand),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>
        /// Command executed when the close button of the notification is pressed.
        /// </summary>
        public ICommand? CloseButtonCommand
        {
            get => (ICommand?)GetValue(CloseButtonCommandProperty);
            set => SetValue(CloseButtonCommandProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CloseButtonCommandParameter</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CloseButtonCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CloseButtonCommandParameter),
                typeof(object),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>
        /// Parameter passed to <c>CloseButtonCommand</c>.
        /// </summary>
        public object? CloseButtonCommandParameter
        {
            get => GetValue(CloseButtonCommandParameterProperty);
            set => SetValue(CloseButtonCommandParameterProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CloseButtonStyle</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CloseButtonStyleProperty =
            DependencyProperty.Register(
                nameof(CloseButtonStyle),
                typeof(Style),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>
        /// Style applied to the close button of the notification.
        /// </summary>
        public Style? CloseButtonStyle
        {
            get => (Style?)GetValue(CloseButtonStyleProperty);
            set => SetValue(CloseButtonStyleProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowIcon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(true));

        /// <summary>
        /// Whether the status icon is shown in the notification. <c>true</c> by default.
        /// </summary>
        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, value);
        }

        /// <summary>
        /// Identifies the <c>FadeBackground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty FadeBackgroundProperty =
            DependencyProperty.Register(
                nameof(FadeBackground),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false));

        /// <summary>
        /// Whether the background of the notification fades out towards its trailing edge.
        /// </summary>
        public bool FadeBackground
        {
            get => (bool)GetValue(FadeBackgroundProperty);
            set => SetValue(FadeBackgroundProperty, value);
        }

        #endregion Buttons, Icons & Behavior
    }
}
