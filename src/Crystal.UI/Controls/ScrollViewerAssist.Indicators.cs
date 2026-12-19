using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that add scroll indicators and offset synchronization to a <c>ScrollViewer</c>.
    /// </summary>
    public static partial class ScrollViewerAssist
    {
        #region ShowSeparators & CanScrollUp / CanScrollDown

        /// <summary>
        /// Identifies the <c>ShowSeparators</c> attached property.
        /// When <c>true</c>, the scroll viewer keeps the <c>CanScrollUp</c> and <c>CanScrollDown</c> flags up to date so the template can show or hide its separators. Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty ShowSeparatorsProperty =
            DependencyProperty.RegisterAttached(
                "ShowSeparators",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false, OnShowSeparatorsChanged));

        /// <summary>
        /// Sets the value of the <c>ShowSeparators</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowSeparators(DependencyObject element, bool value)
            => element.SetValue(ShowSeparatorsProperty, value);

        /// <summary>
        /// Gets the value of the <c>ShowSeparators</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowSeparators(DependencyObject element)
            => (bool)element.GetValue(ShowSeparatorsProperty);

        private static readonly DependencyPropertyKey _canScrollUpPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "CanScrollUp",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Identifies the read-only <c>CanScrollUp</c> attached property, updated while <c>ShowSeparators</c> is <c>true</c>.
        /// </summary>
        public static readonly DependencyProperty CanScrollUpProperty = _canScrollUpPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether the content can still be scrolled up; templates use it to show the top separator.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetCanScrollUp(DependencyObject element)
            => (bool)element.GetValue(CanScrollUpProperty);

        private static readonly DependencyPropertyKey _canScrollDownPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "CanScrollDown",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Identifies the read-only <c>CanScrollDown</c> attached property, updated while <c>ShowSeparators</c> is <c>true</c>.
        /// </summary>
        public static readonly DependencyProperty CanScrollDownProperty = _canScrollDownPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether the content can still be scrolled down; templates use it to show the bottom separator.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetCanScrollDown(DependencyObject element)
            => (bool)element.GetValue(CanScrollDownProperty);

        private static void OnShowSeparatorsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ScrollViewer sv)
                return;

            sv.Loaded -= OnSeparatorScrollViewerLoaded;
            sv.ScrollChanged -= OnSeparatorScrollChanged;

            if ((bool)e.NewValue)
            {
                sv.Loaded += OnSeparatorScrollViewerLoaded;
                sv.ScrollChanged += OnSeparatorScrollChanged;
                if (sv.IsLoaded)
                    UpdateSeparatorStates(sv);
            }
            else
            {
                sv.SetValue(_canScrollUpPropertyKey, false);
                sv.SetValue(_canScrollDownPropertyKey, false);
            }
        }

        private static void OnSeparatorScrollViewerLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is ScrollViewer sv)
                UpdateSeparatorStates(sv);
        }

        private static void OnSeparatorScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (sender is ScrollViewer sv)
                UpdateSeparatorStates(sv);
        }

        private static void UpdateSeparatorStates(ScrollViewer sv)
        {
            var canUp = sv.ScrollableHeight > _offsetEpsilon && sv.VerticalOffset > _offsetEpsilon;
            var canDown = sv.ScrollableHeight > _offsetEpsilon && sv.VerticalOffset < (sv.ScrollableHeight - _offsetEpsilon);

            if (GetCanScrollUp(sv) != canUp)
                sv.SetValue(_canScrollUpPropertyKey, canUp);

            if (GetCanScrollDown(sv) != canDown)
                sv.SetValue(_canScrollDownPropertyKey, canDown);
        }

        #endregion ShowSeparators & CanScrollUp / CanScrollDown
        #region SyncHorizontalOffset & SyncVerticalOffset

        /// <summary>
        /// Identifies the <c>SyncHorizontalOffset</c> attached property.
        /// Assigning it scrolls the viewer to that horizontal offset.
        /// </summary>
        public static readonly DependencyProperty SyncHorizontalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SyncHorizontalOffset",
                typeof(double),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(0d, OnSyncHorizontalOffsetChanged));

        /// <summary>
        /// Sets the value of the <c>SyncHorizontalOffset</c> attached property, which scrolls the viewer to that horizontal offset.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSyncHorizontalOffset(DependencyObject element, double value)
            => element.SetValue(SyncHorizontalOffsetProperty, value);

        /// <summary>
        /// Gets the value of the <c>SyncHorizontalOffset</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetSyncHorizontalOffset(DependencyObject element)
            => (double)element.GetValue(SyncHorizontalOffsetProperty);

        private static void OnSyncHorizontalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer scrollViewer)
                scrollViewer.ScrollToHorizontalOffset((double)e.NewValue);
        }

        /// <summary>
        /// Identifies the <c>SyncVerticalOffset</c> attached property.
        /// Assigning it scrolls the viewer to that vertical offset.
        /// </summary>
        public static readonly DependencyProperty SyncVerticalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SyncVerticalOffset",
                typeof(double),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(0d, OnSyncVerticalOffsetChanged));

        /// <summary>
        /// Sets the value of the <c>SyncVerticalOffset</c> attached property, which scrolls the viewer to that vertical offset.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSyncVerticalOffset(DependencyObject element, double value)
            => element.SetValue(SyncVerticalOffsetProperty, value);

        /// <summary>
        /// Gets the value of the <c>SyncVerticalOffset</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetSyncVerticalOffset(DependencyObject element)
            => (double)element.GetValue(SyncVerticalOffsetProperty);

        private static void OnSyncVerticalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer scrollViewer)
                scrollViewer.ScrollToVerticalOffset((double)e.NewValue);
        }

        #endregion SyncHorizontalOffset & SyncVerticalOffset
    }
}
