using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties for appearance, header slots, animation and grouping of an <c>Expander</c>;
    /// this part covers the action element placed at the right end of the header.
    /// </summary>
    public static partial class ExpanderAssist
    {
        #region HeaderAction

        private static readonly DependencyPropertyKey _hasHeaderActionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderAction",
                typeof(bool),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read-only <c>HasHeaderAction</c> attached property.</summary>
        public static readonly DependencyProperty HasHeaderActionProperty = _hasHeaderActionPropertyKey.DependencyProperty;

        /// <summary>Gets whether the header of the expander shows an action element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasHeaderAction(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderActionProperty);
        }

        /// <summary>Identifies the <c>HeaderAction</c> attached property.</summary>
        public static readonly DependencyProperty HeaderActionProperty =
            DependencyProperty.RegisterAttached(
                "HeaderAction",
                typeof(object),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderActionPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the action element shown at the right end of the header of the expander, usually a button.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetHeaderAction(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderActionProperty);
        }

        /// <summary>Sets the action element shown at the right end of the header of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderAction(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionProperty, value);
        }

        /// <summary>Identifies the <c>HeaderActionTemplate</c> attached property.</summary>
        public static readonly DependencyProperty HeaderActionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplate",
                typeof(DataTemplate),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the template that renders the header action of the expander.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetHeaderActionTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderActionTemplateProperty);
        }

        /// <summary>Sets the template that renders the header action of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderActionTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionTemplateProperty, value);
        }

        /// <summary>Identifies the <c>HeaderActionTemplateSelector</c> attached property.</summary>
        public static readonly DependencyProperty HeaderActionTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the selector that chooses the template of the header action at run time.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplateSelector? GetHeaderActionTemplateSelector(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplateSelector?)element.GetValue(HeaderActionTemplateSelectorProperty);
        }

        /// <summary>Sets the selector that chooses the template of the header action at run time.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderActionTemplateSelector(DependencyObject element, DataTemplateSelector? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionTemplateSelectorProperty, value);
        }

        /// <summary>Identifies the <c>HeaderActionMargin</c> attached property.</summary>
        public static readonly DependencyProperty HeaderActionMarginProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionMargin",
                typeof(Thickness),
                typeof(ExpanderAssist),
                new FrameworkPropertyMetadata(new Thickness(8, 0, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>Gets the margin around the header action of the expander; by default 8 units on the left keep it apart from the header text.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetHeaderActionMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(HeaderActionMarginProperty);
        }

        /// <summary>Sets the margin around the header action of the expander.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderActionMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderActionMarginProperty, value);
        }

        #endregion HeaderAction
    }
}
