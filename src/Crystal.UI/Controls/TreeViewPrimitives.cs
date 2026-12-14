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

    /// <summary>
    /// Декоратор дочернего поддерева <see cref="TreeViewItem"/>:
    /// обеспечивает плавное раскрытие/сворачивание сверху вниз и автоматически уходит в прямой транзит
    /// при включённой виртуализации (<see cref="VirtualizingPanel.IsVirtualizingProperty"/>).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class TreeItemsCollapseDecorator : Decorator
    {
        private static readonly CubicEase _easeOut = CreateFrozenEase();

        private bool _hasLoadedOnce;
        private bool _isAnimating;
        private int _animationVersion;
        private TreeViewItem? _hookedOwner;
        private bool _suppressNextAnimation;

        public TreeItemsCollapseDecorator()
        {
            Visibility = Visibility.Collapsed;
            Opacity = 0.0;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(
                nameof(IsExpanded),
                typeof(bool),
                typeof(TreeItemsCollapseDecorator),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox, OnIsExpandedChanged));

        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(TreeItemsCollapseDecorator),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        private static readonly DependencyProperty _progressProperty =
            DependencyProperty.Register(
                "Progress",
                typeof(double),
                typeof(TreeItemsCollapseDecorator),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

        private double Progress
        {
            get => (double)GetValue(_progressProperty);
            set => SetValue(_progressProperty, value);
        }

        private static CubicEase CreateFrozenEase()
        {
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            ease.Freeze();
            return ease;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            AttachOwner();

            if (!_hasLoadedOnce)
            {
                _hasLoadedOnce = true;
                ApplyInstantState(IsExpanded);
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            DetachOwner();
            if (_isAnimating)
                ApplyInstantState(IsExpanded);
        }

        private void AttachOwner()
        {
            var owner = TemplatedParent as TreeViewItem;
            if (ReferenceEquals(_hookedOwner, owner))
                return;

            DetachOwner();
            if (owner is not null)
            {
                _hookedOwner = owner;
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
        {
            // При переиспользовании контейнера не проигрываем анимацию смены состояния данных
            _suppressNextAnimation = true;
            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Loaded,
                new Action(() => _suppressNextAnimation = false));
        }

        private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TreeItemsCollapseDecorator decorator)
                decorator.TransitionTo((bool)e.NewValue);
        }

        private void TransitionTo(bool expand)
        {
            var canAnimate = ShouldAnimate();
            _suppressNextAnimation = false;

            if (!canAnimate)
            {
                ApplyInstantState(expand);
                return;
            }

            var version = ++_animationVersion;
            _isAnimating = true;
            ClipToBounds = true;

            if (expand)
            {
                var start = Visibility == Visibility.Visible ? Progress : 0.0;
                Visibility = Visibility.Visible;

                var progressAnim = new DoubleAnimation(start, 1.0, TimeSpan.FromMilliseconds(160))
                {
                    EasingFunction = _easeOut
                };
                var opacityAnim = new DoubleAnimation(start, 1.0, TimeSpan.FromMilliseconds(140));

                progressAnim.Completed += (_, _) =>
                {
                    if (_animationVersion != version)
                        return;

                    ApplyInstantState(true);
                };

                BeginAnimation(_progressProperty, progressAnim);
                BeginAnimation(OpacityProperty, opacityAnim);
            }
            else
            {
                var start = Visibility == Visibility.Visible ? Progress : 1.0;

                var progressAnim = new DoubleAnimation(start, 0.0, TimeSpan.FromMilliseconds(140))
                {
                    EasingFunction = _easeOut
                };
                var opacityAnim = new DoubleAnimation(Opacity, 0.0, TimeSpan.FromMilliseconds(110));

                progressAnim.Completed += (_, _) =>
                {
                    if (_animationVersion != version)
                        return;

                    ApplyInstantState(false);
                };

                BeginAnimation(_progressProperty, progressAnim);
                BeginAnimation(OpacityProperty, opacityAnim);
            }
        }

        private void ApplyInstantState(bool expanded)
        {
            ++_animationVersion;
            _isAnimating = false;
            ClipToBounds = false;

            BeginAnimation(_progressProperty, null);
            BeginAnimation(OpacityProperty, null);

            if (expanded)
            {
                Progress = 1.0;
                Opacity = 1.0;
                Visibility = Visibility.Visible;
            }
            else
            {
                Progress = 0.0;
                Opacity = 0.0;
                Visibility = Visibility.Collapsed;
            }
        }

        private bool ShouldAnimate()
        {
            if (!_hasLoadedOnce ||
                _suppressNextAnimation ||
                !IsLoaded ||
                !IsAnimationEnabled ||
                !SystemParameters.ClientAreaAnimation ||
                PresentationSource.FromVisual(this) is null)
            {
                return false;
            }

            if (TemplatedParent is { } tp && VirtualizingPanel.GetIsVirtualizing(tp))
                return false;

            var ownerTree = TreeViewAssist.FindAncestorTreeView(this);
            if (ownerTree is not null && VirtualizingPanel.GetIsVirtualizing(ownerTree))
                return false;

            return true;
        }

        protected override Size MeasureOverride(Size constraint)
        {
            var child = Child;
            if (child is null)
                return default;

            child.Measure(constraint);
            var desired = child.DesiredSize;

            if (!_isAnimating)
                return desired;

            var p = Math.Max(0.0, Math.Min(1.0, Progress));
            return new Size(desired.Width, desired.Height * p);
        }

        protected override Size ArrangeOverride(Size arrangeSize)
        {
            var child = Child;
            if (child is null)
                return arrangeSize;

            var childHeight = _isAnimating
                ? Math.Max(arrangeSize.Height, child.DesiredSize.Height)
                : arrangeSize.Height;

            child.Arrange(new Rect(0.0, 0.0, arrangeSize.Width, childHeight));
            return arrangeSize;
        }
    }
}