using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties for appearance, header slots, animation and grouping of an <c>Expander</c>;
    /// this part covers the leading icon and the icon in the header.
    /// </summary>
    public static partial class ExpanderAssist
    {
        #region Icon & LeadingIcon

        /// <summary>Identifies the <c>HasLeadingIcon</c> attached property.</summary>
        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets whether the expander shows a leading icon before its header.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingIconProperty);
        }

        /// <summary>Sets whether the expander shows a leading icon before its header.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>LeadingIcon</c> attached property.</summary>
        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        /// <summary>Gets the pack icon shown before the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PackIconKind GetLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(LeadingIconProperty);
        }

        /// <summary>Sets the pack icon shown before the header of the expander; setting it turns <c>HasLeadingIcon</c> on.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!GetHasLeadingIcon(d))
                d.SetCurrentValue(HasLeadingIconProperty, BooleanBoxes.TrueBox);
        }

        private static readonly DependencyPropertyKey _hasIconPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasIcon",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read-only <c>HasIcon</c> attached property.</summary>
        public static readonly DependencyProperty HasIconProperty = _hasIconPropertyKey.DependencyProperty;

        /// <summary>Gets whether an icon is set on the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasIconProperty);
        }

        /// <summary>Identifies the <c>Icon</c> attached property.</summary>
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasIconPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the icon shown in the header of the expander: a pack icon or any other content.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(IconProperty);
        }

        /// <summary>Sets the icon shown in the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIcon(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconProperty, value);
        }

        /// <summary>Identifies the <c>IconTemplate</c> attached property.</summary>
        public static readonly DependencyProperty IconTemplateProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplate",
                typeof(DataTemplate),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the template that renders the header icon of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetIconTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(IconTemplateProperty);
        }

        /// <summary>Sets the template that renders the header icon of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIconTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconTemplateProperty, value);
        }

        /// <summary>Identifies the <c>IconTemplateSelector</c> attached property.</summary>
        public static readonly DependencyProperty IconTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "IconTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the selector that chooses the template of the header icon at run time.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplateSelector? GetIconTemplateSelector(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplateSelector?)element.GetValue(IconTemplateSelectorProperty);
        }

        /// <summary>Sets the selector that chooses the template of the header icon at run time.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIconTemplateSelector(DependencyObject element, DataTemplateSelector? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconTemplateSelectorProperty, value);
        }

        /// <summary>Identifies the <c>IconForeground</c> attached property.</summary>
        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets the brush that paints the header icon of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IconForegroundProperty);
        }

        /// <summary>Sets the brush that paints the header icon of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconForegroundProperty, value);
        }

        /// <summary>Identifies the <c>IconSize</c> attached property.</summary>
        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidLengthOrAuto);

        /// <summary>Gets the size of the header icon of the expander; the default is 16.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static double GetIconSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IconSizeProperty);
        }

        /// <summary>Sets the size of the header icon of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconSizeProperty, value);
        }

        /// <summary>Identifies the <c>IconMargin</c> attached property.</summary>
        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.RegisterAttached(
                "IconMargin",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 0, 8, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the margin around the header icon of the expander; by default 8 units on the right keep the header text apart.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetIconMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(IconMarginProperty);
        }

        /// <summary>Sets the margin around the header icon of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIconMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconMarginProperty, value);
        }

        #endregion Icon & LeadingIcon


    }
}
