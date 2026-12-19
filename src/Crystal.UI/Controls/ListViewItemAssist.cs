using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties of a <c>ListViewItem</c>: its corner radius, hover and selection brushes and typography,
    /// and the brush and geometry of its selection indicator.
    /// </summary>
    public static class ListViewItemAssist
    {
        private static readonly CornerRadius _defaultCornerRadius = new(6.0);
        private static readonly CornerRadius _defaultIndicatorCornerRadius = new(2.0);
        private static readonly Thickness _defaultIndicatorMargin = new(0, 4, 4, 4);

        #region CornerRadius

        /// <summary>Identifies the attached property that holds the corner radius of the list item. The value is inherited by the row.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    _defaultCornerRadius,
                    FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets the corner radius of the list item.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        /// <summary>Sets the corner radius of the list item.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        #endregion CornerRadius

        #region State Brushes & Typography

        /// <summary>Identifies the attached property that holds the background brush of the list item while the pointer is over it.</summary>
        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets the background brush of the list item while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        /// <summary>Sets the background brush of the list item while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        /// <summary>Identifies the attached property that holds the background brush of the selected list item.</summary>
        public static readonly DependencyProperty SelectedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedBackground",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets the background brush of the selected list item.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetSelectedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedBackgroundProperty);
        }

        /// <summary>Sets the background brush of the selected list item.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedBackgroundProperty, value);
        }

        /// <summary>Identifies the attached property that holds the foreground brush of the selected list item.</summary>
        public static readonly DependencyProperty SelectedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedForeground",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets the foreground brush of the selected list item.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetSelectedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedForegroundProperty);
        }

        /// <summary>Sets the foreground brush of the selected list item.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedForegroundProperty, value);
        }

        /// <summary>Identifies the attached property that holds the font weight of the selected list item. Default is <c>Normal</c>.</summary>
        public static readonly DependencyProperty SelectedFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectedFontWeight",
                typeof(FontWeight),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    FontWeights.Normal,
                    FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets the font weight of the selected list item.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static FontWeight GetSelectedFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(SelectedFontWeightProperty);
        }

        /// <summary>Sets the font weight of the selected list item.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectedFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedFontWeightProperty, value);
        }

        #endregion State Brushes & Typography

        #region Selection Indicator (Per-Item Brush & Geometry)

        /// <summary>
        /// Individual indicator brush for a specific list item.
        /// When null, the inherited ListViewAssist.SelectionIndicatorBrush is used.
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the brush of the selection indicator of the list item.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        /// <summary>Sets the brush of the selection indicator of the list item; <c>null</c> uses the brush inherited from the list view.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        /// <summary>Identifies the attached property that holds the width of the selection indicator. Default is <c>4.0</c>.</summary>
        public static readonly DependencyProperty SelectionIndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorWidth",
                typeof(double),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.Inherits),
                IsValidNonNegativeDouble);

        /// <summary>Gets the width of the selection indicator of the list item.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetSelectionIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorWidthProperty);
        }

        /// <summary>Sets the width of the selection indicator of the list item.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorWidthProperty, value);
        }

        /// <summary>
        /// Height of the indicator. Defaults to double.NaN (stretches over the row height with SelectionIndicatorMargin).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorHeight",
                typeof(double),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.Inherits),
                IsValidLengthOrAuto);

        /// <summary>Gets the height of the selection indicator; <c>NaN</c> stretches it over the row height.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetSelectionIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorHeightProperty);
        }

        /// <summary>Sets the height of the selection indicator; <c>NaN</c> stretches it over the row height.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorHeightProperty, value);
        }

        /// <summary>Identifies the attached property that holds the corner radius of the selection indicator. Default is <c>2.0</c>.</summary>
        public static readonly DependencyProperty SelectionIndicatorCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorCornerRadius",
                typeof(CornerRadius),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    _defaultIndicatorCornerRadius,
                    FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets the corner radius of the selection indicator.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CornerRadius GetSelectionIndicatorCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(SelectionIndicatorCornerRadiusProperty);
        }

        /// <summary>Sets the corner radius of the selection indicator.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorCornerRadiusProperty, value);
        }

        /// <summary>Identifies the attached property that holds the margin around the selection indicator. Default is <c>0,4,4,4</c>.</summary>
        public static readonly DependencyProperty SelectionIndicatorMarginProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorMargin",
                typeof(Thickness),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    _defaultIndicatorMargin,
                    FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>Gets the margin around the selection indicator.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetSelectionIndicatorMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(SelectionIndicatorMarginProperty);
        }

        /// <summary>Sets the margin around the selection indicator.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorMarginProperty, value);
        }

        #endregion Selection Indicator (Per-Item Brush & Geometry)

        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return double.IsNaN(v) || (!double.IsInfinity(v) && v >= 0.0);
        }
    }
}