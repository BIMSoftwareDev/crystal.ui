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
    /// <summary>
    /// Attached properties that add icons, helper text and validation feedback to <c>ComboBox</c>.
    /// </summary>
    public static partial class ComboBoxAssist
    {
        #region Icons & Addons (+ Backward-Compatible Aliases)

        /// <summary>
        /// Identifies the <c>HasLeadingIcon</c> attached property.
        /// Indicates whether the combo box shows an icon before the selected text. Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>LeadingIcon</c> attached property.
        /// The icon kind shown before the selected text; setting it turns <c>HasLeadingIcon</c> on unless that property was set locally.
        /// </summary>
        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>LeadingIconSize</c> attached property.
        /// Size of the leading icon in device-independent pixels. Default is <c>16</c>.
        /// </summary>
        public static readonly DependencyProperty LeadingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconSize",
                typeof(double),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>ChevronIconSize</c> attached property.
        /// Size of the drop-down chevron in device-independent pixels. Default is <c>14</c>.
        /// </summary>
        public static readonly DependencyProperty ChevronIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "ChevronIconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(14.0),
                IsValidLengthOrAuto);

        /// <summary>
        /// Sets the value of the <c>ChevronIconSize</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetChevronIconSize(DependencyObject element, double value) => element.SetValue(ChevronIconSizeProperty, value);
        /// <summary>
        /// Gets the value of the <c>ChevronIconSize</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetChevronIconSize(DependencyObject element) => (double)element.GetValue(ChevronIconSizeProperty);

        /// <summary>
        /// Identifies the <c>IconForeground</c> attached property.
        /// Brush of the leading icon and of the chevron; <c>null</c> uses the theme brush.
        /// </summary>
        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>LeadingContent</c> attached property.
        /// Custom content shown before the selected text instead of an icon.
        /// </summary>
        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>HasIcon</c> attached property, an alias of <c>HasLeadingIcon</c>.
        /// Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty HasIconProperty =
            DependencyProperty.RegisterAttached(
                "HasIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, static (d, e) => SetHasLeadingIcon(d, (bool)e.NewValue)));

        /// <summary>
        /// Sets the value of the <c>HasIcon</c> attached property, the alias of <c>HasLeadingIcon</c>.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasIcon(DependencyObject element, bool value) => element.SetValue(HasIconProperty, value);
        /// <summary>
        /// Gets the value of the <c>HasIcon</c> attached property, the alias of <c>HasLeadingIcon</c>.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasIcon(DependencyObject element) => GetHasLeadingIcon(element);

        /// <summary>
        /// Identifies the <c>Icon</c> attached property, an alias of <c>LeadingIcon</c>.
        /// Setting it updates <c>LeadingIcon</c>.
        /// </summary>
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
                new PropertyMetadata(default(PackIconKind), static (d, e) => SetLeadingIcon(d, (PackIconKind)e.NewValue)));

        /// <summary>
        /// Sets the value of the <c>Icon</c> attached property, the alias of <c>LeadingIcon</c>.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIcon(DependencyObject element, PackIconKind value) => element.SetValue(IconProperty, value);
        /// <summary>
        /// Gets the value of the <c>Icon</c> attached property, the alias of <c>LeadingIcon</c>.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetIcon(DependencyObject element) => GetLeadingIcon(element);

        /// <summary>
        /// Identifies the <c>IconSize</c> attached property, an alias of <c>LeadingIconSize</c>.
        /// Default is <c>16</c>.
        /// </summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(16.0, static (d, e) => SetLeadingIconSize(d, (double)e.NewValue)),
                IsValidLengthOrAuto);

        /// <summary>
        /// Sets the value of the <c>IconSize</c> attached property, the alias of <c>LeadingIconSize</c>.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconSize(DependencyObject element, double value) => element.SetValue(IconSizeProperty, value);
        // Round-21 F21-CMP-07: negative/infinite sizes bound into Width/Height failed
        // inside the binding; NaN stays accepted as Auto, matching the validated siblings.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }
        /// <summary>
        /// Gets the value of the <c>IconSize</c> attached property, the alias of <c>LeadingIconSize</c>.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetIconSize(DependencyObject element) => GetLeadingIconSize(element);

        #endregion Icons & Addons
        #region Footer (HelperText & Validation)

        /// <summary>
        /// Identifies the <c>HelperText</c> attached property.
        /// Text or content shown below the combo box as a hint.
        /// </summary>
        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(object),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>HelperTextMargin</c> attached property.
        /// Margin of the helper text. Default is <c>0,4,0,0</c>.
        /// </summary>
        public static readonly DependencyProperty HelperTextMarginProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextMargin",
                typeof(Thickness),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new Thickness(0, 4, 0, 0)));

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
        /// Identifies the <c>HelperTextFontWeight</c> attached property.
        /// Font weight of the helper text. Default is <c>FontWeights.Regular</c>.
        /// </summary>
        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>ShowValidationError</c> attached property.
        /// Indicates whether the validation error message is shown in place of the helper text. Default is <c>true</c>.
        /// </summary>
        public static readonly DependencyProperty ShowValidationErrorProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationError",
                typeof(bool),
                typeof(ComboBoxAssist),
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
        /// Identifies the <c>ShowValidationIcon</c> attached property.
        /// Indicates whether the validation icon is shown beside the combo box. Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty ShowValidationIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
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

        #endregion Footer
    }
}
