using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that add a leading and a trailing icon to the header of a <c>TabItem</c>.
    /// </summary>
    public static partial class TabItemAssist
    {
        #region Leading & Trailing Icons

        /// <summary>
        /// Identifies the <c>HasLeadingIcon</c> attached property.
        /// Indicates whether the header shows a leading icon. Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets the value of the <c>HasLeadingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingIconProperty);
        }

        /// <summary>
        /// Sets the value of the <c>HasLeadingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>LeadingIcon</c> attached property.
        /// The icon kind shown before the header text; setting it turns <c>HasLeadingIcon</c> on unless that property was set locally.
        /// </summary>
        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TabItemAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        /// <summary>
        /// Gets the value of the <c>LeadingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(LeadingIconProperty);
        }

        /// <summary>
        /// Sets the value of the <c>LeadingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasLeadingIconProperty, TabAssist.BooleanBoxes.TrueBox);
        }

        /// <summary>
        /// Identifies the <c>HasTrailingIcon</c> attached property.
        /// Indicates whether the header shows a trailing icon. Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets the value of the <c>HasTrailingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingIconProperty);
        }

        /// <summary>
        /// Sets the value of the <c>HasTrailingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHasTrailingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasTrailingIconProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>TrailingIcon</c> attached property.
        /// The icon kind shown after the header text; setting it turns <c>HasTrailingIcon</c> on unless that property was set locally.
        /// </summary>
        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TabItemAssist),
                new PropertyMetadata(default(PackIconKind), OnTrailingIconChanged));

        /// <summary>
        /// Gets the value of the <c>TrailingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(TrailingIconProperty);
        }

        /// <summary>
        /// Sets the value of the <c>TrailingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTrailingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconProperty, value);
        }

        private static void OnTrailingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasTrailingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasTrailingIconProperty, TabAssist.BooleanBoxes.TrueBox);
        }

        /// <summary>
        /// Identifies the <c>IconSize</c> attached property.
        /// Size of the header icons in device-independent pixels. Default is <c>16</c>.
        /// </summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(TabItemAssist),
                new PropertyMetadata(16.0),
                TabAssist.IsValidLengthOrAuto);

        /// <summary>
        /// Gets the value of the <c>IconSize</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetIconSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IconSizeProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IconSize</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconSizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>LeadingIconForeground</c> attached property.
        /// Brush of the leading icon; <c>null</c> uses the foreground brush of the header.
        /// </summary>
        public static readonly DependencyProperty LeadingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>LeadingIconForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetLeadingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(LeadingIconForegroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>LeadingIconForeground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLeadingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>TrailingIconForeground</c> attached property.
        /// Brush of the trailing icon; <c>null</c> uses the foreground brush of the header.
        /// </summary>
        public static readonly DependencyProperty TrailingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>TrailingIconForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetTrailingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(TrailingIconForegroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>TrailingIconForeground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTrailingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconForegroundProperty, value);
        }

        #endregion Leading & Trailing Icons
    }
}
