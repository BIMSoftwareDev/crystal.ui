using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that control how the validation error of a control is displayed.
    /// </summary>
    public static class ValidationAssist
    {
        #region ShowOnFocusProperty

        /// <summary>
        /// Identifies the <c>OnlyShowOnFocus</c> attached property. The value is inherited down the visual tree; default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty OnlyShowOnFocusProperty
            = DependencyProperty.RegisterAttached("OnlyShowOnFocus", typeof(bool), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>OnlyShowOnFocus</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetOnlyShowOnFocus(DependencyObject element) => (bool)element.GetValue(OnlyShowOnFocusProperty);

        /// <summary>
        /// Sets the value of the <c>OnlyShowOnFocus</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetOnlyShowOnFocus(DependencyObject element, bool value) => element.SetValue(OnlyShowOnFocusProperty, value);

        #endregion ShowOnFocusProperty

        #region UsePopupProperty

        /// <summary>
        /// Identifies the <c>UsePopup</c> attached property, which shows the validation error in a popup instead of inline. The value is inherited down the visual tree; default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty UsePopupProperty
            = DependencyProperty.RegisterAttached("UsePopup", typeof(bool), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>UsePopup</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetUsePopup(DependencyObject element) => (bool)element.GetValue(UsePopupProperty);

        /// <summary>
        /// Sets the value of the <c>UsePopup</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetUsePopup(DependencyObject element, bool value) => element.SetValue(UsePopupProperty, value);

        #endregion UsePopupProperty

        #region PopupPlacement

        /// <summary>
        /// Identifies the <c>PopupPlacement</c> attached property, the placement of the validation error popup. The value is inherited down the visual tree; default is <c>PlacementMode.Bottom</c>.
        /// </summary>
        public static readonly DependencyProperty PopupPlacementProperty
            = DependencyProperty.RegisterAttached("PopupPlacement", typeof(PlacementMode), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(PlacementMode.Bottom, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>PopupPlacement</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static PlacementMode GetPopupPlacement(DependencyObject element) => (PlacementMode)element.GetValue(PopupPlacementProperty);

        /// <summary>
        /// Sets the value of the <c>PopupPlacement</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetPopupPlacement(DependencyObject element, PlacementMode value) => element.SetValue(PopupPlacementProperty, value);

        #endregion PopupPlacement

        #region Suppress

        /// <summary>
        /// Identifies the <c>Suppress</c> attached property, which hides the validation error of the element and of its children. The value is inherited down the visual tree; default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty SuppressProperty
            = DependencyProperty.RegisterAttached("Suppress", typeof(bool), typeof(ValidationAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>Suppress</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetSuppress(DependencyObject element) => (bool)element.GetValue(SuppressProperty);

        /// <summary>
        /// Sets the value of the <c>Suppress</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSuppress(DependencyObject element, bool value) => element.SetValue(SuppressProperty, value);

        #endregion Suppress

        #region Background

        /// <summary>
        /// Identifies the <c>Background</c> attached property, the brush behind the validation error text.
        /// </summary>
        public static readonly DependencyProperty BackgroundProperty
            = DependencyProperty.RegisterAttached("Background", typeof(Brush), typeof(ValidationAssist), new PropertyMetadata(default(Brush)));

        /// <summary>
        /// Gets the value of the <c>Background</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush GetBackground(DependencyObject element) => (Brush)element.GetValue(BackgroundProperty);

        /// <summary>
        /// Sets the value of the <c>Background</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetBackground(DependencyObject element, Brush value) => element.SetValue(BackgroundProperty, value);

        #endregion Background

        #region FontSize

        /// <summary>
        /// Identifies the <c>FontSize</c> attached property, the font size of the validation error text; <c>10</c> by default.
        /// </summary>
        public static readonly DependencyProperty FontSizeProperty
            = DependencyProperty.RegisterAttached("FontSize", typeof(double), typeof(ValidationAssist), new PropertyMetadata(10.0));

        /// <summary>
        /// Gets the value of the <c>FontSize</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetFontSize(DependencyObject element) => (double)element.GetValue(FontSizeProperty);

        /// <summary>
        /// Sets the value of the <c>FontSize</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetFontSize(DependencyObject element, double value) => element.SetValue(FontSizeProperty, value);

        #endregion FontSize

        #region HasError

        /// <summary>
        /// Identifies the <c>HasError</c> attached property, which marks an element as showing a validation error. Default is <c>false</c>.
        /// </summary>
        public static readonly DependencyProperty HasErrorProperty
            = DependencyProperty.RegisterAttached("HasError", typeof(bool), typeof(ValidationAssist), new PropertyMetadata(false));

        /// <summary>
        /// Gets the value of the <c>HasError</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasError(DependencyObject element) => (bool)element.GetValue(HasErrorProperty);

        /// <summary>
        /// Sets the value of the <c>HasError</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasError(DependencyObject element, bool value) => element.SetValue(HasErrorProperty, value);

        #endregion HasError

        #region HorizontalAlignment

        /// <summary>
        /// Identifies the <c>HorizontalAlignment</c> attached property, the alignment of the validation error text; <c>HorizontalAlignment.Left</c> by default.
        /// </summary>
        public static readonly DependencyProperty HorizontalAlignmentProperty
            = DependencyProperty.RegisterAttached("HorizontalAlignment", typeof(HorizontalAlignment), typeof(ValidationAssist), new PropertyMetadata(HorizontalAlignment.Left));

        /// <summary>
        /// Gets the value of the <c>HorizontalAlignment</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static HorizontalAlignment GetHorizontalAlignment(DependencyObject element) => (HorizontalAlignment)element.GetValue(HorizontalAlignmentProperty);

        /// <summary>
        /// Sets the value of the <c>HorizontalAlignment</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHorizontalAlignment(DependencyObject element, HorizontalAlignment value) => element.SetValue(HorizontalAlignmentProperty, value);

        #endregion HorizontalAlignment
    }
}