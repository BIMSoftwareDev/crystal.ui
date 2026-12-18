using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Read-only state of the badge: the text shown, whether it is visible and the corner radii resolved from the badge size.
    /// </summary>
    public partial class Badge : Control
    {
        #region Read-Only Computed Properties

        private static readonly DependencyPropertyKey DisplayValuePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(DisplayValue),
                typeof(object),
                typeof(Badge),
                new PropertyMetadata(null));

        /// <summary>
        /// Identifies the <c>DisplayValue</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty DisplayValueProperty = DisplayValuePropertyKey.DependencyProperty;

        /// <summary>
        /// Text the badge displays, derived from <c>Value</c> (numbers above the maximum are shown with a plus sign).
        /// </summary>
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

        /// <summary>
        /// Identifies the <c>IsBadgeVisible</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsBadgeVisibleProperty = IsBadgeVisiblePropertyKey.DependencyProperty;

        /// <summary>
        /// Whether the badge is currently shown.
        /// </summary>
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

        /// <summary>
        /// Identifies the <c>EffectiveCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty EffectiveCornerRadiusProperty = EffectiveCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>
        /// Corner radius of the badge indicator as resolved from its size, so small badges stay round.
        /// </summary>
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

        /// <summary>
        /// Identifies the <c>EffectiveOuterCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty EffectiveOuterCornerRadiusProperty = EffectiveOuterCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>
        /// Corner radius of the cutout ring around the badge, as resolved from its size.
        /// </summary>
        public CornerRadius EffectiveOuterCornerRadius
        {
            get => (CornerRadius)GetValue(EffectiveOuterCornerRadiusProperty);
            private set => SetValue(EffectiveOuterCornerRadiusPropertyKey, value);
        }

        #endregion Read-Only Computed Properties
    }
}
