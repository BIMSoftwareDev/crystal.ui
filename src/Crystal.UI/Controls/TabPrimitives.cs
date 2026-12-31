using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Single-line tab header strip with inter-item spacing support (<see cref="ItemSpacing"/>)
    /// and uniform stretching (<see cref="IsFullWidth"/>) without clipping long tabs.
    /// </summary>
    public class CrystalTabStripPanel : Panel
    {
        private readonly List<UIElement> _visibleChildren = new(8);
        private double[] _allocatedLengths = [];

        /// <summary>Identifies the <c>Placement</c> dependency property.</summary>
        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(Dock),
                typeof(CrystalTabStripPanel),
                new FrameworkPropertyMetadata(
                    Dock.Top,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        /// <summary>
        /// Edge of the control the tab strip is placed on; tabs flow horizontally for <c>Top</c> and <c>Bottom</c>
        /// and vertically for <c>Left</c> and <c>Right</c>. <c>Top</c> by default.
        /// </summary>
        public Dock Placement
        {
            get => (Dock)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        // Round-25 F25-CMP-01: the presenter geometry feeds measure/render paths that
        // only clamp with Math.Max (which propagates NaN); non-finite or negative
        // sizes reject at set time instead of reaching layout.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }
        /// <summary>Identifies the <c>ItemSpacing</c> dependency property.</summary>
        public static readonly DependencyProperty ItemSpacingProperty =
            DependencyProperty.Register(
                nameof(ItemSpacing),
                typeof(double),
                typeof(CrystalTabStripPanel),
                new FrameworkPropertyMetadata(
                    4.0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange),
                IsValidNonNegativeDouble);

        /// <summary>Gap between two neighbouring tabs, in device-independent pixels; 4 by default.</summary>
        public double ItemSpacing
        {
            get => (double)GetValue(ItemSpacingProperty);
            set => SetValue(ItemSpacingProperty, value);
        }

        /// <summary>Identifies the <c>IsFullWidth</c> dependency property.</summary>
        public static readonly DependencyProperty IsFullWidthProperty =
            DependencyProperty.Register(
                nameof(IsFullWidth),
                typeof(bool),
                typeof(CrystalTabStripPanel),
                new FrameworkPropertyMetadata(
                    TabAssist.BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        /// <summary>Stretches the tabs over the whole width of the strip, sharing the free space between them; <c>false</c> by default.</summary>
        public bool IsFullWidth
        {
            get => (bool)GetValue(IsFullWidthProperty);
            set => SetValue(IsFullWidthProperty, TabAssist.BooleanBoxes.Box(value));
        }

        private bool IsHorizontal => Placement is Dock.Top or Dock.Bottom;

        /// <summary>
        /// Measures the visible tabs, applies the item spacing and, when <c>IsFullWidth</c> is set, distributes the free space
        /// between the tabs before returning their total size.
        /// </summary>
        /// <param name="availableSize">The available size that the parent can give to this element.</param>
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

        /// <summary>
        /// Places the visible tabs one after another with the configured spacing, stretching them over the whole strip
        /// when <c>IsFullWidth</c> is set.
        /// </summary>
        /// <param name="finalSize">The final size this element has been given.</param>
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

    internal static class VisualPresentationExtensions
    {
        internal static bool IsConnectedToPresentationSource(this Visual visual)
            => PresentationSource.FromVisual(visual) is not null;
    }
}