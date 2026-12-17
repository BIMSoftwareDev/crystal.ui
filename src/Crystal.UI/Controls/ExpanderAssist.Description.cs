using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class ExpanderAssist
    {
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
    }
}
