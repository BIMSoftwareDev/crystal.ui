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
    public partial class Badge : Control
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