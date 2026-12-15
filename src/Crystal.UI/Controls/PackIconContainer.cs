using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum PackIconContainerVariant
    {
        /// <summary>Поверхность карточки с рамкой 1px (по умолчанию).</summary>
        Outline,

        /// <summary>Мягкая тональная подложка с приглушённой рамкой 1px.</summary>
        Subtle,

        /// <summary>Мягкая тональная подложка без рамки (Material 3 Tonal / Tailwind Soft).</summary>
        Soft,

        /// <summary>Акцентная сплошная заливка с контрастной иконкой.</summary>
        Filled,

        /// <summary>Прозрачный контейнер без рамки и фона.</summary>
        Ghost
    }

    public enum PackIconContainerColor
    {
        Neutral,
        Primary,
        Success,
        Warning,
        Destructive,
        Done,
        Orange,
        Pink,
        Coral
    }

    public enum PackIconContainerSize
    {
        /// <summary>24×24, иконка 12px, радиус 4px.</summary>
        Xs,

        /// <summary>28×28, иконка 16px, радиус 6px (по умолчанию).</summary>
        Sm,

        /// <summary>32×32, иконка 16px, радиус 6px.</summary>
        Md,

        /// <summary>36×36, иконка 20px, радиус 8px.</summary>
        Lg,

        /// <summary>44×44, иконка 24px, радиус 10px.</summary>
        Xl
    }

    public enum PackIconContainerShape
    {
        Rounded,
        Circle,
        Square
    }

    [TemplatePart(Name = SurfacePartName, Type = typeof(PackIconContainerSurface))]
    [TemplatePart(Name = IconPartName, Type = typeof(PackIcon))]
    public class PackIconContainer : Control
    {
        public const string SurfacePartName = "PART_Surface";
        public const string IconPartName = "PART_Icon";

        static PackIconContainer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(typeof(PackIconContainer)));

            FocusableProperty.OverrideMetadata(
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            UpdateExplicitForegroundState();
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == ForegroundProperty)
                UpdateExplicitForegroundState();
        }

        private void UpdateExplicitForegroundState()
        {
            var source = DependencyPropertyHelper.GetValueSource(this, ForegroundProperty).BaseValueSource;
            SetValue(
                _hasExplicitForegroundPropertyKey,
                PackIcon.BooleanBoxes.Box(source > BaseValueSource.DefaultStyleTrigger));
        }

        #region Appearance & Presets

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(PackIconKind),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconKind.None));

        public PackIconKind Kind
        {
            get => (PackIconKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(PackIconContainerVariant),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerVariant.Outline));

        public PackIconContainerVariant Variant
        {
            get => (PackIconContainerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty ColorSchemeProperty =
            DependencyProperty.Register(
                nameof(ColorScheme),
                typeof(PackIconContainerColor),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerColor.Neutral));

        public PackIconContainerColor ColorScheme
        {
            get => (PackIconContainerColor)GetValue(ColorSchemeProperty);
            set => SetValue(ColorSchemeProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(
                nameof(Size),
                typeof(PackIconContainerSize),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerSize.Sm));

        public PackIconContainerSize Size
        {
            get => (PackIconContainerSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShapeProperty =
            DependencyProperty.Register(
                nameof(Shape),
                typeof(PackIconContainerShape),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconContainerShape.Rounded));

        public PackIconContainerShape Shape
        {
            get => (PackIconContainerShape)GetValue(ShapeProperty);
            set => SetValue(ShapeProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(new CornerRadius(6.0)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(
                nameof(IconSize),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(16.0),
                IsValidNonNegativeDouble);

        [TypeConverter(typeof(LengthConverter))]
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.Register(
                nameof(IconMargin),
                typeof(Thickness),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(default(Thickness)));

        public Thickness IconMargin
        {
            get => (Thickness)GetValue(IconMarginProperty);
            set => SetValue(IconMarginProperty, value);
        }

        private static readonly DependencyPropertyKey _hasExplicitForegroundPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasExplicitForeground),
                typeof(bool),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasExplicitForegroundProperty =
            _hasExplicitForegroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasExplicitForeground => (bool)GetValue(HasExplicitForegroundProperty);

        #endregion Appearance & Presets

        #region Icon Transforms & Spin Forwarding

        public static readonly DependencyProperty FlipProperty =
            DependencyProperty.Register(
                nameof(Flip),
                typeof(PackIconFlipOrientation),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIconFlipOrientation.None));

        public PackIconFlipOrientation Flip
        {
            get => (PackIconFlipOrientation)GetValue(FlipProperty);
            set => SetValue(FlipProperty, value);
        }

        public static readonly DependencyProperty RotationProperty =
            DependencyProperty.Register(
                nameof(Rotation),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(0.0));

        public double Rotation
        {
            get => (double)GetValue(RotationProperty);
            set => SetValue(RotationProperty, value);
        }

        public static readonly DependencyProperty SpinProperty =
            DependencyProperty.Register(
                nameof(Spin),
                typeof(bool),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox));

        public bool Spin
        {
            get => (bool)GetValue(SpinProperty);
            set => SetValue(SpinProperty, PackIcon.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty SpinDurationProperty =
            DependencyProperty.Register(
                nameof(SpinDuration),
                typeof(double),
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(1.0));

        public double SpinDuration
        {
            get => (double)GetValue(SpinDurationProperty);
            set => SetValue(SpinDurationProperty, value);
        }

        #endregion Icon Transforms & Spin Forwarding

        private static bool IsValidNonNegativeDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        protected override AutomationPeer OnCreateAutomationPeer()
            => new PackIconContainerAutomationPeer(this);
    }

    public sealed class PackIconContainerAutomationPeer(PackIconContainer owner) : FrameworkElementAutomationPeer(owner)
    {
        private PackIconContainer ContainerOwner => (PackIconContainer)Owner;

        protected override string GetClassNameCore() => nameof(PackIconContainer);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        protected override bool IsContentElementCore() => false;

        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            return ContainerOwner.Kind == PackIconKind.None
                ? string.Empty
                : ContainerOwner.Kind.ToString();
        }
    }

    /// <summary>
    /// Внутренняя поверхность <see cref="PackIconContainer"/>, разрешающая семантические кисти темы
    /// через <see cref="FrameworkElement.SetResourceReference"/> без использования <c>DynamicResource</c> в сеттерах стиля.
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
            public readonly Brush SubtleBg = subtleBg;
            public readonly Brush SubtleBorder = subtleBorder;
            public readonly Brush Foreground = foreground;
            public readonly Brush FilledBg = filledBg;
            public readonly Brush FilledBorder = filledBorder;
        }

        // Замороженные кисти из Palette.Light.xaml на случай превью в дизайнере Visual Studio вне темы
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

        public PackIconContainerSurface()
        {
            OnPresetChanged();
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(PackIconContainerVariant),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(PackIconContainerVariant.Outline, _presetChangedCallback));

        public PackIconContainerVariant Variant
        {
            get => (PackIconContainerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty ColorSchemeProperty =
            DependencyProperty.Register(
                nameof(ColorScheme),
                typeof(PackIconContainerColor),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(PackIconContainerColor.Neutral, _presetChangedCallback));

        public PackIconContainerColor ColorScheme
        {
            get => (PackIconContainerColor)GetValue(ColorSchemeProperty);
            set => SetValue(ColorSchemeProperty, value);
        }

        public static readonly DependencyProperty ExplicitBackgroundProperty =
            DependencyProperty.Register(
                nameof(ExplicitBackground),
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        public Brush? ExplicitBackground
        {
            get => (Brush?)GetValue(ExplicitBackgroundProperty);
            set => SetValue(ExplicitBackgroundProperty, value);
        }

        public static readonly DependencyProperty ExplicitBorderBrushProperty =
            DependencyProperty.Register(
                nameof(ExplicitBorderBrush),
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        public Brush? ExplicitBorderBrush
        {
            get => (Brush?)GetValue(ExplicitBorderBrushProperty);
            set => SetValue(ExplicitBorderBrushProperty, value);
        }

        public static readonly DependencyProperty ExplicitForegroundProperty =
            DependencyProperty.Register(
                nameof(ExplicitForeground),
                typeof(Brush),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(null, _visualSyncCallback));

        public Brush? ExplicitForeground
        {
            get => (Brush?)GetValue(ExplicitForegroundProperty);
            set => SetValue(ExplicitForegroundProperty, value);
        }

        public static readonly DependencyProperty HasExplicitForegroundProperty =
            DependencyProperty.Register(
                nameof(HasExplicitForeground),
                typeof(bool),
                typeof(PackIconContainerSurface),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox, _visualSyncCallback));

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

        public static readonly DependencyProperty ResolvedForegroundProperty =
            _resolvedForegroundPropertyKey.DependencyProperty;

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