using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using System.Xml;
using Expression = System.Linq.Expressions.Expression;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public static partial class ComboBoxAssist
    {
        #region Icons & Addons (+ Backward-Compatible Aliases)

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value);
        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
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
                typeof(ComboBoxAssist),
                new PropertyMetadata(16.0));

        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);
        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        public static readonly DependencyProperty ChevronIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "ChevronIconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(14.0));

        public static void SetChevronIconSize(DependencyObject element, double value) => element.SetValue(ChevronIconSizeProperty, value);
        public static double GetChevronIconSize(DependencyObject element) => (double)element.GetValue(ChevronIconSizeProperty);

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);
        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLeadingContent(DependencyObject element, object? value) => element.SetValue(LeadingContentProperty, value);
        public static object? GetLeadingContent(DependencyObject element) => element.GetValue(LeadingContentProperty);

        public static readonly DependencyProperty HasIconProperty =
            DependencyProperty.RegisterAttached(
                "HasIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, static (d, e) => SetHasLeadingIcon(d, (bool)e.NewValue)));

        public static void SetHasIcon(DependencyObject element, bool value) => element.SetValue(HasIconProperty, value);
        public static bool GetHasIcon(DependencyObject element) => GetHasLeadingIcon(element);

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
                new PropertyMetadata(default(PackIconKind), static (d, e) => SetLeadingIcon(d, (PackIconKind)e.NewValue)));

        public static void SetIcon(DependencyObject element, PackIconKind value) => element.SetValue(IconProperty, value);
        public static PackIconKind GetIcon(DependencyObject element) => GetLeadingIcon(element);

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(16.0, static (d, e) => SetLeadingIconSize(d, (double)e.NewValue)));

        public static void SetIconSize(DependencyObject element, double value) => element.SetValue(IconSizeProperty, value);
        public static double GetIconSize(DependencyObject element) => GetLeadingIconSize(element);

        #endregion Icons & Addons
        #region Footer (HelperText & Validation)

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHelperText(DependencyObject element, object? value) => element.SetValue(HelperTextProperty, value);
        public static object? GetHelperText(DependencyObject element) => element.GetValue(HelperTextProperty);

        public static readonly DependencyProperty HelperTextMarginProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextMargin",
                typeof(Thickness),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new Thickness(0, 4, 0, 0)));

        public static void SetHelperTextMargin(DependencyObject element, Thickness value) => element.SetValue(HelperTextMarginProperty, value);
        public static Thickness GetHelperTextMargin(DependencyObject element) => (Thickness)element.GetValue(HelperTextMarginProperty);

        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(ComboBoxAssist),
                new PropertyMetadata(FontWeights.Regular));

        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value) => element.SetValue(HelperTextFontWeightProperty, value);
        public static FontWeight GetHelperTextFontWeight(DependencyObject element) => (FontWeight)element.GetValue(HelperTextFontWeightProperty);

        public static readonly DependencyProperty ShowValidationErrorProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationError",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowValidationError(DependencyObject element, bool value) => element.SetValue(ShowValidationErrorProperty, value);
        public static bool GetShowValidationError(DependencyObject element) => (bool)element.GetValue(ShowValidationErrorProperty);

        public static readonly DependencyProperty ShowValidationIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowValidationIcon(DependencyObject element, bool value) => element.SetValue(ShowValidationIconProperty, value);
        public static bool GetShowValidationIcon(DependencyObject element) => (bool)element.GetValue(ShowValidationIconProperty);

        #endregion Footer
    }
}
