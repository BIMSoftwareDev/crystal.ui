using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TreeViewItemAssist
    {
        #region Counter Badge

        public static readonly DependencyProperty HasCounterProperty =
            DependencyProperty.RegisterAttached(
                "HasCounter",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static bool GetHasCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterProperty);
        }

        public static void SetHasCounter(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasCounterProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CounterProperty =
            DependencyProperty.RegisterAttached(
                "Counter",
                typeof(string),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null, OnCounterChanged));

        public static string? GetCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(CounterProperty);
        }

        public static void SetCounter(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterProperty, value);
        }

        private static void OnCounterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasCounterProperty) == DependencyProperty.UnsetValue)
            {
                var hasValue = e.NewValue is string s && !string.IsNullOrEmpty(s);
                d.SetCurrentValue(HasCounterProperty, TreeViewAssist.BooleanBoxes.Box(hasValue));
            }
        }

        private static readonly DependencyPropertyKey _hasCounterBackgroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterBackground",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasCounterBackgroundProperty =
            _hasCounterBackgroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterBackgroundProperty);
        }

        public static readonly DependencyProperty CounterBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterBackground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterBackgroundPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static Brush? GetCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterBackgroundProperty);
        }

        public static void SetCounterBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterBackgroundProperty, value);
        }

        private static readonly DependencyPropertyKey _hasCounterForegroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterForeground",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasCounterForegroundProperty =
            _hasCounterForegroundPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterForegroundProperty);
        }

        public static readonly DependencyProperty CounterForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterForegroundPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        public static Brush? GetCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterForegroundProperty);
        }

        public static void SetCounterForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterForegroundProperty, value);
        }

        #endregion Counter Badge
    }
}
