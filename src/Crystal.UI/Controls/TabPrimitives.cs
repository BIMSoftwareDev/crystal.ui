using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Однострочная панель заголовков вкладок с поддержкой межэлементного отступа (<see cref="ItemSpacing"/>)
    /// и равномерного растягивания (<see cref="IsFullWidth"/>) без обрезки длинных вкладок.
    /// </summary>
    public class CrystalTabStripPanel : Panel
    {
        private readonly List<UIElement> _visibleChildren = new(8);
        private double[] _allocatedLengths = [];

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(Dock),
                typeof(CrystalTabStripPanel),
                new FrameworkPropertyMetadata(
                    Dock.Top,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public Dock Placement
        {
            get => (Dock)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        public static readonly DependencyProperty ItemSpacingProperty =
            DependencyProperty.Register(
                nameof(ItemSpacing),
                typeof(double),
                typeof(CrystalTabStripPanel),
                new FrameworkPropertyMetadata(
                    4.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public double ItemSpacing
        {
            get => (double)GetValue(ItemSpacingProperty);
            set => SetValue(ItemSpacingProperty, value);
        }

        public static readonly DependencyProperty IsFullWidthProperty =
            DependencyProperty.Register(
                nameof(IsFullWidth),
                typeof(bool),
                typeof(CrystalTabStripPanel),
                new FrameworkPropertyMetadata(
                    TabAssist.BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public bool IsFullWidth
        {
            get => (bool)GetValue(IsFullWidthProperty);
            set => SetValue(IsFullWidthProperty, TabAssist.BooleanBoxes.Box(value));
        }

        private bool IsHorizontal => Placement is Dock.Top or Dock.Bottom;

        protected override Size MeasureOverride(Size availableSize)
        {
            _visibleChildren.Clear();
            var children = InternalChildren;

            for (var i = 0; i < children.Count; i++)
            {
                var child = children[i];
                if (child is null)
                    continue;

                if (child.Visibility == Visibility.Collapsed)
                {
                    child.Measure(default);
                    continue;
                }

                _visibleChildren.Add(child);
            }

            var count = _visibleChildren.Count;
            if (count == 0)
                return default;

            var horizontal = IsHorizontal;
            var spacing = Math.Max(0.0, ItemSpacing);
            var totalSpacing = spacing * (count - 1);

            var naturalSlot = horizontal
                ? new Size(double.PositiveInfinity, availableSize.Height)
                : new Size(availableSize.Width, double.PositiveInfinity);

            if (_allocatedLengths.Length < count)
                _allocatedLengths = new double[Math.Max(count, 8)];

            var sumNaturalMain = 0.0;
            var maxCross = 0.0;

            for (var i = 0; i < count; i++)
            {
                var child = _visibleChildren[i];
                child.Measure(naturalSlot);
                var desired = child.DesiredSize;

                var main = horizontal ? desired.Width : desired.Height;
                var cross = horizontal ? desired.Height : desired.Width;

                _allocatedLengths[i] = main;
                sumNaturalMain += main;
                if (cross > maxCross)
                    maxCross = cross;
            }

            var totalMain = sumNaturalMain + totalSpacing;

            if (IsFullWidth)
            {
                var targetMain = ResolveTargetMainConstraint(availableSize, horizontal);
                if (!double.IsInfinity(targetMain) && !double.IsNaN(targetMain) && targetMain > totalMain)
                {
                    DistributeWaterFilling(_allocatedLengths, count, targetMain - totalSpacing);
                    maxCross = 0.0;

                    for (var i = 0; i < count; i++)
                    {
                        var child = _visibleChildren[i];
                        var slotMain = _allocatedLengths[i];
                        child.Measure(horizontal
                            ? new Size(slotMain, availableSize.Height)
                            : new Size(availableSize.Width, slotMain));

                        var cross = horizontal ? child.DesiredSize.Height : child.DesiredSize.Width;
                        if (cross > maxCross)
                            maxCross = cross;
                    }

                    totalMain = targetMain;
                }
            }

            return horizontal
                ? new Size(totalMain, maxCross)
                : new Size(maxCross, totalMain);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var count = _visibleChildren.Count;
            if (count == 0)
                return finalSize;

            var horizontal = IsHorizontal;
            var spacing = Math.Max(0.0, ItemSpacing);
            var totalSpacing = spacing * (count - 1);

            var finalMain = horizontal ? finalSize.Width : finalSize.Height;
            var finalCross = horizontal ? finalSize.Height : finalSize.Width;

            if (IsFullWidth)
            {
                var sumCurrent = 0.0;
                for (var i = 0; i < count; i++)
                {
                    var d = _visibleChildren[i].DesiredSize;
                    _allocatedLengths[i] = horizontal ? d.Width : d.Height;
                    sumCurrent += _allocatedLengths[i];
                }

                if (finalMain > sumCurrent + totalSpacing)
                    DistributeWaterFilling(_allocatedLengths, count, finalMain - totalSpacing);
            }

            var offset = 0.0;
            for (var i = 0; i < count; i++)
            {
                var child = _visibleChildren[i];
                var main = IsFullWidth
                    ? _allocatedLengths[i]
                    : (horizontal ? child.DesiredSize.Width : child.DesiredSize.Height);

                if (horizontal)
                    child.Arrange(new Rect(offset, 0.0, main, finalCross));
                else
                    child.Arrange(new Rect(0.0, offset, finalCross, main));

                offset += main + spacing;
            }

            return finalSize;
        }

        private double ResolveTargetMainConstraint(Size availableSize, bool horizontal)
        {
            var direct = horizontal ? availableSize.Width : availableSize.Height;
            if (!double.IsInfinity(direct) && !double.IsNaN(direct))
                return direct;

            DependencyObject? current = this;
            while (current is not null)
            {
                current = VisualTreeHelper.GetParent(current);
                if (current is TabStripScrollViewer scrollViewer)
                {
                    var constraint = scrollViewer.LastMeasureConstraint;
                    return horizontal ? constraint.Width : constraint.Height;
                }
            }

            return double.PositiveInfinity;
        }

        private static void DistributeWaterFilling(double[] lengths, int count, double availableSpace)
        {
            if (count <= 0 || availableSpace <= 0.0)
                return;

            ulong lockedMask = 0;
            var lockedArray = count > 64 ? new bool[count] : null;

            var remainingCount = count;
            var remainingSpace = availableSpace;

            while (remainingCount > 0)
            {
                var share = remainingSpace / remainingCount;
                var anyLockedThisPass = false;

                for (var i = 0; i < count; i++)
                {
                    var isLocked = lockedArray is null
                        ? (lockedMask & (1UL << i)) != 0
                        : lockedArray[i];

                    if (!isLocked && lengths[i] > share)
                    {
                        if (lockedArray is null)
                            lockedMask |= 1UL << i;
                        else
                            lockedArray[i] = true;

                        remainingSpace -= lengths[i];
                        remainingCount--;
                        anyLockedThisPass = true;
                    }
                }

                if (!anyLockedThisPass)
                {
                    for (var i = 0; i < count; i++)
                    {
                        var isLocked = lockedArray is null
                            ? (lockedMask & (1UL << i)) != 0
                            : lockedArray[i];

                        if (!isLocked)
                            lengths[i] = share;
                    }
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Легковесный хост прокрутки полосы вкладок с поддержкой колеса мыши, команд пошаговой прокрутки
    /// и локального автоскролла к выбранной вкладке без смещения внешних <see cref="ScrollViewer"/>.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class TabStripScrollViewer : ScrollViewer
    {
        private const double ScrollTolerance = 0.5;

        public static readonly RoutedCommand ScrollBackwardCommand =
            new(nameof(ScrollBackwardCommand), typeof(TabStripScrollViewer));

        public static readonly RoutedCommand ScrollForwardCommand =
            new(nameof(ScrollForwardCommand), typeof(TabStripScrollViewer));

        internal Size LastMeasureConstraint { get; private set; }

        static TabStripScrollViewer()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(TabStripScrollViewer),
                new CommandBinding(ScrollBackwardCommand, OnScrollBackwardExecuted, OnScrollBackwardCanExecute));

            CommandManager.RegisterClassCommandBinding(
                typeof(TabStripScrollViewer),
                new CommandBinding(ScrollForwardCommand, OnScrollForwardExecuted, OnScrollForwardCanExecute));
        }

        public TabStripScrollViewer()
        {
            Focusable = false;
            IsTabStop = false;
            UpdateScrollBarModes();
            AddHandler(Selector.SelectedEvent, new RoutedEventHandler(OnDescendantTabItemSelected));
        }

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(Orientation.Horizontal, OnScrollModeChanged));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public static readonly DependencyProperty IsScrollableProperty =
            DependencyProperty.Register(
                nameof(IsScrollable),
                typeof(bool),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(TabAssist.BooleanBoxes.TrueBox, OnScrollModeChanged));

        public bool IsScrollable
        {
            get => (bool)GetValue(IsScrollableProperty);
            set => SetValue(IsScrollableProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ScrollStepProperty =
            DependencyProperty.Register(
                nameof(ScrollStep),
                typeof(double),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(160.0));

        public double ScrollStep
        {
            get => (double)GetValue(ScrollStepProperty);
            set => SetValue(ScrollStepProperty, value);
        }

        private static readonly DependencyPropertyKey _hasOverflowPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasOverflow),
                typeof(bool),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasOverflowProperty = _hasOverflowPropertyKey.DependencyProperty;

        public bool HasOverflow
        {
            get => (bool)GetValue(HasOverflowProperty);
            private set => SetValue(_hasOverflowPropertyKey, TabAssist.BooleanBoxes.Box(value));
        }

        private static readonly DependencyPropertyKey _canScrollBackwardPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(CanScrollBackward),
                typeof(bool),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty CanScrollBackwardProperty = _canScrollBackwardPropertyKey.DependencyProperty;

        public bool CanScrollBackward
        {
            get => (bool)GetValue(CanScrollBackwardProperty);
            private set => SetValue(_canScrollBackwardPropertyKey, TabAssist.BooleanBoxes.Box(value));
        }

        private static readonly DependencyPropertyKey _canScrollForwardPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(CanScrollForward),
                typeof(bool),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty CanScrollForwardProperty = _canScrollForwardPropertyKey.DependencyProperty;

        public bool CanScrollForward
        {
            get => (bool)GetValue(CanScrollForwardProperty);
            private set => SetValue(_canScrollForwardPropertyKey, TabAssist.BooleanBoxes.Box(value));
        }

        private static void OnScrollModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TabStripScrollViewer viewer)
            {
                viewer.UpdateScrollBarModes();
                viewer.UpdateScrollFlags();
            }
        }

        private void UpdateScrollBarModes()
        {
            if (!IsScrollable)
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
            }
            else if (Orientation == Orientation.Horizontal)
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
            }
            else
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
                VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
            }
        }

        protected override Size MeasureOverride(Size constraint)
        {
            LastMeasureConstraint = constraint;
            return base.MeasureOverride(constraint);
        }

        protected override void OnScrollChanged(ScrollChangedEventArgs e)
        {
            base.OnScrollChanged(e);
            UpdateScrollFlags();
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            if (!IsScrollable || !HasOverflow || e.Handled)
            {
                base.OnMouseWheel(e);
                return;
            }

            var delta = -e.Delta * 0.5;
            if (Orientation == Orientation.Horizontal)
                ScrollToHorizontalOffset(Math.Max(0.0, Math.Min(ScrollableWidth, HorizontalOffset + delta)));
            else
                ScrollToVerticalOffset(Math.Max(0.0, Math.Min(ScrollableHeight, VerticalOffset + delta)));

            e.Handled = true;
        }

        private void OnDescendantTabItemSelected(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is not TabItem tabItem || !IsScrollable)
                return;

            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Loaded,
                new Action(() => EnsureTabVisible(tabItem)));
        }

        internal void EnsureTabVisible(TabItem tabItem)
        {
            if (!HasOverflow || !tabItem.IsConnectedToPresentationSource() || !IsAncestorOf(tabItem))
                return;

            var bounds = tabItem.TransformToAncestor(this).TransformBounds(new Rect(0, 0, tabItem.ActualWidth, tabItem.ActualHeight));

            if (Orientation == Orientation.Horizontal)
            {
                if (bounds.Left < 0)
                    ScrollToHorizontalOffset(Math.Max(0.0, HorizontalOffset + bounds.Left - 8.0));
                else if (bounds.Right > ViewportWidth)
                    ScrollToHorizontalOffset(Math.Min(ScrollableWidth, HorizontalOffset + (bounds.Right - ViewportWidth) + 8.0));
            }
            else
            {
                if (bounds.Top < 0)
                    ScrollToVerticalOffset(Math.Max(0.0, VerticalOffset + bounds.Top - 8.0));
                else if (bounds.Bottom > ViewportHeight)
                    ScrollToVerticalOffset(Math.Min(ScrollableHeight, VerticalOffset + (bounds.Bottom - ViewportHeight) + 8.0));
            }
        }

        private void UpdateScrollFlags()
        {
            if (!IsScrollable)
            {
                HasOverflow = false;
                CanScrollBackward = false;
                CanScrollForward = false;
                return;
            }

            var scrollable = Orientation == Orientation.Horizontal ? ScrollableWidth : ScrollableHeight;
            var offset = Orientation == Orientation.Horizontal ? HorizontalOffset : VerticalOffset;

            var overflow = scrollable > ScrollTolerance;
            HasOverflow = overflow;
            CanScrollBackward = overflow && offset > ScrollTolerance;
            CanScrollForward = overflow && offset < scrollable - ScrollTolerance;

            CommandManager.InvalidateRequerySuggested();
        }

        private static void OnScrollBackwardCanExecute(object sender, CanExecuteRoutedEventArgs e)
            => e.CanExecute = sender is TabStripScrollViewer { CanScrollBackward: true };

        private static void OnScrollBackwardExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not TabStripScrollViewer viewer)
                return;

            if (viewer.Orientation == Orientation.Horizontal)
                viewer.ScrollToHorizontalOffset(Math.Max(0.0, viewer.HorizontalOffset - viewer.ScrollStep));
            else
                viewer.ScrollToVerticalOffset(Math.Max(0.0, viewer.VerticalOffset - viewer.ScrollStep));
        }

        private static void OnScrollForwardCanExecute(object sender, CanExecuteRoutedEventArgs e)
            => e.CanExecute = sender is TabStripScrollViewer { CanScrollForward: true };

        private static void OnScrollForwardExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not TabStripScrollViewer viewer)
                return;

            if (viewer.Orientation == Orientation.Horizontal)
                viewer.ScrollToHorizontalOffset(Math.Min(viewer.ScrollableWidth, viewer.HorizontalOffset + viewer.ScrollStep));
            else
                viewer.ScrollToVerticalOffset(Math.Min(viewer.ScrollableHeight, viewer.VerticalOffset + viewer.ScrollStep));
        }
    }

    internal static class VisualPresentationExtensions
    {
        internal static bool IsConnectedToPresentationSource(this Visual visual)
            => PresentationSource.FromVisual(visual) is not null;
    }
}