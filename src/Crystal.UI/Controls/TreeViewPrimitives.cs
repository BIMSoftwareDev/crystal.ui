using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Lightweight indent element that draws the hierarchy guide lines (Indent Guides).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class TreeViewIndentPresenter : FrameworkElement
    {
        private int _cachedDepth;
        private TreeViewItem? _hookedOwner;
        private Pen? _cachedPen;
        private Brush? _cachedBrush;
        private double _cachedThickness;

        /// <summary>Initializes a new instance of the <c>TreeViewIndentPresenter</c> class.</summary>
        public TreeViewIndentPresenter()
        {
            IsHitTestVisible = false;
            Focusable = false;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        // Round-25 F25-CMP-01: the presenter geometry feeds measure/render paths that
        // only clamp with Math.Max (which propagates NaN); non-finite or negative
        // sizes reject at set time instead of reaching layout.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }
        /// <summary>Identifies the <c>IndentSize</c> dependency property.</summary>
        public static readonly DependencyProperty IndentSizeProperty =
            DependencyProperty.Register(
                nameof(IndentSize),
                typeof(double),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    16.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the width of one indentation level in device-independent units. Default is <c>16.0</c>.</summary>
        public double IndentSize
        {
            get => (double)GetValue(IndentSizeProperty);
            set => SetValue(IndentSizeProperty, value);
        }

        /// <summary>Identifies the <c>ShowIndentGuides</c> dependency property.</summary>
        public static readonly DependencyProperty ShowIndentGuidesProperty =
            DependencyProperty.Register(
                nameof(ShowIndentGuides),
                typeof(bool),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    TreeViewAssist.BooleanBoxes.TrueBox,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets or sets whether the vertical guide lines of the levels are drawn. The default is <c>true</c>.</summary>
        public bool ShowIndentGuides
        {
            get => (bool)GetValue(ShowIndentGuidesProperty);
            set => SetValue(ShowIndentGuidesProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IndentGuideBrush</c> dependency property.</summary>
        public static readonly DependencyProperty IndentGuideBrushProperty =
            DependencyProperty.Register(
                nameof(IndentGuideBrush),
                typeof(Brush),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Gets or sets the brush of the vertical indent guide lines; no lines are drawn when it is <c>null</c>.</summary>
        public Brush? IndentGuideBrush
        {
            get => (Brush?)GetValue(IndentGuideBrushProperty);
            set => SetValue(IndentGuideBrushProperty, value);
        }

        /// <summary>Identifies the <c>IndentGuideThickness</c> dependency property.</summary>
        public static readonly DependencyProperty IndentGuideThicknessProperty =
            DependencyProperty.Register(
                nameof(IndentGuideThickness),
                typeof(double),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    1.0,
                    FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the thickness of the indent guide lines in device-independent units. Default is <c>1.0</c>.</summary>
        public double IndentGuideThickness
        {
            get => (double)GetValue(IndentGuideThicknessProperty);
            set => SetValue(IndentGuideThicknessProperty, value);
        }

        /// <summary>Identifies the <c>ExpanderColumnWidth</c> dependency property.</summary>
        public static readonly DependencyProperty ExpanderColumnWidthProperty =
            DependencyProperty.Register(
                nameof(ExpanderColumnWidth),
                typeof(double),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    18.0,
                    FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the width of the expander column the guide lines are centred under. Default is <c>18.0</c>.</summary>
        public double ExpanderColumnWidth
        {
            get => (double)GetValue(ExpanderColumnWidthProperty);
            set => SetValue(ExpanderColumnWidthProperty, value);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            AttachOwner();
            RefreshDepthIfChanged();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            DetachOwner();
        }

        private void AttachOwner()
        {
            var currentOwner = TemplatedParent as TreeViewItem;
            if (ReferenceEquals(_hookedOwner, currentOwner))
                return;

            DetachOwner();
            if (currentOwner is not null)
            {
                _hookedOwner = currentOwner;
                _hookedOwner.DataContextChanged += OnOwnerDataContextChanged;
            }
        }

        private void DetachOwner()
        {
            if (_hookedOwner is not null)
            {
                _hookedOwner.DataContextChanged -= OnOwnerDataContextChanged;
                _hookedOwner = null;
            }
        }

        private void OnOwnerDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
            => RefreshDepthIfChanged();

        private void RefreshDepthIfChanged()
        {
            var depth = CalculateDepth(TemplatedParent as TreeViewItem);
            if (depth != _cachedDepth)
                InvalidateMeasure();
        }

        /// <summary>
        /// Measures one indentation width per level of the owning tree item and stores the depth it found
        /// in the depth attached property of the item.
        /// </summary>
        /// <param name="availableSize">The available size that the parent can give to this element.</param>
        protected override Size MeasureOverride(Size availableSize)
        {
            AttachOwner();
            var ownerItem = TemplatedParent as TreeViewItem;
            var depth = CalculateDepth(ownerItem);

            if (_cachedDepth != depth)
            {
                _cachedDepth = depth;
                if (ownerItem is not null)
                    TreeViewItemAssist.SetDepth(ownerItem, depth);
                InvalidateVisual();
            }

            var indent = Math.Max(0.0, IndentSize);
            return new Size(depth * indent, 0.0);
        }

        /// <summary>Draws the vertical guide line of every ancestor level of the owning tree item.</summary>
        /// <param name="dc">The drawing context that renders the element.</param>
        protected override void OnRender(DrawingContext dc)
        {
            var depth = _cachedDepth;
            if (depth <= 0 || !ShowIndentGuides)
                return;

            var brush = IndentGuideBrush;
            var thickness = IndentGuideThickness;
            if (brush is null || thickness <= 0.0 || double.IsNaN(thickness) || double.IsInfinity(thickness))
                return;

            var indent = Math.Max(0.0, IndentSize);
            if (indent <= 0.0)
                return;

            var topExtend = 0.0;
            var bottomExtend = 0.0;
            if (TemplatedParent is Control ownerControl)
            {
                var pad = ownerControl.Padding;
                topExtend = pad.Top;
                bottomExtend = pad.Bottom;
            }

            var y0 = -topExtend;
            var y1 = ActualHeight + bottomExtend;
            if (y1 <= y0)
                return;

            var pen = GetOrCreatePen(brush, thickness);
            var halfThickness = thickness * 0.5;
            var chevronCenter = Math.Min(ExpanderColumnWidth * 0.5, indent - 1.0);
            if (chevronCenter < 0.0)
                chevronCenter = indent * 0.5;

            for (var i = 0; i < depth; i++)
            {
                var x = Math.Round((i * indent) + chevronCenter) + halfThickness;

                var guidelines = new GuidelineSet();
                guidelines.GuidelinesX.Add(x - halfThickness);
                guidelines.GuidelinesX.Add(x + halfThickness);
                dc.PushGuidelineSet(guidelines);
                dc.DrawLine(pen, new Point(x, y0), new Point(x, y1));
                dc.Pop();
            }
        }

        private Pen GetOrCreatePen(Brush brush, double thickness)
        {
            if (_cachedPen is not null &&
                ReferenceEquals(_cachedBrush, brush) &&
                Math.Abs(_cachedThickness - thickness) < 0.001)
            {
                return _cachedPen;
            }

            var pen = new Pen(brush, thickness);
            if (brush.IsFrozen && pen.CanFreeze)
                pen.Freeze();

            _cachedBrush = brush;
            _cachedThickness = thickness;
            _cachedPen = pen;
            return pen;
        }

        private static int CalculateDepth(TreeViewItem? item)
        {
            if (item is null)
                return 0;

            var depth = 0;
            var current = VisualTreeHelper.GetParent(item);
            while (current is not null)
            {
                if (current is TreeViewItem)
                    depth++;
                else if (current is TreeView)
                    break;

                current = VisualTreeHelper.GetParent(current);
            }

            return depth;
        }
    }

}