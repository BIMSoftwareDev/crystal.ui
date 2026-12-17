using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TabItemAssist
    {
        #region Leading & Trailing Icons

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static bool GetHasLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingIconProperty);
        }

        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TabItemAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static PackIconKind GetLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(LeadingIconProperty);
        }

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

        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static bool GetHasTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingIconProperty);
        }

        public static void SetHasTrailingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasTrailingIconProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TabItemAssist),
                new PropertyMetadata(default(PackIconKind), OnTrailingIconChanged));

        public static PackIconKind GetTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(TrailingIconProperty);
        }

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

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(TabItemAssist),
                new PropertyMetadata(16.0));

        public static double GetIconSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IconSizeProperty);
        }

        public static void SetIconSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty LeadingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static Brush? GetLeadingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(LeadingIconForegroundProperty);
        }

        public static void SetLeadingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(LeadingIconForegroundProperty, value);
        }

        public static readonly DependencyProperty TrailingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(null));

        public static Brush? GetTrailingIconForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(TrailingIconForegroundProperty);
        }

        public static void SetTrailingIconForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingIconForegroundProperty, value);
        }

        #endregion Leading & Trailing Icons
    }
}
