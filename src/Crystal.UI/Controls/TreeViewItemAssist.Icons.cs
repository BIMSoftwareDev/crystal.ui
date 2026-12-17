using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TreeViewItemAssist
    {
        #region Leading & Expanded Icons

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasLeadingIconProperty);
        }

        public static void SetHasLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasLeadingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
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
                d.SetCurrentValue(HasLeadingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty HasExpandedLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasExpandedLeadingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasExpandedLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasExpandedLeadingIconProperty);
        }

        public static void SetHasExpandedLeadingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasExpandedLeadingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Альтернативная иконка для раскрытого родительского узла (например, <c>FolderOpen</c>).
        /// </summary>
        public static readonly DependencyProperty ExpandedLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "ExpandedLeadingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(default(PackIconKind), OnExpandedLeadingIconChanged));

        public static PackIconKind GetExpandedLeadingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (PackIconKind)element.GetValue(ExpandedLeadingIconProperty);
        }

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

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(TreeViewItemAssist),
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
                typeof(TreeViewItemAssist),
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

        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasTrailingIcon(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasTrailingIconProperty);
        }

        public static void SetHasTrailingIcon(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasTrailingIconProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TreeViewItemAssist),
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
                d.SetCurrentValue(HasTrailingIconProperty, TreeViewAssist.BooleanBoxes.TrueBox);
        }

        public static readonly DependencyProperty TrailingIconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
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

        #endregion Leading & Expanded Icons
    }
}
