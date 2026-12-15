using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    public enum PackIconFlipOrientation
    {
        None,
        Horizontal,
        Vertical,
        Both
    }

    [TemplatePart(Name = PathPartName, Type = typeof(Path))]
    public class PackIcon : Control
    {
        public const string PathPartName = "PART_Path";

        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private Path? _pathElement;
        private ScaleTransform? _flipTransform;
        private RotateTransform? _rotateTransform;
        private RotateTransform? _spinTransform;
        private bool _spinEventsAttached;
        private bool _isSpinning;

        static PackIcon()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PackIcon),
                new FrameworkPropertyMetadata(typeof(PackIcon)));

            FocusableProperty.OverrideMetadata(
                typeof(PackIcon),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
        }

        #region Kind, Data & DataGeometry

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(PackIconKind),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(PackIconKind.None, OnKindChanged));

        public PackIconKind Kind
        {
            get => (PackIconKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        private static readonly DependencyPropertyKey DataPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(Data),
                typeof(string),
                typeof(PackIcon),
                new PropertyMetadata(null));

        public static readonly DependencyProperty DataProperty = DataPropertyKey.DependencyProperty;

        [TypeConverter(typeof(GeometryConverter))]
        public string? Data
        {
            get => (string?)GetValue(DataProperty);
            private set => SetValue(DataPropertyKey, value);
        }

        private static readonly DependencyPropertyKey DataGeometryPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(DataGeometry),
                typeof(Geometry),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty DataGeometryProperty = DataGeometryPropertyKey.DependencyProperty;

        [Browsable(false)]
        public Geometry? DataGeometry
        {
            get => (Geometry?)GetValue(DataGeometryProperty);
            private set => SetValue(DataGeometryPropertyKey, value);
        }

        private static void OnKindChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((PackIcon)d).UpdateIconData((PackIconKind)e.NewValue);

        private void UpdateIconData(PackIconKind kind)
        {
            if (kind == PackIconKind.None)
            {
                Data = null;
                DataGeometry = null;
                return;
            }

            PackIconDataFactory.TryGetPathData(kind, out var rawData);
            Data = rawData;
            DataGeometry = PackIconDataFactory.GetOrCreateGeometry(kind);
        }

        #endregion Kind, Data & DataGeometry

        #region Size & DefaultSize

        /// <summary>
        /// Контекстный размер по умолчанию для вложенных <see cref="PackIcon"/>, у которых не заданы явные
        /// <see cref="Size"/>, <see cref="FrameworkElement.Width"/> или <see cref="FrameworkElement.Height"/>.
        /// Наследуется вниз по визуальному и логическому дереву (по умолчанию <c>20.0</c>).
        /// </summary>
        public static readonly DependencyProperty DefaultSizeProperty =
            DependencyProperty.RegisterAttached(
                "DefaultSize",
                typeof(double),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(
                    20.0,
                    FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidDefaultSize);

        [TypeConverter(typeof(LengthConverter))]
        public static double GetDefaultSize(DependencyObject element)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            return (double)element.GetValue(DefaultSizeProperty);
        }

        public static void SetDefaultSize(DependencyObject element, double value)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            element.SetValue(DefaultSizeProperty, value);
        }

        /// <summary>
        /// Единый размер конкретного экземпляра иконки. Перекрывает унаследованный <see cref="DefaultSizeProperty"/>.
        /// По умолчанию <see cref="double.NaN"/> (используется <see cref="DefaultSizeProperty"/>).
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(
                nameof(Size),
                typeof(double),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(
                    double.NaN,
                    FrameworkPropertyMetadataOptions.AffectsMeasure),
                IsValidSizeOrNaN);

        [TypeConverter(typeof(LengthConverter))]
        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        private static bool IsValidDefaultSize(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        private static bool IsValidSizeOrNaN(object value)
        {
            var d = (double)value;
            return double.IsNaN(d) || (!double.IsInfinity(d) && d >= 0.0);
        }

        protected override Size MeasureOverride(Size constraint)
        {
            var explicitSize = Size;
            var fallbackSize = !double.IsNaN(explicitSize) ? explicitSize : GetDefaultSize(this);

            var targetWidth = double.IsNaN(Width)
                ? Math.Min(fallbackSize, constraint.Width)
                : constraint.Width;

            var targetHeight = double.IsNaN(Height)
                ? Math.Min(fallbackSize, constraint.Height)
                : constraint.Height;

            var targetSize = new Size(targetWidth, targetHeight);
            base.MeasureOverride(targetSize);
            return targetSize;
        }

        #endregion Size & DefaultSize

        #region Flip & Rotation

        public static readonly DependencyProperty FlipProperty =
            DependencyProperty.Register(
                nameof(Flip),
                typeof(PackIconFlipOrientation),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(PackIconFlipOrientation.None, OnTransformParameterChanged));

        public PackIconFlipOrientation Flip
        {
            get => (PackIconFlipOrientation)GetValue(FlipProperty);
            set => SetValue(FlipProperty, value);
        }

        public static readonly DependencyProperty RotationProperty =
            DependencyProperty.Register(
                nameof(Rotation),
                typeof(double),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(0.0, OnTransformParameterChanged),
                IsValidFiniteDouble);

        public double Rotation
        {
            get => (double)GetValue(RotationProperty);
            set => SetValue(RotationProperty, value);
        }

        private static bool IsValidFiniteDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d);
        }

        private static void OnTransformParameterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((PackIcon)d).SyncTransforms();

        #endregion Flip & Rotation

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

        #region Template & Transform Lifecycle

        public override void OnApplyTemplate()
        {
            StopSpinAnimation();
            base.OnApplyTemplate();

            _pathElement = GetTemplateChild(PathPartName) as Path;
            _flipTransform = null;
            _rotateTransform = null;
            _spinTransform = null;

            SyncTransforms();
            UpdateSpinAnimation(restartIfRunning: false);
        }

        private void UpdateSpinLifecycleSubscription(bool enableSpin)
        {
            if (enableSpin && !_spinEventsAttached)
            {
                Loaded += OnSpinLifecycleEvent;
                Unloaded += OnSpinLifecycleEvent;
                IsVisibleChanged += OnSpinVisibleChanged;
                _spinEventsAttached = true;
            }
            else if (!enableSpin && _spinEventsAttached)
            {
                Loaded -= OnSpinLifecycleEvent;
                Unloaded -= OnSpinLifecycleEvent;
                IsVisibleChanged -= OnSpinVisibleChanged;
                _spinEventsAttached = false;
            }
        }

        private void OnSpinLifecycleEvent(object sender, RoutedEventArgs e)
            => UpdateSpinAnimation(restartIfRunning: false);

        private void OnSpinVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
            => UpdateSpinAnimation(restartIfRunning: false);

        private void SyncTransforms()
        {
            if (_pathElement is null)
                return;

            var flip = Flip;
            var rotation = Rotation;
            var spin = Spin;

            var needsAnyTransform = flip != PackIconFlipOrientation.None
                                    || Math.Abs(rotation) > 0.0001
                                    || spin;

            if (!needsAnyTransform)
            {
                if (_flipTransform is not null || _rotateTransform is not null || _spinTransform is not null)
                {
                    _pathElement.RenderTransform = Transform.Identity;
                    _flipTransform = null;
                    _rotateTransform = null;
                    _spinTransform = null;
                }
                return;
            }

            EnsureTransformGroup();

            if (_flipTransform is not null)
            {
                _flipTransform.ScaleX = flip is PackIconFlipOrientation.Horizontal or PackIconFlipOrientation.Both ? -1.0 : 1.0;
                _flipTransform.ScaleY = flip is PackIconFlipOrientation.Vertical or PackIconFlipOrientation.Both ? -1.0 : 1.0;
            }

            if (_rotateTransform is not null)
            {
                _rotateTransform.Angle = rotation;
            }
        }

        private void EnsureTransformGroup()
        {
            if (_pathElement is null || _spinTransform is not null)
                return;

            _flipTransform = new ScaleTransform(1.0, 1.0);
            _rotateTransform = new RotateTransform(0.0);
            _spinTransform = new RotateTransform(0.0);

            var group = new TransformGroup();
            group.Children.Add(_flipTransform);
            group.Children.Add(_rotateTransform);
            group.Children.Add(_spinTransform);

            _pathElement.RenderTransformOrigin = new Point(0.5, 0.5);
            _pathElement.RenderTransform = group;
        }

        private void UpdateSpinAnimation(bool restartIfRunning)
        {
            var shouldSpin = Spin && _pathElement is not null && IsLoaded && IsVisible;

            if (!shouldSpin)
            {
                StopSpinAnimation();
                return;
            }

            if (_isSpinning && !restartIfRunning)
                return;

            EnsureTransformGroup();
            if (_spinTransform is null)
                return;

            var animation = new DoubleAnimation(0.0, 360.0, new Duration(TimeSpan.FromSeconds(SpinDuration)))
            {
                RepeatBehavior = RepeatBehavior.Forever,
                AutoReverse = SpinAutoReverse,
                EasingFunction = SpinEasingFunction
            };

            _spinTransform.BeginAnimation(RotateTransform.AngleProperty, animation);
            _isSpinning = true;
        }

        private void StopSpinAnimation()
        {
            if (!_isSpinning)
                return;

            _spinTransform?.BeginAnimation(RotateTransform.AngleProperty, null);
            _isSpinning = false;
        }

        protected override AutomationPeer OnCreateAutomationPeer()
            => new PackIconAutomationPeer(this);

        #endregion Template & Transform Lifecycle
    }

    public sealed class PackIconAutomationPeer(PackIcon owner) : FrameworkElementAutomationPeer(owner)
    {
        private PackIcon IconOwner => (PackIcon)Owner;

        protected override string GetClassNameCore() => nameof(PackIcon);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        protected override bool IsContentElementCore() => false;

        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            return IconOwner.Kind == PackIconKind.None
                ? string.Empty
                : IconOwner.Kind.ToString();
        }
    }
}