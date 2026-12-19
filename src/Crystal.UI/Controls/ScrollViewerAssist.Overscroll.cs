using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that control whether the mouse wheel of a <c>ScrollViewer</c> passes to its parent once the viewer reaches its edge.
    /// </summary>
    public static partial class ScrollViewerAssist
    {
        #region OverscrollBehavior & BubbleVerticalScroll

        private static readonly RoutedEventHandler _bubbleMouseWheelHandler = OnScrollViewerMouseWheelBubble;

        [ThreadStatic]
        private static ScrollViewer? _activeWheelTarget;

        [ThreadStatic]
        private static bool _activeTargetCouldScroll;

        /// <summary>
        /// Identifies the <c>OverscrollBehavior</c> attached property.
        /// Decides whether the mouse wheel chains to the parent at the boundaries of the scroll viewer. Default is <c>OverscrollBehavior.None</c>, which never passes the wheel to the parent.
        /// </summary>
        public static readonly DependencyProperty OverscrollBehaviorProperty =
            DependencyProperty.RegisterAttached(
                "OverscrollBehavior",
                typeof(OverscrollBehavior),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(OverscrollBehavior.None, OnWheelChainingChanged));

        /// <summary>
        /// Sets the value of the <c>OverscrollBehavior</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetOverscrollBehavior(DependencyObject element, OverscrollBehavior value)
            => element.SetValue(OverscrollBehaviorProperty, value);

        /// <summary>
        /// Gets the value of the <c>OverscrollBehavior</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static OverscrollBehavior GetOverscrollBehavior(DependencyObject element)
            => (OverscrollBehavior)element.GetValue(OverscrollBehaviorProperty);

        /// <summary>
        /// Identifies the <c>BubbleVerticalScroll</c> attached property.
        /// When <c>true</c>, the mouse wheel passes to the parent as soon as the viewer cannot scroll further in that direction. Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty BubbleVerticalScrollProperty =
            DependencyProperty.RegisterAttached(
                "BubbleVerticalScroll",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false, OnWheelChainingChanged));

        /// <summary>
        /// Sets the value of the <c>BubbleVerticalScroll</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetBubbleVerticalScroll(DependencyObject element, bool value)
            => element.SetValue(BubbleVerticalScrollProperty, value);

        /// <summary>
        /// Gets the value of the <c>BubbleVerticalScroll</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetBubbleVerticalScroll(DependencyObject element)
            => (bool)element.GetValue(BubbleVerticalScrollProperty);

        private static void OnWheelChainingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ScrollViewer sv)
                return;

            sv.RemoveHandler(UIElement.MouseWheelEvent, _bubbleMouseWheelHandler);

            if (GetBubbleVerticalScroll(sv) || GetOverscrollBehavior(sv) != OverscrollBehavior.None)
            {
                sv.AddHandler(UIElement.MouseWheelEvent, _bubbleMouseWheelHandler, handledEventsToo: true);
            }
        }

        private static void OnScrollViewerClassMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta == 0 || sender is not ScrollViewer sv)
                return;

            if (!GetBubbleVerticalScroll(sv) && GetOverscrollBehavior(sv) == OverscrollBehavior.None)
                return;

            _activeWheelTarget = sv;
            _activeTargetCouldScroll = CanScrollVertically(sv, e.Delta);
        }

        private static void OnScrollViewerMouseWheelBubble(object sender, RoutedEventArgs e)
        {
            if (sender is not ScrollViewer sv || e is not MouseWheelEventArgs wheelArgs || wheelArgs.Delta == 0)
                return;

            var wasUnhandledBeforeThisViewer = ReferenceEquals(_activeWheelTarget, sv);
            var couldScrollBefore = _activeTargetCouldScroll;

            if (wasUnhandledBeforeThisViewer)
            {
                _activeWheelTarget = null;
                _activeTargetCouldScroll = false;
            }

            if (!wasUnhandledBeforeThisViewer || !wheelArgs.Handled)
                return;

            if (Keyboard.Modifiers == ModifierKeys.Shift && GetSupportHorizontalScroll(sv))
                return;

            var chainAtBoundary = GetBubbleVerticalScroll(sv) || GetOverscrollBehavior(sv) == OverscrollBehavior.Auto;

            if (chainAtBoundary)
            {
                if (couldScrollBefore || CanScrollVertically(sv, wheelArgs.Delta))
                    return;

                wheelArgs.Handled = false;
            }
            else if (GetOverscrollBehavior(sv) == OverscrollBehavior.Contain)
            {
                if (sv.ScrollableHeight > 0.1d)
                    return;

                wheelArgs.Handled = false;
            }
        }

        private static bool CanScrollVertically(ScrollViewer sv, int wheelDelta)
        {
            if (sv.ScrollableHeight <= 0d)
                return false;

            return wheelDelta > 0
                ? sv.VerticalOffset > 0.1d
                : sv.VerticalOffset < (sv.ScrollableHeight - 0.1d);
        }

        #endregion OverscrollBehavior & BubbleVerticalScroll
        #region Helpers

        private static UIElement? FindParentUIElement(DependencyObject element)
        {
            var current = GetParent(element);
            while (current is not null)
            {
                if (current is UIElement uiElement)
                    return uiElement;

                current = GetParent(current);
            }

            return null;
        }

        private static DependencyObject? GetParent(DependencyObject? element)
        {
            if (element is null)
                return null;

            if (element is Visual || element is Visual3D)
                return VisualTreeHelper.GetParent(element) ?? LogicalTreeHelper.GetParent(element);

            return LogicalTreeHelper.GetParent(element);
        }

        private static double Clamp(double value, double min, double max)
            => value < min ? min : (value > max ? max : value);

        #endregion Helpers
    }
}
