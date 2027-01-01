using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Provides attached properties that add a helper text to a check box or a switch.</summary>
    public static partial class CheckBoxAssist
    {
        #region HelperText

        private static readonly DependencyPropertyKey HasHelperTextPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHelperText",
                typeof(bool),
                typeof(CheckBoxAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasHelperText</c> attached property.</summary>
        public static readonly DependencyProperty HasHelperTextProperty =
            HasHelperTextPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the element shows a helper text, that is whether <c>HelperText</c> is set to a non empty string.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHelperTextProperty);
        }

        /// <summary>Identifies the <c>HelperText</c> attached property.</summary>
        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(string),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null, OnHelperTextChanged, CoerceHelperText));

        /// <summary>Gets the value of the <c>HelperText</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(HelperTextProperty);
        }

        /// <summary>Sets the value of the <c>HelperText</c> attached property, the text shown below the check box caption.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>Identifies the <c>HelperTextForeground</c> attached property.</summary>
        public static readonly DependencyProperty HelperTextForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextForeground",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>HelperTextForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHelperTextForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HelperTextForegroundProperty);
        }

        /// <summary>Sets the value of the <c>HelperTextForeground</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHelperTextForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextForegroundProperty, value);
        }

        /// <summary>Identifies the <c>HelperTextFontSize</c> attached property.</summary>
        public static readonly DependencyProperty HelperTextFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontSize",
                typeof(double),
                typeof(CheckBoxAssist),
                new PropertyMetadata(12.0));

        /// <summary>Gets the value of the <c>HelperTextFontSize</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetHelperTextFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(HelperTextFontSizeProperty);
        }

        /// <summary>Sets the value of the <c>HelperTextFontSize</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHelperTextFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontSizeProperty, value);
        }

        /// <summary>Identifies the <c>HelperTextFontWeight</c> attached property.</summary>
        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(CheckBoxAssist),
                new PropertyMetadata(FontWeights.Regular));

        /// <summary>Gets the value of the <c>HelperTextFontWeight</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontWeight GetHelperTextFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(HelperTextFontWeightProperty);
        }

        /// <summary>Sets the value of the <c>HelperTextFontWeight</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontWeightProperty, value);
        }

        #endregion HelperText
    }
}
