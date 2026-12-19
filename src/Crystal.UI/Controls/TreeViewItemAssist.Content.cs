using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that customize the content of a <c>TreeViewItem</c>.
    /// </summary>
    public static partial class TreeViewItemAssist
    {
        #region Custom Leading & Trailing Content Slots

        private static readonly DependencyPropertyKey _hasLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasLeadingContent",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the read-only attached property that says whether a leading content is set.
        /// </summary>
        public static readonly DependencyProperty HasLeadingContentProperty =
            _hasLeadingContentPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether a leading content is set for the tree view item.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingContentProperty);
        }

        /// <summary>
        /// Identifies the attached property that holds the content shown before the header of the tree view item.
        /// </summary>
        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasLeadingContentPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>
        /// Gets the content shown before the header of the tree view item.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(LeadingContentProperty);
        }

        /// <summary>
        /// Sets the content shown before the header of the tree view item; a non-null value also marks the leading content as present.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingContentProperty, value);
        }

        /// <summary>
        /// Identifies the attached property that holds the data template used to display the leading content.
        /// </summary>
        public static readonly DependencyProperty LeadingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContentTemplate",
                typeof(DataTemplate),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the data template used to display the leading content.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetLeadingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(LeadingContentTemplateProperty);
        }

        /// <summary>
        /// Sets the data template used to display the leading content.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingContentTemplateProperty, value);
        }

        private static readonly DependencyPropertyKey _hasTrailingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasTrailingContent",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the read-only attached property that says whether a trailing content is set.
        /// </summary>
        public static readonly DependencyProperty HasTrailingContentProperty =
            _hasTrailingContentPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether a trailing content is set for the tree view item.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingContentProperty);
        }

        /// <summary>
        /// Identifies the attached property that holds the content shown after the header of the tree view item.
        /// </summary>
        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasTrailingContentPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>
        /// Gets the content shown after the header of the tree view item.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(TrailingContentProperty);
        }

        /// <summary>
        /// Sets the content shown after the header of the tree view item; a non-null value also marks the trailing content as present.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentProperty, value);
        }

        /// <summary>
        /// Identifies the attached property that holds the data template used to display the trailing content.
        /// </summary>
        public static readonly DependencyProperty TrailingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentTemplate",
                typeof(DataTemplate),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the data template used to display the trailing content.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetTrailingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(TrailingContentTemplateProperty);
        }

        /// <summary>
        /// Sets the data template used to display the trailing content.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentTemplateProperty, value);
        }

        #endregion Custom Leading & Trailing Content Slots
    }
}
