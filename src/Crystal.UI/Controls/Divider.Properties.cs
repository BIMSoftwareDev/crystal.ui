using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;


namespace Crystal.UI.Controls
{
    public partial class Divider : Control
    {
        #region Orientation & Line Geometry

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(Divider),
                new FrameworkPropertyMetadata(Orientation.Horizontal));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public static readonly DependencyProperty LineStyleProperty =
            DependencyProperty.Register(
                nameof(LineStyle),
                typeof(DividerLineStyle),
                typeof(Divider),
                new FrameworkPropertyMetadata(DividerLineStyle.Solid));

        public DividerLineStyle LineStyle
        {
            get => (DividerLineStyle)GetValue(LineStyleProperty);
            set => SetValue(LineStyleProperty, value);
        }

        public static readonly DependencyProperty LineThicknessProperty =
            DependencyProperty.Register(
                nameof(LineThickness),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(1.0),
                IsValidNonNegativeDouble);

        public double LineThickness
        {
            get => (double)GetValue(LineThicknessProperty);
            set => SetValue(LineThicknessProperty, value);
        }

        /// <summary>
        /// Inner padding of the divider line itself (for example, <c>48,0,0,0</c> for lists with icons/avatars).
        /// </summary>
        public static readonly DependencyProperty InsetProperty =
            DependencyProperty.Register(
                nameof(Inset),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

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

        public double EdgeLineLength
        {
            get => (double)GetValue(EdgeLineLengthProperty);
            set => SetValue(EdgeLineLengthProperty, value);
        }

        #endregion Orientation & Line Geometry

        #region Icon & Header Container Chrome

        public static readonly DependencyProperty HasIconProperty =
            DependencyProperty.Register(
                nameof(HasIcon),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnHasIconChanged));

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

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(
                nameof(Icon),
                typeof(PackIconKind),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(PackIconKind), OnIconChanged));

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

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(
                nameof(IconSize),
                typeof(double),
                typeof(Divider),
                new FrameworkPropertyMetadata(14.0),
                IsValidNonNegativeDouble);

        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.Register(
                nameof(HeaderBackground),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(Brushes.Transparent));

        public Brush? HeaderBackground
        {
            get => (Brush?)GetValue(HeaderBackgroundProperty);
            set => SetValue(HeaderBackgroundProperty, value);
        }

        public static readonly DependencyProperty HeaderBorderBrushProperty =
            DependencyProperty.Register(
                nameof(HeaderBorderBrush),
                typeof(Brush),
                typeof(Divider),
                new FrameworkPropertyMetadata(Brushes.Transparent));

        public Brush? HeaderBorderBrush
        {
            get => (Brush?)GetValue(HeaderBorderBrushProperty);
            set => SetValue(HeaderBorderBrushProperty, value);
        }

        public static readonly DependencyProperty HeaderBorderThicknessProperty =
            DependencyProperty.Register(
                nameof(HeaderBorderThickness),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

        public Thickness HeaderBorderThickness
        {
            get => (Thickness)GetValue(HeaderBorderThicknessProperty);
            set => SetValue(HeaderBorderThicknessProperty, value);
        }

        public static readonly DependencyProperty HeaderCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(HeaderCornerRadius),
                typeof(CornerRadius),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(CornerRadius)));

        public CornerRadius HeaderCornerRadius
        {
            get => (CornerRadius)GetValue(HeaderCornerRadiusProperty);
            set => SetValue(HeaderCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty HeaderPaddingProperty =
            DependencyProperty.Register(
                nameof(HeaderPadding),
                typeof(Thickness),
                typeof(Divider),
                new FrameworkPropertyMetadata(default(Thickness)));

        public Thickness HeaderPadding
        {
            get => (Thickness)GetValue(HeaderPaddingProperty);
            set => SetValue(HeaderPaddingProperty, value);
        }

        #endregion Icon & Header Container Chrome

    }
}
