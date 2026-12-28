using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Crystal.UI.Theming;

namespace Crystal.UI.Controls
{
    /// <summary>Selects the thickness of a progress bar.</summary>
    public enum CrystalProgressSize
    {
        /// <summary>Extra small size.</summary>
        Xs,
        /// <summary>Small size.</summary>
        Sm,
        /// <summary>Medium size.</summary>
        Md,
        /// <summary>Large size.</summary>
        Lg
    }

    /// <summary>Selects the color of the progress indicator of a progress bar.</summary>
    public enum CrystalProgressVariant
    {
        /// <summary>Default variant, the primary color of the theme.</summary>
        Default,
        /// <summary>Secondary variant, a muted and neutral color.</summary>
        Secondary,
        /// <summary>Success variant, a green color.</summary>
        Success,
        /// <summary>Warning variant, an amber color.</summary>
        Warning,
        /// <summary>Destructive variant, a red color for failed or critical progress.</summary>
        Destructive,
        /// <summary>Done variant, a violet color for completed progress.</summary>
        Done
    }

    /// <summary>Provides attached properties for the size, color, corner radius and animation of progress bars and progress rings.</summary>
    public static class ProgressBarAssist
    {
        private static readonly CubicEase _smoothEasing = CreateFrozenCubicEase();

        #region Size

        /// <summary>Identifies the <c>Size</c> attached property.</summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalProgressSize),
                typeof(ProgressBarAssist),
                new PropertyMetadata(CrystalProgressSize.Md));

        /// <summary>Gets the value of the <c>Size</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalProgressSize GetSize(DependencyObject element)
            => (CrystalProgressSize)element.GetValue(SizeProperty);

        /// <summary>Sets the value of the <c>Size</c> attached property, the thickness preset of the progress indicator.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSize(DependencyObject element, CrystalProgressSize value)
            => element.SetValue(SizeProperty, value);

        #endregion Size

        #region Variant

        /// <summary>Identifies the <c>Variant</c> attached property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalProgressVariant),
                typeof(ProgressBarAssist),
                new PropertyMetadata(CrystalProgressVariant.Default));

        /// <summary>Gets the value of the <c>Variant</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalProgressVariant GetVariant(DependencyObject element)
            => (CrystalProgressVariant)element.GetValue(VariantProperty);

        /// <summary>Sets the value of the <c>Variant</c> attached property, the color variant of the progress indicator.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVariant(DependencyObject element, CrystalProgressVariant value)
            => element.SetValue(VariantProperty, value);

        #endregion Variant

        #region IsPill

        /// <summary>Identifies the <c>IsPill</c> attached property.</summary>
        public static readonly DependencyProperty IsPillProperty =
            DependencyProperty.RegisterAttached(
                "IsPill",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(true, OnCornerGeometryInvalidated));

        /// <summary>Gets the value of the <c>IsPill</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsPill(DependencyObject element)
            => (bool)element.GetValue(IsPillProperty);

        /// <summary>Sets the value of the <c>IsPill</c> attached property, which rounds the ends of the indicator into a pill; enabled by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsPill(DependencyObject element, bool value)
            => element.SetValue(IsPillProperty, value);

        #endregion IsPill

        #region CornerRadius

        /// <summary>Identifies the <c>CornerRadius</c> attached property.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ProgressBarAssist),
                new PropertyMetadata(new CornerRadius(3), OnCornerGeometryInvalidated));

        /// <summary>Gets the value of the <c>CornerRadius</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

        /// <summary>Sets the value of the <c>CornerRadius</c> attached property, the corner radius of the indicator used when it is not a pill.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(CornerRadiusProperty, value);

        #endregion CornerRadius

        #region EffectiveCornerRadius (Read-Only)

        private static readonly DependencyPropertyKey EffectiveCornerRadiusPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "EffectiveCornerRadius",
                typeof(CornerRadius),
                typeof(ProgressBarAssist),
                new PropertyMetadata(new CornerRadius(3)));

        /// <summary>Identifies the read only <c>EffectiveCornerRadius</c> attached property.</summary>
        public static readonly DependencyProperty EffectiveCornerRadiusProperty =
            EffectiveCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>Gets the value of the <c>EffectiveCornerRadius</c> attached property for the specified element, the radius the indicator actually uses after the pill state and the size are applied.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetEffectiveCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(EffectiveCornerRadiusProperty);

        private static void SetEffectiveCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(EffectiveCornerRadiusPropertyKey, value);

        #endregion EffectiveCornerRadius (Read-Only)

        #region StrokeThickness

        /// <summary>Identifies the <c>StrokeThickness</c> attached property.</summary>
        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.RegisterAttached(
                "StrokeThickness",
                typeof(double),
                typeof(ProgressBarAssist),
                new PropertyMetadata(2.5));

        /// <summary>Gets the value of the <c>StrokeThickness</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetStrokeThickness(DependencyObject element)
            => (double)element.GetValue(StrokeThicknessProperty);

        /// <summary>Sets the value of the <c>StrokeThickness</c> attached property, the thickness of the stroke of a progress ring.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetStrokeThickness(DependencyObject element, double value)
            => element.SetValue(StrokeThicknessProperty, value);

        #endregion StrokeThickness

        #region IsSmoothAnimationEnabled

        /// <summary>Identifies the <c>IsSmoothAnimationEnabled</c> attached property.</summary>
        public static readonly DependencyProperty IsSmoothAnimationEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsSmoothAnimationEnabled",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(true, OnIsSmoothAnimationEnabledChanged));

        /// <summary>Gets the value of the <c>IsSmoothAnimationEnabled</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsSmoothAnimationEnabled(DependencyObject element)
            => (bool)element.GetValue(IsSmoothAnimationEnabledProperty);

        /// <summary>Sets the value of the <c>IsSmoothAnimationEnabled</c> attached property, which animates changes of the value instead of jumping to them; enabled by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsSmoothAnimationEnabled(DependencyObject element, bool value)
            => element.SetValue(IsSmoothAnimationEnabledProperty, value);

        #endregion IsSmoothAnimationEnabled

        #region SmoothAnimationDuration

        /// <summary>Identifies the <c>SmoothAnimationDuration</c> attached property.</summary>
        public static readonly DependencyProperty SmoothAnimationDurationProperty =
            DependencyProperty.RegisterAttached(
                "SmoothAnimationDuration",
                typeof(Duration),
                typeof(ProgressBarAssist),
                new PropertyMetadata(new Duration(TimeSpan.FromMilliseconds(200))),
                IsValidDuration);

        // Round-21 F21-CMP-05: Automatic and zero keep their documented no-animation
        // meaning; a negative duration is rejected at set time instead of silently
        // disabling the smooth animation.
        private static bool IsValidDuration(object value)
            => value is Duration duration && (!duration.HasTimeSpan || duration.TimeSpan >= TimeSpan.Zero);

        /// <summary>Gets the value of the <c>SmoothAnimationDuration</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Duration GetSmoothAnimationDuration(DependencyObject element)
            => (Duration)element.GetValue(SmoothAnimationDurationProperty);

        /// <summary>Sets the value of the <c>SmoothAnimationDuration</c> attached property, the duration of the smooth value animation; two hundred milliseconds by default.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSmoothAnimationDuration(DependencyObject element, Duration value)
            => element.SetValue(SmoothAnimationDurationProperty, value);

        #endregion SmoothAnimationDuration

        #region Internal Template Hooks

        /// <summary>Identifies the <c>IsMonitoring</c> attached property used by the control templates to opt into value monitoring.</summary>
        public static readonly DependencyProperty IsMonitoringProperty =
            DependencyProperty.RegisterAttached(
                "IsMonitoring",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(false, OnIsMonitoringChanged));

        /// <summary>Gets the value of the <c>IsMonitoring</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsMonitoring(DependencyObject element)
            => (bool)element.GetValue(IsMonitoringProperty);

        /// <summary>Sets the value of the <c>IsMonitoring</c> attached property, which starts the monitoring of the progress value of the specified element.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsMonitoring(DependencyObject element, bool value)
            => element.SetValue(IsMonitoringProperty, value);

        /// <summary>Identifies the <c>EnablePillClip</c> attached property used by the control templates to clip the indicator to its rounded shape.</summary>
        public static readonly DependencyProperty EnablePillClipProperty =
            DependencyProperty.RegisterAttached(
                "EnablePillClip",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(false, OnEnablePillClipChanged));

        /// <summary>Gets the value of the <c>EnablePillClip</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetEnablePillClip(DependencyObject element)
            => (bool)element.GetValue(EnablePillClipProperty);

        /// <summary>Sets the value of the <c>EnablePillClip</c> attached property, which clips the progress indicator to a pill shaped outline.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetEnablePillClip(DependencyObject element, bool value)
            => element.SetValue(EnablePillClipProperty, value);

        #endregion Internal Template Hooks

        private static void OnIsMonitoringChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ProgressBar progressBar)
                return;

            progressBar.Loaded -= OnProgressBarLoaded;
            progressBar.Unloaded -= OnProgressBarUnloaded;
            progressBar.ValueChanged -= OnProgressBarValueChanged;

            if ((bool)e.NewValue)
            {
                progressBar.Loaded += OnProgressBarLoaded;
                progressBar.Unloaded += OnProgressBarUnloaded;
                progressBar.ValueChanged += OnProgressBarValueChanged;
            }
        }

        private static void OnProgressBarLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ProgressBar progressBar)
                return;

            progressBar.ValueChanged -= OnProgressBarValueChanged;
            progressBar.ValueChanged += OnProgressBarValueChanged;

            if (progressBar.Template?.FindName("PART_ClipContainer", progressBar) is FrameworkElement clipContainer)
                UpdatePillGeometry(progressBar, clipContainer);
        }

        private static void OnProgressBarUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ProgressBar progressBar)
                return;

            progressBar.ValueChanged -= OnProgressBarValueChanged;
            ClearActiveAnimations(progressBar);
        }

        private static void OnIsSmoothAnimationEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ProgressBar progressBar && !(bool)e.NewValue)
                ClearActiveAnimations(progressBar);
        }

        private static void OnProgressBarValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (sender is not ProgressBar progressBar)
                return;

            if (!GetIsSmoothAnimationEnabled(progressBar) ||
                progressBar.IsIndeterminate ||
                !progressBar.IsLoaded ||
                !progressBar.IsVisible)
            {
                return;
            }

            var configuredDuration = GetSmoothAnimationDuration(progressBar);
            var duration = new Duration(MotionDurations.GetReducedAware(progressBar, CrystalThemeKeys.Motion.Normal, configuredDuration.HasTimeSpan ? configuredDuration.TimeSpan : TimeSpan.Zero));
            if (!duration.HasTimeSpan || duration.TimeSpan <= TimeSpan.Zero)
                return;

            var min = progressBar.Minimum;
            var max = progressBar.Maximum;
            if (max <= min || double.IsNaN(e.NewValue) || double.IsInfinity(e.NewValue))
                return;

            // 1. Linear mode (animates the width of the visual indicator without touching PART_Indicator)
            if (progressBar.Template?.FindName("PART_VisualIndicator", progressBar) is FrameworkElement visualIndicator &&
                progressBar.Template.FindName("PART_Track", progressBar) is FrameworkElement track)
            {
                var trackLength = track.ActualWidth;
                if (trackLength <= 0.0)
                    return;

                var fromWidth = visualIndicator.ActualWidth;
                var clampedNew = Clamp(e.NewValue, min, max);
                var toWidth = ((clampedNew - min) / (max - min)) * trackLength;

                if (Math.Abs(toWidth - fromWidth) < 0.5)
                    return;

                var widthAnimation = new DoubleAnimation(fromWidth, toWidth, duration)
                {
                    EasingFunction = _smoothEasing,
                    FillBehavior = FillBehavior.Stop
                };

                visualIndicator.BeginAnimation(FrameworkElement.WidthProperty, widthAnimation, HandoffBehavior.SnapshotAndReplace);
                return;
            }

            // 2. Circular mode (animates PART_Arc.Value and automatically reverts to the TemplateBinding)
            if (progressBar.Template?.FindName("PART_Arc", progressBar) is Arc arc)
            {
                var fromValue = arc.HasAnimatedProperties ? arc.Value : e.OldValue;
                if (!IsFinite(fromValue))
                    fromValue = min;

                if (Math.Abs(e.NewValue - fromValue) < 0.01)
                    return;

                var arcAnimation = new DoubleAnimation(fromValue, e.NewValue, duration)
                {
                    EasingFunction = _smoothEasing,
                    FillBehavior = FillBehavior.Stop
                };

                arc.BeginAnimation(Arc.ValueProperty, arcAnimation, HandoffBehavior.SnapshotAndReplace);
            }
        }

        private static void OnEnablePillClipChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not FrameworkElement clipContainer)
                return;

            clipContainer.SizeChanged -= OnClipContainerSizeChanged;
            if ((bool)e.NewValue)
                clipContainer.SizeChanged += OnClipContainerSizeChanged;
        }

        private static void OnClipContainerSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is FrameworkElement clipContainer && clipContainer.TemplatedParent is ProgressBar progressBar)
                UpdatePillGeometry(progressBar, clipContainer);
        }

        private static void OnCornerGeometryInvalidated(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ProgressBar progressBar &&
                progressBar.Template?.FindName("PART_ClipContainer", progressBar) is FrameworkElement clipContainer)
            {
                UpdatePillGeometry(progressBar, clipContainer);
            }
        }

        private static void UpdatePillGeometry(ProgressBar progressBar, FrameworkElement clipContainer)
        {
            var width = clipContainer.ActualWidth;
            var height = clipContainer.ActualHeight;

            if (width <= 0.0 || height <= 0.0)
                return;

            double radius;
            CornerRadius effectiveRadius;

            if (GetIsPill(progressBar))
            {
                radius = Math.Min(width, height) * 0.5;
                effectiveRadius = new CornerRadius(radius);
            }
            else
            {
                effectiveRadius = GetCornerRadius(progressBar);
                radius = Math.Max(0.0, effectiveRadius.TopLeft);
            }

            SetEffectiveCornerRadius(progressBar, effectiveRadius);

            var clip = new RectangleGeometry(new Rect(0.0, 0.0, width, height), radius, radius);
            clip.Freeze();
            clipContainer.Clip = clip;
        }

        private static void ClearActiveAnimations(ProgressBar progressBar)
        {
            if (progressBar.Template?.FindName("PART_VisualIndicator", progressBar) is FrameworkElement visualIndicator)
                visualIndicator.BeginAnimation(FrameworkElement.WidthProperty, null);

            if (progressBar.Template?.FindName("PART_Arc", progressBar) is Arc arc)
                arc.BeginAnimation(Arc.ValueProperty, null);
        }

        private static CubicEase CreateFrozenCubicEase()
        {
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            ease.Freeze();
            return ease;
        }

        private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

        private static double Clamp(double value, double min, double max)
            => value < min ? min : (value > max ? max : value);
    }
}