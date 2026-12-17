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


    }
}
