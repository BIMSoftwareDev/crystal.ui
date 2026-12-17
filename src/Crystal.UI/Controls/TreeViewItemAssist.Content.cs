using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TreeViewItemAssist
    {
        #region Custom Leading & Trailing Content Slots

        private static readonly DependencyPropertyKey _hasLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasLeadingContent",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasLeadingContentProperty =
            _hasLeadingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingContentProperty);
        }

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasLeadingContentPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(LeadingContentProperty);
        }

        public static void SetLeadingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingContentProperty, value);
        }

        public static readonly DependencyProperty LeadingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContentTemplate",
                typeof(DataTemplate),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static DataTemplate? GetLeadingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(LeadingContentTemplateProperty);
        }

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

        public static readonly DependencyProperty HasTrailingContentProperty =
            _hasTrailingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingContentProperty);
        }

        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasTrailingContentPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(TrailingContentProperty);
        }

        public static void SetTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentProperty, value);
        }

        public static readonly DependencyProperty TrailingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentTemplate",
                typeof(DataTemplate),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null));

        public static DataTemplate? GetTrailingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(TrailingContentTemplateProperty);
        }

        public static void SetTrailingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentTemplateProperty, value);
        }

        #endregion Custom Leading & Trailing Content Slots
    }
}
