using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    [TemplatePart(Name = ClipBorderPartName, Type = typeof(Border))]
    public class Card : HeaderedContentControl
    {
        public const string ClipBorderPartName = "PART_ClipBorder";
        private const double _defaultUniformCornerRadius = 8.4;

        private Border? _clipBorder;

        static Card()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Card),
                new FrameworkPropertyMetadata(typeof(Card)));

            BorderThicknessProperty.OverrideMetadata(
                typeof(Card),
                new FrameworkPropertyMetadata(OnBorderThicknessChanged));
        }

        #region UniformCornerRadius & EffectiveCornerRadius

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(Card),
                new FrameworkPropertyMetadata(
                    _defaultUniformCornerRadius,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                    OnUniformCornerRadiusChanged),
                IsValidCornerRadius);

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        private static readonly DependencyPropertyKey _effectiveCornerRadiusPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(EffectiveCornerRadius),
                typeof(CornerRadius),
                typeof(Card),
                new FrameworkPropertyMetadata(
                    new CornerRadius(_defaultUniformCornerRadius),
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty EffectiveCornerRadiusProperty =
            _effectiveCornerRadiusPropertyKey.DependencyProperty;

        [Browsable(false)]
        public CornerRadius EffectiveCornerRadius
        {
            get => (CornerRadius)GetValue(EffectiveCornerRadiusProperty);
            private set => SetValue(_effectiveCornerRadiusPropertyKey, value);
        }

        private static bool IsValidCornerRadius(object value)
        {
            var r = (double)value;
            return !double.IsNaN(r) && !double.IsInfinity(r) && r >= 0.0;
        }

        private static void OnUniformCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var card = (Card)d;
            var radius = (double)e.NewValue;
            card.EffectiveCornerRadius = new CornerRadius(radius);
            card.UpdateContentClip();
        }

        #endregion UniformCornerRadius & EffectiveCornerRadius

        #region ClipContent & ContentClip

        public static readonly DependencyProperty ClipContentProperty =
            DependencyProperty.Register(
                nameof(ClipContent),
                typeof(bool),
                typeof(Card),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnClipContentChanged));

        public bool ClipContent
        {
            get => (bool)GetValue(ClipContentProperty);
            set => SetValue(ClipContentProperty, value);
        }

        private static readonly DependencyPropertyKey _contentClipPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ContentClip),
                typeof(Geometry),
                typeof(Card),
                new PropertyMetadata(null));

        public static readonly DependencyProperty ContentClipProperty =
            _contentClipPropertyKey.DependencyProperty;

        [Browsable(false)]
        public Geometry? ContentClip
        {
            get => (Geometry?)GetValue(ContentClipProperty);
            private set => SetValue(_contentClipPropertyKey, value);
        }

        private static void OnClipContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var card = (Card)d;
            card.SyncClipSubscription();
            card.UpdateContentClip();
        }

        private static void OnBorderThicknessChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((Card)d).UpdateContentClip();

        private void SyncClipSubscription()
        {
            if (_clipBorder is null)
                return;

            _clipBorder.SizeChanged -= OnClipBorderSizeChanged;
            if (ClipContent)
                _clipBorder.SizeChanged += OnClipBorderSizeChanged;
        }

        #endregion ClipContent & ContentClip

        #region Footer

        public static readonly DependencyProperty FooterProperty =
            DependencyProperty.Register(
                nameof(Footer),
                typeof(object),
                typeof(Card),
                new FrameworkPropertyMetadata(null, OnFooterChanged));

        [Bindable(true)]
        [Category("Content")]
        public object? Footer
        {
            get => GetValue(FooterProperty);
            set => SetValue(FooterProperty, value);
        }

        private static readonly DependencyPropertyKey _hasFooterPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasFooter),
                typeof(bool),
                typeof(Card),
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty HasFooterProperty =
            _hasFooterPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasFooter
        {
            get => (bool)GetValue(HasFooterProperty);
            private set => SetValue(_hasFooterPropertyKey, value);
        }

        public static readonly DependencyProperty FooterTemplateProperty =
            DependencyProperty.Register(
                nameof(FooterTemplate),
                typeof(DataTemplate),
                typeof(Card),
                new FrameworkPropertyMetadata(null));

        [Bindable(true)]
        [Category("Content")]
        public DataTemplate? FooterTemplate
        {
            get => (DataTemplate?)GetValue(FooterTemplateProperty);
            set => SetValue(FooterTemplateProperty, value);
        }

        public static readonly DependencyProperty FooterTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(FooterTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(Card),
                new FrameworkPropertyMetadata(null));

        [Bindable(true)]
        [Category("Content")]
        public DataTemplateSelector? FooterTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(FooterTemplateSelectorProperty);
            set => SetValue(FooterTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty FooterStringFormatProperty =
            DependencyProperty.Register(
                nameof(FooterStringFormat),
                typeof(string),
                typeof(Card),
                new FrameworkPropertyMetadata(null));

        [Bindable(true)]
        [Category("Content")]
        public string? FooterStringFormat
        {
            get => (string?)GetValue(FooterStringFormatProperty);
            set => SetValue(FooterStringFormatProperty, value);
        }

        private static void OnFooterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var card = (Card)d;
            card.HasFooter = e.NewValue is not null;
            card.OnFooterChanged(e.OldValue, e.NewValue);
        }

        private void OnFooterChanged(object? oldFooter, object? newFooter)
        {
            RemoveLogicalChild(oldFooter);
            AddLogicalChild(newFooter);
        }

        #endregion Footer

        #region Section Paddings & Dividers

        public static readonly DependencyProperty HeaderPaddingProperty =
            DependencyProperty.Register(
                nameof(HeaderPadding),
                typeof(Thickness),
                typeof(Card),
                new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public Thickness HeaderPadding
        {
            get => (Thickness)GetValue(HeaderPaddingProperty);
            set => SetValue(HeaderPaddingProperty, value);
        }

        public static readonly DependencyProperty FooterPaddingProperty =
            DependencyProperty.Register(
                nameof(FooterPadding),
                typeof(Thickness),
                typeof(Card),
                new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public Thickness FooterPadding
        {
            get => (Thickness)GetValue(FooterPaddingProperty);
            set => SetValue(FooterPaddingProperty, value);
        }

        public static readonly DependencyProperty IsHeaderDividerVisibleProperty =
            DependencyProperty.Register(
                nameof(IsHeaderDividerVisible),
                typeof(bool),
                typeof(Card),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public bool IsHeaderDividerVisible
        {
            get => (bool)GetValue(IsHeaderDividerVisibleProperty);
            set => SetValue(IsHeaderDividerVisibleProperty, value);
        }

        public static readonly DependencyProperty IsFooterDividerVisibleProperty =
            DependencyProperty.Register(
                nameof(IsFooterDividerVisible),
                typeof(bool),
                typeof(Card),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public bool IsFooterDividerVisible
        {
            get => (bool)GetValue(IsFooterDividerVisibleProperty);
            set => SetValue(IsFooterDividerVisibleProperty, value);
        }

        #endregion Section Paddings & Dividers

        public override void OnApplyTemplate()
        {
            if (_clipBorder is not null)
                _clipBorder.SizeChanged -= OnClipBorderSizeChanged;

            base.OnApplyTemplate();

            _clipBorder = GetTemplateChild(ClipBorderPartName) as Border;
            SyncClipSubscription();
            UpdateContentClip();
        }

        private void OnClipBorderSizeChanged(object sender, SizeChangedEventArgs e)
            => UpdateContentClip();

        private void UpdateContentClip()
        {
            if (!ClipContent || _clipBorder is null)
            {
                ContentClip = null;
                return;
            }

            var width = Math.Max(0.0, _clipBorder.ActualWidth);
            var height = Math.Max(0.0, _clipBorder.ActualHeight);

            if (width <= 0.0 || height <= 0.0)
            {
                ContentClip = Geometry.Empty;
                return;
            }

            var border = BorderThickness;
            var horizontalInset = Math.Max(0.0, (border.Left + border.Right) * 0.5);
            var verticalInset = Math.Max(0.0, (border.Top + border.Bottom) * 0.5);

            var radiusX = Math.Max(0.0, UniformCornerRadius - horizontalInset);
            var radiusY = Math.Max(0.0, UniformCornerRadius - verticalInset);

            var clip = new RectangleGeometry(new Rect(0.0, 0.0, width, height), radiusX, radiusY);
            clip.Freeze();

            ContentClip = clip;
        }
    }
}