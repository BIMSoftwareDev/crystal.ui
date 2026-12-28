using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Content control that overlays a badge indicator on its content, positioned by <c>BadgePlacementMode</c> and <c>BadgeOffset</c>.
    /// </summary>
    [TemplatePart(Name = BadgePartName, Type = typeof(Badge))]
    public class Badged : ContentControl
    {
        /// <summary>
        /// Name of the template part that hosts the badge indicator.
        /// </summary>
        public const string BadgePartName = "PART_Badge";

        private Badge? _badge;
        private readonly TranslateTransform _badgeTranslate = new();

        static Badged()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Badged),
                new FrameworkPropertyMetadata(typeof(Badged)));
        }

        #region Properties

        /// <summary>
        /// Identifies the <c>Badge</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BadgeProperty =
            DependencyProperty.Register(nameof(Badge), typeof(object), typeof(Badged), new PropertyMetadata(null));

        /// <summary>
        /// Value shown in the badge: a number, a string or any object; numbers above <c>MaxValue</c> are shown in the form "<c>MaxValue+</c>". <c>null</c> hides the badge.
        /// </summary>
        public object? Badge
        {
            get => GetValue(BadgeProperty);
            set => SetValue(BadgeProperty, value);
        }

        // Round-20 F20-CMP-06: MaxValue is a literal cap now (0 caps every positive
        // number at "0+"); negatives are rejected instead of silently disabling the cap.
        private static bool IsValidMaxValue(object value) => value is int maxValue && maxValue >= 0;

        /// <summary>
        /// Identifies the <c>MaxValue</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(nameof(MaxValue), typeof(int), typeof(Badged), new PropertyMetadata(99), IsValidMaxValue);

        /// <summary>
        /// Largest number shown as is; larger numbers are displayed as "<c>MaxValue+</c>".
        /// Must be zero or greater; zero displays every positive number as "0+".
        /// </summary>
        public int MaxValue
        {
            get => (int)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowZero</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowZeroProperty =
            DependencyProperty.Register(nameof(ShowZero), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        /// <summary>
        /// Whether a zero value is shown instead of hiding the badge.
        /// </summary>
        public bool ShowZero
        {
            get => (bool)GetValue(ShowZeroProperty);
            set => SetValue(ShowZeroProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsDot</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsDotProperty =
            DependencyProperty.Register(nameof(IsDot), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        /// <summary>
        /// Whether the badge is shown as a small dot without text.
        /// </summary>
        public bool IsDot
        {
            get => (bool)GetValue(IsDotProperty);
            set => SetValue(IsDotProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Variant</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(nameof(Variant), typeof(CrystalBadgeVariant), typeof(Badged), new PropertyMetadata(CrystalBadgeVariant.Destructive));

        /// <summary>
        /// Color variant of the badge.
        /// </summary>
        public CrystalBadgeVariant Variant
        {
            get => (CrystalBadgeVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BadgePlacementMode</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BadgePlacementModeProperty =
            DependencyProperty.Register(
                nameof(BadgePlacementMode),
                typeof(BadgePlacementMode),
                typeof(Badged),
                new PropertyMetadata(BadgePlacementMode.TopRight, OnPositionPropertyChanged));

        /// <summary>
        /// Corner of the content the badge is anchored to.
        /// </summary>
        public BadgePlacementMode BadgePlacementMode
        {
            get => (BadgePlacementMode)GetValue(BadgePlacementModeProperty);
            set => SetValue(BadgePlacementModeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BadgeOffset</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BadgeOffsetProperty =
            DependencyProperty.Register(
                nameof(BadgeOffset),
                typeof(Point),
                typeof(Badged),
                new PropertyMetadata(default(Point), OnPositionPropertyChanged));

        /// <summary>
        /// Additional offset applied to the badge position, in device-independent pixels.
        /// </summary>
        public Point BadgeOffset
        {
            get => (Point)GetValue(BadgeOffsetProperty);
            set => SetValue(BadgeOffsetProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowCutout</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowCutoutProperty =
            DependencyProperty.Register(nameof(ShowCutout), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        /// <summary>
        /// Whether a ring in the surface color is drawn around the badge to separate it from the content.
        /// </summary>
        public bool ShowCutout
        {
            get => (bool)GetValue(ShowCutoutProperty);
            set => SetValue(ShowCutoutProperty, value);
        }

        /// <summary>
        /// Identifies the <c>AnimateOnChange</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty AnimateOnChangeProperty =
            DependencyProperty.Register(nameof(AnimateOnChange), typeof(bool), typeof(Badged), new PropertyMetadata(true));

        /// <summary>
        /// Whether a change of the badge value is animated.
        /// </summary>
        public bool AnimateOnChange
        {
            get => (bool)GetValue(AnimateOnChangeProperty);
            set => SetValue(AnimateOnChangeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BadgeBackground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BadgeBackgroundProperty =
            DependencyProperty.Register(nameof(BadgeBackground), typeof(Brush), typeof(Badged), new PropertyMetadata(null, OnOptionalBrushChanged));

        /// <summary>
        /// Background brush of the badge; when <c>null</c> the brush comes from the theme for the selected variant.
        /// </summary>
        public Brush? BadgeBackground
        {
            get => (Brush?)GetValue(BadgeBackgroundProperty);
            set => SetValue(BadgeBackgroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BadgeForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BadgeForegroundProperty =
            DependencyProperty.Register(nameof(BadgeForeground), typeof(Brush), typeof(Badged), new PropertyMetadata(null, OnOptionalBrushChanged));

        /// <summary>
        /// Foreground brush of the badge text; when <c>null</c> the brush comes from the theme for the selected variant.
        /// </summary>
        public Brush? BadgeForeground
        {
            get => (Brush?)GetValue(BadgeForegroundProperty);
            set => SetValue(BadgeForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(Badged), new PropertyMetadata(default(CornerRadius)));

        /// <summary>
        /// Rounding of the wrapper around the content itself (not of the indicator).
        /// </summary>
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsBadgeHitTestVisible</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsBadgeHitTestVisibleProperty =
            DependencyProperty.Register(nameof(IsBadgeHitTestVisible), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        /// <summary>
        /// Whether the badge takes part in hit testing; <c>false</c> by default so clicks reach the content.
        /// </summary>
        public bool IsBadgeHitTestVisible
        {
            get => (bool)GetValue(IsBadgeHitTestVisibleProperty);
            set => SetValue(IsBadgeHitTestVisibleProperty, value);
        }

        #endregion Properties

        /// <summary>
        /// Applies the control template: locates the badge part and positions it over the content.
        /// </summary>
        public override void OnApplyTemplate()
        {
            if (_badge is not null)
                _badge.SizeChanged -= OnBadgeSizeChanged;

            base.OnApplyTemplate();

            _badge = GetTemplateChild(BadgePartName) as Badge;
            if (_badge is not null)
            {
                // The part's RenderTransform is owned by this control and replaces any template-authored transform (round-15 F15-CMP-18).
                _badge.RenderTransform = _badgeTranslate;
                _badge.SizeChanged += OnBadgeSizeChanged;
                SyncOptionalBrushes();
                UpdateBadgePosition(RenderSize);
            }
        }

        /// <summary>
        /// Arranges the content and repositions the badge for the final size.
        /// </summary>
        /// <param name="arrangeBounds">The final size the control has been given.</param>
        protected override Size ArrangeOverride(Size arrangeBounds)
        {
            var finalSize = base.ArrangeOverride(arrangeBounds);
            UpdateBadgePosition(finalSize);
            return finalSize;
        }

        private void OnBadgeSizeChanged(object sender, SizeChangedEventArgs e)
            => UpdateBadgePosition(RenderSize);

        private static void OnPositionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var badged = (Badged)d;
            badged.UpdateBadgePosition(badged.RenderSize);
        }

        private static void OnOptionalBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((Badged)d).SyncOptionalBrushes();

        private void SyncOptionalBrushes()
        {
            if (_badge is null)
                return;

            if (BadgeBackground is not null)
                _badge.Background = BadgeBackground;
            else
                _badge.ClearValue(BackgroundProperty);

            if (BadgeForeground is not null)
                _badge.Foreground = BadgeForeground;
            else
                _badge.ClearValue(ForegroundProperty);
        }

        private void UpdateBadgePosition(Size hostSize)
        {
            if (_badge is null)
                return;

            var badgeSize = _badge.RenderSize.Width > 0.0 && _badge.RenderSize.Height > 0.0
                ? _badge.RenderSize
                : _badge.DesiredSize;

            var pos = BadgePlacementHelper.CalculatePosition(hostSize, badgeSize, BadgePlacementMode, BadgeOffset);
            _badgeTranslate.X = pos.X;
            _badgeTranslate.Y = pos.Y;
        }
    }
}