using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a themed container that shows an icon on a surface of a color scheme, size, shape and variant.</summary>
    public partial class PackIconContainer : Control
    {
        #region Appearance & Presets

        /// <summary>Identifies the <c>Kind</c> dependency property.</summary>
        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(PackIconKind),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconKind.None));

        /// <summary>Gets or sets the icon shown inside the container.</summary>
        public PackIconKind Kind
        {
            get => (PackIconKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        /// <summary>Identifies the <c>Variant</c> dependency property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(PackIconContainerVariant),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerVariant.Outline));

        /// <summary>Gets or sets the variant of the container surface, outlined or filled; outlined by default.</summary>
        public PackIconContainerVariant Variant
        {
            get => (PackIconContainerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>Identifies the <c>ColorScheme</c> dependency property.</summary>
        public static readonly DependencyProperty ColorSchemeProperty =
            DependencyProperty.Register(
                nameof(ColorScheme),
                typeof(PackIconContainerColor),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerColor.Neutral));

        /// <summary>Gets or sets the color scheme of the container surface; neutral by default.</summary>
        public PackIconContainerColor ColorScheme
        {
            get => (PackIconContainerColor)GetValue(ColorSchemeProperty);
            set => SetValue(ColorSchemeProperty, value);
        }

        /// <summary>Identifies the <c>Size</c> dependency property.</summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(
                nameof(Size),
                typeof(PackIconContainerSize),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerSize.Sm));

        /// <summary>Gets or sets the preset size of the container; small by default.</summary>
        public PackIconContainerSize Size
        {
            get => (PackIconContainerSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>Identifies the <c>Shape</c> dependency property.</summary>
        public static readonly DependencyProperty ShapeProperty =
            DependencyProperty.Register(
                nameof(Shape),
                typeof(PackIconContainerShape),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerShape.Rounded));

        /// <summary>Gets or sets the shape of the container surface; rounded by default.</summary>
        public PackIconContainerShape Shape
        {
            get => (PackIconContainerShape)GetValue(ShapeProperty);
            set => SetValue(ShapeProperty, value);
        }

        /// <summary>Identifies the <c>CornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(new CornerRadius(6.0)));

        /// <summary>Gets or sets the corner radius of the container surface, six device independent pixels by default.</summary>
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        /// <summary>Identifies the <c>IconSize</c> dependency property.</summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(
                nameof(IconSize),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(16.0),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the size of the icon inside the container, sixteen device independent pixels by default.</summary>
        [TypeConverter(typeof(LengthConverter))]
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        /// <summary>Identifies the <c>IconMargin</c> dependency property.</summary>
        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.Register(
                nameof(IconMargin),
                typeof(Thickness),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(default(Thickness)));

        /// <summary>Gets or sets the margin around the icon inside the container.</summary>
        public Thickness IconMargin
        {
            get => (Thickness)GetValue(IconMarginProperty);
            set => SetValue(IconMarginProperty, value);
        }

        private static readonly DependencyPropertyKey _hasExplicitForegroundPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasExplicitForeground),
                typeof(bool),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasExplicitForeground</c> dependency property.</summary>
        public static readonly DependencyProperty HasExplicitForegroundProperty =
            _hasExplicitForegroundPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether a foreground brush was set explicitly on the container instead of being taken from its color scheme.</summary>
        [Browsable(false)]
        public bool HasExplicitForeground => (bool)GetValue(HasExplicitForegroundProperty);

        #endregion Appearance & Presets
        #region Icon Transforms & Spin Forwarding

        /// <summary>Identifies the <c>Flip</c> dependency property.</summary>
        public static readonly DependencyProperty FlipProperty =
            DependencyProperty.Register(
                nameof(Flip),
                typeof(PackIconFlipOrientation),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconFlipOrientation.None));

        /// <summary>Gets or sets the flip orientation applied to the icon.</summary>
        public PackIconFlipOrientation Flip
        {
            get => (PackIconFlipOrientation)GetValue(FlipProperty);
            set => SetValue(FlipProperty, value);
        }

        /// <summary>Identifies the <c>Rotation</c> dependency property.</summary>
        public static readonly DependencyProperty RotationProperty =
            DependencyProperty.Register(
                nameof(Rotation),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(0.0));

        /// <summary>Gets or sets the rotation of the icon in degrees.</summary>
        public double Rotation
        {
            get => (double)GetValue(RotationProperty);
            set => SetValue(RotationProperty, value);
        }

        /// <summary>Identifies the <c>Spin</c> dependency property.</summary>
        public static readonly DependencyProperty SpinProperty =
            DependencyProperty.Register(
                nameof(Spin),
                typeof(bool),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox));

        /// <summary>Gets or sets a value indicating whether the icon spins continuously.</summary>
        public bool Spin
        {
            get => (bool)GetValue(SpinProperty);
            set => SetValue(SpinProperty, PackIcon.BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>SpinDuration</c> dependency property.</summary>
        public static readonly DependencyProperty SpinDurationProperty =
            DependencyProperty.Register(
                nameof(SpinDuration),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(1.0, null, CoerceSpinDuration),
                IsValidFiniteDouble);

        /// <summary>Gets or sets the duration of one spin turn in seconds; one second by default, coerced into the 0.05 to 3600 seconds range.</summary>
        public double SpinDuration
        {
            get => (double)GetValue(SpinDurationProperty);
            set => SetValue(SpinDurationProperty, value);
        }

        private const double MaxSpinDurationSeconds = 3600.0;

        private static object CoerceSpinDuration(DependencyObject d, object baseValue)
        {
            var val = (double)baseValue;
            if (val < 0.05)
            {
                return 0.05;
            }

            return val > MaxSpinDurationSeconds ? MaxSpinDurationSeconds : val;
        }

        private static bool IsValidFiniteDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d);
        }

        #endregion Icon Transforms & Spin Forwarding
    }
}
