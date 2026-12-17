using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class GroupBoxAssist
    {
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
    }
}
