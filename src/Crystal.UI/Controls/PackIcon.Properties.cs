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
    }
}
