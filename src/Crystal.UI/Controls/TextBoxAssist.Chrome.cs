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
    /// Attached properties of an extended <c>TextBox</c>: its icons, prefix and suffix, custom addons and the footer with helper text, validation and the character counter.
    /// </summary>
    public static partial class TextBoxAssist
    {
        #region Icons, Prefix/Suffix & Custom Addons

        /// <summary>
        /// Whether an icon is shown in front of the text. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>HasLeadingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value);

        /// <summary>
        /// Gets the value of the <c>HasLeadingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        /// <summary>
        /// Glyph of the icon in front of the text; setting it shows the icon unless the visibility flag is set explicitly.
        /// </summary>
        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        /// <summary>
        /// Sets the value of the <c>LeadingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingIcon(DependencyObject element, PackIconKind value) => element.SetValue(LeadingIconProperty, value);

        /// <summary>
        /// Gets the value of the <c>LeadingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetLeadingIcon(DependencyObject element) => (PackIconKind)element.GetValue(LeadingIconProperty);

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                SetHasLeadingIcon(d, true);
        }

        /// <summary>
        /// Size of the icon in front of the text, in device-independent pixels. 16 by default.
        /// </summary>
        public static readonly DependencyProperty LeadingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconSize",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(16.0),
                IsValidLengthOrAuto);

        /// <summary>
        /// Sets the value of the <c>LeadingIconSize</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);

        /// <summary>
        /// Gets the value of the <c>LeadingIconSize</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        /// <summary>
        /// Whether an icon is shown after the text. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>HasTrailingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasTrailingIcon(DependencyObject element, bool value) => element.SetValue(HasTrailingIconProperty, value);

        /// <summary>
        /// Gets the value of the <c>HasTrailingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasTrailingIcon(DependencyObject element) => (bool)element.GetValue(HasTrailingIconProperty);

        /// <summary>
        /// Glyph of the icon after the text; setting it shows the icon unless the visibility flag is set explicitly.
        /// </summary>
        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnTrailingIconChanged));

        /// <summary>
        /// Sets the value of the <c>TrailingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingIcon(DependencyObject element, PackIconKind value) => element.SetValue(TrailingIconProperty, value);

        /// <summary>
        /// Gets the value of the <c>TrailingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetTrailingIcon(DependencyObject element) => (PackIconKind)element.GetValue(TrailingIconProperty);

        private static void OnTrailingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasTrailingIconProperty) == DependencyProperty.UnsetValue)
                SetHasTrailingIcon(d, true);
        }

        /// <summary>
        /// Size of the icon after the text, in device-independent pixels. 16 by default.
        /// </summary>
        public static readonly DependencyProperty TrailingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconSize",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(16.0),
                IsValidLengthOrAuto);

        /// <summary>
        /// Sets the value of the <c>TrailingIconSize</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingIconSize(DependencyObject element, double value) => element.SetValue(TrailingIconSizeProperty, value);
        // Round-21 F21-CMP-07: negative/infinite sizes bound into Width/Height failed
        // inside the binding; NaN stays accepted as Auto, matching the validated siblings.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        /// <summary>
        /// Gets the value of the <c>TrailingIconSize</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetTrailingIconSize(DependencyObject element) => (double)element.GetValue(TrailingIconSizeProperty);

        /// <summary>
        /// Brush of the leading and trailing icons; when <c>null</c> the theme muted foreground is used.
        /// </summary>
        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>IconForeground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);

        /// <summary>
        /// Gets the value of the <c>IconForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        /// <summary>
        /// Short text shown before the typed value, for example a currency sign or a protocol.
        /// </summary>
        public static readonly DependencyProperty PrefixTextProperty =
            DependencyProperty.RegisterAttached(
                "PrefixText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>PrefixText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetPrefixText(DependencyObject element, string? value) => element.SetValue(PrefixTextProperty, value);

        /// <summary>
        /// Gets the value of the <c>PrefixText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetPrefixText(DependencyObject element) => (string?)element.GetValue(PrefixTextProperty);

        /// <summary>
        /// Short text shown after the typed value, for example a unit.
        /// </summary>
        public static readonly DependencyProperty SuffixTextProperty =
            DependencyProperty.RegisterAttached(
                "SuffixText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>SuffixText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSuffixText(DependencyObject element, string? value) => element.SetValue(SuffixTextProperty, value);

        /// <summary>
        /// Gets the value of the <c>SuffixText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetSuffixText(DependencyObject element) => (string?)element.GetValue(SuffixTextProperty);

        /// <summary>
        /// Element shown at the leading edge of the text box, for example a button or a badge.
        /// </summary>
        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>LeadingContent</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingContent(DependencyObject element, object? value) => element.SetValue(LeadingContentProperty, value);

        /// <summary>
        /// Gets the value of the <c>LeadingContent</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetLeadingContent(DependencyObject element) => element.GetValue(LeadingContentProperty);

        /// <summary>
        /// Element shown at the trailing edge of the text box, for example a button or a badge.
        /// </summary>
        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>TrailingContent</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingContent(DependencyObject element, object? value) => element.SetValue(TrailingContentProperty, value);

        /// <summary>
        /// Gets the value of the <c>TrailingContent</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetTrailingContent(DependencyObject element) => element.GetValue(TrailingContentProperty);

        #endregion Icons, Prefix/Suffix & Custom Addons
        #region Footer (HelperText, Validation, CharacterCounter)

        /// <summary>
        /// Helper line shown under the text box; replaced by the validation error while there is one.
        /// </summary>
        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>HelperText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHelperText(DependencyObject element, object? value) => element.SetValue(HelperTextProperty, value);

        /// <summary>
        /// Gets the value of the <c>HelperText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetHelperText(DependencyObject element) => element.GetValue(HelperTextProperty);

        /// <summary>
        /// Margin of the helper line. Defaults to 0, 6, 0, 0.
        /// </summary>
        public static readonly DependencyProperty HelperTextMarginProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextMargin",
                typeof(Thickness),
                typeof(TextBoxAssist),
                new PropertyMetadata(new Thickness(0, 6, 0, 0)));

        /// <summary>
        /// Sets the value of the <c>HelperTextMargin</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHelperTextMargin(DependencyObject element, Thickness value) => element.SetValue(HelperTextMarginProperty, value);

        /// <summary>
        /// Gets the value of the <c>HelperTextMargin</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetHelperTextMargin(DependencyObject element) => (Thickness)element.GetValue(HelperTextMarginProperty);

        /// <summary>
        /// Font weight of the helper line. Regular by default.
        /// </summary>
        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(TextBoxAssist),
                new PropertyMetadata(FontWeights.Regular));

        /// <summary>
        /// Sets the value of the <c>HelperTextFontWeight</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value) => element.SetValue(HelperTextFontWeightProperty, value);

        /// <summary>
        /// Gets the value of the <c>HelperTextFontWeight</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontWeight GetHelperTextFontWeight(DependencyObject element) => (FontWeight)element.GetValue(HelperTextFontWeightProperty);

        /// <summary>
        /// Visibility of the character counter under the text box. Collapsed by default.
        /// </summary>
        public static readonly DependencyProperty CharacterCounterVisibilityProperty =
            DependencyProperty.RegisterAttached(
                "CharacterCounterVisibility",
                typeof(Visibility),
                typeof(TextBoxAssist),
                new PropertyMetadata(Visibility.Collapsed));

        /// <summary>
        /// Sets the value of the <c>CharacterCounterVisibility</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCharacterCounterVisibility(DependencyObject element, Visibility value) => element.SetValue(CharacterCounterVisibilityProperty, value);

        /// <summary>
        /// Gets the value of the <c>CharacterCounterVisibility</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Visibility GetCharacterCounterVisibility(DependencyObject element) => (Visibility)element.GetValue(CharacterCounterVisibilityProperty);

        /// <summary>
        /// Whether the first validation error is shown under the text box instead of the helper text. <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty ShowValidationErrorProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationError",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(true));

        /// <summary>
        /// Sets the value of the <c>ShowValidationError</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowValidationError(DependencyObject element, bool value) => element.SetValue(ShowValidationErrorProperty, value);

        /// <summary>
        /// Gets the value of the <c>ShowValidationError</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowValidationError(DependencyObject element) => (bool)element.GetValue(ShowValidationErrorProperty);

        /// <summary>
        /// Whether a validation glyph is shown in the trailing slot of the text box. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty ShowValidationIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>ShowValidationIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowValidationIcon(DependencyObject element, bool value) => element.SetValue(ShowValidationIconProperty, value);

        /// <summary>
        /// Gets the value of the <c>ShowValidationIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowValidationIcon(DependencyObject element) => (bool)element.GetValue(ShowValidationIconProperty);

        #endregion Footer (HelperText, Validation, CharacterCounter)
    }
}
