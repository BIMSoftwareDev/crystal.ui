using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class ExpanderAssist
    {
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

    }
}
