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
        #region Placement

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(ScrollBarPlacement),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(ScrollBarPlacement.Overlay));

        public static void SetPlacement(DependencyObject element, ScrollBarPlacement value)
            => element.SetValue(PlacementProperty, value);

        public static ScrollBarPlacement GetPlacement(DependencyObject element)
            => (ScrollBarPlacement)element.GetValue(PlacementProperty);

        #endregion Placement
        #region IsCompact

        public static readonly DependencyProperty IsCompactProperty =
            DependencyProperty.RegisterAttached(
                "IsCompact",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static void SetIsCompact(DependencyObject element, bool value)
            => element.SetValue(IsCompactProperty, value);

        public static bool GetIsCompact(DependencyObject element)
            => (bool)element.GetValue(IsCompactProperty);

        #endregion IsCompact
        #region IsAutoHideEnabled

        public static readonly DependencyProperty IsAutoHideEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsAutoHideEnabled",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static void SetIsAutoHideEnabled(DependencyObject element, bool value)
            => element.SetValue(IsAutoHideEnabledProperty, value);

        public static bool GetIsAutoHideEnabled(DependencyObject element)
            => (bool)element.GetValue(IsAutoHideEnabledProperty);

        #endregion IsAutoHideEnabled
        #region CornerRectangleVisibility

        public static readonly DependencyProperty CornerRectangleVisibilityProperty =
            DependencyProperty.RegisterAttached(
                "CornerRectangleVisibility",
                typeof(Visibility),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(Visibility.Collapsed));

        public static void SetCornerRectangleVisibility(DependencyObject element, Visibility value)
            => element.SetValue(CornerRectangleVisibilityProperty, value);

        public static Visibility GetCornerRectangleVisibility(DependencyObject element)
            => (Visibility)element.GetValue(CornerRectangleVisibilityProperty);

        #endregion CornerRectangleVisibility
        #region IgnorePadding

        public static readonly DependencyProperty IgnorePaddingProperty =
            DependencyProperty.RegisterAttached(
                "IgnorePadding",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        public static void SetIgnorePadding(DependencyObject element, bool value)
            => element.SetValue(IgnorePaddingProperty, value);

        public static bool GetIgnorePadding(DependencyObject element)
            => (bool)element.GetValue(IgnorePaddingProperty);

        #endregion IgnorePadding
    }
}
