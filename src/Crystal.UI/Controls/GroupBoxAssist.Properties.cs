using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class GroupBoxAssist
    {
        #region CornerRadius & UniformCornerRadius

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    default(CornerRadius),
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidCornerRadiusStruct);

        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(CornerRadiusProperty, value);

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "UniformCornerRadius",
                typeof(double),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    0.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
                    OnUniformCornerRadiusChanged),
                IsValidUniformCornerRadius);

        public static double GetUniformCornerRadius(DependencyObject element)
            => (double)element.GetValue(UniformCornerRadiusProperty);

        public static void SetUniformCornerRadius(DependencyObject element, double value)
            => element.SetValue(UniformCornerRadiusProperty, value);

        private static void OnUniformCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (DependencyPropertyHelper.GetValueSource(d, UniformCornerRadiusProperty).BaseValueSource == BaseValueSource.Default)
            {
                d.ClearValue(CornerRadiusProperty);
                return;
            }

            SetCornerRadius(d, new CornerRadius((double)e.NewValue));
        }

        #endregion CornerRadius & UniformCornerRadius
    }
}
