using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TextBoxAssist
    {
        #region Icons, Prefix/Suffix & Custom Addons

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value);

        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value) => element.SetValue(LeadingIconProperty, value);

        public static PackIconKind GetLeadingIcon(DependencyObject element) => (PackIconKind)element.GetValue(LeadingIconProperty);

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                SetHasLeadingIcon(d, true);
        }

        public static readonly DependencyProperty LeadingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconSize",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(16.0));

        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);

        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasTrailingIcon(DependencyObject element, bool value) => element.SetValue(HasTrailingIconProperty, value);

        public static bool GetHasTrailingIcon(DependencyObject element) => (bool)element.GetValue(HasTrailingIconProperty);

        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnTrailingIconChanged));

        public static void SetTrailingIcon(DependencyObject element, PackIconKind value) => element.SetValue(TrailingIconProperty, value);

        public static PackIconKind GetTrailingIcon(DependencyObject element) => (PackIconKind)element.GetValue(TrailingIconProperty);

        private static void OnTrailingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasTrailingIconProperty) == DependencyProperty.UnsetValue)
                SetHasTrailingIcon(d, true);
        }

        public static readonly DependencyProperty TrailingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconSize",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(16.0));

        public static void SetTrailingIconSize(DependencyObject element, double value) => element.SetValue(TrailingIconSizeProperty, value);

        public static double GetTrailingIconSize(DependencyObject element) => (double)element.GetValue(TrailingIconSizeProperty);

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);

        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        public static readonly DependencyProperty PrefixTextProperty =
            DependencyProperty.RegisterAttached(
                "PrefixText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetPrefixText(DependencyObject element, string? value) => element.SetValue(PrefixTextProperty, value);

        public static string? GetPrefixText(DependencyObject element) => (string?)element.GetValue(PrefixTextProperty);

        public static readonly DependencyProperty SuffixTextProperty =
            DependencyProperty.RegisterAttached(
                "SuffixText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetSuffixText(DependencyObject element, string? value) => element.SetValue(SuffixTextProperty, value);

        public static string? GetSuffixText(DependencyObject element) => (string?)element.GetValue(SuffixTextProperty);

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetLeadingContent(DependencyObject element, object? value) => element.SetValue(LeadingContentProperty, value);

        public static object? GetLeadingContent(DependencyObject element) => element.GetValue(LeadingContentProperty);

        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetTrailingContent(DependencyObject element, object? value) => element.SetValue(TrailingContentProperty, value);

        public static object? GetTrailingContent(DependencyObject element) => element.GetValue(TrailingContentProperty);

        #endregion Icons, Prefix/Suffix & Custom Addons
        #region Footer (HelperText, Validation, CharacterCounter)

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHelperText(DependencyObject element, object? value) => element.SetValue(HelperTextProperty, value);

        public static object? GetHelperText(DependencyObject element) => element.GetValue(HelperTextProperty);

        public static readonly DependencyProperty HelperTextMarginProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextMargin",
                typeof(Thickness),
                typeof(TextBoxAssist),
                new PropertyMetadata(new Thickness(0, 6, 0, 0)));

        public static void SetHelperTextMargin(DependencyObject element, Thickness value) => element.SetValue(HelperTextMarginProperty, value);

        public static Thickness GetHelperTextMargin(DependencyObject element) => (Thickness)element.GetValue(HelperTextMarginProperty);

        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(TextBoxAssist),
                new PropertyMetadata(FontWeights.Regular));

        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value) => element.SetValue(HelperTextFontWeightProperty, value);

        public static FontWeight GetHelperTextFontWeight(DependencyObject element) => (FontWeight)element.GetValue(HelperTextFontWeightProperty);

        public static readonly DependencyProperty CharacterCounterVisibilityProperty =
            DependencyProperty.RegisterAttached(
                "CharacterCounterVisibility",
                typeof(Visibility),
                typeof(TextBoxAssist),
                new PropertyMetadata(Visibility.Collapsed));

        public static void SetCharacterCounterVisibility(DependencyObject element, Visibility value) => element.SetValue(CharacterCounterVisibilityProperty, value);

        public static Visibility GetCharacterCounterVisibility(DependencyObject element) => (Visibility)element.GetValue(CharacterCounterVisibilityProperty);

        public static readonly DependencyProperty ShowValidationErrorProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationError",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowValidationError(DependencyObject element, bool value) => element.SetValue(ShowValidationErrorProperty, value);

        public static bool GetShowValidationError(DependencyObject element) => (bool)element.GetValue(ShowValidationErrorProperty);

        public static readonly DependencyProperty ShowValidationIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowValidationIcon(DependencyObject element, bool value) => element.SetValue(ShowValidationIconProperty, value);

        public static bool GetShowValidationIcon(DependencyObject element) => (bool)element.GetValue(ShowValidationIconProperty);

        #endregion Footer (HelperText, Validation, CharacterCounter)
    }
}
