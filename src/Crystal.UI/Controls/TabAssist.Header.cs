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
    public static partial class TabAssist
    {
        #region Header Leading & Trailing Slots

        private static readonly DependencyPropertyKey _hasHeaderLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderLeadingContent",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderLeadingContentProperty =
            _hasHeaderLeadingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderLeadingContentProperty);
        }

        public static readonly DependencyProperty HeaderLeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderLeadingContent",
                typeof(object),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderLeadingContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetHeaderLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderLeadingContentProperty);
        }

        public static void SetHeaderLeadingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderLeadingContentProperty, value);
        }

        public static readonly DependencyProperty HeaderLeadingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderLeadingContentTemplate",
                typeof(DataTemplate),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetHeaderLeadingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderLeadingContentTemplateProperty);
        }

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

        public static readonly DependencyProperty HasHeaderTrailingContentProperty =
            _hasHeaderTrailingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderTrailingContentProperty);
        }

        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderTrailingContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetHeaderTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderTrailingContentProperty);
        }

        public static void SetHeaderTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderTrailingContentProperty, value);
        }

        public static readonly DependencyProperty HeaderTrailingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContentTemplate",
                typeof(DataTemplate),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetHeaderTrailingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderTrailingContentTemplateProperty);
        }

        public static void SetHeaderTrailingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderTrailingContentTemplateProperty, value);
        }

        #endregion Header Leading & Trailing Slots

    }
}
