using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static class ListViewItemAssist
    {
        private static readonly CornerRadius _defaultCornerRadius = new(6.0);
        private static readonly CornerRadius _defaultIndicatorCornerRadius = new(2.0);
        private static readonly Thickness _defaultIndicatorMargin = new(0, 4, 4, 4);

        #region CornerRadius

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    _defaultCornerRadius,
                    FrameworkPropertyMetadataOptions.Inherits));

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        #endregion CornerRadius

        #region State Brushes & Typography

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        public static readonly DependencyProperty SelectedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedBackground",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetSelectedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedBackgroundProperty);
        }

        public static void SetSelectedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedBackgroundProperty, value);
        }

        public static readonly DependencyProperty SelectedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedForeground",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetSelectedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedForegroundProperty);
        }

        public static void SetSelectedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedForegroundProperty, value);
        }

        public static readonly DependencyProperty SelectedFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectedFontWeight",
                typeof(FontWeight),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    FontWeights.Normal,
                    FrameworkPropertyMetadataOptions.Inherits));

        public static FontWeight GetSelectedFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(SelectedFontWeightProperty);
        }

        public static void SetSelectedFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedFontWeightProperty, value);
        }

        #endregion State Brushes & Typography

        #region Selection Indicator (Per-Item Brush & Geometry)

        /// <summary>
        /// Индивидуальная кисть индикатора для конкретного элемента списка.
        /// Если равна null, используется унаследованная кисть ListViewAssist.SelectionIndicatorBrush.
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorWidth",
                typeof(double),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.Inherits),
                IsValidNonNegativeDouble);

        public static double GetSelectionIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorWidthProperty);
        }

        public static void SetSelectionIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorWidthProperty, value);
        }

        /// <summary>
        /// Высота индикатора. По умолчанию double.NaN (растягивается по высоте строки с учётом SelectionIndicatorMargin).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorHeight",
                typeof(double),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.Inherits),
                IsValidLengthOrAuto);

        public static double GetSelectionIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorHeightProperty);
        }

        public static void SetSelectionIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorHeightProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorCornerRadius",
                typeof(CornerRadius),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    _defaultIndicatorCornerRadius,
                    FrameworkPropertyMetadataOptions.Inherits));

        public static CornerRadius GetSelectionIndicatorCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(SelectionIndicatorCornerRadiusProperty);
        }

        public static void SetSelectionIndicatorCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorMarginProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorMargin",
                typeof(Thickness),
                typeof(ListViewItemAssist),
                new FrameworkPropertyMetadata(
                    _defaultIndicatorMargin,
                    FrameworkPropertyMetadataOptions.Inherits));

        public static Thickness GetSelectionIndicatorMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(SelectionIndicatorMarginProperty);
        }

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