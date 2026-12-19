using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties, commands and events at the level of a tab control;
    /// this part covers the leading and trailing slots of the tab header.
    /// </summary>
    public static partial class TabAssist
    {
        #region Header Leading & Trailing Slots

        private static readonly DependencyPropertyKey _hasHeaderLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderLeadingContent",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read-only <c>HasHeaderLeadingContent</c> attached property.</summary>
        public static readonly DependencyProperty HasHeaderLeadingContentProperty =
            _hasHeaderLeadingContentPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasHeaderLeadingContent</c> attached property for the specified element:
        /// <c>true</c> while a leading header content is set.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasHeaderLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderLeadingContentProperty);
        }

        /// <summary>Identifies the <c>HeaderLeadingContent</c> attached property.</summary>
        public static readonly DependencyProperty HeaderLeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderLeadingContent",
                typeof(object),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderLeadingContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the value of the <c>HeaderLeadingContent</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetHeaderLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderLeadingContentProperty);
        }

        /// <summary>Sets the value of the <c>HeaderLeadingContent</c> attached property, the content shown before the tab header.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderLeadingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderLeadingContentProperty, value);
        }

        /// <summary>Identifies the <c>HeaderLeadingContentTemplate</c> attached property.</summary>
        public static readonly DependencyProperty HeaderLeadingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderLeadingContentTemplate",
                typeof(DataTemplate),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>HeaderLeadingContentTemplate</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetHeaderLeadingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderLeadingContentTemplateProperty);
        }

        /// <summary>Sets the value of the <c>HeaderLeadingContentTemplate</c> attached property, the template that renders the leading header content.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderLeadingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderLeadingContentTemplateProperty, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderTrailingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderTrailingContent",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read-only <c>HasHeaderTrailingContent</c> attached property.</summary>
        public static readonly DependencyProperty HasHeaderTrailingContentProperty =
            _hasHeaderTrailingContentPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasHeaderTrailingContent</c> attached property for the specified element:
        /// <c>true</c> while a trailing header content is set.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasHeaderTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderTrailingContentProperty);
        }

        /// <summary>Identifies the <c>HeaderTrailingContent</c> attached property.</summary>
        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderTrailingContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the value of the <c>HeaderTrailingContent</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetHeaderTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderTrailingContentProperty);
        }

        /// <summary>Sets the value of the <c>HeaderTrailingContent</c> attached property, the content shown after the tab header.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderTrailingContentProperty, value);
        }

        /// <summary>Identifies the <c>HeaderTrailingContentTemplate</c> attached property.</summary>
        public static readonly DependencyProperty HeaderTrailingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContentTemplate",
                typeof(DataTemplate),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>HeaderTrailingContentTemplate</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetHeaderTrailingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderTrailingContentTemplateProperty);
        }

        /// <summary>Sets the value of the <c>HeaderTrailingContentTemplate</c> attached property, the template that renders the trailing header content.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderTrailingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderTrailingContentTemplateProperty, value);
        }

        #endregion Header Leading & Trailing Slots

    }
}
