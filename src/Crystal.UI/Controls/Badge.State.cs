using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    public partial class Badge : Control
    {
        #region Read-Only Computed Properties

        private static readonly DependencyPropertyKey DisplayValuePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(DisplayValue),
                typeof(object),
                typeof(Badge),
                new PropertyMetadata(null));

        public static readonly DependencyProperty DisplayValueProperty = DisplayValuePropertyKey.DependencyProperty;

        public object? DisplayValue
        {
            get => GetValue(DisplayValueProperty);
            private set => SetValue(DisplayValuePropertyKey, value);
        }

        private static readonly DependencyPropertyKey IsBadgeVisiblePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsBadgeVisible),
                typeof(bool),
                typeof(Badge),
                new PropertyMetadata(false));

        public static readonly DependencyProperty IsBadgeVisibleProperty = IsBadgeVisiblePropertyKey.DependencyProperty;

        public bool IsBadgeVisible
        {
            get => (bool)GetValue(IsBadgeVisibleProperty);
            private set => SetValue(IsBadgeVisiblePropertyKey, value);
        }

        private static readonly DependencyPropertyKey EffectiveCornerRadiusPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(EffectiveCornerRadius),
                typeof(CornerRadius),
                typeof(Badge),
                new PropertyMetadata(new CornerRadius(9)));

        public static readonly DependencyProperty EffectiveCornerRadiusProperty = EffectiveCornerRadiusPropertyKey.DependencyProperty;

        public CornerRadius EffectiveCornerRadius
        {
            get => (CornerRadius)GetValue(EffectiveCornerRadiusProperty);
            private set => SetValue(EffectiveCornerRadiusPropertyKey, value);
        }

        private static readonly DependencyPropertyKey EffectiveOuterCornerRadiusPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(EffectiveOuterCornerRadius),
                typeof(CornerRadius),
                typeof(Badge),
                new PropertyMetadata(new CornerRadius(9)));

        public static readonly DependencyProperty EffectiveOuterCornerRadiusProperty = EffectiveOuterCornerRadiusPropertyKey.DependencyProperty;

        public CornerRadius EffectiveOuterCornerRadius
        {
            get => (CornerRadius)GetValue(EffectiveOuterCornerRadiusProperty);
            private set => SetValue(EffectiveOuterCornerRadiusPropertyKey, value);
        }

        #endregion Read-Only Computed Properties
    }
}
