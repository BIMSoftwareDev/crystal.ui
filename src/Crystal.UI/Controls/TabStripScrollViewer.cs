using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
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
}
