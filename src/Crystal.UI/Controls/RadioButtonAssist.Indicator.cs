using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Provides attached properties that configure the indicator, the card style and the brushes of a radio button.</summary>
    public static partial class RadioButtonAssist
    {
        #region Indicator Geometry & Brushes

        /// <summary>Identifies the <c>IndicatorSize</c> attached property.</summary>
        public static readonly DependencyProperty IndicatorSizeProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(16.0));

        /// <summary>Gets the value of the <c>IndicatorSize</c> attached property for the specified element.</summary>
        public static double GetIndicatorSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorSizeProperty);
        }

        /// <summary>Sets the value of the <c>IndicatorSize</c> attached property, the size of the radio indicator circle; sixteen device independent pixels by default.</summary>
        public static void SetIndicatorSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorSizeProperty, value);
        }

        /// <summary>Identifies the <c>DotSize</c> attached property.</summary>
        public static readonly DependencyProperty DotSizeProperty =
            DependencyProperty.RegisterAttached(
                "DotSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(6.0));

        /// <summary>Gets the value of the <c>DotSize</c> attached property for the specified element.</summary>
        public static double GetDotSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(DotSizeProperty);
        }

        /// <summary>Sets the value of the <c>DotSize</c> attached property, the size of the dot inside the selected radio indicator; six device independent pixels by default.</summary>
        public static void SetDotSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DotSizeProperty, value);
        }

        /// <summary>
        /// Container corner radius for the CrystalCardRadioButton card style.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(new CornerRadius(8.0)));

        /// <summary>Gets the value of the <c>CornerRadius</c> attached property for the specified element.</summary>
        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        /// <summary>Sets the value of the <c>CornerRadius</c> attached property, the corner radius of the container of the card style radio button.</summary>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        /// <summary>Identifies the <c>CheckedBackground</c> attached property.</summary>
        public static readonly DependencyProperty CheckedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedBackground",
                typeof(Brush),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>CheckedBackground</c> attached property for the specified element.</summary>
        public static Brush? GetCheckedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedBackgroundProperty);
        }

        /// <summary>Sets the value of the <c>CheckedBackground</c> attached property, the background brush of the radio button while it is checked.</summary>
        public static void SetCheckedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>CheckedForeground</c> attached property.</summary>
        public static readonly DependencyProperty CheckedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedForeground",
                typeof(Brush),
                typeof(RadioButtonAssist),
                new PropertyMetadata(null));

        /// <summary>Gets the value of the <c>CheckedForeground</c> attached property for the specified element.</summary>
        public static Brush? GetCheckedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedForegroundProperty);
        }

        /// <summary>Sets the value of the <c>CheckedForeground</c> attached property, the foreground brush of the radio button while it is checked.</summary>
        public static void SetCheckedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedForegroundProperty, value);
        }

        #endregion Indicator Geometry & Brushes
    }
}
