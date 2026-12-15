using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static class ValidationAssist
    {
        #region ShowOnFocusProperty

        public static readonly DependencyProperty OnlyShowOnFocusProperty
            = DependencyProperty.RegisterAttached("OnlyShowOnFocus", typeof(bool), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetOnlyShowOnFocus(DependencyObject element) => (bool)element.GetValue(OnlyShowOnFocusProperty);

        public static void SetOnlyShowOnFocus(DependencyObject element, bool value) => element.SetValue(OnlyShowOnFocusProperty, value);

        #endregion ShowOnFocusProperty

        #region UsePopupProperty

        public static readonly DependencyProperty UsePopupProperty
            = DependencyProperty.RegisterAttached("UsePopup", typeof(bool), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetUsePopup(DependencyObject element) => (bool)element.GetValue(UsePopupProperty);

        public static void SetUsePopup(DependencyObject element, bool value) => element.SetValue(UsePopupProperty, value);

        #endregion UsePopupProperty

        #region PopupPlacement

        public static readonly DependencyProperty PopupPlacementProperty
            = DependencyProperty.RegisterAttached("PopupPlacement", typeof(PlacementMode), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(PlacementMode.Bottom, FrameworkPropertyMetadataOptions.Inherits));

        public static PlacementMode GetPopupPlacement(DependencyObject element) => (PlacementMode)element.GetValue(PopupPlacementProperty);

        public static void SetPopupPlacement(DependencyObject element, PlacementMode value) => element.SetValue(PopupPlacementProperty, value);

        #endregion PopupPlacement

        #region Suppress

        public static readonly DependencyProperty SuppressProperty
            = DependencyProperty.RegisterAttached("Suppress", typeof(bool), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetSuppress(DependencyObject element) => (bool)element.GetValue(SuppressProperty);

        public static void SetSuppress(DependencyObject element, bool value) => element.SetValue(SuppressProperty, value);

        #endregion Suppress

        #region Background

        public static readonly DependencyProperty BackgroundProperty
            = DependencyProperty.RegisterAttached("Background", typeof(Brush), typeof(ValidationAssist), new PropertyMetadata(default(Brush)));

        public static Brush GetBackground(DependencyObject element) => (Brush)element.GetValue(BackgroundProperty);

        public static void SetBackground(DependencyObject element, Brush value) => element.SetValue(BackgroundProperty, value);

        #endregion Background

        #region FontSize

        public static readonly DependencyProperty FontSizeProperty
            = DependencyProperty.RegisterAttached("FontSize", typeof(double), typeof(ValidationAssist), new PropertyMetadata(10.0));

        public static double GetFontSize(DependencyObject element) => (double)element.GetValue(FontSizeProperty);

        public static void SetFontSize(DependencyObject element, double value) => element.SetValue(FontSizeProperty, value);

        #endregion FontSize

        #region HasError

        public static readonly DependencyProperty HasErrorProperty
            = DependencyProperty.RegisterAttached("HasError", typeof(bool), typeof(ValidationAssist), new PropertyMetadata(false));

        public static bool GetHasError(DependencyObject element) => (bool)element.GetValue(HasErrorProperty);

        public static void SetHasError(DependencyObject element, bool value) => element.SetValue(HasErrorProperty, value);

        #endregion HasError

        #region HorizontalAlignment

        public static readonly DependencyProperty HorizontalAlignmentProperty
            = DependencyProperty.RegisterAttached("HorizontalAlignment", typeof(HorizontalAlignment), typeof(ValidationAssist), new PropertyMetadata(HorizontalAlignment.Left));

        public static HorizontalAlignment GetHorizontalAlignment(DependencyObject element) => (HorizontalAlignment)element.GetValue(HorizontalAlignmentProperty);

        public static void SetHorizontalAlignment(DependencyObject element, HorizontalAlignment value) => element.SetValue(HorizontalAlignmentProperty, value);

        #endregion HorizontalAlignment
    }
}