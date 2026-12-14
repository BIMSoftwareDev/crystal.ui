using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static class GroupBoxAssist
    {
        #region CornerRadius & UniformCornerRadius

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    default(CornerRadius),
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidCornerRadiusStruct);

        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(CornerRadiusProperty, value);

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "UniformCornerRadius",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    0.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                    OnUniformCornerRadiusChanged),
                IsValidUniformCornerRadius);

        public static double GetUniformCornerRadius(DependencyObject element)
            => (double)element.GetValue(UniformCornerRadiusProperty);

        public static void SetUniformCornerRadius(DependencyObject element, double value)
            => element.SetValue(UniformCornerRadiusProperty, value);

        private static void OnUniformCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (DependencyPropertyHelper.GetValueSource(d, UniformCornerRadiusProperty).BaseValueSource == BaseValueSource.Default)
            {
                d.ClearValue(CornerRadiusProperty);
                return;
            }

            SetCornerRadius(d, new CornerRadius((double)e.NewValue));
        }

        #endregion CornerRadius & UniformCornerRadius

        #region Header Layout & Typography

        public static readonly DependencyProperty HeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "HeaderPadding",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    new Thickness(16, 16, 16, 0),
                    FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetHeaderPadding(DependencyObject element)
            => (Thickness)element.GetValue(HeaderPaddingProperty);

        public static void SetHeaderPadding(DependencyObject element, Thickness value)
            => element.SetValue(HeaderPaddingProperty, value);

        private static readonly DependencyPropertyKey HasHeaderBackgroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderBackground",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty HasHeaderBackgroundProperty =
            HasHeaderBackgroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderBackground(DependencyObject element)
            => (bool)element.GetValue(HasHeaderBackgroundProperty);

        private static void SetHasHeaderBackground(DependencyObject element, bool value)
            => element.SetValue(HasHeaderBackgroundPropertyKey, value);

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderBackground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnHeaderBackgroundChanged));

        public static Brush? GetHeaderBackground(DependencyObject element)
            => (Brush?)element.GetValue(HeaderBackgroundProperty);

        public static void SetHeaderBackground(DependencyObject element, Brush? value)
            => element.SetValue(HeaderBackgroundProperty, value);

        private static void OnHeaderBackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetHasHeaderBackground(d, e.NewValue is not null);

        public static readonly DependencyProperty HeaderForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderForeground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetHeaderForeground(DependencyObject element)
            => (Brush?)element.GetValue(HeaderForegroundProperty);

        public static void SetHeaderForeground(DependencyObject element, Brush? value)
            => element.SetValue(HeaderForegroundProperty, value);

        public static readonly DependencyProperty HeaderFontFamilyProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontFamily",
                typeof(FontFamily),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static FontFamily? GetHeaderFontFamily(DependencyObject element)
            => (FontFamily?)element.GetValue(HeaderFontFamilyProperty);

        public static void SetHeaderFontFamily(DependencyObject element, FontFamily? value)
            => element.SetValue(HeaderFontFamilyProperty, value);

        public static readonly DependencyProperty HeaderFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontSize",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(15.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetHeaderFontSize(DependencyObject element)
            => (double)element.GetValue(HeaderFontSizeProperty);

        public static void SetHeaderFontSize(DependencyObject element, double value)
            => element.SetValue(HeaderFontSizeProperty, value);

        public static readonly DependencyProperty HeaderFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontWeight",
                typeof(FontWeight),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(FontWeights.SemiBold, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static FontWeight GetHeaderFontWeight(DependencyObject element)
            => (FontWeight)element.GetValue(HeaderFontWeightProperty);

        public static void SetHeaderFontWeight(DependencyObject element, FontWeight value)
            => element.SetValue(HeaderFontWeightProperty, value);

        public static readonly DependencyProperty HorizontalHeaderAlignmentProperty =
            DependencyProperty.RegisterAttached(
                "HorizontalHeaderAlignment",
                typeof(HorizontalAlignment),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(HorizontalAlignment.Stretch, FrameworkPropertyMetadataOptions.AffectsArrange));

        public static HorizontalAlignment GetHorizontalHeaderAlignment(DependencyObject element)
            => (HorizontalAlignment)element.GetValue(HorizontalHeaderAlignmentProperty);

        public static void SetHorizontalHeaderAlignment(DependencyObject element, HorizontalAlignment value)
            => element.SetValue(HorizontalHeaderAlignmentProperty, value);

        #endregion Header Layout & Typography

        #region Icon

        private static readonly DependencyPropertyKey HasIconPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasIcon",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty HasIconProperty =
            HasIconPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasIcon(DependencyObject element)
            => (bool)element.GetValue(HasIconProperty);

        private static void SetHasIcon(DependencyObject element, bool value)
            => element.SetValue(HasIconPropertyKey, value);

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, OnIconChanged));

        public static object? GetIcon(DependencyObject element)
            => element.GetValue(IconProperty);

        public static void SetIcon(DependencyObject element, object? value)
            => element.SetValue(IconProperty, value);

        private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetHasIcon(d, e.NewValue is not null);

        public static readonly DependencyProperty IconTemplateProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplate",
                typeof(DataTemplate),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetIconTemplate(DependencyObject element)
            => (DataTemplate?)element.GetValue(IconTemplateProperty);

        public static void SetIconTemplate(DependencyObject element, DataTemplate? value)
            => element.SetValue(IconTemplateProperty, value);

        public static readonly DependencyProperty IconTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplateSelector? GetIconTemplateSelector(DependencyObject element)
            => (DataTemplateSelector?)element.GetValue(IconTemplateSelectorProperty);

        public static void SetIconTemplateSelector(DependencyObject element, DataTemplateSelector? value)
            => element.SetValue(IconTemplateSelectorProperty, value);

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetIconForeground(DependencyObject element)
            => (Brush?)element.GetValue(IconForegroundProperty);

        public static void SetIconForeground(DependencyObject element, Brush? value)
            => element.SetValue(IconForegroundProperty, value);

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidLengthOrAuto);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetIconSize(DependencyObject element)
            => (double)element.GetValue(IconSizeProperty);

        public static void SetIconSize(DependencyObject element, double value)
            => element.SetValue(IconSizeProperty, value);

        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.RegisterAttached(
                "IconMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 0, 8, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetIconMargin(DependencyObject element)
            => (Thickness)element.GetValue(IconMarginProperty);

        public static void SetIconMargin(DependencyObject element, Thickness value)
            => element.SetValue(IconMarginProperty, value);

        #endregion Icon

        #region Description

        private static readonly DependencyPropertyKey HasDescriptionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasDescription",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty HasDescriptionProperty =
            HasDescriptionPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasDescription(DependencyObject element)
            => (bool)element.GetValue(HasDescriptionProperty);

        private static void SetHasDescription(DependencyObject element, bool value)
            => element.SetValue(HasDescriptionPropertyKey, value);

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.RegisterAttached(
                "Description",
                typeof(object),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, OnDescriptionChanged));

        public static object? GetDescription(DependencyObject element)
            => element.GetValue(DescriptionProperty);

        public static void SetDescription(DependencyObject element, object? value)
            => element.SetValue(DescriptionProperty, value);

        private static void OnDescriptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasValue = e.NewValue switch
            {
                null => false,
                string s => !string.IsNullOrEmpty(s),
                _ => true
            };
            SetHasDescription(d, hasValue);
        }

        public static readonly DependencyProperty DescriptionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionTemplate",
                typeof(DataTemplate),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetDescriptionTemplate(DependencyObject element)
            => (DataTemplate?)element.GetValue(DescriptionTemplateProperty);

        public static void SetDescriptionTemplate(DependencyObject element, DataTemplate? value)
            => element.SetValue(DescriptionTemplateProperty, value);

        public static readonly DependencyProperty DescriptionStringFormatProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionStringFormat",
                typeof(string),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        public static string? GetDescriptionStringFormat(DependencyObject element)
            => (string?)element.GetValue(DescriptionStringFormatProperty);

        public static void SetDescriptionStringFormat(DependencyObject element, string? value)
            => element.SetValue(DescriptionStringFormatProperty, value);

        public static readonly DependencyProperty DescriptionForegroundProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionForeground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetDescriptionForeground(DependencyObject element)
            => (Brush?)element.GetValue(DescriptionForegroundProperty);

        public static void SetDescriptionForeground(DependencyObject element, Brush? value)
            => element.SetValue(DescriptionForegroundProperty, value);

        public static readonly DependencyProperty DescriptionFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionFontSize",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(12.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetDescriptionFontSize(DependencyObject element)
            => (double)element.GetValue(DescriptionFontSizeProperty);

        public static void SetDescriptionFontSize(DependencyObject element, double value)
            => element.SetValue(DescriptionFontSizeProperty, value);

        public static readonly DependencyProperty DescriptionMarginProperty =
            DependencyProperty.RegisterAttached(
                "DescriptionMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 4, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetDescriptionMargin(DependencyObject element)
            => (Thickness)element.GetValue(DescriptionMarginProperty);

        public static void SetDescriptionMargin(DependencyObject element, Thickness value)
            => element.SetValue(DescriptionMarginProperty, value);

        #endregion Description

        #region HeaderAction

        private static readonly DependencyPropertyKey HasHeaderActionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderAction",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty HasHeaderActionProperty =
            HasHeaderActionPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderAction(DependencyObject element)
            => (bool)element.GetValue(HasHeaderActionProperty);

        private static void SetHasHeaderAction(DependencyObject element, bool value)
            => element.SetValue(HasHeaderActionPropertyKey, value);

        public static readonly DependencyProperty HeaderActionProperty =
            DependencyProperty.RegisterAttached(
                "HeaderAction",
                typeof(object),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, OnHeaderActionChanged));

        public static object? GetHeaderAction(DependencyObject element)
            => element.GetValue(HeaderActionProperty);

        public static void SetHeaderAction(DependencyObject element, object? value)
            => element.SetValue(HeaderActionProperty, value);

        private static void OnHeaderActionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetHasHeaderAction(d, e.NewValue is not null);

        public static readonly DependencyProperty HeaderActionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplate",
                typeof(DataTemplate),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetHeaderActionTemplate(DependencyObject element)
            => (DataTemplate?)element.GetValue(HeaderActionTemplateProperty);

        public static void SetHeaderActionTemplate(DependencyObject element, DataTemplate? value)
            => element.SetValue(HeaderActionTemplateProperty, value);

        public static readonly DependencyProperty HeaderActionTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplateSelector? GetHeaderActionTemplateSelector(DependencyObject element)
            => (DataTemplateSelector?)element.GetValue(HeaderActionTemplateSelectorProperty);

        public static void SetHeaderActionTemplateSelector(DependencyObject element, DataTemplateSelector? value)
            => element.SetValue(HeaderActionTemplateSelectorProperty, value);

        public static readonly DependencyProperty HeaderActionMarginProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(new Thickness(12, 0, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetHeaderActionMargin(DependencyObject element)
            => (Thickness)element.GetValue(HeaderActionMarginProperty);

        public static void SetHeaderActionMargin(DependencyObject element, Thickness value)
            => element.SetValue(HeaderActionMarginProperty, value);

        #endregion HeaderAction

        #region Header Divider

        public static readonly DependencyProperty IsHeaderDividerVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsHeaderDividerVisible",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static bool GetIsHeaderDividerVisible(DependencyObject element)
            => (bool)element.GetValue(IsHeaderDividerVisibleProperty);

        public static void SetIsHeaderDividerVisible(DependencyObject element, bool value)
            => element.SetValue(IsHeaderDividerVisibleProperty, value);

        [Obsolete("Используйте IsHeaderDividerVisible для единообразия с Card.")]
        public static readonly DependencyProperty ShowUnderlineProperty =
            DependencyProperty.RegisterAttached(
                "ShowUnderline",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false, OnShowUnderlineChanged));

        [Obsolete("Используйте GetIsHeaderDividerVisible.")]
        public static bool GetShowUnderline(DependencyObject element)
            => (bool)element.GetValue(ShowUnderlineProperty);

        [Obsolete("Используйте SetIsHeaderDividerVisible.")]
        public static void SetShowUnderline(DependencyObject element, bool value)
            => element.SetValue(ShowUnderlineProperty, value);

        private static void OnShowUnderlineChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetIsHeaderDividerVisible(d, (bool)e.NewValue);

        public static readonly DependencyProperty HeaderDividerBrushProperty =
            DependencyProperty.RegisterAttached(
                "HeaderDividerBrush",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static Brush? GetHeaderDividerBrush(DependencyObject element)
            => (Brush?)element.GetValue(HeaderDividerBrushProperty);

        public static void SetHeaderDividerBrush(DependencyObject element, Brush? value)
            => element.SetValue(HeaderDividerBrushProperty, value);

        public static readonly DependencyProperty HeaderDividerMarginProperty =
            DependencyProperty.RegisterAttached(
                "HeaderDividerMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static Thickness GetHeaderDividerMargin(DependencyObject element)
            => (Thickness)element.GetValue(HeaderDividerMarginProperty);

        public static void SetHeaderDividerMargin(DependencyObject element, Thickness value)
            => element.SetValue(HeaderDividerMarginProperty, value);

        #endregion Header Divider

        #region Validation Callbacks

        private static bool IsValidUniformCornerRadius(object value)
        {
            var r = (double)value;
            return !double.IsNaN(r) && !double.IsInfinity(r) && r >= 0.0;
        }

        private static bool IsValidCornerRadiusStruct(object value)
        {
            var cr = (CornerRadius)value;
            return IsValidUniformCornerRadius(cr.TopLeft)
                && IsValidUniformCornerRadius(cr.TopRight)
                && IsValidUniformCornerRadius(cr.BottomRight)
                && IsValidUniformCornerRadius(cr.BottomLeft);
        }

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