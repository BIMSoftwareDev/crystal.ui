using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public partial class PackIconContainer : Control
    {
        #region Appearance & Presets

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(PackIconKind),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconKind.None));

        public PackIconKind Kind
        {
            get => (PackIconKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(PackIconContainerVariant),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerVariant.Outline));

        public PackIconContainerVariant Variant
        {
            get => (PackIconContainerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty ColorSchemeProperty =
            DependencyProperty.Register(
                nameof(ColorScheme),
                typeof(PackIconContainerColor),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerColor.Neutral));

        public PackIconContainerColor ColorScheme
        {
            get => (PackIconContainerColor)GetValue(ColorSchemeProperty);
            set => SetValue(ColorSchemeProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(
                nameof(Size),
                typeof(PackIconContainerSize),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerSize.Sm));

        public PackIconContainerSize Size
        {
            get => (PackIconContainerSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShapeProperty =
            DependencyProperty.Register(
                nameof(Shape),
                typeof(PackIconContainerShape),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerShape.Rounded));

        public PackIconContainerShape Shape
        {
            get => (PackIconContainerShape)GetValue(ShapeProperty);
            set => SetValue(ShapeProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(new CornerRadius(6.0)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(
                nameof(IconSize),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(16.0),
                IsValidNonNegativeDouble);

        [TypeConverter(typeof(LengthConverter))]
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.Register(
                nameof(IconMargin),
                typeof(Thickness),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(default(Thickness)));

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

        public static readonly DependencyProperty HasExplicitForegroundProperty =
            _hasExplicitForegroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasExplicitForeground => (bool)GetValue(HasExplicitForegroundProperty);

        #endregion Appearance & Presets
        #region Icon Transforms & Spin Forwarding

        public static readonly DependencyProperty FlipProperty =
            DependencyProperty.Register(
                nameof(Flip),
                typeof(PackIconFlipOrientation),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconFlipOrientation.None));

        public PackIconFlipOrientation Flip
        {
            get => (PackIconFlipOrientation)GetValue(FlipProperty);
            set => SetValue(FlipProperty, value);
        }

        public static readonly DependencyProperty RotationProperty =
            DependencyProperty.Register(
                nameof(Rotation),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(0.0));

        public double Rotation
        {
            get => (double)GetValue(RotationProperty);
            set => SetValue(RotationProperty, value);
        }

        public static readonly DependencyProperty SpinProperty =
            DependencyProperty.Register(
                nameof(Spin),
                typeof(bool),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox));

        public bool Spin
        {
            get => (bool)GetValue(SpinProperty);
            set => SetValue(SpinProperty, PackIcon.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty SpinDurationProperty =
            DependencyProperty.Register(
                nameof(SpinDuration),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(1.0));

        public double SpinDuration
        {
            get => (double)GetValue(SpinDurationProperty);
            set => SetValue(SpinDurationProperty, value);
        }

        #endregion Icon Transforms & Spin Forwarding
    }
}
