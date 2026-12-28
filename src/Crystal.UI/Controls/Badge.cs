using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>Colour variants of the <c>Badge</c> control.</summary>
    public enum CrystalBadgeVariant
    {
        /// <summary>Destructive red variant, for errors and counts that need attention.</summary>
        Destructive,
        /// <summary>Primary accent variant.</summary>
        Primary,
        /// <summary>Secondary variant on the muted surface.</summary>
        Secondary,
        /// <summary>Neutral grey variant.</summary>
        Neutral,
        /// <summary>Success green variant.</summary>
        Success,
        /// <summary>Warning yellow variant.</summary>
        Warning,
        /// <summary>Done blue variant, marking completed work.</summary>
        Done,
        /// <summary>Outlined variant with a transparent background.</summary>
        Outline
    }

    /// <summary>Position of the badge around the content it is attached to.</summary>
    public enum BadgePlacementMode
    {
        /// <summary>Above and to the left of the content.</summary>
        TopLeft,
        /// <summary>Above and centred on the content.</summary>
        Top,
        /// <summary>Above and to the right of the content.</summary>
        TopRight,
        /// <summary>To the right of the content.</summary>
        Right,
        /// <summary>Below and to the right of the content.</summary>
        BottomRight,
        /// <summary>Below and centred on the content.</summary>
        Bottom,
        /// <summary>Below and to the left of the content.</summary>
        BottomLeft,
        /// <summary>To the left of the content.</summary>
        Left
    }

    /// <summary>Small count or status label shown over the item it marks, such as an icon, a tab or a navigation entry.</summary>
    [ContentProperty(nameof(Value))]
    [TemplatePart(Name = RootPartName, Type = typeof(FrameworkElement))]
    public partial class Badge : Control
    {
        /// <summary>Name of the badge surface template part (<c>PART_Root</c>).</summary>
        public const string RootPartName = "PART_Root";

        private FrameworkElement? _rootElement;
        private bool _pendingAnimation;

        static Badge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Badge),
                new FrameworkPropertyMetadata(typeof(Badge)));
        }

        /// <summary>Initializes a new instance of the <c>Badge</c> class and derives its visible text from the current property values.</summary>
        public Badge()
        {
            UpdateBadgeState(triggerAnimation: false);
        }


        /// <summary>Finds the root template part, refreshes the corner radii and plays a change animation that was deferred until the template was applied.</summary>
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

        /// <summary>Recomputes the inner and outer corner radii for the new size so the pill shape and the cutout stay in sync.</summary>
        /// <param name="sizeInfo">The event data that carries the new size of the element.</param>
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            UpdateCornerRadii(sizeInfo.NewSize);
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var badge = (Badge)d;
            badge.UpdateBadgeState(triggerAnimation: true);

            // Fault isolation (round-18 F18-CMP-04): a throwing ValueChanged handler
            // is traced; the badge state above already applied.
            try
            {
                badge.RaiseEvent(new RoutedPropertyChangedEventArgs<object?>(e.OldValue, e.NewValue, ValueChangedEvent));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a Badge ValueChanged handler threw: {ex}");
            }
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
                // Round-20 F20-CMP-06: MaxValue is validated >= 0, so 0 is a literal cap.
                DisplayValue = number > max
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