using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Provides attached properties that configure the icon, the indentation and the counter badge of a tree view item.</summary>
    public static partial class TreeViewItemAssist
    {
        #region Counter Badge

        /// <summary>Identifies the <c>HasCounter</c> attached property.</summary>
        public static readonly DependencyProperty HasCounterProperty =
            DependencyProperty.RegisterAttached(
                "HasCounter",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        /// <summary>Gets the value of the <c>HasCounter</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterProperty);
        }

        /// <summary>Sets the value of the <c>HasCounter</c> attached property, which shows the counter badge of the tree view item; disabled by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasCounter(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasCounterProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>Counter</c> attached property.</summary>
        public static readonly DependencyProperty CounterProperty =
            DependencyProperty.RegisterAttached(
                "Counter",
                typeof(string),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(null, OnCounterChanged));

        /// <summary>Gets the value of the <c>Counter</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(CounterProperty);
        }

        /// <summary>Sets the value of the <c>Counter</c> attached property, the text of the counter badge; when it is not set locally, setting the text also enables <c>HasCounter</c>.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCounter(DependencyObject element, string? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterProperty, value);
        }

        private static void OnCounterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasCounterProperty) == DependencyProperty.UnsetValue)
            {
                var hasValue = e.NewValue is string s && !string.IsNullOrWhiteSpace(s);
                d.SetCurrentValue(HasCounterProperty, TreeViewAssist.BooleanBoxes.Box(hasValue));
            }
        }

        private static readonly DependencyPropertyKey _hasCounterBackgroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterBackground",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasCounterBackground</c> attached property.</summary>
        public static readonly DependencyProperty HasCounterBackgroundProperty =
            _hasCounterBackgroundPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the counter badge of the element has a background brush of its own.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterBackgroundProperty);
        }

        /// <summary>Identifies the <c>CounterBackground</c> attached property.</summary>
        public static readonly DependencyProperty CounterBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterBackground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterBackgroundPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the value of the <c>CounterBackground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterBackgroundProperty);
        }

        /// <summary>Sets the value of the <c>CounterBackground</c> attached property, the background brush of the counter badge.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>Identifies the read only <c>HasCounterForeground</c> attached property.</summary>
        public static readonly DependencyProperty HasCounterForegroundProperty =
            _hasCounterForegroundPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the counter badge of the element has a foreground brush of its own.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterForegroundProperty);
        }

        /// <summary>Identifies the <c>CounterForeground</c> attached property.</summary>
        public static readonly DependencyProperty CounterForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterForeground",
                typeof(Brush),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterForegroundPropertyKey, TreeViewAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>Gets the value of the <c>CounterForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterForegroundProperty);
        }

        /// <summary>Sets the value of the <c>CounterForeground</c> attached property, the foreground brush of the counter badge.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCounterForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterForegroundProperty, value);
        }

        #endregion Counter Badge
    }
}
