using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class GroupBoxAssist
    {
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
    }
}
