using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class CheckBoxAssist
    {
        #region Size & Layout

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CheckBoxSize),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(CheckBoxSize.Md));

        public static CheckBoxSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CheckBoxSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CheckBoxSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ContentPlacementProperty =
            DependencyProperty.RegisterAttached(
                "ContentPlacement",
                typeof(CheckBoxContentPlacement),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(CheckBoxContentPlacement.Right));

        public static CheckBoxContentPlacement GetContentPlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CheckBoxContentPlacement)element.GetValue(ContentPlacementProperty);
        }

        public static void SetContentPlacement(DependencyObject element, CheckBoxContentPlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ContentPlacementProperty, value);
        }

        #endregion Size & Layout
        #region Indicator Geometry & Brushes

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(new CornerRadius(4.0)));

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

        public static readonly DependencyProperty IndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorWidth",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(16.0));

        public static double GetIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorWidthProperty);
        }

        public static void SetIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorWidthProperty, value);
        }

        public static readonly DependencyProperty IndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorHeight",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(16.0));

        public static double GetIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorHeightProperty);
        }

        public static void SetIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorHeightProperty, value);
        }

        public static readonly DependencyProperty ThumbSizeProperty =
            DependencyProperty.RegisterAttached(
                "ThumbSize",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(14.0));

        public static double GetThumbSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ThumbSizeProperty);
        }

        public static void SetThumbSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbSizeProperty, value);
        }

        public static readonly DependencyProperty CheckedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedBackground",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        public static Brush? GetCheckedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedBackgroundProperty);
        }

        public static void SetCheckedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedBackgroundProperty, value);
        }

        public static readonly DependencyProperty CheckedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedForeground",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        public static Brush? GetCheckedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedForegroundProperty);
        }

        public static void SetCheckedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedForegroundProperty, value);
        }

        public static readonly DependencyProperty ThumbBrushProperty =
            DependencyProperty.RegisterAttached(
                "ThumbBrush",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        public static Brush? GetThumbBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ThumbBrushProperty);
        }

        public static void SetThumbBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbBrushProperty, value);
        }

        /// <summary>
        /// Нормализованный прогресс положения бегунка Switch (0.0 — выкл, 0.5 — неопределённо, 1.0 — вкл).
        /// Анимируется через VisualStateManager без привязки к пиксельным размерам.
        /// </summary>
        public static readonly DependencyProperty ThumbProgressProperty =
            DependencyProperty.RegisterAttached(
                "ThumbProgress",
                typeof(double),
                typeof(CheckBoxAssist),
                new PropertyMetadata(0.0));

        public static double GetThumbProgress(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ThumbProgressProperty);
        }

        public static void SetThumbProgress(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbProgressProperty, value);
        }

        #endregion Indicator Geometry & Brushes
    }
}
