using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Content surface with an optional header and footer, each separated from the body by a thin divider.</summary>
    [TemplatePart(Name = ClipBorderPartName, Type = typeof(Border))]
    public class Card : HeaderedContentControl
    {
        /// <summary>Name of the border template part whose size defines the content clip (<c>PART_ClipBorder</c>).</summary>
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

        /// <summary>Identifies the <c>UniformCornerRadius</c> dependency property.</summary>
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

        /// <summary>Corner radius applied to all four corners of the card; defaults to 8.4.</summary>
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

        /// <summary>Identifies the read-only <c>EffectiveCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty EffectiveCornerRadiusProperty =
            _effectiveCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>Corner radius of the card as a <c>CornerRadius</c> value built from <c>UniformCornerRadius</c>.</summary>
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

        /// <summary>Identifies the <c>ClipContent</c> dependency property.</summary>
        public static readonly DependencyProperty ClipContentProperty =
            DependencyProperty.Register(
                nameof(ClipContent),
                typeof(bool),
                typeof(Card),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnClipContentChanged));

        /// <summary>Whether the content of the card is clipped to its rounded shape, so child surfaces do not spill over the corners; off by default.</summary>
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

        /// <summary>Identifies the read-only <c>ContentClip</c> dependency property.</summary>
        public static readonly DependencyProperty ContentClipProperty =
            _contentClipPropertyKey.DependencyProperty;

        /// <summary>Geometry that clips the content to the rounded card, computed from the border size, border thickness and corner radius; <c>null</c> when clipping is off.</summary>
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

        /// <summary>Identifies the <c>Footer</c> dependency property.</summary>
        public static readonly DependencyProperty FooterProperty =
            DependencyProperty.Register(
                nameof(Footer),
                typeof(object),
                typeof(Card),
                new FrameworkPropertyMetadata(null, OnFooterChanged));

        /// <summary>Content shown in the footer section of the card.</summary>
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

        /// <summary>Identifies the read-only <c>HasFooter</c> dependency property.</summary>
        public static readonly DependencyProperty HasFooterProperty =
            _hasFooterPropertyKey.DependencyProperty;

        /// <summary>Whether the card has a footer, which shows or hides the footer section of the template.</summary>
        [Browsable(false)]
        public bool HasFooter
        {
            get => (bool)GetValue(HasFooterProperty);
            private set => SetValue(_hasFooterPropertyKey, value);
        }

        /// <summary>Identifies the <c>FooterTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty FooterTemplateProperty =
            DependencyProperty.Register(
                nameof(FooterTemplate),
                typeof(DataTemplate),
                typeof(Card),
                new FrameworkPropertyMetadata(null));

        /// <summary>Template that renders the <c>Footer</c> content.</summary>
        [Bindable(true)]
        [Category("Content")]
        public DataTemplate? FooterTemplate
        {
            get => (DataTemplate?)GetValue(FooterTemplateProperty);
            set => SetValue(FooterTemplateProperty, value);
        }

        /// <summary>Identifies the <c>FooterTemplateSelector</c> dependency property.</summary>
        public static readonly DependencyProperty FooterTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(FooterTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(Card),
                new FrameworkPropertyMetadata(null));

        /// <summary>Selector that chooses the template of the footer at run time.</summary>
        [Bindable(true)]
        [Category("Content")]
        public DataTemplateSelector? FooterTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(FooterTemplateSelectorProperty);
            set => SetValue(FooterTemplateSelectorProperty, value);
        }

        /// <summary>Identifies the <c>FooterStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty FooterStringFormatProperty =
            DependencyProperty.Register(
                nameof(FooterStringFormat),
                typeof(string),
                typeof(Card),
                new FrameworkPropertyMetadata(null));

        /// <summary>Format string applied when the footer content is shown as text.</summary>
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

        /// <summary>Identifies the <c>HeaderPadding</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderPaddingProperty =
            DependencyProperty.Register(
                nameof(HeaderPadding),
                typeof(Thickness),
                typeof(Card),
                new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Padding around the header section of the card.</summary>
        public Thickness HeaderPadding
        {
            get => (Thickness)GetValue(HeaderPaddingProperty);
            set => SetValue(HeaderPaddingProperty, value);
        }

        /// <summary>Identifies the <c>FooterPadding</c> dependency property.</summary>
        public static readonly DependencyProperty FooterPaddingProperty =
            DependencyProperty.Register(
                nameof(FooterPadding),
                typeof(Thickness),
                typeof(Card),
                new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Padding around the footer section of the card.</summary>
        public Thickness FooterPadding
        {
            get => (Thickness)GetValue(FooterPaddingProperty);
            set => SetValue(FooterPaddingProperty, value);
        }

        /// <summary>Identifies the <c>IsHeaderDividerVisible</c> dependency property.</summary>
        public static readonly DependencyProperty IsHeaderDividerVisibleProperty =
            DependencyProperty.Register(
                nameof(IsHeaderDividerVisible),
                typeof(bool),
                typeof(Card),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Whether the divider line under the header is shown; off by default.</summary>
        public bool IsHeaderDividerVisible
        {
            get => (bool)GetValue(IsHeaderDividerVisibleProperty);
            set => SetValue(IsHeaderDividerVisibleProperty, value);
        }

        /// <summary>Identifies the <c>IsFooterDividerVisible</c> dependency property.</summary>
        public static readonly DependencyProperty IsFooterDividerVisibleProperty =
            DependencyProperty.Register(
                nameof(IsFooterDividerVisible),
                typeof(bool),
                typeof(Card),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Whether the divider line above the footer is shown; off by default.</summary>
        public bool IsFooterDividerVisible
        {
            get => (bool)GetValue(IsFooterDividerVisibleProperty);
            set => SetValue(IsFooterDividerVisibleProperty, value);
        }

        #endregion Section Paddings & Dividers

        /// <summary>Finds the clip border template part and refreshes the content clipping geometry.</summary>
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