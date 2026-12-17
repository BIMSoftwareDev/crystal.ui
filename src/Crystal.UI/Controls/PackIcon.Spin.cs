using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    public partial class PackIcon : Control
    {
        #region Spin Animation

        public static readonly DependencyProperty SpinProperty =
            DependencyProperty.Register(
                nameof(Spin),
                typeof(bool),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnSpinChanged));

        public bool Spin
        {
            get => (bool)GetValue(SpinProperty);
            set => SetValue(SpinProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty SpinDurationProperty =
            DependencyProperty.Register(
                nameof(SpinDuration),
                typeof(double),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(1.0, OnSpinParameterChanged, CoerceSpinDuration),
                IsValidFiniteDouble);

        /// <summary>Длительность одного полного оборота в секундах (по умолчанию <c>1.0</c>).</summary>
        public double SpinDuration
        {
            get => (double)GetValue(SpinDurationProperty);
            set => SetValue(SpinDurationProperty, value);
        }

        public static readonly DependencyProperty SpinAutoReverseProperty =
            DependencyProperty.Register(
                nameof(SpinAutoReverse),
                typeof(bool),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnSpinParameterChanged));

        public bool SpinAutoReverse
        {
            get => (bool)GetValue(SpinAutoReverseProperty);
            set => SetValue(SpinAutoReverseProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty SpinEasingFunctionProperty =
            DependencyProperty.Register(
                nameof(SpinEasingFunction),
                typeof(IEasingFunction),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(null, OnSpinParameterChanged));

        public IEasingFunction? SpinEasingFunction
        {
            get => (IEasingFunction?)GetValue(SpinEasingFunctionProperty);
            set => SetValue(SpinEasingFunctionProperty, value);
        }

        private static object CoerceSpinDuration(DependencyObject d, object baseValue)
        {
            var val = (double)baseValue;
            return val < 0.05 ? 0.05 : val;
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
