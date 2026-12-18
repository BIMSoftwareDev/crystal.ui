using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    public enum CrystalProgressSize
    {
        Xs,
        Sm,
        Md,
        Lg
    }

    public enum CrystalProgressVariant
    {
        Default,
        Secondary,
        Success,
        Warning,
        Destructive,
        Done
    }

    public static class ProgressBarAssist
    {
        private static readonly CubicEase _smoothEasing = CreateFrozenCubicEase();

        #region Size

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalProgressSize),
                typeof(ProgressBarAssist),
                new PropertyMetadata(CrystalProgressSize.Md));

        public static CrystalProgressSize GetSize(DependencyObject element)
            => (CrystalProgressSize)element.GetValue(SizeProperty);

        public static void SetSize(DependencyObject element, CrystalProgressSize value)
            => element.SetValue(SizeProperty, value);

        #endregion Size

        #region Variant

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalProgressVariant),
                typeof(ProgressBarAssist),
                new PropertyMetadata(CrystalProgressVariant.Default));

        public static CrystalProgressVariant GetVariant(DependencyObject element)
            => (CrystalProgressVariant)element.GetValue(VariantProperty);

        public static void SetVariant(DependencyObject element, CrystalProgressVariant value)
            => element.SetValue(VariantProperty, value);

        #endregion Variant

        #region IsPill

        public static readonly DependencyProperty IsPillProperty =
            DependencyProperty.RegisterAttached(
                "IsPill",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(true, OnCornerGeometryInvalidated));

        public static bool GetIsPill(DependencyObject element)
            => (bool)element.GetValue(IsPillProperty);

        public static void SetIsPill(DependencyObject element, bool value)
            => element.SetValue(IsPillProperty, value);

        #endregion IsPill

        #region CornerRadius

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ProgressBarAssist),
                new PropertyMetadata(new CornerRadius(3), OnCornerGeometryInvalidated));

        public static CornerRadius GetCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(CornerRadiusProperty);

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

        public static readonly DependencyProperty EffectiveCornerRadiusProperty =
            EffectiveCornerRadiusPropertyKey.DependencyProperty;

        public static CornerRadius GetEffectiveCornerRadius(DependencyObject element)
            => (CornerRadius)element.GetValue(EffectiveCornerRadiusProperty);

        private static void SetEffectiveCornerRadius(DependencyObject element, CornerRadius value)
            => element.SetValue(EffectiveCornerRadiusPropertyKey, value);

        #endregion EffectiveCornerRadius (Read-Only)

        #region StrokeThickness

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.RegisterAttached(
                "StrokeThickness",
                typeof(double),
                typeof(ProgressBarAssist),
                new PropertyMetadata(2.5));

        public static double GetStrokeThickness(DependencyObject element)
            => (double)element.GetValue(StrokeThicknessProperty);

        public static void SetStrokeThickness(DependencyObject element, double value)
            => element.SetValue(StrokeThicknessProperty, value);

        #endregion StrokeThickness

        #region IsSmoothAnimationEnabled

        public static readonly DependencyProperty IsSmoothAnimationEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsSmoothAnimationEnabled",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(true, OnIsSmoothAnimationEnabledChanged));

        public static bool GetIsSmoothAnimationEnabled(DependencyObject element)
            => (bool)element.GetValue(IsSmoothAnimationEnabledProperty);

        public static void SetIsSmoothAnimationEnabled(DependencyObject element, bool value)
            => element.SetValue(IsSmoothAnimationEnabledProperty, value);

        #endregion IsSmoothAnimationEnabled

        #region SmoothAnimationDuration

        public static readonly DependencyProperty SmoothAnimationDurationProperty =
            DependencyProperty.RegisterAttached(
                "SmoothAnimationDuration",
                typeof(Duration),
                typeof(ProgressBarAssist),
                new PropertyMetadata(new Duration(TimeSpan.FromMilliseconds(200))));

        public static Duration GetSmoothAnimationDuration(DependencyObject element)
            => (Duration)element.GetValue(SmoothAnimationDurationProperty);

        public static void SetSmoothAnimationDuration(DependencyObject element, Duration value)
            => element.SetValue(SmoothAnimationDurationProperty, value);

        #endregion SmoothAnimationDuration

        #region Internal Template Hooks

        public static readonly DependencyProperty IsMonitoringProperty =
            DependencyProperty.RegisterAttached(
                "IsMonitoring",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(false, OnIsMonitoringChanged));

        public static bool GetIsMonitoring(DependencyObject element)
            => (bool)element.GetValue(IsMonitoringProperty);

        public static void SetIsMonitoring(DependencyObject element, bool value)
            => element.SetValue(IsMonitoringProperty, value);

        public static readonly DependencyProperty EnablePillClipProperty =
            DependencyProperty.RegisterAttached(
                "EnablePillClip",
                typeof(bool),
                typeof(ProgressBarAssist),
                new PropertyMetadata(false, OnEnablePillClipChanged));

        public static bool GetEnablePillClip(DependencyObject element)
            => (bool)element.GetValue(EnablePillClipProperty);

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

            var duration = GetSmoothAnimationDuration(progressBar);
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