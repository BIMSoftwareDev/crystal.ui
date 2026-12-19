using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Draws a circular arc inside its layout bounds, optionally over a full track ring; used for gauges and circular progress indicators.
    /// </summary>
    public sealed class Arc : FrameworkElement
    {
        private Pen? _cachedForegroundPen;
        private Pen? _cachedTrackPen;

        #region Stroke

        /// <summary>
        /// Identifies the <c>Stroke</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register(
                nameof(Stroke),
                typeof(Brush),
                typeof(Arc),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender,
                    OnPenInvalidated));

        /// <summary>
        /// Gets or sets the brush of the arc itself, that is the filled (foreground) part of the ring. When <c>null</c> only the track is drawn.
        /// </summary>
        public Brush? Stroke
        {
            get => (Brush?)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        #endregion Stroke

        #region TrackStroke

        /// <summary>
        /// Identifies the <c>TrackStroke</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty TrackStrokeProperty =
            DependencyProperty.Register(
                nameof(TrackStroke),
                typeof(Brush),
                typeof(Arc),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender,
                    OnTrackPenInvalidated));

        /// <summary>
        /// Gets or sets the brush of the full background track ring drawn behind the arc. When <c>null</c> no track is drawn.
        /// </summary>
        public Brush? TrackStroke
        {
            get => (Brush?)GetValue(TrackStrokeProperty);
            set => SetValue(TrackStrokeProperty, value);
        }

        #endregion TrackStroke

        #region StrokeThickness

        /// <summary>
        /// Identifies the <c>StrokeThickness</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register(
                nameof(StrokeThickness),
                typeof(double),
                typeof(Arc),
                new FrameworkPropertyMetadata(
                    2.5,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnAllPensInvalidated));

        /// <summary>
        /// Gets or sets the thickness of the arc and of the track stroke in device-independent pixels. Default is <c>2.5</c>.
        /// </summary>
        public double StrokeThickness
        {
            get => (double)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        #endregion StrokeThickness

        #region StrokeLineCap

        /// <summary>
        /// Identifies the <c>StrokeLineCap</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty StrokeLineCapProperty =
            DependencyProperty.Register(
                nameof(StrokeLineCap),
                typeof(PenLineCap),
                typeof(Arc),
                new FrameworkPropertyMetadata(
                    PenLineCap.Round,
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    OnPenInvalidated));

        /// <summary>
        /// Gets or sets the line cap applied to both ends of the arc stroke. Default is <c>PenLineCap.Round</c>.
        /// </summary>
        public PenLineCap StrokeLineCap
        {
            get => (PenLineCap)GetValue(StrokeLineCapProperty);
            set => SetValue(StrokeLineCapProperty, value);
        }

        #endregion StrokeLineCap

        #region StartAngle

        /// <summary>
        /// Identifies the <c>StartAngle</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty StartAngleProperty =
            DependencyProperty.Register(
                nameof(StartAngle),
                typeof(double),
                typeof(Arc),
                new FrameworkPropertyMetadata(-90.0, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Start angle of the arc in degrees (-90° corresponds to 12 o'clock).
        /// </summary>
        public double StartAngle
        {
            get => (double)GetValue(StartAngleProperty);
            set => SetValue(StartAngleProperty, value);
        }

        #endregion StartAngle

        #region SweepAngle

        /// <summary>
        /// Identifies the <c>SweepAngle</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SweepAngleProperty =
            DependencyProperty.Register(
                nameof(SweepAngle),
                typeof(double),
                typeof(Arc),
                new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Sweep angle of the arc in degrees. When it equals <see cref="double.NaN"/>,
        /// computed automatically from <see cref="Minimum"/>, <see cref="Maximum"/> and <see cref="Value"/>.
        /// </summary>
        public double SweepAngle
        {
            get => (double)GetValue(SweepAngleProperty);
            set => SetValue(SweepAngleProperty, value);
        }

        #endregion SweepAngle

        #region Minimum / Maximum / Value

        /// <summary>
        /// Identifies the <c>Minimum</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register(
                nameof(Minimum),
                typeof(double),
                typeof(Arc),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Gets or sets the lower bound of the range used to derive the sweep angle when <c>SweepAngle</c> is <c>NaN</c>. Default is <c>0</c>.
        /// </summary>
        public double Minimum
        {
            get => (double)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Maximum</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(
                nameof(Maximum),
                typeof(double),
                typeof(Arc),
                new FrameworkPropertyMetadata(100.0, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Gets or sets the upper bound of the range used to derive the sweep angle when <c>SweepAngle</c> is <c>NaN</c>. Default is <c>100</c>.
        /// </summary>
        public double Maximum
        {
            get => (double)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Value</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(double),
                typeof(Arc),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Gets or sets the current value inside the <c>Minimum</c> to <c>Maximum</c> range. The fraction of the range is mapped to a full turn of 360 degrees when <c>SweepAngle</c> is not set.
        /// </summary>
        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        #endregion Minimum / Maximum / Value

        /// <summary>
        /// Draws the track ring and the foreground arc for the current start and sweep angles, caching the pens created from the brushes.
        /// </summary>
        /// <param name="drawingContext">The drawing context that renders the element.</param>
        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            var width = ActualWidth;
            var height = ActualHeight;
            var thickness = StrokeThickness;

            if (!IsFinite(width) || !IsFinite(height) || !IsFinite(thickness) ||
                width <= 0.0 || height <= 0.0 || thickness <= 0.0)
            {
                return;
            }

            var radiusX = Math.Max(0.0, (width - thickness) * 0.5);
            var radiusY = Math.Max(0.0, (height - thickness) * 0.5);
            if (radiusX <= 0.0 || radiusY <= 0.0)
                return;

            var center = new Point(width * 0.5, height * 0.5);

            var trackPen = GetOrCreateTrackPen(thickness);
            if (trackPen is not null)
                drawingContext.DrawEllipse(null, trackPen, center, radiusX, radiusY);

            var sweep = ResolveSweepAngle();
            if (Math.Abs(sweep) < 0.05)
                return;

            var foregroundPen = GetOrCreateForegroundPen(thickness);
            if (foregroundPen is null)
                return;

            if (Math.Abs(sweep) >= 359.99)
            {
                drawingContext.DrawEllipse(null, foregroundPen, center, radiusX, radiusY);
                return;
            }

            var startAngle = IsFinite(StartAngle) ? StartAngle : -90.0;
            var startRad = startAngle * (Math.PI / 180.0);
            var endRad = (startAngle + sweep) * (Math.PI / 180.0);

            var startPoint = new Point(
                center.X + radiusX * Math.Cos(startRad),
                center.Y + radiusY * Math.Sin(startRad));
            var endPoint = new Point(
                center.X + radiusX * Math.Cos(endRad),
                center.Y + radiusY * Math.Sin(endRad));

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(startPoint, isFilled: false, isClosed: false);
                ctx.ArcTo(
                    endPoint,
                    new Size(radiusX, radiusY),
                    rotationAngle: 0.0,
                    isLargeArc: Math.Abs(sweep) > 180.0,
                    sweepDirection: sweep >= 0.0 ? SweepDirection.Clockwise : SweepDirection.Counterclockwise,
                    isStroked: true,
                    isSmoothJoin: false);
            }

            geometry.Freeze();
            drawingContext.DrawGeometry(null, foregroundPen, geometry);
        }

        private double ResolveSweepAngle()
        {
            var explicitSweep = SweepAngle;
            if (IsFinite(explicitSweep))
                return Clamp(explicitSweep, -360.0, 360.0);

            var min = Minimum;
            var max = Maximum;
            var val = Value;

            if (!IsFinite(min) || !IsFinite(max) || !IsFinite(val) || max <= min)
                return 0.0;

            var ratio = (Clamp(val, min, max) - min) / (max - min);
            return ratio * 360.0;
        }

        private Pen? GetOrCreateForegroundPen(double thickness)
        {
            var stroke = Stroke;
            if (stroke is null)
                return null;

            if (_cachedForegroundPen is not null)
                return _cachedForegroundPen;

            var cap = StrokeLineCap;
            var pen = new Pen(stroke, thickness)
            {
                StartLineCap = cap,
                EndLineCap = cap
            };

            if (stroke.IsFrozen)
            {
                pen.Freeze();
                _cachedForegroundPen = pen;
            }

            return pen;
        }

        private Pen? GetOrCreateTrackPen(double thickness)
        {
            var trackStroke = TrackStroke;
            if (trackStroke is null)
                return null;

            if (_cachedTrackPen is not null)
                return _cachedTrackPen;

            var pen = new Pen(trackStroke, thickness);
            if (trackStroke.IsFrozen)
            {
                pen.Freeze();
                _cachedTrackPen = pen;
            }

            return pen;
        }

        private static void OnPenInvalidated(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Arc arc)
                arc._cachedForegroundPen = null;
        }

        private static void OnTrackPenInvalidated(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Arc arc)
                arc._cachedTrackPen = null;
        }

        private static void OnAllPensInvalidated(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Arc arc)
            {
                arc._cachedForegroundPen = null;
                arc._cachedTrackPen = null;
            }
        }

        private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

        private static double Clamp(double value, double min, double max)
            => value < min ? min : (value > max ? max : value);
    }
}