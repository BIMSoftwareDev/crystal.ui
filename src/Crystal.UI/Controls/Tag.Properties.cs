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
    /// <summary>
    /// Compact label with optional dot, leading icon and left and right content slots, styled by variant, color and size.
    /// </summary>
    public partial class Tag : ContentControl, ICommandSource
    {
        #region Appearance & Clamped Capsule Geometry

        /// <summary>
        /// Identifies the <c>Variant</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant),
            typeof(TagVariant),
            typeof(Tag),
            new PropertyMetadata(TagVariant.Outline));

        /// <summary>
        /// Gets or sets the visual variant of the tag. Default is <c>TagVariant.Outline</c>.
        /// </summary>
        public TagVariant Variant
        {
            get => (TagVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Color</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color),
            typeof(TagColor),
            typeof(Tag),
            new PropertyMetadata(TagColor.Neutral));

        /// <summary>
        /// Gets or sets the semantic color of the tag. Default is <c>TagColor.Neutral</c>.
        /// </summary>
        public TagColor Color
        {
            get => (TagColor)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Size</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size),
            typeof(TagSize),
            typeof(Tag),
            new PropertyMetadata(TagSize.Md));

        /// <summary>
        /// Gets or sets the size of the tag. Default is <c>TagSize.Md</c>.
        /// </summary>
        public TagSize Size
        {
            get => (TagSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsPill</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsPillProperty = DependencyProperty.Register(
            nameof(IsPill),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox, OnCornerGeometryFactorChanged));

        /// <summary>
        /// Gets or sets a value indicating whether the corners are fully rounded, turning the tag into a capsule. Default is <c>false</c>.
        /// </summary>
        public bool IsPill
        {
            get => (bool)GetValue(IsPillProperty);
            set => SetValue(IsPillProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>CornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new FrameworkPropertyMetadata(_defaultCornerRadius, OnCornerGeometryFactorChanged));

        /// <summary>
        /// Gets or sets the requested corner radius of the tag. It is clamped at runtime to half of the smaller side, and ignored while <c>IsPill</c> is <c>true</c>.
        /// </summary>
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        /// <summary>
        /// Identifies the <c>UniformCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty = DependencyProperty.Register(
            nameof(UniformCornerRadius),
            typeof(double),
            typeof(Tag),
            new FrameworkPropertyMetadata(double.NaN, OnUniformCornerRadiusChanged));

        /// <summary>
        /// Gets or sets a corner radius applied to all four corners. Assigning a finite non-negative value copies it into <c>CornerRadius</c>; <c>NaN</c> means not set.
        /// </summary>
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

        /// <summary>
        /// Identifies the read-only <c>EffectiveCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty EffectiveCornerRadiusProperty = _effectiveCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>
        /// Actual corner radius clamped to min(ActualWidth, ActualHeight) / 2
        /// (avoids turning capsules into ovals in a WPF Border).
        /// </summary>
        public CornerRadius EffectiveCornerRadius => (CornerRadius)GetValue(EffectiveCornerRadiusProperty);

        private static readonly DependencyPropertyKey _innerCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(InnerCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultCornerRadius));

        /// <summary>
        /// Identifies the read-only <c>InnerCornerRadius</c> dependency property, the corner radius of the content area inside the border.
        /// </summary>
        public static readonly DependencyProperty InnerCornerRadiusProperty = _innerCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the corner radius of the inner content area, which is the effective radius reduced by the border thickness.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public CornerRadius InnerCornerRadius => (CornerRadius)GetValue(InnerCornerRadiusProperty);

        private static readonly DependencyPropertyKey _focusRingCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(FocusRingCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultFocusCornerRadius));

        /// <summary>
        /// Identifies the read-only <c>FocusRingCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty FocusRingCornerRadiusProperty = _focusRingCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the corner radius of the focus ring, which is the effective radius grown by the focus ring offset.
        /// </summary>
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

        /// <summary>
        /// Recomputes the effective, inner and focus ring corner radii when the size of the tag changes.
        /// </summary>
        /// <param name="sizeInfo">The event data of the size change.</param>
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

        /// <summary>
        /// Identifies the <c>ShowDot</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowDotProperty = DependencyProperty.Register(
            nameof(ShowDot),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets or sets a value indicating whether a small status dot is shown before the content. Default is <c>false</c>.
        /// </summary>
        public bool ShowDot
        {
            get => (bool)GetValue(ShowDotProperty);
            set => SetValue(ShowDotProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>DotBrush</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty DotBrushProperty = DependencyProperty.Register(
            nameof(DotBrush),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the brush of the status dot. When <c>null</c> the theme brush of the tag color is used.
        /// </summary>
        public Brush? DotBrush
        {
            get => (Brush?)GetValue(DotBrushProperty);
            set => SetValue(DotBrushProperty, value);
        }

        /// <summary>
        /// Identifies the <c>HasLeadingIcon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasLeadingIconProperty = DependencyProperty.Register(
            nameof(HasLeadingIcon),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets or sets a value indicating whether an icon is shown before the content. Default is <c>false</c>; setting <c>LeadingIcon</c> turns it on.
        /// </summary>
        public bool HasLeadingIcon
        {
            get => (bool)GetValue(HasLeadingIconProperty);
            set => SetValue(HasLeadingIconProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>LeadingIcon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeadingIconProperty = DependencyProperty.Register(
            nameof(LeadingIcon),
            typeof(PackIconKind),
            typeof(Tag),
            new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        /// <summary>
        /// Gets or sets the icon shown before the content of the tag. Setting it turns <c>HasLeadingIcon</c> on.
        /// </summary>
        public PackIconKind LeadingIcon
        {
            get => (PackIconKind)GetValue(LeadingIconProperty);
            set => SetValue(LeadingIconProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IconSize</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
            nameof(IconSize),
            typeof(double),
            typeof(Tag),
            new PropertyMetadata(12.0),
            IsValidLengthOrAuto);

        /// <summary>
        /// Gets or sets the size of the leading icon in device-independent pixels. Default is <c>12</c>.
        /// </summary>
        [TypeConverter(typeof(LengthConverter))]
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }
        // Round-21 F21-CMP-07: negative/infinite sizes bound into Width/Height failed
        // inside the binding; NaN stays accepted as Auto, matching the validated siblings.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        private static readonly DependencyPropertyKey _hasIconForegroundPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasIconForeground),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the read-only <c>HasIconForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasIconForegroundProperty = _hasIconForegroundPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether an explicit brush is set for the icon through <c>IconForeground</c>.
        /// </summary>
        public bool HasIconForeground => (bool)GetValue(HasIconForegroundProperty);

        /// <summary>
        /// Identifies the <c>IconForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.Register(
            nameof(IconForeground),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null, OnIconForegroundChanged));

        /// <summary>
        /// Gets or sets the brush of the leading icon. When <c>null</c> the foreground brush of the tag is used.
        /// </summary>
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

        /// <summary>
        /// Identifies the read-only <c>HasLeftContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasLeftContentProperty = _hasLeftContentPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether <c>LeftContent</c> holds something to display.
        /// </summary>
        public bool HasLeftContent => (bool)GetValue(HasLeftContentProperty);

        /// <summary>
        /// Identifies the <c>LeftContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftContentProperty = DependencyProperty.Register(
            nameof(LeftContent),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnLeftContentChanged));

        /// <summary>
        /// Gets or sets the content shown at the start of the tag, before the main content.
        /// </summary>
        public object? LeftContent
        {
            get => GetValue(LeftContentProperty);
            set => SetValue(LeftContentProperty, value);
        }

        /// <summary>
        /// Identifies the <c>LeftContentTemplate</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftContentTemplateProperty = DependencyProperty.Register(
            nameof(LeftContentTemplate),
            typeof(DataTemplate),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the data template used to display <c>LeftContent</c>.
        /// </summary>
        public DataTemplate? LeftContentTemplate
        {
            get => (DataTemplate?)GetValue(LeftContentTemplateProperty);
            set => SetValue(LeftContentTemplateProperty, value);
        }

        /// <summary>
        /// Identifies the <c>LeftContentStringFormat</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftContentStringFormatProperty = DependencyProperty.Register(
            nameof(LeftContentStringFormat),
            typeof(string),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the composite string format applied when <c>LeftContent</c> is displayed as text.
        /// </summary>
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

        /// <summary>
        /// Identifies the read-only <c>HasRightContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasRightContentProperty = _hasRightContentPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether <c>RightContent</c> holds something to display.
        /// </summary>
        public bool HasRightContent => (bool)GetValue(HasRightContentProperty);

        /// <summary>
        /// Identifies the <c>RightContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty RightContentProperty = DependencyProperty.Register(
            nameof(RightContent),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnRightContentChanged));

        /// <summary>
        /// Gets or sets the content shown at the end of the tag, after the main content.
        /// </summary>
        public object? RightContent
        {
            get => GetValue(RightContentProperty);
            set => SetValue(RightContentProperty, value);
        }

        /// <summary>
        /// Identifies the <c>RightContentTemplate</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty RightContentTemplateProperty = DependencyProperty.Register(
            nameof(RightContentTemplate),
            typeof(DataTemplate),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the data template used to display <c>RightContent</c>.
        /// </summary>
        public DataTemplate? RightContentTemplate
        {
            get => (DataTemplate?)GetValue(RightContentTemplateProperty);
            set => SetValue(RightContentTemplateProperty, value);
        }

        /// <summary>
        /// Identifies the <c>RightContentStringFormat</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty RightContentStringFormatProperty = DependencyProperty.Register(
            nameof(RightContentStringFormat),
            typeof(string),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the composite string format applied when <c>RightContent</c> is displayed as text.
        /// </summary>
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
