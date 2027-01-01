using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// Separator control with an optional header, icon and styled line.
    /// </summary>
    public partial class Divider : Control
    {
        #region Orientation & Line Geometry

        /// <summary>
        /// Identifies the <c>Orientation</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(Divider),
                new FrameworkPropertyMetadata(Orientation.Horizontal));

        /// <summary>
        /// Gets or sets the direction of the divider line. Default is <c>Orientation.Horizontal</c>.
        /// </summary>
        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        /// <summary>
        /// Identifies the <c>LineStyle</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LineStyleProperty =
            DependencyProperty.Register(
                nameof(LineStyle),
                typeof(DividerLineStyle),
                typeof(Divider),
                new FrameworkPropertyMetadata(DividerLineStyle.Solid));

        /// <summary>
        /// Gets or sets the stroke style of the line. Default is <c>DividerLineStyle.Solid</c>.
        /// </summary>
        public DividerLineStyle LineStyle
        {
            get => (DividerLineStyle)GetValue(LineStyleProperty);
            set => SetValue(LineStyleProperty, value);
        }

        /// <summary>
        /// Identifies the <c>LineThickness</c> dependency property.
        /// Default is <c>1</c>; negative values are rejected.
        /// </summary>
        public static readonly DependencyProperty LineThicknessProperty =
            DependencyProperty.Register(
                nameof(LineThickness),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(1.0),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Gets or sets the thickness of the divider line in device-independent pixels. Default is <c>1</c>.
        /// </summary>
        public double LineThickness
        {
            get => (double)GetValue(LineThicknessProperty);
            set => SetValue(LineThicknessProperty, value);
        }

        /// <summary>
        /// Inner padding of the divider line itself (for example, <c>48,0,0,0</c> for lists with icons/avatars).
        /// </summary>
        // Round-27 F27-CMP-02: the wrapper carries the panel twin's validator (finite
        // components, negatives allowed) so a non-finite set rejects at set time here
        // instead of surfacing as a template-binding error against the panel.
        public static readonly DependencyProperty InsetProperty =
            DependencyProperty.Register(
                nameof(Inset),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)),
                IsValidThickness);

        /// <summary>
        /// Gets or sets the inner padding of the divider line itself, for example <c>48,0,0,0</c> for lists with icons or avatars.
        /// </summary>
        public Thickness Inset
        {
            get => (Thickness)GetValue(InsetProperty);
            set => SetValue(InsetProperty, value);
        }

        /// <summary>
        /// Gap between the line and the header block.
        /// </summary>
        public static readonly DependencyProperty HeaderGapProperty =
            DependencyProperty.Register(
                nameof(HeaderGap),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(8.0),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Gets or sets the gap between the line and the header block. Default is <c>8</c>.
        /// </summary>
        public double HeaderGap
        {
            get => (double)GetValue(HeaderGapProperty);
            set => SetValue(HeaderGapProperty, value);
        }

        /// <summary>
        /// Length of the short side segment of the line on the side the header is pinned to, for the <see cref="DividerHeaderPlacement.Left"/> and <see cref="DividerHeaderPlacement.Right"/> modes.
        /// A value of <c>0</c> hides the side segment.
        /// </summary>
        public static readonly DependencyProperty EdgeLineLengthProperty =
            DependencyProperty.Register(
                nameof(EdgeLineLength),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(0.0),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Gets or sets the length of the short side segment of the line on the side the header is pinned to, used by the left and right header placements. <c>0</c> hides that segment.
        /// </summary>
        public double EdgeLineLength
        {
            get => (double)GetValue(EdgeLineLengthProperty);
            set => SetValue(EdgeLineLengthProperty, value);
        }

        #endregion Orientation & Line Geometry

        #region Icon & Header Container Chrome

        /// <summary>
        /// Identifies the <c>HasIcon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasIconProperty =
            DependencyProperty.Register(
                nameof(HasIcon),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnHasIconChanged));

        /// <summary>
        /// Gets or sets a value indicating whether the header shows an icon. Default is <c>false</c>; setting <c>Icon</c> turns it on.
        /// </summary>
        public bool HasIcon
        {
            get => (bool)GetValue(HasIconProperty);
            set => SetValue(HasIconProperty, BooleanBoxes.Box(value));
        }

        private static void OnHasIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Divider divider)
                divider.UpdateHeaderStates();
        }

        /// <summary>
        /// Identifies the <c>Icon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(
                nameof(Icon),
                typeof(PackIconKind),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(PackIconKind), OnIconChanged));

        /// <summary>
        /// Gets or sets the icon shown in the header. Setting it switches <c>HasIcon</c> on unless that property was set locally.
        /// </summary>
        public PackIconKind Icon
        {
            get => (PackIconKind)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasIconProperty, BooleanBoxes.TrueBox);
        }

        /// <summary>
        /// Identifies the <c>IconSize</c> dependency property.
        /// Default is <c>14</c>; negative values are rejected.
        /// </summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(
                nameof(IconSize),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(14.0),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Gets or sets the size of the header icon in device-independent pixels. Default is <c>14</c>.
        /// </summary>
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IconForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the brush of the header icon. When <c>null</c> the theme brush is used.
        /// </summary>
        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>HeaderBackground</c> dependency property.
        /// Default is <c>Brushes.Transparent</c>.
        /// </summary>
        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.Register(
                nameof(HeaderBackground),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(Brushes.Transparent));

        /// <summary>
        /// Gets or sets the background brush of the header container.
        /// </summary>
        public Brush? HeaderBackground
        {
            get => (Brush?)GetValue(HeaderBackgroundProperty);
            set => SetValue(HeaderBackgroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>HeaderBorderBrush</c> dependency property.
        /// Default is <c>Brushes.Transparent</c>.
        /// </summary>
        public static readonly DependencyProperty HeaderBorderBrushProperty =
            DependencyProperty.Register(
                nameof(HeaderBorderBrush),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(Brushes.Transparent));

        /// <summary>
        /// Gets or sets the border brush of the header container.
        /// </summary>
        public Brush? HeaderBorderBrush
        {
            get => (Brush?)GetValue(HeaderBorderBrushProperty);
            set => SetValue(HeaderBorderBrushProperty, value);
        }

        /// <summary>
        /// Identifies the <c>HeaderBorderThickness</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HeaderBorderThicknessProperty =
            DependencyProperty.Register(
                nameof(HeaderBorderThickness),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

        /// <summary>
        /// Gets or sets the border thickness of the header container. Default is <c>0</c>.
        /// </summary>
        public Thickness HeaderBorderThickness
        {
            get => (Thickness)GetValue(HeaderBorderThicknessProperty);
            set => SetValue(HeaderBorderThicknessProperty, value);
        }

        /// <summary>
        /// Identifies the <c>HeaderCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HeaderCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(HeaderCornerRadius),
                typeof(CornerRadius),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(CornerRadius)));

        /// <summary>
        /// Gets or sets the corner radius of the header container, for example to draw a pill-shaped label.
        /// </summary>
        public CornerRadius HeaderCornerRadius
        {
            get => (CornerRadius)GetValue(HeaderCornerRadiusProperty);
            set => SetValue(HeaderCornerRadiusProperty, value);
        }

        /// <summary>
        /// Identifies the <c>HeaderPadding</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HeaderPaddingProperty =
            DependencyProperty.Register(
                nameof(HeaderPadding),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

        /// <summary>
        /// Gets or sets the padding inside the header container.
        /// </summary>
        public Thickness HeaderPadding
        {
            get => (Thickness)GetValue(HeaderPaddingProperty);
            set => SetValue(HeaderPaddingProperty, value);
        }

        #endregion Icon & Header Container Chrome

    }
}
