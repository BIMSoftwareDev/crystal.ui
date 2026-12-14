using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Вид встроенного индикатора раскрытия <see cref="Expander"/>.
    /// </summary>
    public enum ExpanderToggleKind
    {
        /// <summary>Поворачивающийся шеврон.</summary>
        Chevron = 0,

        /// <summary>Плавная смена значков Plus / Minus.</summary>
        PlusMinus = 1,

        /// <summary>Без индикатора.</summary>
        None = 2
    }

    /// <summary>
    /// Расположение индикатора раскрытия в горизонтальной шапке <see cref="Expander"/>.
    /// </summary>
    public enum ExpanderTogglePlacement
    {
        /// <summary>Прижат к правому краю шапки (по умолчанию).</summary>
        Right = 0,

        /// <summary>Слева перед иконкой и заголовком (стиль дерева / инспектора свойств).</summary>
        Left = 1,

        /// <summary>Сразу после текста заголовка.</summary>
        Inline = 2
    }

    /// <summary>
    /// Присоединённые свойства для настройки внешнего вида, слотов шапки, анимации и группировки <see cref="Expander"/>.
    /// </summary>
    public static class ExpanderAssist
    {
        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private static readonly Thickness _defaultHorizontalHeaderPadding = new(12, 8, 12, 8);
        private static readonly Thickness _defaultVerticalHeaderPadding = new(8, 12, 8, 12);
        private static readonly Duration _defaultAnimationDuration = new(TimeSpan.FromMilliseconds(200));

        [ThreadStatic]
        private static Dictionary<string, List<WeakReference<Expander>>>? _accordionGroups;

        #region CornerRadius & UniformCornerRadius

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    default(CornerRadius),
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidCornerRadiusStruct);

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "UniformCornerRadius",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    double.NaN,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                    OnUniformCornerRadiusChanged),
                IsValidUniformCornerRadiusOrNaN);

        public static double GetUniformCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(UniformCornerRadiusProperty);
        }

        public static void SetUniformCornerRadius(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(UniformCornerRadiusProperty, value);
        }

        private static void OnUniformCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (DependencyPropertyHelper.GetValueSource(d, UniformCornerRadiusProperty).BaseValueSource == BaseValueSource.Default
                || e.NewValue is not double r
                || double.IsNaN(r))
            {
                return;
            }

            d.SetCurrentValue(CornerRadiusProperty, new CornerRadius(r));
        }

        #endregion CornerRadius & UniformCornerRadius

        #region Header Padding, Surface & Typography

        public static readonly DependencyProperty HorizontalHeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "HorizontalHeaderPadding",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(_defaultHorizontalHeaderPadding, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetHorizontalHeaderPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(HorizontalHeaderPaddingProperty);
        }

        public static void SetHorizontalHeaderPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HorizontalHeaderPaddingProperty, value);
        }

        public static readonly DependencyProperty VerticalHeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "VerticalHeaderPadding",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(_defaultVerticalHeaderPadding, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetVerticalHeaderPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(VerticalHeaderPaddingProperty);
        }

        public static void SetVerticalHeaderPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VerticalHeaderPaddingProperty, value);
        }

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderBackground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetHeaderBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderBackgroundProperty);
        }

        public static void SetHeaderBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderBackgroundProperty, value);
        }

        public static readonly DependencyProperty HeaderHoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderHoverBackground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetHeaderHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderHoverBackgroundProperty);
        }

        public static void SetHeaderHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderHoverBackgroundProperty, value);
        }

        public static readonly DependencyProperty HeaderPressedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderPressedBackground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetHeaderPressedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderPressedBackgroundProperty);
        }

        public static void SetHeaderPressedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderPressedBackgroundProperty, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderForegroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderForeground",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderForegroundProperty =
            _hasHeaderForegroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderForegroundProperty);
        }

        public static readonly DependencyProperty HeaderForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    (d, e) => d.SetValue(_hasHeaderForegroundPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static Brush? GetHeaderForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderForegroundProperty);
        }

        public static void SetHeaderForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderForegroundProperty, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderFontFamilyPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderFontFamily",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderFontFamilyProperty =
            _hasHeaderFontFamilyPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderFontFamily(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderFontFamilyProperty);
        }

        public static readonly DependencyProperty HeaderFontFamilyProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontFamily",
                typeof(FontFamily),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsMeasure,
                    (d, e) => d.SetValue(_hasHeaderFontFamilyPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static FontFamily? GetHeaderFontFamily(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontFamily?)element.GetValue(HeaderFontFamilyProperty);
        }

        public static void SetHeaderFontFamily(DependencyObject element, FontFamily? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderFontFamilyProperty, value);
        }

        public static readonly DependencyProperty HeaderFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(13.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetHeaderFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(HeaderFontSizeProperty);
        }

        public static void SetHeaderFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderFontSizeProperty, value);
        }

        public static readonly DependencyProperty HeaderFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontWeight",
                typeof(FontWeight),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(FontWeights.Medium, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static FontWeight GetHeaderFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(HeaderFontWeightProperty);
        }

        public static void SetHeaderFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderFontWeightProperty, value);
        }

        public static readonly DependencyProperty StretchHeaderProperty =
            DependencyProperty.RegisterAttached(
                "StretchHeader",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static bool GetStretchHeader(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(StretchHeaderProperty);
        }

        public static void SetStretchHeader(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(StretchHeaderProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsHeaderUnderlineOnHoverProperty =
            DependencyProperty.RegisterAttached(
                "IsHeaderUnderlineOnHover",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsHeaderUnderlineOnHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsHeaderUnderlineOnHoverProperty);
        }

        public static void SetIsHeaderUnderlineOnHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsHeaderUnderlineOnHoverProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty RotateVerticalHeaderProperty =
            DependencyProperty.RegisterAttached(
                "RotateVerticalHeader",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static bool GetRotateVerticalHeader(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(RotateVerticalHeaderProperty);
        }

        public static void SetRotateVerticalHeader(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RotateVerticalHeaderProperty, BooleanBoxes.Box(value));
        }

        #endregion Header Padding, Surface & Typography

        #region Toggle Indicator

        public static readonly DependencyProperty ToggleKindProperty =
            DependencyProperty.RegisterAttached(
                "ToggleKind",
                typeof(ExpanderToggleKind),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(ExpanderToggleKind.Chevron, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static ExpanderToggleKind GetToggleKind(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ExpanderToggleKind)element.GetValue(ToggleKindProperty);
        }

        public static void SetToggleKind(DependencyObject element, ExpanderToggleKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleKindProperty, value);
        }

        public static readonly DependencyProperty TogglePlacementProperty =
            DependencyProperty.RegisterAttached(
                "TogglePlacement",
                typeof(ExpanderTogglePlacement),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(ExpanderTogglePlacement.Right, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static ExpanderTogglePlacement GetTogglePlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ExpanderTogglePlacement)element.GetValue(TogglePlacementProperty);
        }

        public static void SetTogglePlacement(DependencyObject element, ExpanderTogglePlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TogglePlacementProperty, value);
        }

        public static readonly DependencyProperty ToggleForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ToggleForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetToggleForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ToggleForegroundProperty);
        }

        public static void SetToggleForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleForegroundProperty, value);
        }

        public static readonly DependencyProperty ToggleSizeProperty =
            DependencyProperty.RegisterAttached(
                "ToggleSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidLengthOrAuto);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetToggleSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ToggleSizeProperty);
        }

        public static void SetToggleSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleSizeProperty, value);
        }

        private static readonly DependencyPropertyKey _hasExpanderButtonContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasExpanderButtonContent",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasExpanderButtonContentProperty =
            _hasExpanderButtonContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasExpanderButtonContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasExpanderButtonContentProperty);
        }

        public static readonly DependencyProperty ExpanderButtonContentProperty =
            DependencyProperty.RegisterAttached(
                "ExpanderButtonContent",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasExpanderButtonContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetExpanderButtonContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(ExpanderButtonContentProperty);
        }

        public static void SetExpanderButtonContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ExpanderButtonContentProperty, value);
        }

        private static readonly DependencyPropertyKey _hasToggleButtonStylePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasToggleButtonStyle",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasToggleButtonStyleProperty =
            _hasToggleButtonStylePropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasToggleButtonStyle(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasToggleButtonStyleProperty);
        }

        public static readonly DependencyProperty ToggleButtonStyleProperty =
            DependencyProperty.RegisterAttached(
                "ToggleButtonStyle",
                typeof(Style),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasToggleButtonStylePropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static Style? GetToggleButtonStyle(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Style?)element.GetValue(ToggleButtonStyleProperty);
        }

        public static void SetToggleButtonStyle(DependencyObject element, Style? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ToggleButtonStyleProperty, value);
        }

        #endregion Toggle Indicator

        #region Icon & LeadingIcon

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static bool GetHasLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingIconProperty);
        }

        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static PackIconKind GetLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(LeadingIconProperty);
        }

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!GetHasLeadingIcon(d))
                d.SetCurrentValue(HasLeadingIconProperty, BooleanBoxes.TrueBox);
        }

        private static readonly DependencyPropertyKey _hasIconPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasIcon",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasIconProperty = _hasIconPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasIconProperty);
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasIconPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(IconProperty);
        }

        public static void SetIcon(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty IconTemplateProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplate",
                typeof(DataTemplate),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetIconTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(IconTemplateProperty);
        }

        public static void SetIconTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconTemplateProperty, value);
        }

        public static readonly DependencyProperty IconTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplateSelector? GetIconTemplateSelector(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplateSelector?)element.GetValue(IconTemplateSelectorProperty);
        }

        public static void SetIconTemplateSelector(DependencyObject element, DataTemplateSelector? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IconForegroundProperty);
        }

        public static void SetIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconForegroundProperty, value);
        }

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidLengthOrAuto);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetIconSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IconSizeProperty);
        }

        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.RegisterAttached(
                "IconMargin",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 0, 8, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetIconMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(IconMarginProperty);
        }

        public static void SetIconMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconMarginProperty, value);
        }

        #endregion Icon & LeadingIcon

        #region Description

        private static readonly DependencyPropertyKey _hasDescriptionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasDescription",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasDescriptionProperty = _hasDescriptionPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasDescription(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasDescriptionProperty);
        }

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, OnDescriptionChanged));

        public static object? GetDescription(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(DescriptionProperty);
        }

        public static void SetDescription(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionProperty, value);
        }

        private static void OnDescriptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasValue = e.NewValue switch
            {
                null => false,
                string s => !string.IsNullOrEmpty(s),
                _ => true
            };
            d.SetValue(_hasDescriptionPropertyKey, BooleanBoxes.Box(hasValue));
        }

        public static readonly DependencyProperty DescriptionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionTemplate",
                typeof(DataTemplate),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetDescriptionTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(DescriptionTemplateProperty);
        }

        public static void SetDescriptionTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionTemplateProperty, value);
        }

        public static readonly DependencyProperty DescriptionStringFormatProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionStringFormat",
                typeof(string),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        public static string? GetDescriptionStringFormat(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(DescriptionStringFormatProperty);
        }

        public static void SetDescriptionStringFormat(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionStringFormatProperty, value);
        }

        public static readonly DependencyProperty DescriptionForegroundProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetDescriptionForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(DescriptionForegroundProperty);
        }

        public static void SetDescriptionForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionForegroundProperty, value);
        }

        public static readonly DependencyProperty DescriptionFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionFontSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(12.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetDescriptionFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(DescriptionFontSizeProperty);
        }

        public static void SetDescriptionFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionFontSizeProperty, value);
        }

        public static readonly DependencyProperty DescriptionMarginProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionMargin",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 6, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetDescriptionMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(DescriptionMarginProperty);
        }

        public static void SetDescriptionMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DescriptionMarginProperty, value);
        }

        #endregion Description

        #region HeaderAction

        private static readonly DependencyPropertyKey _hasHeaderActionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderAction",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderActionProperty = _hasHeaderActionPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderAction(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderActionProperty);
        }

        public static readonly DependencyProperty HeaderActionProperty =
            DependencyProperty.RegisterAttached(
                "HeaderAction",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderActionPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetHeaderAction(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderActionProperty);
        }

        public static void SetHeaderAction(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionProperty, value);
        }

        public static readonly DependencyProperty HeaderActionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplate",
                typeof(DataTemplate),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetHeaderActionTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderActionTemplateProperty);
        }

        public static void SetHeaderActionTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionTemplateProperty, value);
        }

        public static readonly DependencyProperty HeaderActionTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplateSelector? GetHeaderActionTemplateSelector(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplateSelector?)element.GetValue(HeaderActionTemplateSelectorProperty);
        }

        public static void SetHeaderActionTemplateSelector(DependencyObject element, DataTemplateSelector? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty HeaderActionMarginProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionMargin",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(new Thickness(8, 0, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetHeaderActionMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(HeaderActionMarginProperty);
        }

        public static void SetHeaderActionMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionMarginProperty, value);
        }

        #endregion HeaderAction

        #region Header Divider

        public static readonly DependencyProperty IsHeaderDividerVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsHeaderDividerVisible",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static bool GetIsHeaderDividerVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsHeaderDividerVisibleProperty);
        }

        public static void SetIsHeaderDividerVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsHeaderDividerVisibleProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty HeaderDividerBrushProperty =
            DependencyProperty.RegisterAttached(
                "HeaderDividerBrush",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetHeaderDividerBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderDividerBrushProperty);
        }

        public static void SetHeaderDividerBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderDividerBrushProperty, value);
        }

        public static readonly DependencyProperty HeaderDividerMarginProperty =
            DependencyProperty.RegisterAttached(
                "HeaderDividerMargin",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetHeaderDividerMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(HeaderDividerMarginProperty);
        }

        public static void SetHeaderDividerMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderDividerMarginProperty, value);
        }

        #endregion Header Divider

        #region Motion & Accordion GroupName

        public static readonly DependencyProperty IsAnimatedProperty =
            DependencyProperty.RegisterAttached(
                "IsAnimated",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetIsAnimated(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsAnimatedProperty);
        }

        public static void SetIsAnimated(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsAnimatedProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty AnimationDurationProperty =
            DependencyProperty.RegisterAttached(
                "AnimationDuration",
                typeof(Duration),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(_defaultAnimationDuration));

        public static Duration GetAnimationDuration(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Duration)element.GetValue(AnimationDurationProperty);
        }

        public static void SetAnimationDuration(DependencyObject element, Duration value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AnimationDurationProperty, value);
        }

        /// <summary>
        /// Объединяет несколько <see cref="Expander"/> в аккордеон с одиночным раскрытием:
        /// открытие одного элемента автоматически сворачивает остальные элементы с тем же <c>GroupName</c> в пределах одного корневого контейнера/окна.
        /// </summary>
        public static readonly DependencyProperty GroupNameProperty =
            DependencyProperty.RegisterAttached(
                "GroupName",
                typeof(string),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, OnGroupNameChanged));

        public static string? GetGroupName(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(GroupNameProperty);
        }

        public static void SetGroupName(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(GroupNameProperty, value);
        }

        private static void OnGroupNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Expander expander)
                return;

            var oldName = e.OldValue as string;
            var newName = e.NewValue as string;

            if (!string.IsNullOrEmpty(oldName))
                UnregisterFromGroup(oldName!, expander);

            if (!string.IsNullOrEmpty(newName))
            {
                RegisterInGroup(newName!, expander);
                expander.Expanded -= OnGroupedExpanderExpanded;
                expander.Expanded += OnGroupedExpanderExpanded;
                expander.Loaded -= OnGroupedExpanderLoaded;
                expander.Loaded += OnGroupedExpanderLoaded;

                if (expander.IsExpanded && expander.IsLoaded)
                    CollapsePeers(expander, newName!);
            }
            else
            {
                expander.Expanded -= OnGroupedExpanderExpanded;
                expander.Loaded -= OnGroupedExpanderLoaded;
            }
        }

        private static void OnGroupedExpanderLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is Expander { IsExpanded: true } expander)
            {
                var groupName = GetGroupName(expander);
                if (!string.IsNullOrEmpty(groupName))
                    CollapsePeers(expander, groupName!);
            }
        }

        private static void OnGroupedExpanderExpanded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(sender, e.OriginalSource) || sender is not Expander expander)
                return;

            var groupName = GetGroupName(expander);
            if (!string.IsNullOrEmpty(groupName))
                CollapsePeers(expander, groupName!);
        }

        private static void RegisterInGroup(string groupName, Expander expander)
        {
            _accordionGroups ??= new Dictionary<string, List<WeakReference<Expander>>>(StringComparer.Ordinal);
            if (!_accordionGroups.TryGetValue(groupName, out var list))
            {
                list = new List<WeakReference<Expander>>(4);
                _accordionGroups[groupName] = list;
            }

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i].TryGetTarget(out var target))
                    list.RemoveAt(i);
                else if (ReferenceEquals(target, expander))
                    return;
            }

            list.Add(new WeakReference<Expander>(expander));
        }

        private static void UnregisterFromGroup(string groupName, Expander expander)
        {
            if (_accordionGroups is null || !_accordionGroups.TryGetValue(groupName, out var list))
                return;

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i].TryGetTarget(out var target) || ReferenceEquals(target, expander))
                    list.RemoveAt(i);
            }

            if (list.Count == 0)
                _accordionGroups.Remove(groupName);
        }

        private static void CollapsePeers(Expander active, string groupName)
        {
            if (_accordionGroups is null || !_accordionGroups.TryGetValue(groupName, out var list))
                return;

            var activeScope = GetRootScope(active);

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i].TryGetTarget(out var peer))
                {
                    list.RemoveAt(i);
                    continue;
                }

                if (ReferenceEquals(peer, active) || !peer.IsExpanded)
                    continue;

                if (ReferenceEquals(GetRootScope(peer), activeScope))
                    peer.SetCurrentValue(Expander.IsExpandedProperty, BooleanBoxes.FalseBox);
            }
        }

        private static DependencyObject GetRootScope(DependencyObject element)
        {
            var current = element;
            while (true)
            {
                var next = (current is Visual ? VisualTreeHelper.GetParent(current) : null)
                           ?? LogicalTreeHelper.GetParent(current);
                if (next is null)
                    return current;

                current = next;
            }
        }

        #endregion Motion & Accordion GroupName

        #region Validation Callbacks

        private static bool IsValidUniformCornerRadiusOrNaN(object value)
        {
            var r = (double)value;
            return !double.IsInfinity(r) && (double.IsNaN(r) || r >= 0.0);
        }

        private static bool IsValidCornerRadiusStruct(object value)
        {
            var cr = (CornerRadius)value;
            return IsValidNonNegativeFinite(cr.TopLeft)
                && IsValidNonNegativeFinite(cr.TopRight)
                && IsValidNonNegativeFinite(cr.BottomRight)
                && IsValidNonNegativeFinite(cr.BottomLeft);
        }

        private static bool IsValidNonNegativeFinite(double value)
            => !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0.0;

        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        private static bool IsValidFontSize(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v > 0.0;
        }

        #endregion Validation Callbacks
    }
}