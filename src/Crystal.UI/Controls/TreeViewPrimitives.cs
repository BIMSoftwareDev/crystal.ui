using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Легковесный элемент отступа уровня вложенности и отрисовки направляющих линий иерархии (Indent Guides).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class TreeViewIndentPresenter : FrameworkElement
    {
        private int _cachedDepth;
        private TreeViewItem? _hookedOwner;
        private Pen? _cachedPen;
        private Brush? _cachedBrush;
        private double _cachedThickness;

        public TreeViewIndentPresenter()
        {
            IsHitTestVisible = false;
            Focusable = false;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        public static readonly DependencyProperty IndentSizeProperty =
            DependencyProperty.Register(
                nameof(IndentSize),
                typeof(double),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    16.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public double IndentSize
        {
            get => (double)GetValue(IndentSizeProperty);
            set => SetValue(IndentSizeProperty, value);
        }

        public static readonly DependencyProperty ShowIndentGuidesProperty =
            DependencyProperty.Register(
                nameof(ShowIndentGuides),
                typeof(bool),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    TreeViewAssist.BooleanBoxes.TrueBox,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public bool ShowIndentGuides
        {
            get => (bool)GetValue(ShowIndentGuidesProperty);
            set => SetValue(ShowIndentGuidesProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IndentGuideBrushProperty =
            DependencyProperty.Register(
                nameof(IndentGuideBrush),
                typeof(Brush),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush? IndentGuideBrush
        {
            get => (Brush?)GetValue(IndentGuideBrushProperty);
            set => SetValue(IndentGuideBrushProperty, value);
        }

        public static readonly DependencyProperty IndentGuideThicknessProperty =
            DependencyProperty.Register(
                nameof(IndentGuideThickness),
                typeof(double),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    1.0,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public double IndentGuideThickness
        {
            get => (double)GetValue(IndentGuideThicknessProperty);
            set => SetValue(IndentGuideThicknessProperty, value);
        }

        public static readonly DependencyProperty ExpanderColumnWidthProperty =
            DependencyProperty.Register(
                nameof(ExpanderColumnWidth),
                typeof(double),
                typeof(TreeViewIndentPresenter),
                new FrameworkPropertyMetadata(
                    18.0,
                    FrameworkPropertyMetadataOptions.AffectsRender));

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