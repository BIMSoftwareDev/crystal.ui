using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Controls
{
    public static class ScrollBarAssist
    {
        #region ThumbCornerRadius

        public static readonly DependencyProperty ThumbCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "ThumbCornerRadius",
                typeof(CornerRadius),
                typeof(ScrollBarAssist),
                new PropertyMetadata(new CornerRadius(4d)));

        public static void SetThumbCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(ThumbCornerRadiusProperty, value);

        public static CornerRadius GetThumbCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(ThumbCornerRadiusProperty);

        #endregion ThumbCornerRadius

        #region ThumbThickness

        public static readonly DependencyProperty ThumbThicknessProperty =
            DependencyProperty.RegisterAttached(
                "ThumbThickness",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(4d));

        public static void SetThumbThickness(DependencyObject element, double value)
            => element.SetValue(ThumbThicknessProperty, value);

        public static double GetThumbThickness(DependencyObject element)
            => (double)element.GetValue(ThumbThicknessProperty);

        #endregion ThumbThickness

        #region ThumbHoverThickness

        public static readonly DependencyProperty ThumbHoverThicknessProperty =
            DependencyProperty.RegisterAttached(
                "ThumbHoverThickness",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(8d));

        public static void SetThumbHoverThickness(DependencyObject element, double value)
            => element.SetValue(ThumbHoverThicknessProperty, value);

        public static double GetThumbHoverThickness(DependencyObject element)
            => (double)element.GetValue(ThumbHoverThicknessProperty);

        #endregion ThumbHoverThickness

        #region ThumbMinLength

        public static readonly DependencyProperty ThumbMinLengthProperty =
            DependencyProperty.RegisterAttached(
                "ThumbMinLength",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(24d));

        public static void SetThumbMinLength(DependencyObject element, double value)
            => element.SetValue(ThumbMinLengthProperty, value);

        public static double GetThumbMinLength(DependencyObject element)
            => (double)element.GetValue(ThumbMinLengthProperty);

        #endregion ThumbMinLength

        #region IsExpandOnHoverEnabled

        public static readonly DependencyProperty IsExpandOnHoverEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsExpandOnHoverEnabled",
                typeof(bool),
                typeof(ScrollBarAssist),
                new PropertyMetadata(true));

        public static void SetIsExpandOnHoverEnabled(DependencyObject element, bool value)
            => element.SetValue(IsExpandOnHoverEnabledProperty, value);

        public static bool GetIsExpandOnHoverEnabled(DependencyObject element)
            => (bool)element.GetValue(IsExpandOnHoverEnabledProperty);

        #endregion IsExpandOnHoverEnabled

        #region ExpandProgress (Infrastructure)

        /// <summary>
        /// Service property for the thumb expansion animation progress (0..1).
        /// Public so PropertyPath resolves correctly in a Storyboard on net48/net8.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty ExpandProgressProperty =
            DependencyProperty.RegisterAttached(
                "ExpandProgress",
                typeof(double),
                typeof(ScrollBarAssist),
                new PropertyMetadata(0d));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetExpandProgress(DependencyObject element, double value)
            => element.SetValue(ExpandProgressProperty, value);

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
        public static ScrollBarThumbThicknessConverter Instance { get; } = new();

        private ScrollBarThumbThicknessConverter()
        {
        }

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

            if (double.IsNaN(baseThickness) || baseThickness < 0d)
                baseThickness = 4d;

            if (!expandEnabled || double.IsNaN(hoverThickness) || hoverThickness <= 0d)
                return baseThickness;

            if (progress <= 0d)
                return baseThickness;

            if (progress >= 1d)
                return hoverThickness;

            return baseThickness + ((hoverThickness - baseThickness) * progress);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}