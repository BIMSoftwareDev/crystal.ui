using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TabItemAssist
    {
        #region Custom Leading & Trailing Content

        private static readonly DependencyPropertyKey _hasLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasLeadingContent",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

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
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasLeadingContentPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetLeadingContent(DependencyObject element)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            return element.GetValue(LeadingContentProperty);
        }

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
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasTrailingContentPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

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

        #endregion Custom Leading & Trailing Content
    }
}
