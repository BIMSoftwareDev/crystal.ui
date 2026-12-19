using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties of a <c>GroupBox</c> that set the corner radius of its frame.</summary>
    public static partial class GroupBoxAssist
    {
        #region CornerRadius & UniformCornerRadius

        /// <summary>Identifies the attached property that holds the corner radius of the group box frame.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(
                    default(CornerRadius),
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidCornerRadiusStruct);

        /// <summary>Gets the corner radius of the group box frame.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

        /// <summary>Sets the corner radius of the group box frame.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(CornerRadiusProperty, value);

        /// <summary>Identifies the attached property that sets the same corner radius on all four corners of the group box frame.</summary>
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

        /// <summary>Gets the uniform corner radius of the group box frame.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetUniformCornerRadius(DependencyObject element)
            => (double)element.GetValue(UniformCornerRadiusProperty);

        /// <summary>Sets the uniform corner radius of the group box frame and copies it to the <c>CornerRadius</c> property.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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
