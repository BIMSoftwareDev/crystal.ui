using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// Lightweight divider line primitive that snaps to physical monitor pixels.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class DividerLine : FrameworkElement
    {
        private static readonly DashStyle _dashedStyle = CreateFrozenDashStyle([4.0, 3.0]);
        private static readonly DashStyle _dottedStyle = CreateFrozenDashStyle([0.0, 2.5]);

        private Pen? _cachedPen;
        private Brush? _cachedBrush;
        private double _cachedThickness;
        private DividerLineStyle _cachedStyle;

        /// <summary>
        /// Initializes a new instance of the <c>DividerLine</c> class.
        /// </summary>
        public DividerLine()
        {
            IsHitTestVisible = false;
            Focusable = false;
        }

        /// <summary>
        /// Identifies the <c>Stroke</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register(
                nameof(Stroke),
                typeof(Brush),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Brush of the line; when <c>null</c> the theme divider brush is used.
        /// </summary>
        public Brush? Stroke
        {
            get => (Brush?)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>LineThickness</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LineThicknessProperty =
            DependencyProperty.Register(
                nameof(LineThickness),
                typeof(double),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(
                    1.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Thickness of the line in device-independent pixels. 1 by default.
        /// </summary>
        public double LineThickness
        {
            get => (double)GetValue(LineThicknessProperty);
            set => SetValue(LineThicknessProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Orientation</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(
                    Orientation.Horizontal,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Direction of the line: horizontal stretches across its container, vertical stretches down it. Horizontal by default.
        /// </summary>
        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        /// <summary>
        /// Identifies the <c>LineStyle</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LineStyleProperty =
            DependencyProperty.Register(
                nameof(LineStyle),
                typeof(DividerLineStyle),
                typeof(DividerLine),
                new FrameworkPropertyMetadata(
                    DividerLineStyle.Solid,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Stroke pattern of the line: solid, dashed or dotted. Solid by default.
        /// </summary>
        public DividerLineStyle LineStyle
        {
            get => (DividerLineStyle)GetValue(LineStyleProperty);
            set => SetValue(LineStyleProperty, value);
        }

        /// <summary>
        /// Measures the line: it takes the available length along its direction and only <c>LineThickness</c> across it.
        /// </summary>
        /// <param name="availableSize">The available size that the parent can give to this element.</param>
        protected override Size MeasureOverride(Size availableSize)
        {
            var t = LineThickness;
            if (double.IsNaN(t) || double.IsInfinity(t) || t < 0.0)
                t = 0.0;

            return Orientation == Orientation.Horizontal
                ? new Size(0.0, t)
                : new Size(t, 0.0);
        }

        /// <summary>
        /// Draws the line with the current stroke, thickness, orientation and style.
        /// </summary>
        /// <param name="dc">The drawing context that renders the element.</param>
        protected override void OnRender(DrawingContext dc)
        {
            if (RenderSize.Width <= 0.0 || RenderSize.Height <= 0.0)
                return;

            var brush = Stroke;
            var thickness = LineThickness;
            if (brush is null || thickness <= 0.0 || double.IsNaN(thickness) || double.IsInfinity(thickness))
                return;

            var dpi = VisualTreeHelper.GetDpi(this);
            var dpiX = dpi.DpiScaleX > 0.0 ? dpi.DpiScaleX : 1.0;
            var dpiY = dpi.DpiScaleY > 0.0 ? dpi.DpiScaleY : 1.0;
            var lineStyle = LineStyle;

            if (Orientation == Orientation.Horizontal)
            {
                var snappedHeight = Math.Max(1.0, Math.Round(thickness * dpiY)) / dpiY;
                var y0 = Math.Round(((RenderSize.Height - snappedHeight) * 0.5) * dpiY) / dpiY;
                var y1 = y0 + snappedHeight;
                var width = RenderSize.Width;

                var guidelines = new GuidelineSet();
                guidelines.GuidelinesY.Add(y0);
                guidelines.GuidelinesY.Add(y1);
                dc.PushGuidelineSet(guidelines);

                if (lineStyle == DividerLineStyle.Solid)
                {
                    dc.DrawRectangle(brush, null, new Rect(0.0, y0, width, snappedHeight));
                }
                else
                {
                    var pen = GetOrCreateDashedPen(brush, snappedHeight, lineStyle);
                    var yCenter = y0 + (snappedHeight * 0.5);
                    var capInset = lineStyle == DividerLineStyle.Dotted ? snappedHeight * 0.5 : 0.0;
                    if (width - capInset > capInset)
                        dc.DrawLine(pen, new Point(capInset, yCenter), new Point(width - capInset, yCenter));
                }

                dc.Pop();
            }
            else
            {
                var snappedWidth = Math.Max(1.0, Math.Round(thickness * dpiX)) / dpiX;
                var x0 = Math.Round(((RenderSize.Width - snappedWidth) * 0.5) * dpiX) / dpiX;
                var x1 = x0 + snappedWidth;
                var height = RenderSize.Height;

                var guidelines = new GuidelineSet();
                guidelines.GuidelinesX.Add(x0);
                guidelines.GuidelinesX.Add(x1);
                dc.PushGuidelineSet(guidelines);

                if (lineStyle == DividerLineStyle.Solid)
                {
                    dc.DrawRectangle(brush, null, new Rect(x0, 0.0, snappedWidth, height));
                }
                else
                {
                    var pen = GetOrCreateDashedPen(brush, snappedWidth, lineStyle);
                    var xCenter = x0 + (snappedWidth * 0.5);
                    var capInset = lineStyle == DividerLineStyle.Dotted ? snappedWidth * 0.5 : 0.0;
                    if (height - capInset > capInset)
                        dc.DrawLine(pen, new Point(xCenter, capInset), new Point(xCenter, height - capInset));
                }

                dc.Pop();
            }
        }

        private Pen GetOrCreateDashedPen(Brush brush, double thickness, DividerLineStyle style)
        {
            if (_cachedPen is not null &&
                ReferenceEquals(_cachedBrush, brush) &&
                _cachedStyle == style &&
                Math.Abs(_cachedThickness - thickness) < 0.0005)
            {
                return _cachedPen;
            }

            var isDotted = style == DividerLineStyle.Dotted;
            var pen = new Pen(brush, thickness)
            {
                DashStyle = isDotted ? _dottedStyle : _dashedStyle,
                DashCap = isDotted ? PenLineCap.Round : PenLineCap.Flat,
                StartLineCap = isDotted ? PenLineCap.Round : PenLineCap.Flat,
                EndLineCap = isDotted ? PenLineCap.Round : PenLineCap.Flat
            };

            if (brush.IsFrozen && pen.CanFreeze)
                pen.Freeze();

            _cachedBrush = brush;
            _cachedThickness = thickness;
            _cachedStyle = style;
            _cachedPen = pen;
            return pen;
        }

        private static DashStyle CreateFrozenDashStyle(double[] dashes)
        {
            var dashStyle = new DashStyle(dashes, 0.0);
            dashStyle.Freeze();
            return dashStyle;
        }
    }
}
