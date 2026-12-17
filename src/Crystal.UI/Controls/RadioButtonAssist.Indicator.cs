using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class RadioButtonAssist
    {
        #region Indicator Geometry & Brushes

        public static readonly DependencyProperty IndicatorSizeProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(16.0));

        public static double GetIndicatorSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorSizeProperty);
        }

        public static void SetIndicatorSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorSizeProperty, value);
        }

        public static readonly DependencyProperty DotSizeProperty =
            DependencyProperty.RegisterAttached(
                "DotSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(6.0));

        public static double GetDotSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(DotSizeProperty);
        }

        public static void SetDotSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DotSizeProperty, value);
        }

        /// <summary>
        /// Радиус скругления контейнера для карточного стиля CrystalCardRadioButton.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(new CornerRadius(8.0)));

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

        public static readonly DependencyProperty CheckedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedBackground",
                typeof(Brush),
                typeof(RadioButtonAssist),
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
                typeof(RadioButtonAssist),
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

        #endregion Indicator Geometry & Brushes
    }
}
