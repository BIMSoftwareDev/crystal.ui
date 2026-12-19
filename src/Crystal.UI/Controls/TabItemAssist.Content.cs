using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties of a <c>TabItem</c> that add custom content before and after the tab header.</summary>
    public static partial class TabItemAssist
    {
        #region Custom Leading & Trailing Content

        private static readonly DependencyPropertyKey _hasLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasLeadingContent",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>Identifies the attached read-only property that says whether the tab item has leading content.</summary>
        public static readonly DependencyProperty HasLeadingContentProperty =
            _hasLeadingContentPropertyKey.DependencyProperty;

        /// <summary>Gets whether the tab item has custom content before its header.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingContentProperty);
        }

        /// <summary>Identifies the attached property that holds the content placed before the tab header.</summary>
        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasLeadingContentPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the content placed before the tab header.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetLeadingContent(DependencyObject element)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            return element.GetValue(LeadingContentProperty);
        }

        /// <summary>Sets the content placed before the tab header.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLeadingContent(DependencyObject element, object? value)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            element.SetValue(LeadingContentProperty, value);
        }

        private static readonly DependencyPropertyKey _hasTrailingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasTrailingContent",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>Identifies the attached read-only property that says whether the tab item has trailing content.</summary>
        public static readonly DependencyProperty HasTrailingContentProperty =
            _hasTrailingContentPropertyKey.DependencyProperty;

        /// <summary>Gets whether the tab item has custom content after its header.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingContentProperty);
        }

        /// <summary>Identifies the attached property that holds the content placed after the tab header.</summary>
        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasTrailingContentPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the content placed after the tab header.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(TrailingContentProperty);
        }

        /// <summary>Sets the content placed after the tab header.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentProperty, value);
        }

        #endregion Custom Leading & Trailing Content
    }
}
