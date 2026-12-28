using System.Windows;
using Crystal.UI.Theming;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that animate the darkening of a drop shadow and propagate the cache mode and the animation duration down the visual tree.
    /// </summary>
    public static class ShadowAssist
    {
        #region LocalInfoPropertyKey

        private static readonly DependencyPropertyKey _localInfoPropertyKey
            = DependencyProperty.RegisterAttachedReadOnly("LocalInfo", typeof(ShadowLocalInfo), typeof(ShadowAssist), new PropertyMetadata(default(ShadowLocalInfo)));

        private static void SetLocalInfo(DependencyObject element, ShadowLocalInfo value) => element.SetValue(_localInfoPropertyKey, value);

        private static ShadowLocalInfo GetLocalInfo(DependencyObject element) => (ShadowLocalInfo)element.GetValue(_localInfoPropertyKey.DependencyProperty);

        private class ShadowLocalInfo
        {
            /// <summary>
            /// Initializes a new instance of the <c>ShadowLocalInfo</c> class that remembers the opacity the shadow had before it was darkened.
            /// </summary>
            /// <param name="standardOpacity">The opacity the shadow has without darkening.</param>
            public ShadowLocalInfo(double standardOpacity) => StandardOpacity = standardOpacity;

            /// <summary>
            /// Gets the opacity of the drop shadow before it was darkened.
            /// </summary>
            public double StandardOpacity { get; }
        }

        #endregion LocalInfoPropertyKey

        #region DarkenProperty

        /// <summary>
        /// Identifies the <c>Darken</c> attached property, which animates the opacity of the <c>DropShadowEffect</c> of an element to full opacity while it is set to <c>true</c>.
        /// </summary>
        public static readonly DependencyProperty DarkenProperty
            = DependencyProperty.RegisterAttached("Darken", typeof(bool), typeof(ShadowAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, DarkenPropertyChangedCallback));

        private static void DarkenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
            var uiElement = dependencyObject as UIElement;
            if (uiElement?.Effect is not DropShadowEffect dropShadowEffect)
            {
                return;
            }

            double? toOpacity;

            if ((bool)dependencyPropertyChangedEventArgs.NewValue)
            {
                dropShadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, null);

                SetLocalInfo(dependencyObject, new ShadowLocalInfo(dropShadowEffect.Opacity));

                toOpacity = 1;
            }
            else
            {
                var shadowLocalInfo = GetLocalInfo(dependencyObject);

                toOpacity = shadowLocalInfo.StandardOpacity;
            }

            var time = GetShadowAnimationDuration(dependencyObject);

            var doubleAnimation = new DoubleAnimation()
            {
                To = toOpacity,
                Duration = new Duration(dependencyObject is FrameworkElement fe ? MotionDurations.GetReducedAware(fe, CrystalThemeKeys.Motion.Fast, time) : time),
                FillBehavior = FillBehavior.HoldEnd,
                EasingFunction = new CubicEase(),
                AccelerationRatio = 0.4,
                DecelerationRatio = 0.2
            };

            dropShadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, doubleAnimation);
        }

        /// <summary>
        /// Sets the value of the <c>Darken</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDarken(DependencyObject element, bool value) => element.SetValue(DarkenProperty, value);

        /// <summary>
        /// Gets the value of the <c>Darken</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetDarken(DependencyObject element) => (bool)element.GetValue(DarkenProperty);

        #endregion DarkenProperty

        #region CacheModeProperty

        /// <summary>
        /// Identifies the <c>CacheMode</c> attached property. The value is inherited down the visual tree and defaults to a bitmap cache with ClearType and pixel snapping enabled.
        /// </summary>
        public static readonly DependencyProperty CacheModeProperty
            = DependencyProperty.RegisterAttached("CacheMode", typeof(CacheMode), typeof(ShadowAssist),
                new FrameworkPropertyMetadata(new BitmapCache { EnableClearType = true, SnapsToDevicePixels = true }, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Sets the value of the <c>CacheMode</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCacheMode(DependencyObject element, CacheMode value) => element.SetValue(CacheModeProperty, value);

        /// <summary>
        /// Gets the value of the <c>CacheMode</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CacheMode GetCacheMode(DependencyObject element) => (CacheMode)element.GetValue(CacheModeProperty);

        #endregion CacheModeProperty

        #region ShadowAnimationDurationProperty

        /// <summary>
        /// Identifies the <c>ShadowAnimationDuration</c> attached property: the duration of the darken animation, 180 ms by default, inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty ShadowAnimationDurationProperty
            = DependencyProperty.RegisterAttached(
                "ShadowAnimationDuration",
                typeof(TimeSpan),
                typeof(ShadowAssist),
                new FrameworkPropertyMetadata(defaultValue: new TimeSpan(0, 0, 0, 0, 180), flags: FrameworkPropertyMetadataOptions.Inherits),
                IsValidDuration);

        /// <summary>
        /// Gets the value of the <c>ShadowAnimationDuration</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static TimeSpan GetShadowAnimationDuration(DependencyObject element) => (TimeSpan)element.GetValue(ShadowAnimationDurationProperty);

        /// <summary>
        /// Sets the value of the <c>ShadowAnimationDuration</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShadowAnimationDuration(DependencyObject element, TimeSpan value) => element.SetValue(ShadowAnimationDurationProperty, value);

        #endregion ShadowAnimationDurationProperty

        // Round-21 F21-CMP-04: a negative duration surfaced as an invalid-duration
        // failure at animation time; it is now rejected at set time instead.
        private static bool IsValidDuration(object value)
            => value is TimeSpan duration && duration >= TimeSpan.Zero;
    }
}