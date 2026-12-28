using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that give a <c>TreeViewItem</c> a leading icon, an expanded-state icon, a trailing icon and their colors.
    /// </summary>
    public static partial class TreeViewItemAssist
    {
        #region Leading & Expanded Icons

        /// <summary>
        /// Whether the icon in front of the header content is shown. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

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
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Glyph of the icon in front of the header content; setting it shows the icon unless the visibility flag is set explicitly.
        /// </summary>
        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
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
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasLeadingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        /// <summary>
        /// Whether the icon shown while the node is expanded is visible. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty HasExpandedLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasExpandedLeadingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets the value of the <c>HasExpandedLeadingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasExpandedLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasExpandedLeadingIconProperty);
        }

        /// <summary>
        /// Sets the value of the <c>HasExpandedLeadingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasExpandedLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasExpandedLeadingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Alternative icon for an expanded parent node (for example, <c>FolderOpen</c>).
        /// </summary>
        public static readonly DependencyProperty ExpandedLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "ExpandedLeadingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(default(PackIconKind), OnExpandedLeadingIconChanged));

        /// <summary>
        /// Gets the value of the <c>ExpandedLeadingIcon</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetExpandedLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(ExpandedLeadingIconProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ExpandedLeadingIcon</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetExpandedLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ExpandedLeadingIconProperty, value);
        }

        private static void OnExpandedLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasExpandedLeadingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasExpandedLeadingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        /// <summary>
        /// Size of the icons of the tree view item, in device-independent pixels. 16 by default.
        /// </summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(16.0),
                IsValidLengthOrAuto);

        // Round-21 F21-CMP-07: negative/infinite sizes bound into Width/Height failed
        // inside the binding; NaN stays accepted as Auto, matching the validated siblings.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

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
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconSizeProperty, value);
        }

        /// <summary>
        /// Brush of the leading icon; when <c>null</c> the theme foreground is used.
        /// </summary>
        public static readonly DependencyProperty LeadingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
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
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconForegroundProperty, value);
        }

        /// <summary>
        /// Whether the icon after the header content is shown. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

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
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasTrailingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasTrailingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Glyph of the icon after the header content; setting it shows the icon unless the visibility flag is set explicitly.
        /// </summary>
        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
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
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconProperty, value);
        }

        private static void OnTrailingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasTrailingIconProperty) == DependencyProperty.UnsetValue)
                d.SetCurrentValue(HasTrailingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        /// <summary>
        /// Brush of the trailing icon; when <c>null</c> the theme muted foreground is used.
        /// </summary>
        public static readonly DependencyProperty TrailingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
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
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconForegroundProperty, value);
        }

        #endregion Leading & Expanded Icons
    }
}
