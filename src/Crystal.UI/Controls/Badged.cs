using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    [TemplatePart(Name = BadgePartName, Type = typeof(Badge))]
    public class Badged : ContentControl
    {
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

        public static readonly DependencyProperty BadgeProperty =
            DependencyProperty.Register(nameof(Badge), typeof(object), typeof(Badged), new PropertyMetadata(null));

        public object? Badge
        {
            get => GetValue(BadgeProperty);
            set => SetValue(BadgeProperty, value);
        }

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(nameof(MaxValue), typeof(int), typeof(Badged), new PropertyMetadata(99));

        public int MaxValue
        {
            get => (int)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public static readonly DependencyProperty ShowZeroProperty =
            DependencyProperty.Register(nameof(ShowZero), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        public bool ShowZero
        {
            get => (bool)GetValue(ShowZeroProperty);
            set => SetValue(ShowZeroProperty, value);
        }

        public static readonly DependencyProperty IsDotProperty =
            DependencyProperty.Register(nameof(IsDot), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        public bool IsDot
        {
            get => (bool)GetValue(IsDotProperty);
            set => SetValue(IsDotProperty, value);
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(nameof(Variant), typeof(CrystalBadgeVariant), typeof(Badged), new PropertyMetadata(CrystalBadgeVariant.Destructive));

        public CrystalBadgeVariant Variant
        {
            get => (CrystalBadgeVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty BadgePlacementModeProperty =
            DependencyProperty.Register(
                nameof(BadgePlacementMode),
                typeof(BadgePlacementMode),
                typeof(Badged),
                new PropertyMetadata(BadgePlacementMode.TopRight, OnPositionPropertyChanged));

        public BadgePlacementMode BadgePlacementMode
        {
            get => (BadgePlacementMode)GetValue(BadgePlacementModeProperty);
            set => SetValue(BadgePlacementModeProperty, value);
        }

        public static readonly DependencyProperty BadgeOffsetProperty =
            DependencyProperty.Register(
                nameof(BadgeOffset),
                typeof(Point),
                typeof(Badged),
                new PropertyMetadata(default(Point), OnPositionPropertyChanged));

        public Point BadgeOffset
        {
            get => (Point)GetValue(BadgeOffsetProperty);
            set => SetValue(BadgeOffsetProperty, value);
        }

        public static readonly DependencyProperty ShowCutoutProperty =
            DependencyProperty.Register(nameof(ShowCutout), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        public bool ShowCutout
        {
            get => (bool)GetValue(ShowCutoutProperty);
            set => SetValue(ShowCutoutProperty, value);
        }

        public static readonly DependencyProperty AnimateOnChangeProperty =
            DependencyProperty.Register(nameof(AnimateOnChange), typeof(bool), typeof(Badged), new PropertyMetadata(true));

        public bool AnimateOnChange
        {
            get => (bool)GetValue(AnimateOnChangeProperty);
            set => SetValue(AnimateOnChangeProperty, value);
        }

        public static readonly DependencyProperty BadgeBackgroundProperty =
            DependencyProperty.Register(nameof(BadgeBackground), typeof(Brush), typeof(Badged), new PropertyMetadata(null, OnOptionalBrushChanged));

        public Brush? BadgeBackground
        {
            get => (Brush?)GetValue(BadgeBackgroundProperty);
            set => SetValue(BadgeBackgroundProperty, value);
        }

        public static readonly DependencyProperty BadgeForegroundProperty =
            DependencyProperty.Register(nameof(BadgeForeground), typeof(Brush), typeof(Badged), new PropertyMetadata(null, OnOptionalBrushChanged));

        public Brush? BadgeForeground
        {
            get => (Brush?)GetValue(BadgeForegroundProperty);
            set => SetValue(BadgeForegroundProperty, value);
        }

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

        public static readonly DependencyProperty IsBadgeHitTestVisibleProperty =
            DependencyProperty.Register(nameof(IsBadgeHitTestVisible), typeof(bool), typeof(Badged), new PropertyMetadata(false));

        public bool IsBadgeHitTestVisible
        {
            get => (bool)GetValue(IsBadgeHitTestVisibleProperty);
            set => SetValue(IsBadgeHitTestVisibleProperty, value);
        }

        #endregion Properties

        public override void OnApplyTemplate()
        {
            if (_badge is not null)
                _badge.SizeChanged -= OnBadgeSizeChanged;

            base.OnApplyTemplate();

            _badge = GetTemplateChild(BadgePartName) as Badge;
            if (_badge is not null)
            {
                _badge.RenderTransform = _badgeTranslate;
                _badge.SizeChanged += OnBadgeSizeChanged;
                SyncOptionalBrushes();
                UpdateBadgePosition(RenderSize);
            }
        }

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