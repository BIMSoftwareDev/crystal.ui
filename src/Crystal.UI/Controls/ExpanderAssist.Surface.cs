using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties for appearance, header slots, animation and grouping of an <c>Expander</c>;
    /// this part covers the header padding, the surface and the typography of the header.
    /// </summary>
    public static partial class ExpanderAssist
    {
        #region Header Padding, Surface & Typography

        /// <summary>Identifies the <c>HorizontalHeaderPadding</c> attached property.</summary>
        public static readonly DependencyProperty HorizontalHeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "HorizontalHeaderPadding",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(_defaultHorizontalHeaderPadding, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the padding applied to the left and right of the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetHorizontalHeaderPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(HorizontalHeaderPaddingProperty);
        }

        /// <summary>Sets the padding applied to the left and right of the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHorizontalHeaderPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HorizontalHeaderPaddingProperty, value);
        }

        /// <summary>Identifies the <c>VerticalHeaderPadding</c> attached property.</summary>
        public static readonly DependencyProperty VerticalHeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "VerticalHeaderPadding",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(_defaultVerticalHeaderPadding, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the padding applied above and below the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetVerticalHeaderPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(VerticalHeaderPaddingProperty);
        }

        /// <summary>Sets the padding applied above and below the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVerticalHeaderPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VerticalHeaderPaddingProperty, value);
        }

        /// <summary>Identifies the <c>HeaderBackground</c> attached property.</summary>
        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderBackground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the brush painted behind the header of the expander; transparent by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHeaderBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderBackgroundProperty);
        }

        /// <summary>Sets the brush painted behind the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>HeaderHoverBackground</c> attached property.</summary>
        public static readonly DependencyProperty HeaderHoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderHoverBackground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the brush painted behind the header of the expander while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHeaderHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderHoverBackgroundProperty);
        }

        /// <summary>Sets the brush painted behind the header of the expander while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderHoverBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>HeaderPressedBackground</c> attached property.</summary>
        public static readonly DependencyProperty HeaderPressedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderPressedBackground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the brush painted behind the header of the expander while it is pressed.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHeaderPressedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderPressedBackgroundProperty);
        }

        /// <summary>Sets the brush painted behind the header of the expander while it is pressed.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>Identifies the read-only <c>HasHeaderForeground</c> attached property.</summary>
        public static readonly DependencyProperty HasHeaderForegroundProperty =
            _hasHeaderForegroundPropertyKey.DependencyProperty;

        /// <summary>Gets whether a foreground brush is set for the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasHeaderForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderForegroundProperty);
        }

        /// <summary>Identifies the <c>HeaderForeground</c> attached property.</summary>
        public static readonly DependencyProperty HeaderForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    (d, e) => d.SetValue(_hasHeaderForegroundPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the brush that paints the text of the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHeaderForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderForegroundProperty);
        }

        /// <summary>Sets the brush that paints the text of the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>Identifies the read-only <c>HasHeaderFontFamily</c> attached property.</summary>
        public static readonly DependencyProperty HasHeaderFontFamilyProperty =
            _hasHeaderFontFamilyPropertyKey.DependencyProperty;

        /// <summary>Gets whether a font family is set for the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasHeaderFontFamily(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderFontFamilyProperty);
        }

        /// <summary>Identifies the <c>HeaderFontFamily</c> attached property.</summary>
        public static readonly DependencyProperty HeaderFontFamilyProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontFamily",
                typeof(FontFamily),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsMeasure,
                    (d, e) => d.SetValue(_hasHeaderFontFamilyPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the font family of the header text of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontFamily? GetHeaderFontFamily(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontFamily?)element.GetValue(HeaderFontFamilyProperty);
        }

        /// <summary>Sets the font family of the header text of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderFontFamily(DependencyObject element, FontFamily? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderFontFamilyProperty, value);
        }

        /// <summary>Identifies the <c>HeaderFontSize</c> attached property.</summary>
        public static readonly DependencyProperty HeaderFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(13.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidFontSize);

        /// <summary>Gets the font size of the header text of the expander; the default is 13.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(FontSizeConverter))]
        public static double GetHeaderFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(HeaderFontSizeProperty);
        }

        /// <summary>Sets the font size of the header text of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderFontSizeProperty, value);
        }

        /// <summary>Identifies the <c>HeaderFontWeight</c> attached property.</summary>
        public static readonly DependencyProperty HeaderFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HeaderFontWeight",
                typeof(FontWeight),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(FontWeights.Medium, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the font weight of the header text of the expander; medium by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontWeight GetHeaderFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(HeaderFontWeightProperty);
        }

        /// <summary>Sets the font weight of the header text of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderFontWeightProperty, value);
        }

        /// <summary>Identifies the <c>StretchHeader</c> attached property.</summary>
        public static readonly DependencyProperty StretchHeaderProperty =
            DependencyProperty.RegisterAttached(
                "StretchHeader",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets whether the header of the expander stretches over the full width of the control; on by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetStretchHeader(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(StretchHeaderProperty);
        }

        /// <summary>Sets whether the header of the expander stretches over the full width of the control.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetStretchHeader(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(StretchHeaderProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IsHeaderUnderlineOnHover</c> attached property.</summary>
        public static readonly DependencyProperty IsHeaderUnderlineOnHoverProperty =
            DependencyProperty.RegisterAttached(
                "IsHeaderUnderlineOnHover",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets whether the header text of the expander is underlined while the pointer is over it; off by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsHeaderUnderlineOnHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsHeaderUnderlineOnHoverProperty);
        }

        /// <summary>Sets whether the header text of the expander is underlined while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsHeaderUnderlineOnHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsHeaderUnderlineOnHoverProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>RotateVerticalHeader</c> attached property.</summary>
        public static readonly DependencyProperty RotateVerticalHeaderProperty =
            DependencyProperty.RegisterAttached(
                "RotateVerticalHeader",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets whether the header text is rotated when the expander expands to the left or to the right; on by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetRotateVerticalHeader(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(RotateVerticalHeaderProperty);
        }

        /// <summary>Sets whether the header text is rotated when the expander expands to the left or to the right.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetRotateVerticalHeader(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RotateVerticalHeaderProperty, BooleanBoxes.Box(value));
        }

        #endregion Header Padding, Surface & Typography
    }
}
