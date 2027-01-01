using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that show a small counter chip in the header of a <c>TabItem</c>.
    /// </summary>
    public static partial class TabItemAssist
    {
        #region Counter

        /// <summary>
        /// Whether the tab item shows the counter chip. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty HasCounterProperty =
            DependencyProperty.RegisterAttached(
                "HasCounter",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets the value of the <c>HasCounter</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterProperty);
        }

        /// <summary>
        /// Sets the value of the <c>HasCounter</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasCounter(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HasCounterProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Text of the counter chip of the tab item, for example a number of open documents.
        /// </summary>
        public static readonly DependencyProperty CounterProperty =
            DependencyProperty.RegisterAttached(
                "Counter",
                typeof(string),
                typeof(TabItemAssist),
                new PropertyMetadata(null, OnCounterChanged));

        /// <summary>
        /// Gets the value of the <c>Counter</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetCounter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (string?)element.GetValue(CounterProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Counter</c> attached property.
        /// </summary>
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
                d.SetCurrentValue(HasCounterProperty, TabAssist.BooleanBoxes.Box(hasValue));
            }
        }

        private static readonly DependencyPropertyKey _hasCounterBackgroundPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasCounterBackground",
                typeof(bool),
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the <c>HasCounterBackground</c> attached property.
        /// </summary>
        public static readonly DependencyProperty HasCounterBackgroundProperty =
            _hasCounterBackgroundPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasCounterBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterBackgroundProperty);
        }

        /// <summary>
        /// Background brush of the counter chip; when <c>null</c> the theme chip brush is used.
        /// </summary>
        public static readonly DependencyProperty CounterBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterBackground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterBackgroundPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>
        /// Gets the value of the <c>CounterBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetCounterBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterBackgroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CounterBackground</c> attached property.
        /// </summary>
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
                typeof(TabItemAssist),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the <c>HasCounterForeground</c> attached property.
        /// </summary>
        public static readonly DependencyProperty HasCounterForegroundProperty =
            _hasCounterForegroundPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasCounterForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [Browsable(false)]
        public static bool GetHasCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasCounterForegroundProperty);
        }

        /// <summary>
        /// Foreground brush of the counter chip text; when <c>null</c> the theme foreground is used.
        /// </summary>
        public static readonly DependencyProperty CounterForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CounterForeground",
                typeof(Brush),
                typeof(TabItemAssist),
                new PropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasCounterForegroundPropertyKey, TabAssist.BooleanBoxes.Box(e.NewValue is not null))));

        /// <summary>
        /// Gets the value of the <c>CounterForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetCounterForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CounterForegroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CounterForeground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCounterForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CounterForegroundProperty, value);
        }

        #endregion Counter
    }
}
