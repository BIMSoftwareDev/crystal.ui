using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Lightweight scroll host for the tab strip with mouse wheel support, step-scroll commands
    /// and local auto-scroll to the selected tab without shifting the outer <see cref="ScrollViewer"/>s.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class TabStripScrollViewer : ScrollViewer
    {
        private const double ScrollTolerance = 0.5;

        /// <summary>Gets the routed command that scrolls the tab strip one step backward.</summary>
        public static readonly RoutedCommand ScrollBackwardCommand =
            new(nameof(ScrollBackwardCommand), typeof(TabStripScrollViewer));

        /// <summary>Gets the routed command that scrolls the tab strip one step forward.</summary>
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

        /// <summary>Represents the scroll host of a tab strip, with mouse wheel scrolling, step scroll commands and local auto-scroll to the selected tab.</summary>
        public TabStripScrollViewer()
        {
            Focusable = false;
            IsTabStop = false;
            UpdateScrollBarModes();
            AddHandler(Selector.SelectedEvent, new RoutedEventHandler(OnDescendantTabItemSelected));
        }

        /// <summary>Identifies the <c>Orientation</c> dependency property.</summary>
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(Orientation.Horizontal, OnScrollModeChanged));

        /// <summary>Gets or sets the axis along which the tabs are scrolled; horizontal by default.</summary>
        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        /// <summary>Identifies the <c>IsScrollable</c> dependency property.</summary>
        public static readonly DependencyProperty IsScrollableProperty =
            DependencyProperty.Register(
                nameof(IsScrollable),
                typeof(bool),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(TabAssist.BooleanBoxes.TrueBox, OnScrollModeChanged));

        /// <summary>Gets or sets a value indicating whether the tabs may be scrolled; enabled by default.</summary>
        public bool IsScrollable
        {
            get => (bool)GetValue(IsScrollableProperty);
            set => SetValue(IsScrollableProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ScrollStep</c> dependency property.</summary>
        public static readonly DependencyProperty ScrollStepProperty =
            DependencyProperty.Register(
                nameof(ScrollStep),
                typeof(double),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(160.0),
                IsValidPositiveDouble);

        /// <summary>Gets or sets the distance the scroll commands move the viewport by, in device independent pixels; 160 by default.</summary>
        public double ScrollStep
        {
            get => (double)GetValue(ScrollStepProperty);
            set => SetValue(ScrollStepProperty, value);
        }
        // Round-21 F21-CMP-08: a non-positive or non-finite step reversed scrolling
        // or propagated NaN into the scroll offsets; rejected at set time now.
        private static bool IsValidPositiveDouble(object value)
            => value is double step && !double.IsNaN(step) && !double.IsInfinity(step) && step > 0.0;

        private static readonly DependencyPropertyKey _hasOverflowPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasOverflow),
                typeof(bool),
                typeof(TabStripScrollViewer),
                new PropertyMetadata(TabAssist.BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasOverflow</c> dependency property.</summary>
        public static readonly DependencyProperty HasOverflowProperty = _hasOverflowPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the tabs overflow the viewport along the orientation of the strip.</summary>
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

        /// <summary>Identifies the read only <c>CanScrollBackward</c> dependency property.</summary>
        public static readonly DependencyProperty CanScrollBackwardProperty = _canScrollBackwardPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the tab strip can still be scrolled backward.</summary>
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

        /// <summary>Identifies the read only <c>CanScrollForward</c> dependency property.</summary>
        public static readonly DependencyProperty CanScrollForwardProperty = _canScrollForwardPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the tab strip can still be scrolled forward.</summary>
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

        /// <summary>Stores the last measure constraint and measures the tabs with it.</summary>
        /// <param name="constraint">The available size that the parent can give to this element.</param>
        protected override Size MeasureOverride(Size constraint)
        {
            LastMeasureConstraint = constraint;
            return base.MeasureOverride(constraint);
        }

        /// <summary>Updates the overflow and scroll direction flags after the offset of the viewer changed.</summary>
        /// <param name="e">The event data of the scroll change.</param>
        protected override void OnScrollChanged(ScrollChangedEventArgs e)
        {
            base.OnScrollChanged(e);
            UpdateScrollFlags();
        }

        /// <summary>Scrolls the tab strip along its orientation with the mouse wheel and marks the event handled when the strip scrolls.</summary>
        /// <param name="e">The event data of the mouse wheel change.</param>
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
}
