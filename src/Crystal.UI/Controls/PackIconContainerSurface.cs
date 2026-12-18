using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Inner surface of <see cref="PackIconContainer"/> that resolves semantic theme brushes
    /// through <see cref="FrameworkElement.SetResourceReference"/> without using <c>DynamicResource</c> in style setters.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class PackIconContainerSurface : Border
    {
        private readonly struct FallbackScheme(
            Brush subtleBg,
            Brush subtleBorder,
            Brush foreground,
            Brush filledBg,
            Brush filledBorder)
        {
            /// <summary>Background brush of the subtle variant of this color scheme.</summary>
            public readonly Brush SubtleBg = subtleBg;
            /// <summary>Border brush of the subtle variant of this color scheme.</summary>
            public readonly Brush SubtleBorder = subtleBorder;
            /// <summary>Foreground brush of this color scheme, used for the icon.</summary>
            public readonly Brush Foreground = foreground;
            /// <summary>Background brush of the filled variant of this color scheme.</summary>
            public readonly Brush FilledBg = filledBg;
            /// <summary>Border brush of the filled variant of this color scheme.</summary>
            public readonly Brush FilledBorder = filledBorder;
        }

        // Frozen brushes from Palette.Light.xaml, for previewing in the Visual Studio designer outside a theme
        private static readonly Brush _cardFallback = Frozen(0xFF, 0xFF, 0xFF);        // Neutral.0

        private static readonly Brush _borderFallback = Frozen(0xD1, 0xD9, 0xE0);      // Neutral.5
        private static readonly Brush _mutedFgFallback = Frozen(0x59, 0x63, 0x6E);     // Neutral.9
        private static readonly Brush _whiteFallback = Frozen(0xFF, 0xFF, 0xFF);       // White

        private static readonly FallbackScheme _neutralScheme = new(
            Frozen(0xF6, 0xF8, 0xFA), Frozen(0xE0, 0xE6, 0xEB), Frozen(0x39, 0x3F, 0x46),
            Frozen(0x25, 0x29, 0x2E), Frozen(0x1F, 0x23, 0x28));

        private static readonly FallbackScheme _primaryScheme = new(
            Frozen(0xDD, 0xF4, 0xFF), Frozen(0x80, 0xCC, 0xFF), Frozen(0x05, 0x50, 0xAE),
            Frozen(0x09, 0x69, 0xDA), Frozen(0x05, 0x50, 0xAE));

        private static readonly FallbackScheme _successScheme = new(
            Frozen(0xDA, 0xFB, 0xE1), Frozen(0x6F, 0xDD, 0x8B), Frozen(0x11, 0x63, 0x29),
            Frozen(0x1A, 0x7F, 0x37), Frozen(0x11, 0x63, 0x29));

        private static readonly FallbackScheme _warningScheme = new(
            Frozen(0xFF, 0xF8, 0xC5), Frozen(0xEA, 0xC5, 0x4F), Frozen(0x7D, 0x4E, 0x00),
            Frozen(0x9A, 0x67, 0x00), Frozen(0x7D, 0x4E, 0x00));

        private static readonly FallbackScheme _destructiveScheme = new(
            Frozen(0xFF, 0xEB, 0xE9), Frozen(0xFF, 0xAB, 0xA8), Frozen(0xA4, 0x0E, 0x26),
            Frozen(0xCF, 0x22, 0x2E), Frozen(0xA4, 0x0E, 0x26));

        private static readonly FallbackScheme _doneScheme = new(
            Frozen(0xFB, 0xEF, 0xFF), Frozen(0xD8, 0xB9, 0xFF), Frozen(0x66, 0x39, 0xBA),
            Frozen(0x82, 0x50, 0xDF), Frozen(0x66, 0x39, 0xBA));

        private static readonly FallbackScheme _orangeScheme = new(
            Frozen(0xFF, 0xF1, 0xE5), Frozen(0xFF, 0xB7, 0x7C), Frozen(0x95, 0x38, 0x00),
            Frozen(0xBC, 0x4C, 0x00), Frozen(0x95, 0x38, 0x00));

        private static readonly FallbackScheme _pinkScheme = new(
            Frozen(0xFF, 0xEF, 0xF7), Frozen(0xFF, 0xAD, 0xDA), Frozen(0x99, 0x28, 0x6E),
            Frozen(0xBF, 0x39, 0x89), Frozen(0x99, 0x28, 0x6E));

        private static readonly FallbackScheme _coralScheme = new(
            Frozen(0xFF, 0xF0, 0xEB), Frozen(0xFF, 0xB4, 0xA1), Frozen(0x9E, 0x2F, 0x1C),
            Frozen(0xC4, 0x43, 0x2B), Frozen(0x9E, 0x2F, 0x1C));

        private static readonly PropertyChangedCallback _presetChangedCallback =
            static (d, _) => ((PackIconContainerSurface)d).OnPresetChanged();

        private static readonly PropertyChangedCallback _visualSyncCallback =
            static (d, _) => ((PackIconContainerSurface)d).SyncVisuals();

        /// <summary>Initializes a new instance of the <c>PackIconContainerSurface</c> class and resolves the brushes of the current preset.</summary>
        public PackIconContainerSurface()
        {
            OnPresetChanged();
        }

        /// <summary>Identifies the <c>Variant</c> dependency property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(PackIconContainerVariant),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(PackIconContainerVariant.Outline, _presetChangedCallback));

        /// <summary>Gets or sets the variant of the surface, outlined or filled; outlined by default.</summary>
        public PackIconContainerVariant Variant
        {
            get => (PackIconContainerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>Identifies the <c>ColorScheme</c> dependency property.</summary>
        public static readonly DependencyProperty ColorSchemeProperty =
            DependencyProperty.Register(
                nameof(ColorScheme),
                typeof(PackIconContainerColor),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(PackIconContainerColor.Neutral, _presetChangedCallback));

        /// <summary>Gets or sets the color scheme whose theme brushes the surface resolves; neutral by default.</summary>
        public PackIconContainerColor ColorScheme
        {
            get => (PackIconContainerColor)GetValue(ColorSchemeProperty);
            set => SetValue(ColorSchemeProperty, value);
        }

        /// <summary>Identifies the <c>ExplicitBackground</c> dependency property.</summary>
        public static readonly DependencyProperty ExplicitBackgroundProperty =
            DependencyProperty.Register(
                nameof(ExplicitBackground),
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        /// <summary>Gets or sets the background brush that overrides the brush of the color scheme.</summary>
        public Brush? ExplicitBackground
        {
            get => (Brush?)GetValue(ExplicitBackgroundProperty);
            set => SetValue(ExplicitBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>ExplicitBorderBrush</c> dependency property.</summary>
        public static readonly DependencyProperty ExplicitBorderBrushProperty =
            DependencyProperty.Register(
                nameof(ExplicitBorderBrush),
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        /// <summary>Gets or sets the border brush that overrides the brush of the color scheme.</summary>
        public Brush? ExplicitBorderBrush
        {
            get => (Brush?)GetValue(ExplicitBorderBrushProperty);
            set => SetValue(ExplicitBorderBrushProperty, value);
        }

        /// <summary>Identifies the <c>ExplicitForeground</c> dependency property.</summary>
        public static readonly DependencyProperty ExplicitForegroundProperty =
            DependencyProperty.Register(
                nameof(ExplicitForeground),
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        /// <summary>Gets or sets the foreground brush that overrides the brush of the color scheme.</summary>
        public Brush? ExplicitForeground
        {
            get => (Brush?)GetValue(ExplicitForegroundProperty);
            set => SetValue(ExplicitForegroundProperty, value);
        }

        /// <summary>Identifies the <c>HasExplicitForeground</c> dependency property.</summary>
        public static readonly DependencyProperty HasExplicitForegroundProperty =
            DependencyProperty.Register(
                nameof(HasExplicitForeground),
                typeof(bool),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox, _visualSyncCallback));

        /// <summary>Gets or sets a value indicating whether a foreground brush is set explicitly, so that the container forwards it instead of using the scheme foreground.</summary>
        public bool HasExplicitForeground
        {
            get => (bool)GetValue(HasExplicitForegroundProperty);
            set => SetValue(HasExplicitForegroundProperty, PackIcon.BooleanBoxes.Box(value));
        }

        private static readonly DependencyProperty _themeBackgroundProperty =
            DependencyProperty.Register(
                "_themeBackground",
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        private static readonly DependencyProperty _themeBorderBrushProperty =
            DependencyProperty.Register(
                "_themeBorderBrush",
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        private static readonly DependencyProperty _themeForegroundProperty =
            DependencyProperty.Register(
                "_themeForeground",
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        private static readonly DependencyPropertyKey _resolvedForegroundPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ResolvedForeground),
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(_mutedFgFallback));

        /// <summary>Identifies the read only <c>ResolvedForeground</c> dependency property.</summary>
        public static readonly DependencyProperty ResolvedForegroundProperty =
            _resolvedForegroundPropertyKey.DependencyProperty;

        /// <summary>Gets the foreground brush the surface has resolved from its explicit foreground or from its color scheme.</summary>
        public Brush ResolvedForeground => (Brush)GetValue(ResolvedForegroundProperty);

        private void OnPresetChanged()
        {
            GetResourceKeys(ColorScheme, Variant, out var bgKey, out var borderKey, out var fgKey);

            if (bgKey is not null)
                SetResourceReference(_themeBackgroundProperty, bgKey);
            else
                ClearValue(_themeBackgroundProperty);

            if (borderKey is not null)
                SetResourceReference(_themeBorderBrushProperty, borderKey);
            else
                ClearValue(_themeBorderBrushProperty);

            SetResourceReference(_themeForegroundProperty, fgKey);
            SyncVisuals();
        }

        private void SyncVisuals()
        {
            var scheme = ColorScheme;
            var variant = Variant;
            GetFallbackBrushes(scheme, variant, out var fallbackBg, out var fallbackBorder, out var fallbackFg);

            var bg = ExplicitBackground
                     ?? (Brush?)GetValue(_themeBackgroundProperty)
                     ?? fallbackBg;
            SetCurrentValue(BackgroundProperty, bg);

            var border = ExplicitBorderBrush
                         ?? (Brush?)GetValue(_themeBorderBrushProperty)
                         ?? fallbackBorder;
            SetCurrentValue(BorderBrushProperty, border);

            var fg = (HasExplicitForeground ? ExplicitForeground : null)
                     ?? (Brush?)GetValue(_themeForegroundProperty)
                     ?? fallbackFg;
            SetValue(_resolvedForegroundPropertyKey, fg);
        }

        private static void GetResourceKeys(
            PackIconContainerColor color,
            PackIconContainerVariant variant,
            out string? bgKey,
            out string? borderKey,
            out string fgKey)
        {
            if (color == PackIconContainerColor.Neutral)
            {
                switch (variant)
                {
                    case PackIconContainerVariant.Outline:
                        bgKey = "Crystal.Brush.Card";
                        borderKey = "Crystal.Brush.Border";
                        fgKey = "Crystal.Brush.Muted.Foreground";
                        return;

                    case PackIconContainerVariant.Subtle:
                        bgKey = "Crystal.Brush.Tag.Subtle";
                        borderKey = "Crystal.Brush.Tag.Subtle.Border";
                        fgKey = "Crystal.Brush.Tag.Subtle.Foreground";
                        return;

                    case PackIconContainerVariant.Soft:
                        bgKey = "Crystal.Brush.Tag.Subtle";
                        borderKey = null;
                        fgKey = "Crystal.Brush.Tag.Subtle.Foreground";
                        return;

                    case PackIconContainerVariant.Filled:
                        bgKey = "Crystal.Brush.Tag.Filled";
                        borderKey = "Crystal.Brush.Tag.Filled.Border";
                        fgKey = "Crystal.Brush.Tag.Filled.Foreground";
                        return;

                    default: // Ghost
                        bgKey = null;
                        borderKey = null;
                        fgKey = "Crystal.Brush.Muted.Foreground";
                        return;
                }
            }

            var token = GetColorTokenName(color);
            switch (variant)
            {
                case PackIconContainerVariant.Outline:
                    bgKey = "Crystal.Brush.Card";
                    borderKey = $"Crystal.Brush.Tag.{token}.Subtle.Border";
                    fgKey = $"Crystal.Brush.Tag.{token}.Foreground";
                    break;

                case PackIconContainerVariant.Subtle:
                    bgKey = $"Crystal.Brush.Tag.{token}.Subtle";
                    borderKey = $"Crystal.Brush.Tag.{token}.Subtle.Border";
                    fgKey = $"Crystal.Brush.Tag.{token}.Foreground";
                    break;

                case PackIconContainerVariant.Soft:
                    bgKey = $"Crystal.Brush.Tag.{token}.Subtle";
                    borderKey = null;
                    fgKey = $"Crystal.Brush.Tag.{token}.Foreground";
                    break;

                case PackIconContainerVariant.Filled:
                    bgKey = $"Crystal.Brush.Tag.{token}.Filled";
                    borderKey = $"Crystal.Brush.Tag.{token}.Filled.Border";
                    fgKey = $"Crystal.Brush.Tag.{token}.Filled.Foreground";
                    break;

                default: // Ghost
                    bgKey = null;
                    borderKey = null;
                    fgKey = $"Crystal.Brush.Tag.{token}.Foreground";
                    break;
            }
        }

        private static string GetColorTokenName(PackIconContainerColor color) => color switch
        {
            PackIconContainerColor.Primary => "Primary",
            PackIconContainerColor.Success => "Success",
            PackIconContainerColor.Warning => "Warning",
            PackIconContainerColor.Destructive => "Destructive",
            PackIconContainerColor.Done => "Done",
            PackIconContainerColor.Orange => "Orange",
            PackIconContainerColor.Pink => "Pink",
            PackIconContainerColor.Coral => "Coral",
            _ => "Neutral"
        };

        private static void GetFallbackBrushes(
            PackIconContainerColor color,
            PackIconContainerVariant variant,
            out Brush bg,
            out Brush border,
            out Brush fg)
        {
            if (color == PackIconContainerColor.Neutral)
            {
                switch (variant)
                {
                    case PackIconContainerVariant.Outline:
                        bg = _cardFallback;
                        border = _borderFallback;
                        fg = _mutedFgFallback;
                        return;

                    case PackIconContainerVariant.Subtle:
                        bg = _neutralScheme.SubtleBg;
                        border = _neutralScheme.SubtleBorder;
                        fg = _neutralScheme.Foreground;
                        return;

                    case PackIconContainerVariant.Soft:
                        bg = _neutralScheme.SubtleBg;
                        border = Brushes.Transparent;
                        fg = _neutralScheme.Foreground;
                        return;

                    case PackIconContainerVariant.Filled:
                        bg = _neutralScheme.FilledBg;
                        border = _neutralScheme.FilledBorder;
                        fg = _whiteFallback;
                        return;

                    default:
                        bg = Brushes.Transparent;
                        border = Brushes.Transparent;
                        fg = _mutedFgFallback;
                        return;
                }
            }

            var scheme = color switch
            {
                PackIconContainerColor.Primary => _primaryScheme,
                PackIconContainerColor.Success => _successScheme,
                PackIconContainerColor.Warning => _warningScheme,
                PackIconContainerColor.Destructive => _destructiveScheme,
                PackIconContainerColor.Done => _doneScheme,
                PackIconContainerColor.Orange => _orangeScheme,
                PackIconContainerColor.Pink => _pinkScheme,
                PackIconContainerColor.Coral => _coralScheme,
                _ => _neutralScheme
            };

            switch (variant)
            {
                case PackIconContainerVariant.Outline:
                    bg = _cardFallback;
                    border = scheme.SubtleBorder;
                    fg = scheme.Foreground;
                    break;

                case PackIconContainerVariant.Subtle:
                    bg = scheme.SubtleBg;
                    border = scheme.SubtleBorder;
                    fg = scheme.Foreground;
                    break;

                case PackIconContainerVariant.Soft:
                    bg = scheme.SubtleBg;
                    border = Brushes.Transparent;
                    fg = scheme.Foreground;
                    break;

                case PackIconContainerVariant.Filled:
                    bg = scheme.FilledBg;
                    border = scheme.FilledBorder;
                    fg = _whiteFallback;
                    break;

                default:
                    bg = Brushes.Transparent;
                    border = Brushes.Transparent;
                    fg = scheme.Foreground;
                    break;
            }
        }

        private static SolidColorBrush Frozen(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }
    }
}
