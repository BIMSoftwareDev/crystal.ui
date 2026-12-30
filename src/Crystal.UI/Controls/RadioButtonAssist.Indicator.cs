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
        // Round-23 F23-CMP-01: mirror the CheckBoxAssist indicators (round-22
        // F22-CMP-03): NaN = auto is preserved, negative/infinite sizes reject at set time.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        #region Indicator Geometry & Brushes

        /// <summary>Identifies the <c>IndicatorSize</c> attached property.</summary>
        public static readonly DependencyProperty IndicatorSizeProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorSize",
                typeof(double),
                typeof(RadioButtonAssist),
                new FrameworkPropertyMetadata(16.0),
                IsValidLengthOrAuto);

        /// <summary>Gets the value of the <c>IndicatorSize</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetIndicatorSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorSizeProperty);
        }

        /// <summary>Sets the value of the <c>IndicatorSize</c> attached property, the size of the radio indicator circle; sixteen device independent pixels by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
                new FrameworkPropertyMetadata(6.0),
                IsValidLengthOrAuto);

        /// <summary>Gets the value of the <c>DotSize</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetDotSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(DotSizeProperty);
        }

        /// <summary>Sets the value of the <c>DotSize</c> attached property, the size of the dot inside the selected radio indicator; six device independent pixels by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        /// <summary>Sets the value of the <c>CornerRadius</c> attached property, the corner radius of the container of the card style radio button.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetCheckedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedBackgroundProperty);
        }

        /// <summary>Sets the value of the <c>CheckedBackground</c> attached property, the background brush of the radio button while it is checked.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetCheckedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedForegroundProperty);
        }

        /// <summary>Sets the value of the <c>CheckedForeground</c> attached property, the foreground brush of the radio button while it is checked.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCheckedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedForegroundProperty, value);
        }

        #endregion Indicator Geometry & Brushes
    }
}
