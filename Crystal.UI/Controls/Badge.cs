using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    public enum CrystalBadgeVariant
    {
        Destructive,
        Primary,
        Secondary,
        Neutral,
        Success,
        Warning,
        Done,
        Outline
    }

    public enum BadgePlacementMode
    {
        TopLeft,
        Top,
        TopRight,
        Right,
        BottomRight,
        Bottom,
        BottomLeft,
        Left
    }

    [ContentProperty(nameof(Value))]
    [TemplatePart(Name = RootPartName, Type = typeof(FrameworkElement))]
    public class Badge : Control
    {
        public const string RootPartName = "PART_Root";

        private FrameworkElement? _rootElement;
        private bool _pendingAnimation;

        static Badge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Badge),
                new FrameworkPropertyMetadata(typeof(Badge)));
        }

        public Badge()
        {
            UpdateBadgeState(triggerAnimation: false);
        }

        #region Value & Formatting

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(object),
                typeof(Badge),
                new FrameworkPropertyMetadata(null, OnValueChanged));

        public object? Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly DependencyProperty ValueTemplateProperty =
            DependencyProperty.Register(
                nameof(ValueTemplate),
                typeof(DataTemplate),
                typeof(Badge),
                new PropertyMetadata(null));

        public DataTemplate? ValueTemplate
        {
            get => (DataTemplate?)GetValue(ValueTemplateProperty);
            set => SetValue(ValueTemplateProperty, value);
        }

        public static readonly DependencyProperty ValueStringFormatProperty =
            DependencyProperty.Register(
                nameof(ValueStringFormat),
                typeof(string),
                typeof(Badge),
                new PropertyMetadata(null));

        public string? ValueStringFormat
        {
            get => (string?)GetValue(ValueStringFormatProperty);
            set => SetValue(ValueStringFormatProperty, value);
        }

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(
                nameof(MaxValue),
                typeof(int),
                typeof(Badge),
                new FrameworkPropertyMetadata(99, OnFormattingPropertyChanged));

        /// <summary>
        /// Максимальное число до сокращения в "{MaxValue}+". Значение &lt;= 0 отключает лимит.
        /// </summary>
        public int MaxValue
        {
            get => (int)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public static readonly DependencyProperty ShowZeroProperty =
            DependencyProperty.Register(
                nameof(ShowZero),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnFormattingPropertyChanged));

        public bool ShowZero
        {
            get => (bool)GetValue(ShowZeroProperty);
            set => SetValue(ShowZeroProperty, value);
        }

        public static readonly DependencyProperty IsDotProperty =
            DependencyProperty.Register(
                nameof(IsDot),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnFormattingPropertyChanged));

        public bool IsDot
        {
            get => (bool)GetValue(IsDotProperty);
            set => SetValue(IsDotProperty, value);
        }

        #endregion Value & Formatting

        #region Appearance & Cutout

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(CrystalBadgeVariant),
                typeof(Badge),
                new PropertyMetadata(CrystalBadgeVariant.Destructive));

        public CrystalBadgeVariant Variant
        {
            get => (CrystalBadgeVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty IsPillProperty =
            DependencyProperty.Register(
                nameof(IsPill),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(true, OnCornerPropertyChanged));

        public bool IsPill
        {
            get => (bool)GetValue(IsPillProperty);
            set => SetValue(IsPillProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(Badge),
                new FrameworkPropertyMetadata(new CornerRadius(9), OnCornerPropertyChanged));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty ShowCutoutProperty =
            DependencyProperty.Register(
                nameof(ShowCutout),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnCornerPropertyChanged));

        public bool ShowCutout
        {
            get => (bool)GetValue(ShowCutoutProperty);
            set => SetValue(ShowCutoutProperty, value);
        }

        public static readonly DependencyProperty CutoutBrushProperty =
            DependencyProperty.Register(
                nameof(CutoutBrush),
                typeof(Brush),
                typeof(Badge),
                new PropertyMetadata(null));

        public Brush? CutoutBrush
        {
            get => (Brush?)GetValue(CutoutBrushProperty);
            set => SetValue(CutoutBrushProperty, value);
        }

        public static readonly DependencyProperty CutoutThicknessProperty =
            DependencyProperty.Register(
                nameof(CutoutThickness),
                typeof(Thickness),
                typeof(Badge),
                new FrameworkPropertyMetadata(new Thickness(2), OnCornerPropertyChanged));

        public Thickness CutoutThickness
        {
            get => (Thickness)GetValue(CutoutThicknessProperty);
            set => SetValue(CutoutThicknessProperty, value);
        }

        #endregion Appearance & Cutout

        #region Animation & Events

        public static readonly DependencyProperty AnimateOnChangeProperty =
            DependencyProperty.Register(
                nameof(AnimateOnChange),
                typeof(bool),
                typeof(Badge),
                new PropertyMetadata(true));

        public bool AnimateOnChange
        {
            get => (bool)GetValue(AnimateOnChangeProperty);
            set => SetValue(AnimateOnChangeProperty, value);
        }

        public static readonly DependencyProperty ValueChangedStoryboardProperty =
            DependencyProperty.Register(
                nameof(ValueChangedStoryboard),
                typeof(Storyboard),
                typeof(Badge),
                new PropertyMetadata(null));

        public Storyboard? ValueChangedStoryboard
        {
            get => (Storyboard?)GetValue(ValueChangedStoryboardProperty);
            set => SetValue(ValueChangedStoryboardProperty, value);
        }

        public static readonly RoutedEvent ValueChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(ValueChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<object?>),
                typeof(Badge));

        public event RoutedPropertyChangedEventHandler<object?> ValueChanged
        {
            add => AddHandler(ValueChangedEvent, value);
            remove => RemoveHandler(ValueChangedEvent, value);
        }

        #endregion Animation & Events

        #region Read-Only Computed Properties

        private static readonly DependencyPropertyKey DisplayValuePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(DisplayValue),
                typeof(object),
                typeof(Badge),
                new PropertyMetadata(null));

        public static readonly DependencyProperty DisplayValueProperty = DisplayValuePropertyKey.DependencyProperty;

        public object? DisplayValue
        {
            get => GetValue(DisplayValueProperty);
            private set => SetValue(DisplayValuePropertyKey, value);
        }

        private static readonly DependencyPropertyKey IsBadgeVisiblePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsBadgeVisible),
                typeof(bool),
                typeof(Badge),
                new PropertyMetadata(false));

        public static readonly DependencyProperty IsBadgeVisibleProperty = IsBadgeVisiblePropertyKey.DependencyProperty;

        public bool IsBadgeVisible
        {
            get => (bool)GetValue(IsBadgeVisibleProperty);
            private set => SetValue(IsBadgeVisiblePropertyKey, value);
        }

        private static readonly DependencyPropertyKey EffectiveCornerRadiusPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(EffectiveCornerRadius),
                typeof(CornerRadius),
                typeof(Badge),
                new PropertyMetadata(new CornerRadius(9)));

        public static readonly DependencyProperty EffectiveCornerRadiusProperty = EffectiveCornerRadiusPropertyKey.DependencyProperty;

        public CornerRadius EffectiveCornerRadius
        {
            get => (CornerRadius)GetValue(EffectiveCornerRadiusProperty);
            private set => SetValue(EffectiveCornerRadiusPropertyKey, value);
        }

        private static readonly DependencyPropertyKey EffectiveOuterCornerRadiusPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(EffectiveOuterCornerRadius),
                typeof(CornerRadius),
                typeof(Badge),
                new PropertyMetadata(new CornerRadius(9)));

        public static readonly DependencyProperty EffectiveOuterCornerRadiusProperty = EffectiveOuterCornerRadiusPropertyKey.DependencyProperty;

        public CornerRadius EffectiveOuterCornerRadius
        {
            get => (CornerRadius)GetValue(EffectiveOuterCornerRadiusProperty);
            private set => SetValue(EffectiveOuterCornerRadiusPropertyKey, value);
        }

        #endregion Read-Only Computed Properties

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _rootElement = GetTemplateChild(RootPartName) as FrameworkElement;
            UpdateCornerRadii(RenderSize);

            if (_pendingAnimation)
            {
                _pendingAnimation = false;
                PlayChangeAnimation();
            }
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            UpdateCornerRadii(sizeInfo.NewSize);
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var badge = (Badge)d;
            badge.UpdateBadgeState(triggerAnimation: true);

            badge.RaiseEvent(new RoutedPropertyChangedEventArgs<object?>(e.OldValue, e.NewValue, ValueChangedEvent));
        }

        private static void OnFormattingPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((Badge)d).UpdateBadgeState(triggerAnimation: false);
        }

        private static void OnCornerPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var badge = (Badge)d;
            badge.UpdateCornerRadii(badge.RenderSize);
        }

        private void UpdateBadgeState(bool triggerAnimation)
        {
            if (IsDot)
            {
                DisplayValue = null;
                IsBadgeVisible = true;
                return;
            }

            var raw = Value;
            if (raw is null)
            {
                DisplayValue = null;
                IsBadgeVisible = false;
                _pendingAnimation = false;
                return;
            }

            if (raw is string text)
            {
                var hasText = !string.IsNullOrWhiteSpace(text);
                DisplayValue = hasText ? text : null;
                IsBadgeVisible = hasText;
            }
            else if (TryConvertToInt64(raw, out var number))
            {
                if (number == 0 && !ShowZero)
                {
                    DisplayValue = null;
                    IsBadgeVisible = false;
                    _pendingAnimation = false;
                    return;
                }

                var max = MaxValue;
                DisplayValue = max > 0 && number > max
                    ? string.Concat(max.ToString(CultureInfo.CurrentCulture), "+")
                    : number.ToString(CultureInfo.CurrentCulture);
                IsBadgeVisible = true;
            }
            else
            {
                DisplayValue = raw;
                IsBadgeVisible = true;
            }

            if (triggerAnimation && IsBadgeVisible && AnimateOnChange && IsLoaded)
            {
                if (_rootElement is not null)
                    PlayChangeAnimation();
                else
                    _pendingAnimation = true;
            }
        }

        private void PlayChangeAnimation()
        {
            if (_rootElement is null || ValueChangedStoryboard is null || !SystemParameters.ClientAreaAnimation)
                return;

            ValueChangedStoryboard.Begin(_rootElement, HandoffBehavior.SnapshotAndReplace, isControllable: false);
        }

        private void UpdateCornerRadii(Size renderSize)
        {
            var cutout = ShowCutout ? Math.Max(0.0, CutoutThickness.Left) : 0.0;

            CornerRadius inner;
            CornerRadius outer;

            if (IsPill)
            {
                if (renderSize.Width > 0.0 && renderSize.Height > 0.0)
                {
                    var outerRadius = Math.Min(renderSize.Width, renderSize.Height) * 0.5;
                    var innerRadius = Math.Max(0.0, outerRadius - cutout);
                    outer = new CornerRadius(outerRadius);
                    inner = new CornerRadius(innerRadius);
                }
                else
                {
                    var fallbackInner = IsDot ? 4.0 : 9.0;
                    inner = new CornerRadius(fallbackInner);
                    outer = new CornerRadius(fallbackInner + cutout);
                }
            }
            else
            {
                inner = CornerRadius;
                outer = cutout > 0.0
                    ? new CornerRadius(
                        inner.TopLeft + cutout,
                        inner.TopRight + cutout,
                        inner.BottomRight + cutout,
                        inner.BottomLeft + cutout)
                    : inner;
            }

            if (!AreClose(EffectiveCornerRadius, inner))
                EffectiveCornerRadius = inner;

            if (!AreClose(EffectiveOuterCornerRadius, outer))
                EffectiveOuterCornerRadius = outer;
        }

        private static bool AreClose(CornerRadius a, CornerRadius b)
            => Math.Abs(a.TopLeft - b.TopLeft) < 0.01
            && Math.Abs(a.TopRight - b.TopRight) < 0.01
            && Math.Abs(a.BottomRight - b.BottomRight) < 0.01
            && Math.Abs(a.BottomLeft - b.BottomLeft) < 0.01;

        private static bool TryConvertToInt64(object value, out long result)
        {
            switch (value)
            {
                case int i: result = i; return true;
                case long l: result = l; return true;
                case short s: result = s; return true;
                case byte b: result = b; return true;
                case sbyte sb: result = sb; return true;
                case ushort us: result = us; return true;
                case uint ui: result = ui; return true;
                case ulong ul when ul <= long.MaxValue: result = (long)ul; return true;
                default:
                    result = 0;
                    return false;
            }
        }
    }
}