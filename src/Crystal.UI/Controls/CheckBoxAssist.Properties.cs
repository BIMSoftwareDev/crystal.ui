using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that customize the size, geometry and brushes of <c>CheckBox</c> and its switch variant.
    /// </summary>
    public static partial class CheckBoxAssist
    {
        #region FocusVisible (:focus-visible)

        private static readonly DependencyPropertyKey IsFocusVisiblePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsFocusVisible",
                typeof(bool),
                typeof(CheckBoxAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Identifies the read-only attached property that tells whether the focus ring of a <c>CheckBox</c> should be shown, following the focus-visible behaviour of the web.
        /// </summary>
        public static readonly DependencyProperty IsFocusVisibleProperty =
            IsFocusVisiblePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether the focus ring of the check box should be visible.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsFocusVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsFocusVisibleProperty);
        }

        private static void OnCheckBoxPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                d.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.FalseBox);
            }
        }

        private static void OnCheckBoxPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is UIElement { IsKeyboardFocused: true } element &&
                e.Key is Key.Tab or Key.Space or Key.Enter)
            {
                element.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.TrueBox);
            }
        }

        private static void OnCheckBoxGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                var isKeyboard = InputManager.Current?.MostRecentInputDevice is KeyboardDevice;
                d.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.Box(isKeyboard));
            }
        }

        private static void OnCheckBoxLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                d.SetValue(IsFocusVisiblePropertyKey, BooleanBoxes.FalseBox);
            }
        }

        #endregion FocusVisible (:focus-visible)
        #region Size & Layout

        /// <summary>
        /// Identifies the <c>Size</c> attached property.
        /// Default is <c>CheckBoxSize.Md</c>.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CheckBoxSize),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(CheckBoxSize.Md));

        /// <summary>
        /// Gets the value of the <c>Size</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CheckBoxSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CheckBoxSize)element.GetValue(SizeProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Size</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSize(DependencyObject element, CheckBoxSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ContentPlacement</c> attached property.
        /// Default is <c>CheckBoxContentPlacement.Right</c>.
        /// </summary>
        public static readonly DependencyProperty ContentPlacementProperty =
            DependencyProperty.RegisterAttached(
                "ContentPlacement",
                typeof(CheckBoxContentPlacement),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(CheckBoxContentPlacement.Right));

        /// <summary>
        /// Gets the value of the <c>ContentPlacement</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CheckBoxContentPlacement GetContentPlacement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CheckBoxContentPlacement)element.GetValue(ContentPlacementProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ContentPlacement</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetContentPlacement(DependencyObject element, CheckBoxContentPlacement value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ContentPlacementProperty, value);
        }

        #endregion Size & Layout
        #region Indicator Geometry & Brushes

        /// <summary>
        /// Identifies the <c>CornerRadius</c> attached property.
        /// Default is <c>4</c>.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(new CornerRadius(4.0)));

        /// <summary>
        /// Gets the value of the <c>CornerRadius</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CornerRadius</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        // Round-22 F22-CMP-03: indicator sizes bind Width/Height (NaN = auto,
        // preserved); thumb size also binds CornerRadius, where NaN has no
        // meaning, so it rejects non-finite values outright.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        /// <summary>
        /// Identifies the <c>IndicatorWidth</c> attached property.
        /// Default is <c>16</c>.
        /// </summary>
        public static readonly DependencyProperty IndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorWidth",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(16.0),
                IsValidLengthOrAuto);

        /// <summary>
        /// Gets the value of the <c>IndicatorWidth</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorWidthProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IndicatorWidth</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorWidthProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IndicatorHeight</c> attached property.
        /// Default is <c>16</c>.
        /// </summary>
        public static readonly DependencyProperty IndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorHeight",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(16.0),
                IsValidLengthOrAuto);

        /// <summary>
        /// Gets the value of the <c>IndicatorHeight</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndicatorHeightProperty);
        }

        /// <summary>
        /// Sets the value of the <c>IndicatorHeight</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorHeightProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ThumbSize</c> attached property.
        /// Default is <c>14</c>.
        /// </summary>
        public static readonly DependencyProperty ThumbSizeProperty =
            DependencyProperty.RegisterAttached(
                "ThumbSize",
                typeof(double),
                typeof(CheckBoxAssist),
                new FrameworkPropertyMetadata(14.0),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Gets the value of the <c>ThumbSize</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetThumbSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ThumbSizeProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ThumbSize</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetThumbSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbSizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CheckedBackground</c> attached property.
        /// Overrides the brush of the indicator box while the check box is checked.
        /// </summary>
        public static readonly DependencyProperty CheckedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedBackground",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>CheckedBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetCheckedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedBackgroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CheckedBackground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCheckedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedBackgroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CheckedForeground</c> attached property.
        /// Overrides the brush of the check mark while the check box is checked.
        /// </summary>
        public static readonly DependencyProperty CheckedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "CheckedForeground",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>CheckedForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetCheckedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(CheckedForegroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CheckedForeground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCheckedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CheckedForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ThumbBrush</c> attached property.
        /// Overrides the brush of the thumb in the switch variant.
        /// </summary>
        public static readonly DependencyProperty ThumbBrushProperty =
            DependencyProperty.RegisterAttached(
                "ThumbBrush",
                typeof(Brush),
                typeof(CheckBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the value of the <c>ThumbBrush</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetThumbBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ThumbBrushProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ThumbBrush</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetThumbBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbBrushProperty, value);
        }

        /// <summary>
        /// Normalized progress of the Switch thumb position (0.0 — off, 0.5 — indeterminate, 1.0 — on).
        /// Animated through VisualStateManager, with no dependency on pixel sizes.
        /// </summary>
        public static readonly DependencyProperty ThumbProgressProperty =
            DependencyProperty.RegisterAttached(
                "ThumbProgress",
                typeof(double),
                typeof(CheckBoxAssist),
                new PropertyMetadata(0.0));

        /// <summary>
        /// Gets the value of the <c>ThumbProgress</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetThumbProgress(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ThumbProgressProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ThumbProgress</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetThumbProgress(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ThumbProgressProperty, value);
        }

        #endregion Indicator Geometry & Brushes
    }
}
