using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties of a <c>ScrollViewer</c>: the scroll bar placement, the compact style, auto-hide, the corner rectangle and padding handling.
    /// </summary>
    public static partial class ScrollViewerAssist
    {
        #region Placement

        /// <summary>
        /// Where the scroll bars sit: over the content or in a separate column or row beside it. Overlay by default.
        /// </summary>
        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.RegisterAttached(
                "Placement",
                typeof(ScrollBarPlacement),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(ScrollBarPlacement.Overlay));

        /// <summary>
        /// Sets the value of the <c>Placement</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetPlacement(DependencyObject element, ScrollBarPlacement value)
            => element.SetValue(PlacementProperty, value);

        /// <summary>
        /// Gets the value of the <c>Placement</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ScrollBarPlacement GetPlacement(DependencyObject element)
            => (ScrollBarPlacement)element.GetValue(PlacementProperty);

        #endregion Placement
        #region IsCompact

        /// <summary>
        /// Whether the scroll bars use the thin compact style. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty IsCompactProperty =
            DependencyProperty.RegisterAttached(
                "IsCompact",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>IsCompact</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsCompact(DependencyObject element, bool value)
            => element.SetValue(IsCompactProperty, value);

        /// <summary>
        /// Gets the value of the <c>IsCompact</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsCompact(DependencyObject element)
            => (bool)element.GetValue(IsCompactProperty);

        #endregion IsCompact
        #region IsAutoHideEnabled

        /// <summary>
        /// Whether the scroll bars hide themselves while the pointer is away. <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty IsAutoHideEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsAutoHideEnabled",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>IsAutoHideEnabled</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsAutoHideEnabled(DependencyObject element, bool value)
            => element.SetValue(IsAutoHideEnabledProperty, value);

        /// <summary>
        /// Gets the value of the <c>IsAutoHideEnabled</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsAutoHideEnabled(DependencyObject element)
            => (bool)element.GetValue(IsAutoHideEnabledProperty);

        #endregion IsAutoHideEnabled
        #region CornerRectangleVisibility

        /// <summary>
        /// Visibility of the corner rectangle drawn where the two scroll bars meet. Collapsed by default.
        /// </summary>
        public static readonly DependencyProperty CornerRectangleVisibilityProperty =
            DependencyProperty.RegisterAttached(
                "CornerRectangleVisibility",
                typeof(Visibility),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(Visibility.Collapsed));

        /// <summary>
        /// Sets the value of the <c>CornerRectangleVisibility</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCornerRectangleVisibility(DependencyObject element, Visibility value)
            => element.SetValue(CornerRectangleVisibilityProperty, value);

        /// <summary>
        /// Gets the value of the <c>CornerRectangleVisibility</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Visibility GetCornerRectangleVisibility(DependencyObject element)
            => (Visibility)element.GetValue(CornerRectangleVisibilityProperty);

        #endregion CornerRectangleVisibility
        #region IgnorePadding

        /// <summary>
        /// Whether the scroll viewer ignores its own padding, so the scroll bars sit at the outer edge of the control.
        /// </summary>
        public static readonly DependencyProperty IgnorePaddingProperty =
            DependencyProperty.RegisterAttached(
                "IgnorePadding",
                typeof(bool),
                typeof(ScrollViewerAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>IgnorePadding</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIgnorePadding(DependencyObject element, bool value)
            => element.SetValue(IgnorePaddingProperty, value);

        /// <summary>
        /// Gets the value of the <c>IgnorePadding</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIgnorePadding(DependencyObject element)
            => (bool)element.GetValue(IgnorePaddingProperty);

        #endregion IgnorePadding
    }
}
