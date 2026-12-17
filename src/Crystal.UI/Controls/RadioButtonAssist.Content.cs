using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class RadioButtonAssist
    {
        #region HelperText

        private static readonly DependencyPropertyKey HasHelperTextPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHelperText",
                typeof(bool),
                typeof(RadioButtonAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHelperTextProperty =
            HasHelperTextPropertyKey.DependencyProperty;

        public static bool GetHasHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHelperTextProperty);
        }

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(string),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null, OnHelperTextChanged));

        public static string? GetHelperText(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(HelperTextProperty);
        }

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

        public static readonly DependencyProperty HelperTextForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextForeground",
                typeof(Brush),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null));

        public static Brush? GetHelperTextForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HelperTextForegroundProperty);
        }

        public static void SetHelperTextForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextForegroundProperty, value);
        }

        public static readonly DependencyProperty HelperTextFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new PropertyMetadata(12.0));

        public static double GetHelperTextFontSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(HelperTextFontSizeProperty);
        }

        public static void SetHelperTextFontSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontSizeProperty, value);
        }

        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(RadioButtonAssist),
                new PropertyMetadata(FontWeights.Regular));

        public static FontWeight GetHelperTextFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(HelperTextFontWeightProperty);
        }

        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HelperTextFontWeightProperty, value);
        }

        #endregion HelperText
    }
}
