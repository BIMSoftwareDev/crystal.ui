using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class GroupBoxAssist
    {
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
    }
}
