using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class GroupBoxAssist
    {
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
    }
}
