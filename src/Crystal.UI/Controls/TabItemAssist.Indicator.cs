using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties that configure the selection indicator of a <c>TabItem</c>: its visibility, brush, width, height, corner radius and margin.</summary>
    public static partial class TabItemAssist
    {
        #region Selection Indicator (Vertical Left Pill — ListViewItem Style)

        /// <summary>Identifies the <c>ShowSelectionIndicator</c> attached property.</summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.BooleanBoxes.TrueBox));

        /// <summary>Gets whether the selection indicator is shown for the specified element; the default is <c>true</c>.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        /// <summary>Sets whether the selection indicator is shown for the tab.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Individual side indicator brush for a specific tab.
        /// When null, the brush of the parent TabControl is used (SelectionIndicatorBrush / IndicatorBrush).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the value of the <c>SelectionIndicatorBrush</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        /// <summary>Sets the value of the <c>SelectionIndicatorBrush</c> attached property.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        /// <summary>Identifies the <c>SelectionIndicatorWidth</c> attached property.</summary>
        public static readonly DependencyProperty SelectionIndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorWidth",
                typeof(double),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(4.0),
                TabAssist.IsValidNonNegativeDouble);

        /// <summary>Gets the width of the selection indicator for the specified element; the default is 4.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetSelectionIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorWidthProperty);
        }

        /// <summary>Sets the width of the selection indicator of the tab.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorWidthProperty, value);
        }

        /// <summary>
        /// Height of the side indicator. Defaults to double.NaN (stretches over the tab height with SelectionIndicatorMargin).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorHeight",
                typeof(double),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(double.NaN),
                TabAssist.IsValidLengthOrAuto);

        /// <summary>Gets the height of the selection indicator for the specified element; <c>NaN</c>, the default, stretches it over the tab height.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetSelectionIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorHeightProperty);
        }

        /// <summary>Sets the height of the selection indicator of the tab.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorHeightProperty, value);
        }

        /// <summary>Identifies the <c>SelectionIndicatorCornerRadius</c> attached property.</summary>
        public static readonly DependencyProperty SelectionIndicatorCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorCornerRadius",
                typeof(CornerRadius),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.DefaultIndicatorCornerRadius));

        /// <summary>Gets the corner radius of the selection indicator for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CornerRadius GetSelectionIndicatorCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(SelectionIndicatorCornerRadiusProperty);
        }

        /// <summary>Sets the corner radius of the selection indicator of the tab.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorCornerRadiusProperty, value);
        }

        /// <summary>Identifies the <c>SelectionIndicatorMargin</c> attached property.</summary>
        public static readonly DependencyProperty SelectionIndicatorMarginProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorMargin",
                typeof(Thickness),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.DefaultIndicatorMargin));

        /// <summary>Gets the margin of the selection indicator for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetSelectionIndicatorMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(SelectionIndicatorMarginProperty);
        }

        /// <summary>Sets the margin of the selection indicator of the tab.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorMarginProperty, value);
        }

        #endregion Selection Indicator (Vertical Left Pill — ListViewItem Style)
    }
}
