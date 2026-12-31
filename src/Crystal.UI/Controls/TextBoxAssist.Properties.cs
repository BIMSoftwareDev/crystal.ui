using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// TextBoxAssist part with the attached properties of an extended text box: size and geometry, interactive
    /// brushes, the header label and the placeholder hint.
    /// </summary>
    public static partial class TextBoxAssist
    {
        #region Size & Geometry

        /// <summary>Identifies the attached property that holds the size of the text box. Default is <c>Md</c>.</summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(TextBoxSize),
                typeof(TextBoxAssist),
                new PropertyMetadata(TextBoxSize.Md));

        /// <summary>Sets the size of the text box.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSize(DependencyObject element, TextBoxSize value) => element.SetValue(SizeProperty, value);

        /// <summary>Gets the size of the text box.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static TextBoxSize GetSize(DependencyObject element) => (TextBoxSize)element.GetValue(SizeProperty);

        // Round-24 F24-CMP-01: the field minimum feeds MinHeight in the templates and the
        // resize clamp; negative or non-finite values reject at set time.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        /// <summary>Identifies the attached property that holds the minimum height of the field of the text box. Default is <c>32.0</c>.</summary>
        public static readonly DependencyProperty FieldMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "FieldMinHeight",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(32.0),
                IsValidNonNegativeDouble);

        /// <summary>Sets the minimum height of the field of the text box.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetFieldMinHeight(DependencyObject element, double value) => element.SetValue(FieldMinHeightProperty, value);

        /// <summary>Gets the minimum height of the field of the text box.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetFieldMinHeight(DependencyObject element) => (double)element.GetValue(FieldMinHeightProperty);

        /// <summary>Identifies the attached property that holds the corner radius of the field of the text box. Default is <c>6</c>.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TextBoxAssist),
                new PropertyMetadata(new CornerRadius(6.0)));

        /// <summary>Sets the corner radius of the field of the text box.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);

        /// <summary>Gets the corner radius of the field of the text box.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        /// <summary>
        /// Kept for backward compatibility: synced with <see cref="CornerRadiusProperty"/>.
        /// </summary>
        public static readonly DependencyProperty TextFieldCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "TextFieldCornerRadius",
                typeof(CornerRadius),
                typeof(TextBoxAssist),
                new PropertyMetadata(new CornerRadius(0.0), OnTextFieldCornerRadiusChanged));

        /// <summary>Sets the legacy text field corner radius, which is copied to the corner radius of the field.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTextFieldCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(TextFieldCornerRadiusProperty, value);

        /// <summary>Gets the legacy text field corner radius.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CornerRadius GetTextFieldCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(TextFieldCornerRadiusProperty);

        private static void OnTextFieldCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetCornerRadius(d, (CornerRadius)e.NewValue);

        #endregion Size & Geometry
        #region Interactive Brushes

        /// <summary>Identifies the attached property that holds the background brush of the text box while the pointer is over it.</summary>
        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the background brush of the text box while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);

        /// <summary>Gets the background brush of the text box while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        /// <summary>Identifies the attached property that holds the border brush of the text box while the pointer is over it.</summary>
        public static readonly DependencyProperty HoverBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "HoverBorderBrush",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the border brush of the text box while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHoverBorderBrush(DependencyObject element, Brush? value) => element.SetValue(HoverBorderBrushProperty, value);

        /// <summary>Gets the border brush of the text box while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetHoverBorderBrush(DependencyObject element) => (Brush?)element.GetValue(HoverBorderBrushProperty);

        /// <summary>Identifies the attached property that holds the background brush of the text box while it has keyboard focus.</summary>
        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBackground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the background brush of the text box while it has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetFocusedBackground(DependencyObject element, Brush? value) => element.SetValue(FocusedBackgroundProperty, value);

        /// <summary>Gets the background brush of the text box while it has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetFocusedBackground(DependencyObject element) => (Brush?)element.GetValue(FocusedBackgroundProperty);

        /// <summary>Identifies the attached property that holds the border brush of the text box while it has keyboard focus.</summary>
        public static readonly DependencyProperty FocusedBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBorderBrush",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the border brush of the text box while it has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetFocusedBorderBrush(DependencyObject element, Brush? value) => element.SetValue(FocusedBorderBrushProperty, value);

        /// <summary>Gets the border brush of the text box while it has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetFocusedBorderBrush(DependencyObject element) => (Brush?)element.GetValue(FocusedBorderBrushProperty);

        #endregion Interactive Brushes
        #region Header (Label, IsRequired, HeaderTrailingContent)

        /// <summary>Identifies the attached property that holds the label shown above the text box.</summary>
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the label shown above the text box.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLabel(DependencyObject element, object? value) => element.SetValue(LabelProperty, value);

        /// <summary>Gets the label shown above the text box.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static object? GetLabel(DependencyObject element) => element.GetValue(LabelProperty);

        /// <summary>Identifies the attached property that says whether the text box is required, which adds a required mark to the label. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty IsRequiredProperty =
            DependencyProperty.RegisterAttached(
                "IsRequired",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        /// <summary>Sets whether the text box is marked as required.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIsRequired(DependencyObject element, bool value) => element.SetValue(IsRequiredProperty, value);

        /// <summary>Gets whether the text box is marked as required.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetIsRequired(DependencyObject element) => (bool)element.GetValue(IsRequiredProperty);

        /// <summary>Identifies the attached property that holds the content shown at the trailing side of the header.</summary>
        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the content shown at the trailing side of the header.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderTrailingContent(DependencyObject element, object? value) => element.SetValue(HeaderTrailingContentProperty, value);

        /// <summary>Gets the content shown at the trailing side of the header.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static object? GetHeaderTrailingContent(DependencyObject element) => element.GetValue(HeaderTrailingContentProperty);

        /// <summary>Identifies the attached property that holds the margin of the label. Default is <c>0,0,0,6</c>.</summary>
        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(TextBoxAssist),
                new PropertyMetadata(new Thickness(0, 0, 0, 6)));

        /// <summary>Sets the margin of the label.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLabelMargin(DependencyObject element, Thickness value) => element.SetValue(LabelMarginProperty, value);

        /// <summary>Gets the margin of the label.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetLabelMargin(DependencyObject element) => (Thickness)element.GetValue(LabelMarginProperty);

        /// <summary>Identifies the attached property that holds the font weight of the label. Default is <c>Medium</c>.</summary>
        public static readonly DependencyProperty LabelFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "LabelFontWeight",
                typeof(FontWeight),
                typeof(TextBoxAssist),
                new PropertyMetadata(FontWeights.Medium));

        /// <summary>Sets the font weight of the label.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLabelFontWeight(DependencyObject element, FontWeight value) => element.SetValue(LabelFontWeightProperty, value);

        /// <summary>Gets the font weight of the label.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static FontWeight GetLabelFontWeight(DependencyObject element) => (FontWeight)element.GetValue(LabelFontWeightProperty);

        #endregion Header (Label, IsRequired, HeaderTrailingContent)
        #region Hint (Placeholder)

        /// <summary>Identifies the attached property that holds the placeholder hint shown while the text box is empty.</summary>
        public static readonly DependencyProperty HintProperty =
            DependencyProperty.RegisterAttached(
                "Hint",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the placeholder hint shown while the text box is empty.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHint(DependencyObject element, object? value) => element.SetValue(HintProperty, value);

        /// <summary>Gets the placeholder hint shown while the text box is empty.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static object? GetHint(DependencyObject element) => element.GetValue(HintProperty);

        /// <summary>Identifies the attached property that holds the template used to display the placeholder hint.</summary>
        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HintTemplate",
                typeof(DataTemplate),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the template used to display the placeholder hint.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHintTemplate(DependencyObject element, DataTemplate? value) => element.SetValue(HintTemplateProperty, value);

        /// <summary>Gets the template used to display the placeholder hint.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static DataTemplate? GetHintTemplate(DependencyObject element) => (DataTemplate?)element.GetValue(HintTemplateProperty);

        /// <summary>Identifies the attached property that holds the brush of the placeholder hint.</summary>
        public static readonly DependencyProperty HintForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HintForeground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the brush of the placeholder hint.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHintForeground(DependencyObject element, Brush? value) => element.SetValue(HintForegroundProperty, value);

        /// <summary>Gets the brush of the placeholder hint.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetHintForeground(DependencyObject element) => (Brush?)element.GetValue(HintForegroundProperty);

        /// <summary>Identifies the attached property that holds the opacity of the placeholder hint. Default is <c>1.0</c>.</summary>
        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.RegisterAttached(
                "HintOpacity",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(1.0));

        /// <summary>Sets the opacity of the placeholder hint.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHintOpacity(DependencyObject element, double value) => element.SetValue(HintOpacityProperty, value);

        /// <summary>Gets the opacity of the placeholder hint.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetHintOpacity(DependencyObject element) => (double)element.GetValue(HintOpacityProperty);

        /// <summary>Identifies the attached property that says whether the placeholder hint is hidden while the text box has keyboard focus. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty HideHintOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "HideHintOnFocus",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        /// <summary>Sets whether the placeholder hint is hidden while the text box has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHideHintOnFocus(DependencyObject element, bool value) => element.SetValue(HideHintOnFocusProperty, value);

        /// <summary>Gets whether the placeholder hint is hidden while the text box has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetHideHintOnFocus(DependencyObject element) => (bool)element.GetValue(HideHintOnFocusProperty);

        #endregion Hint (Placeholder)
    }
}
