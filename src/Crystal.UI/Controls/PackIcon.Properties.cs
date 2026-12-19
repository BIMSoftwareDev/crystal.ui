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
    /// Icon control that renders a pack icon as a vector path; this part holds its kind, path data, size,
    /// flip and rotation.
    /// </summary>
    public partial class PackIcon : Control
    {
        #region Kind, Data & DataGeometry

        /// <summary>Identifies the <c>Kind</c> dependency property.</summary>
        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(PackIconKind),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(PackIconKind.None, OnKindChanged));

        /// <summary>Gets or sets the icon glyph to show; <c>None</c> by default.</summary>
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

        /// <summary>Identifies the read-only <c>Data</c> dependency property.</summary>
        public static readonly DependencyProperty DataProperty = DataPropertyKey.DependencyProperty;

        /// <summary>Gets the path data of the current icon as a markup string; <c>null</c> when no icon is set.</summary>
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

        /// <summary>Identifies the read-only <c>DataGeometry</c> dependency property.</summary>
        public static readonly DependencyProperty DataGeometryProperty = DataGeometryPropertyKey.DependencyProperty;

        /// <summary>Gets the parsed geometry of the current icon, cached per icon kind; <c>null</c> when no icon is set.</summary>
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
        /// Default context size for nested <see cref="PackIcon"/> instances that have no explicit
        /// <see cref="Size"/>, <see cref="FrameworkElement.Width"/> or <see cref="FrameworkElement.Height"/>.
        /// Inherited down the visual and logical tree (default <c>20.0</c>).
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

        /// <summary>Gets the value of the <c>DefaultSize</c> attached property for the specified element; 20 by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        [TypeConverter(typeof(LengthConverter))]
        public static double GetDefaultSize(DependencyObject element)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            return (double)element.GetValue(DefaultSizeProperty);
        }

        /// <summary>Sets the value of the <c>DefaultSize</c> attached property, the size nested icons fall back to.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDefaultSize(DependencyObject element, double value)
        {
            if (element is null)
                throw new ArgumentNullException(nameof(element));

            element.SetValue(DefaultSizeProperty, value);
        }

        /// <summary>
        /// Single size for one icon instance. Overrides the inherited <see cref="DefaultSizeProperty"/>.
        /// Defaults to <see cref="double.NaN"/> (<see cref="DefaultSizeProperty"/> is used).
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

        /// <summary>Gets or sets the size of this icon; <c>double.NaN</c> falls back to <c>DefaultSize</c>.</summary>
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

        /// <summary>
        /// Measures the icon at its explicit <c>Size</c>, or at the inherited default size, bounded by the constraint
        /// and by the explicit width and height when they are set.
        /// </summary>
        /// <param name="constraint">The available size that the parent can give to this element.</param>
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

        /// <summary>Identifies the <c>Flip</c> dependency property.</summary>
        public static readonly DependencyProperty FlipProperty =
            DependencyProperty.Register(
                nameof(Flip),
                typeof(PackIconFlipOrientation),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(PackIconFlipOrientation.None, OnTransformParameterChanged));

        /// <summary>Gets or sets the mirroring applied to the icon; <c>None</c> by default.</summary>
        public PackIconFlipOrientation Flip
        {
            get => (PackIconFlipOrientation)GetValue(FlipProperty);
            set => SetValue(FlipProperty, value);
        }

        /// <summary>Identifies the <c>Rotation</c> dependency property.</summary>
        public static readonly DependencyProperty RotationProperty =
            DependencyProperty.Register(
                nameof(Rotation),
                typeof(double),
                typeof(PackIcon),
                new FrameworkPropertyMetadata(0.0, OnTransformParameterChanged),
                IsValidFiniteDouble);

        /// <summary>Gets or sets the rotation of the icon in degrees; 0 by default.</summary>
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
