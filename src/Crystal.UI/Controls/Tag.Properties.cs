using Crystal.UI.Theming;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;


namespace Crystal.UI.Controls
{
    public partial class Tag : ContentControl, ICommandSource
    {
        #region Appearance & Clamped Capsule Geometry

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant),
            typeof(TagVariant),
            typeof(Tag),
            new PropertyMetadata(TagVariant.Outline));

        public TagVariant Variant
        {
            get => (TagVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color),
            typeof(TagColor),
            typeof(Tag),
            new PropertyMetadata(TagColor.Neutral));

        public TagColor Color
        {
            get => (TagColor)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size),
            typeof(TagSize),
            typeof(Tag),
            new PropertyMetadata(TagSize.Md));

        public TagSize Size
        {
            get => (TagSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty IsPillProperty = DependencyProperty.Register(
            nameof(IsPill),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox, OnCornerGeometryFactorChanged));

        public bool IsPill
        {
            get => (bool)GetValue(IsPillProperty);
            set => SetValue(IsPillProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new FrameworkPropertyMetadata(_defaultCornerRadius, OnCornerGeometryFactorChanged));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty UniformCornerRadiusProperty = DependencyProperty.Register(
            nameof(UniformCornerRadius),
            typeof(double),
            typeof(Tag),
            new FrameworkPropertyMetadata(double.NaN, OnUniformCornerRadiusChanged));

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        private static readonly DependencyPropertyKey _effectiveCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(EffectiveCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultCornerRadius));

        public static readonly DependencyProperty EffectiveCornerRadiusProperty = _effectiveCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>
        /// Фактический радиус скругления с ограничением по min(ActualWidth, ActualHeight) / 2
        /// (исключает превращение капсул в овалы в WPF Border).
        /// </summary>
        public CornerRadius EffectiveCornerRadius => (CornerRadius)GetValue(EffectiveCornerRadiusProperty);

        private static readonly DependencyPropertyKey _innerCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(InnerCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultCornerRadius));

        public static readonly DependencyProperty InnerCornerRadiusProperty = _innerCornerRadiusPropertyKey.DependencyProperty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public CornerRadius InnerCornerRadius => (CornerRadius)GetValue(InnerCornerRadiusProperty);

        private static readonly DependencyPropertyKey _focusRingCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(FocusRingCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultFocusCornerRadius));

        public static readonly DependencyProperty FocusRingCornerRadiusProperty = _focusRingCornerRadiusPropertyKey.DependencyProperty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public CornerRadius FocusRingCornerRadius => (CornerRadius)GetValue(FocusRingCornerRadiusProperty);

        private static void OnUniformCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag && e.NewValue is double radius && !double.IsNaN(radius) && !double.IsInfinity(radius) && radius >= 0.0)
            {
                tag.SetCurrentValue(CornerRadiusProperty, new CornerRadius(radius));
            }
        }

        private static void OnCornerGeometryFactorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag)
                tag.UpdateCornerRadii(tag.RenderSize);
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            UpdateCornerRadii(sizeInfo.NewSize);
        }

        private void UpdateCornerRadii(Size size)
        {
            var hasValidSize = size.Width > 0.0 && size.Height > 0.0 &&
                               !double.IsNaN(size.Width) && !double.IsNaN(size.Height);

            var maxRadius = hasValidSize
                ? Math.Max(0.0, Math.Min(size.Width, size.Height) * 0.5)
                : Math.Max(0.0, (MinHeight > 0.0 && !double.IsNaN(MinHeight) ? MinHeight : 24.0) * 0.5);

            CornerRadius effective;
            if (IsPill)
            {
                effective = new CornerRadius(maxRadius);
            }
            else
            {
                var raw = CornerRadius;
                effective = new CornerRadius(
                    ClampCorner(raw.TopLeft, maxRadius),
                    ClampCorner(raw.TopRight, maxRadius),
                    ClampCorner(raw.BottomRight, maxRadius),
                    ClampCorner(raw.BottomLeft, maxRadius));
            }

            var bt = BorderThickness;
            var inset = Math.Max(Math.Max(bt.Left, bt.Right), Math.Max(bt.Top, bt.Bottom));

            var inner = new CornerRadius(
                Math.Max(0.0, effective.TopLeft - inset),
                Math.Max(0.0, effective.TopRight - inset),
                Math.Max(0.0, effective.BottomRight - inset),
                Math.Max(0.0, effective.BottomLeft - inset));

            var focus = new CornerRadius(
                effective.TopLeft + _focusRingOffset,
                effective.TopRight + _focusRingOffset,
                effective.BottomRight + _focusRingOffset,
                effective.BottomLeft + _focusRingOffset);

            SetValue(_effectiveCornerRadiusPropertyKey, effective);
            SetValue(_innerCornerRadiusPropertyKey, inner);
            SetValue(_focusRingCornerRadiusPropertyKey, focus);
        }

        private static double ClampCorner(double value, double max)
        {
            if (double.IsNaN(value) || value < 0.0)
                return 0.0;

            return value > max ? max : value;
        }

        #endregion Appearance & Clamped Capsule Geometry

        #region Dot Indicator & Leading Icon

        public static readonly DependencyProperty ShowDotProperty = DependencyProperty.Register(
            nameof(ShowDot),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowDot
        {
            get => (bool)GetValue(ShowDotProperty);
            set => SetValue(ShowDotProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty DotBrushProperty = DependencyProperty.Register(
            nameof(DotBrush),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null));

        public Brush? DotBrush
        {
            get => (Brush?)GetValue(DotBrushProperty);
            set => SetValue(DotBrushProperty, value);
        }

        public static readonly DependencyProperty HasLeadingIconProperty = DependencyProperty.Register(
            nameof(HasLeadingIcon),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool HasLeadingIcon
        {
            get => (bool)GetValue(HasLeadingIconProperty);
            set => SetValue(HasLeadingIconProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeadingIconProperty = DependencyProperty.Register(
            nameof(LeadingIcon),
            typeof(PackIconKind),
            typeof(Tag),
            new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public PackIconKind LeadingIcon
        {
            get => (PackIconKind)GetValue(LeadingIconProperty);
            set => SetValue(LeadingIconProperty, value);
        }

        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
            nameof(IconSize),
            typeof(double),
            typeof(Tag),
            new PropertyMetadata(12.0));

        [TypeConverter(typeof(LengthConverter))]
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        private static readonly DependencyPropertyKey _hasIconForegroundPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasIconForeground),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasIconForegroundProperty = _hasIconForegroundPropertyKey.DependencyProperty;

        public bool HasIconForeground => (bool)GetValue(HasIconForegroundProperty);

        public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.Register(
            nameof(IconForeground),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null, OnIconForegroundChanged));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag && !tag.HasLeadingIcon)
                tag.SetCurrentValue(HasLeadingIconProperty, BooleanBoxes.TrueBox);
        }

        private static void OnIconForegroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => d.SetValue(_hasIconForegroundPropertyKey, BooleanBoxes.Box(e.NewValue is not null));

        #endregion Dot Indicator & Leading Icon

        #region LeftContent & RightContent Slots

        private static readonly DependencyPropertyKey _hasLeftContentPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasLeftContent),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasLeftContentProperty = _hasLeftContentPropertyKey.DependencyProperty;

        public bool HasLeftContent => (bool)GetValue(HasLeftContentProperty);

        public static readonly DependencyProperty LeftContentProperty = DependencyProperty.Register(
            nameof(LeftContent),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnLeftContentChanged));

        public object? LeftContent
        {
            get => GetValue(LeftContentProperty);
            set => SetValue(LeftContentProperty, value);
        }

        public static readonly DependencyProperty LeftContentTemplateProperty = DependencyProperty.Register(
            nameof(LeftContentTemplate),
            typeof(DataTemplate),
            typeof(Tag),
            new PropertyMetadata(null));

        public DataTemplate? LeftContentTemplate
        {
            get => (DataTemplate?)GetValue(LeftContentTemplateProperty);
            set => SetValue(LeftContentTemplateProperty, value);
        }

        public static readonly DependencyProperty LeftContentStringFormatProperty = DependencyProperty.Register(
            nameof(LeftContentStringFormat),
            typeof(string),
            typeof(Tag),
            new PropertyMetadata(null));

        public string? LeftContentStringFormat
        {
            get => (string?)GetValue(LeftContentStringFormatProperty);
            set => SetValue(LeftContentStringFormatProperty, value);
        }

        private static readonly DependencyPropertyKey _hasRightContentPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasRightContent),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasRightContentProperty = _hasRightContentPropertyKey.DependencyProperty;

        public bool HasRightContent => (bool)GetValue(HasRightContentProperty);

        public static readonly DependencyProperty RightContentProperty = DependencyProperty.Register(
            nameof(RightContent),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnRightContentChanged));

        public object? RightContent
        {
            get => GetValue(RightContentProperty);
            set => SetValue(RightContentProperty, value);
        }

        public static readonly DependencyProperty RightContentTemplateProperty = DependencyProperty.Register(
            nameof(RightContentTemplate),
            typeof(DataTemplate),
            typeof(Tag),
            new PropertyMetadata(null));

        public DataTemplate? RightContentTemplate
        {
            get => (DataTemplate?)GetValue(RightContentTemplateProperty);
            set => SetValue(RightContentTemplateProperty, value);
        }

        public static readonly DependencyProperty RightContentStringFormatProperty = DependencyProperty.Register(
            nameof(RightContentStringFormat),
            typeof(string),
            typeof(Tag),
            new PropertyMetadata(null));

        public string? RightContentStringFormat
        {
            get => (string?)GetValue(RightContentStringFormatProperty);
            set => SetValue(RightContentStringFormatProperty, value);
        }

        private static void OnLeftContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => d.SetValue(_hasLeftContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null));

        private static void OnRightContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => d.SetValue(_hasRightContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null));

        #endregion LeftContent & RightContent Slots

    }
}
