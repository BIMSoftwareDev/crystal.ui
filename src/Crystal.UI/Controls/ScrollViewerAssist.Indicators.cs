using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    public static partial class ScrollViewerAssist
    {
        #region ShowSeparators & CanScrollUp / CanScrollDown

        public static readonly DependencyProperty ShowSeparatorsProperty =
            DependencyProperty.RegisterAttached(
                "ShowSeparators",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false, OnShowSeparatorsChanged));

        public static void SetShowSeparators(DependencyObject element, bool value)
            => element.SetValue(ShowSeparatorsProperty, value);

        public static bool GetShowSeparators(DependencyObject element)
            => (bool)element.GetValue(ShowSeparatorsProperty);

        private static readonly DependencyPropertyKey _canScrollUpPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "CanScrollUp",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CanScrollUpProperty = _canScrollUpPropertyKey.DependencyProperty;

        public static bool GetCanScrollUp(DependencyObject element)
            => (bool)element.GetValue(CanScrollUpProperty);

        private static readonly DependencyPropertyKey _canScrollDownPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "CanScrollDown",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CanScrollDownProperty = _canScrollDownPropertyKey.DependencyProperty;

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

        public static readonly DependencyProperty SyncHorizontalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SyncHorizontalOffset",
                typeof(double),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(0d, OnSyncHorizontalOffsetChanged));

        public static void SetSyncHorizontalOffset(DependencyObject element, double value)
            => element.SetValue(SyncHorizontalOffsetProperty, value);

        public static double GetSyncHorizontalOffset(DependencyObject element)
            => (double)element.GetValue(SyncHorizontalOffsetProperty);

        private static void OnSyncHorizontalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer scrollViewer)
                scrollViewer.ScrollToHorizontalOffset((double)e.NewValue);
        }

        public static readonly DependencyProperty SyncVerticalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "SyncVerticalOffset",
                typeof(double),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(0d, OnSyncVerticalOffsetChanged));

        public static void SetSyncVerticalOffset(DependencyObject element, double value)
            => element.SetValue(SyncVerticalOffsetProperty, value);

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
