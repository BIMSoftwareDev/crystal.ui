using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that shape the header of a <c>GroupBox</c>: its padding, colors, typography and alignment.
    /// </summary>
    public static partial class GroupBoxAssist
    {
        #region Header Layout & Typography

        /// <summary>
        /// Padding around the header content of the group box. Defaults to 16, 16, 16, 0.
        /// </summary>
        public static readonly DependencyProperty HeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "HeaderPadding",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    new Thickness(16, 16, 16, 0),
                    FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the value of the <c>HeaderPadding</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetHeaderPadding(DependencyObject element)
            => (Thickness)element.GetValue(HeaderPaddingProperty);

        /// <summary>
        /// Sets the value of the <c>HeaderPadding</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderPadding(DependencyObject element, Thickness value)
            => element.SetValue(HeaderPaddingProperty, value);

        private static readonly DependencyPropertyKey HasHeaderBackgroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderBackground",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Read-only flag that reports whether the header has its own background brush; set when <c>HeaderBackground</c> becomes non-null.
        /// </summary>
        public static readonly DependencyProperty HasHeaderBackgroundProperty =
            HasHeaderBackgroundPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasHeaderBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasHeaderBackground(DependencyObject element)
            => (bool)element.GetValue(HasHeaderBackgroundProperty);

        private static void SetHasHeaderBackground(DependencyObject element, bool value)
            => element.SetValue(HasHeaderBackgroundPropertyKey, value);

        /// <summary>
        /// Background brush of the header of the group box; when <c>null</c> the header stays transparent.
        /// </summary>
        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderBackground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnHeaderBackgroundChanged));

        /// <summary>
        /// Gets the value of the <c>HeaderBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHeaderBackground(DependencyObject element)
            => (Brush?)element.GetValue(HeaderBackgroundProperty);

        /// <summary>
        /// Sets the value of the <c>HeaderBackground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderBackground(DependencyObject element, Brush? value)
            => element.SetValue(HeaderBackgroundProperty, value);

        private static void OnHeaderBackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetHasHeaderBackground(d, e.NewValue is not null);

        /// <summary>
        /// Brush of the header text; when <c>null</c> the theme foreground is used.
        /// </summary>
        public static readonly DependencyProperty HeaderForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderForeground",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Gets the value of the <c>HeaderForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHeaderForeground(DependencyObject element)
            => (Brush?)element.GetValue(HeaderForegroundProperty);

        /// <summary>
        /// Sets the value of the <c>HeaderForeground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderForeground(DependencyObject element, Brush? value)
            => element.SetValue(HeaderForegroundProperty, value);

        /// <summary>
        /// Font family of the header text; when <c>null</c> the font of the group box is used.
        /// </summary>
        public static readonly DependencyProperty HeaderFontFamilyProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontFamily",
                typeof(FontFamily),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the value of the <c>HeaderFontFamily</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontFamily? GetHeaderFontFamily(DependencyObject element)
            => (FontFamily?)element.GetValue(HeaderFontFamilyProperty);

        /// <summary>
        /// Sets the value of the <c>HeaderFontFamily</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderFontFamily(DependencyObject element, FontFamily? value)
            => element.SetValue(HeaderFontFamilyProperty, value);

        /// <summary>
        /// Font size of the header text, in device-independent pixels. 15 by default.
        /// </summary>
        public static readonly DependencyProperty HeaderFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontSize",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(15.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        /// <summary>
        /// Gets the value of the <c>HeaderFontSize</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetHeaderFontSize(DependencyObject element)
            => (double)element.GetValue(HeaderFontSizeProperty);

        /// <summary>
        /// Sets the value of the <c>HeaderFontSize</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderFontSize(DependencyObject element, double value)
            => element.SetValue(HeaderFontSizeProperty, value);

        /// <summary>
        /// Font weight of the header text. Semi bold by default.
        /// </summary>
        public static readonly DependencyProperty HeaderFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontWeight",
                typeof(FontWeight),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(FontWeights.SemiBold, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the value of the <c>HeaderFontWeight</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontWeight GetHeaderFontWeight(DependencyObject element)
            => (FontWeight)element.GetValue(HeaderFontWeightProperty);

        /// <summary>
        /// Sets the value of the <c>HeaderFontWeight</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderFontWeight(DependencyObject element, FontWeight value)
            => element.SetValue(HeaderFontWeightProperty, value);

        /// <summary>
        /// Horizontal alignment of the header content inside the group box. Stretch by default.
        /// </summary>
        public static readonly DependencyProperty HorizontalHeaderAlignmentProperty =
            DependencyProperty.RegisterAttached(
                "HorizontalHeaderAlignment",
                typeof(HorizontalAlignment),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(HorizontalAlignment.Stretch, FrameworkPropertyMetadataOptions.AffectsArrange));

        /// <summary>
        /// Gets the value of the <c>HorizontalHeaderAlignment</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static HorizontalAlignment GetHorizontalHeaderAlignment(DependencyObject element)
            => (HorizontalAlignment)element.GetValue(HorizontalHeaderAlignmentProperty);

        /// <summary>
        /// Sets the value of the <c>HorizontalHeaderAlignment</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHorizontalHeaderAlignment(DependencyObject element, HorizontalAlignment value)
            => element.SetValue(HorizontalHeaderAlignmentProperty, value);

        #endregion Header Layout & Typography
    }
}
