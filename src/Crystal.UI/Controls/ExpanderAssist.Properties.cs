using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class ExpanderAssist
    {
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

    }
}
