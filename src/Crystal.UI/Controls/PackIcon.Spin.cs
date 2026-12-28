using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Control that draws a vector icon and can rotate it as a busy indicator.
    /// </summary>
    public partial class PackIcon : Control
    {
        #region Spin Animation

        /// <summary>
        /// Identifies the <c>Spin</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SpinProperty =
            DependencyProperty.Register(
                nameof(Spin),
                typeof(bool),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnSpinChanged));

        /// <summary>
        /// Gets or sets a value indicating whether the icon rotates continuously. Default is <c>false</c>.
        /// </summary>
        public bool Spin
        {
            get => (bool)GetValue(SpinProperty);
            set => SetValue(SpinProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>SpinDuration</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SpinDurationProperty =
            DependencyProperty.Register(
                nameof(SpinDuration),
                typeof(double),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(1.0, OnSpinParameterChanged, CoerceSpinDuration),
                IsValidFiniteDouble);

        /// <summary>Duration of one full revolution in seconds (default <c>1.0</c>); coerced into the 0.05 to 3600 seconds range.</summary>
        public double SpinDuration
        {
            get => (double)GetValue(SpinDurationProperty);
            set => SetValue(SpinDurationProperty, value);
        }

        /// <summary>
        /// Identifies the <c>SpinAutoReverse</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SpinAutoReverseProperty =
            DependencyProperty.Register(
                nameof(SpinAutoReverse),
                typeof(bool),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnSpinParameterChanged));

        /// <summary>
        /// Gets or sets a value indicating whether the rotation reverses direction after every turn. Default is <c>false</c>.
        /// </summary>
        public bool SpinAutoReverse
        {
            get => (bool)GetValue(SpinAutoReverseProperty);
            set => SetValue(SpinAutoReverseProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>SpinEasingFunction</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SpinEasingFunctionProperty =
            DependencyProperty.Register(
                nameof(SpinEasingFunction),
                typeof(IEasingFunction),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(null, OnSpinParameterChanged));

        /// <summary>
        /// Gets or sets the easing function applied to each turn of the spin animation.
        /// </summary>
        public IEasingFunction? SpinEasingFunction
        {
            get => (IEasingFunction?)GetValue(SpinEasingFunctionProperty);
            set => SetValue(SpinEasingFunctionProperty, value);
        }

        private const double MaxSpinDurationSeconds = 3600.0;

        private static object CoerceSpinDuration(DependencyObject d, object baseValue)
        {
            var val = (double)baseValue;

            // Round-19 F19-CMP-02: non-finite values are rejected by the
            // registration validator before coercion, but a huge finite value
            // would overflow TimeSpan.FromSeconds on first spin use; clamp it.
            if (val < 0.05)
            {
                return 0.05;
            }

            return val > MaxSpinDurationSeconds ? MaxSpinDurationSeconds : val;
        }

        private static void OnSpinChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var icon = (PackIcon)d;
            icon.UpdateSpinLifecycleSubscription((bool)e.NewValue);
            icon.SyncTransforms();
            icon.UpdateSpinAnimation(restartIfRunning: false);
        }

        private static void OnSpinParameterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var icon = (PackIcon)d;
            if (icon._isSpinning)
                icon.UpdateSpinAnimation(restartIfRunning: true);
        }

        #endregion Spin Animation
    }
}
