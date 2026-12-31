using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that customize the thumb of a scroll bar: its corner radius, thickness, minimum length and its expansion on hover.
    /// </summary>
    public static class ScrollBarAssist
    {
        // Round-23 F23-CMP-04: thumb thicknesses feed Width/Height and the
        // interpolation below; negative or non-finite values reject at set time.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        #region ThumbCornerRadius

        /// <summary>
        /// Identifies the <c>ThumbCornerRadius</c> attached property.
        /// Corner radius of the scroll bar thumb; <c>4</c> by default.
        /// </summary>
        public static readonly DependencyProperty ThumbCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "ThumbCornerRadius",
                typeof(CornerRadius),
                typeof(ScrollBarAssist),
                new PropertyMetadata(new CornerRadius(4d)));

        /// <summary>
        /// Sets the value of the <c>ThumbCornerRadius</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetThumbCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(ThumbCornerRadiusProperty, value);

        /// <summary>
        /// Gets the value of the <c>ThumbCornerRadius</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetThumbCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(ThumbCornerRadiusProperty);

        #endregion ThumbCornerRadius

        #region ThumbThickness

        /// <summary>
        /// Identifies the <c>ThumbThickness</c> attached property.
        /// Thickness of the thumb in the resting state, <c>4</c> by default.
        /// </summary>
        public static readonly DependencyProperty ThumbThicknessProperty =
            DependencyProperty.RegisterAttached(
                "ThumbThickness",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(4d),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Sets the value of the <c>ThumbThickness</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetThumbThickness(DependencyObject element, double value)
            => element.SetValue(ThumbThicknessProperty, value);

        /// <summary>
        /// Gets the value of the <c>ThumbThickness</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetThumbThickness(DependencyObject element)
            => (double)element.GetValue(ThumbThicknessProperty);

        #endregion ThumbThickness

        #region ThumbHoverThickness

        /// <summary>
        /// Identifies the <c>ThumbHoverThickness</c> attached property.
        /// Thickness the thumb grows to while the pointer is over it, <c>8</c> by default.
        /// </summary>
        public static readonly DependencyProperty ThumbHoverThicknessProperty =
            DependencyProperty.RegisterAttached(
                "ThumbHoverThickness",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(8d),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Sets the value of the <c>ThumbHoverThickness</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetThumbHoverThickness(DependencyObject element, double value)
            => element.SetValue(ThumbHoverThicknessProperty, value);

        /// <summary>
        /// Gets the value of the <c>ThumbHoverThickness</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetThumbHoverThickness(DependencyObject element)
            => (double)element.GetValue(ThumbHoverThicknessProperty);

        #endregion ThumbHoverThickness

        #region ThumbMinLength

        /// <summary>
        /// Identifies the <c>ThumbMinLength</c> attached property.
        /// Smallest length of the thumb along the scroll axis, <c>24</c> by default.
        /// </summary>
        public static readonly DependencyProperty ThumbMinLengthProperty =
            DependencyProperty.RegisterAttached(
                "ThumbMinLength",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(24d),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Sets the value of the <c>ThumbMinLength</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetThumbMinLength(DependencyObject element, double value)
            => element.SetValue(ThumbMinLengthProperty, value);

        /// <summary>
        /// Gets the value of the <c>ThumbMinLength</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetThumbMinLength(DependencyObject element)
            => (double)element.GetValue(ThumbMinLengthProperty);

        #endregion ThumbMinLength

        #region IsExpandOnHoverEnabled

        /// <summary>
        /// Identifies the <c>IsExpandOnHoverEnabled</c> attached property.
        /// Indicates whether the thumb thickens while hovered; <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty IsExpandOnHoverEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsExpandOnHoverEnabled",
                typeof(bool),
                typeof(ScrollBarAssist),
                new PropertyMetadata(true));

        /// <summary>
        /// Sets the value of the <c>IsExpandOnHoverEnabled</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsExpandOnHoverEnabled(DependencyObject element, bool value)
            => element.SetValue(IsExpandOnHoverEnabledProperty, value);

        /// <summary>
        /// Gets the value of the <c>IsExpandOnHoverEnabled</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsExpandOnHoverEnabled(DependencyObject element)
            => (bool)element.GetValue(IsExpandOnHoverEnabledProperty);

        #endregion IsExpandOnHoverEnabled

        #region ExpandProgress (Infrastructure)

        /// <summary>
        /// Service property for the thumb expansion animation progress (0..1).
        /// Public so PropertyPath resolves correctly in a Storyboard on the single net10.0-windows target.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty ExpandProgressProperty =
            DependencyProperty.RegisterAttached(
                "ExpandProgress",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(0d));

        /// <summary>
        /// Sets the expansion progress of the thumb (0 to 1), used by the storyboard of the scroll bar template.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetExpandProgress(DependencyObject element, double value)
            => element.SetValue(ExpandProgressProperty, value);

        /// <summary>
        /// Gets the expansion progress of the thumb (0 to 1).
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static double GetExpandProgress(DependencyObject element)
            => (double)element.GetValue(ExpandProgressProperty);

        #endregion ExpandProgress (Infrastructure)
    }

    /// <summary>
    /// Computes the current thumb thickness from the base thickness, the hover thickness and the animation progress (0..1).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class ScrollBarThumbThicknessConverter : IMultiValueConverter
    {
        /// <summary>
        /// Gets the shared converter instance.
        /// </summary>
        public static ScrollBarThumbThicknessConverter Instance { get; } = new();

        private ScrollBarThumbThicknessConverter()
        {
        }

        /// <summary>
        /// Returns the thumb thickness interpolated between the base thickness and the hover thickness by the expansion progress. Falls back to <c>4</c> for unexpected input.
        /// </summary>
        /// <param name="values">The values produced by the binding sources.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 4 ||
                values[0] is not double baseThickness ||
                values[1] is not double hoverThickness ||
                values[2] is not double progress ||
                values[3] is not bool expandEnabled)
            {
                return 4d;
            }

            // Round-23 F23-CMP-04: non-finite inputs take the NaN fallbacks (the
            // comparisons below are all false for Infinity/NaN progress).
            if (double.IsNaN(baseThickness) || double.IsInfinity(baseThickness) || baseThickness < 0d)
                baseThickness = 4d;

            if (!expandEnabled || double.IsNaN(hoverThickness) || double.IsInfinity(hoverThickness) || hoverThickness <= 0d)
                return baseThickness;

            if (double.IsNaN(progress) || progress <= 0d)
                return baseThickness;

            if (progress >= 1d)
                return hoverThickness;

            return baseThickness + ((hoverThickness - baseThickness) * progress);
        }

        /// <summary>
        /// Not supported; the thumb thickness is computed one way only.
        /// </summary>
        /// <param name="value">The value that the binding target produces.</param>
        /// <param name="targetTypes">The types of the binding target properties.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the conversion.</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}