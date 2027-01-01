using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that add a helper text line to a <c>RadioButton</c>.
    /// </summary>
    public static partial class RadioButtonAssist
    {
        #region HelperText

        private static readonly DependencyPropertyKey HasHelperTextPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHelperText",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the read-only attached property that says whether a helper text is set.
        /// </summary>
        public static readonly DependencyProperty HasHelperTextProperty =
            HasHelperTextPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether a helper text is set for the radio button.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHelperTextProperty);
        }

        /// <summary>
        /// Identifies the attached property that holds the helper text shown under the label of the radio button.
        /// </summary>
        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(string),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null, OnHelperTextChanged, CoerceHelperText));

        /// <summary>
        /// Gets the helper text of the radio button.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(HelperTextProperty);
        }

        /// <summary>
        /// Sets the helper text of the radio button; a non-blank value also sets the has helper text flag.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHelperText(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextProperty, value);
        }

        private static void OnHelperTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasText = !string.IsNullOrWhiteSpace(e.NewValue as string);
            d.SetValue(HasHelperTextPropertyKey, BooleanBoxes.Box(hasText));
        }

        // Round-28 F28-A11Y-02: a whitespace-only helper string coerces to no helper
        // text, so the direct AutomationProperties.HelpText setters in the templates
        // forward null exactly like the input path forwards UnsetValue - without
        // changing any template setter value (theme-key stability on PATCH trains).
        private static object? CoerceHelperText(DependencyObject d, object? baseValue)
            => baseValue is string text && string.IsNullOrWhiteSpace(text) ? null : baseValue;

        /// <summary>
        /// Identifies the attached property that holds the brush of the helper text.
        /// </summary>
        public static readonly DependencyProperty HelperTextForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextForeground",
                typeof(Brush),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the brush of the helper text.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHelperTextForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HelperTextForegroundProperty);
        }

        /// <summary>
        /// Sets the brush of the helper text.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHelperTextForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the attached property that holds the font size of the helper text; <c>12</c> by default.
        /// </summary>
        public static readonly DependencyProperty HelperTextFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new PropertyMetadata(12.0));

        /// <summary>
        /// Gets the font size of the helper text.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetHelperTextFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(HelperTextFontSizeProperty);
        }

        /// <summary>
        /// Sets the font size of the helper text.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHelperTextFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontSizeProperty, value);
        }

        /// <summary>
        /// Identifies the attached property that holds the font weight of the helper text; <c>FontWeights.Regular</c> by default.
        /// </summary>
        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(RadioButtonAssist),
                new PropertyMetadata(FontWeights.Regular));

        /// <summary>
        /// Gets the font weight of the helper text.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontWeight GetHelperTextFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(HelperTextFontWeightProperty);
        }

        /// <summary>
        /// Sets the font weight of the helper text.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontWeightProperty, value);
        }

        #endregion HelperText
    }
}
