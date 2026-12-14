using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace Crystal.UI.Controls
{
    public static class ShadowAssist
    {
        #region LocalInfoPropertyKey

        private static readonly DependencyPropertyKey _localInfoPropertyKey
            = DependencyProperty.RegisterAttachedReadOnly("LocalInfo", typeof(ShadowLocalInfo), typeof(ShadowAssist), new PropertyMetadata(default(ShadowLocalInfo)));

        private static void SetLocalInfo(DependencyObject element, ShadowLocalInfo value) => element.SetValue(_localInfoPropertyKey, value);

        private static ShadowLocalInfo GetLocalInfo(DependencyObject element) => (ShadowLocalInfo)element.GetValue(_localInfoPropertyKey.DependencyProperty);

        private class ShadowLocalInfo
        {
            public ShadowLocalInfo(double standardOpacity) => StandardOpacity = standardOpacity;

            public double StandardOpacity { get; }
        }

        #endregion LocalInfoPropertyKey

        #region DarkenProperty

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
                Duration = new Duration(time),
                FillBehavior = FillBehavior.HoldEnd,
                EasingFunction = new CubicEase(),
                AccelerationRatio = 0.4,
                DecelerationRatio = 0.2
            };

            dropShadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, doubleAnimation);
        }

        public static void SetDarken(DependencyObject element, bool value) => element.SetValue(DarkenProperty, value);

        public static bool GetDarken(DependencyObject element) => (bool)element.GetValue(DarkenProperty);

        #endregion DarkenProperty

        #region CacheModeProperty

        public static readonly DependencyProperty CacheModeProperty
            = DependencyProperty.RegisterAttached("CacheMode", typeof(CacheMode), typeof(ShadowAssist),
                new FrameworkPropertyMetadata(new BitmapCache { EnableClearType = true, SnapsToDevicePixels = true }, FrameworkPropertyMetadataOptions.Inherits));

        public static void SetCacheMode(DependencyObject element, CacheMode value) => element.SetValue(CacheModeProperty, value);

        public static CacheMode GetCacheMode(DependencyObject element) => (CacheMode)element.GetValue(CacheModeProperty);

        #endregion CacheModeProperty

        #region ShadowAnimationDurationProperty

        public static readonly DependencyProperty ShadowAnimationDurationProperty
            = DependencyProperty.RegisterAttached(name: "ShadowAnimationDuration", propertyType: typeof(TimeSpan), ownerType: typeof(ShadowAssist), defaultMetadata:
                new FrameworkPropertyMetadata(defaultValue: new TimeSpan(0, 0, 0, 0, 180), flags: FrameworkPropertyMetadataOptions.Inherits));

        public static TimeSpan GetShadowAnimationDuration(DependencyObject element) => (TimeSpan)element.GetValue(ShadowAnimationDurationProperty);

        public static void SetShadowAnimationDuration(DependencyObject element, TimeSpan value) => element.SetValue(ShadowAnimationDurationProperty, value);

        #endregion ShadowAnimationDurationProperty
    }
}