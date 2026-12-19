using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// TabAssist part with the attached properties of the tab strip: variant, size, spacing, the underline
    /// or side selection indicator and the strip border.
    /// </summary>
    public static partial class TabAssist
    {
        #region Variant, Size, Hover & Layout

        /// <summary>Identifies the attached property that holds the visual variant of the tabs. Default is <c>Underlined</c>.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTabVariant),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(CrystalTabVariant.Underlined));

        /// <summary>Gets the visual variant of the tabs.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalTabVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabVariant)element.GetValue(VariantProperty);
        }

        /// <summary>Sets the visual variant of the tabs.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVariant(DependencyObject element, CrystalTabVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        /// <summary>Identifies the attached property that holds the size of the tabs. Default is <c>Md</c>.</summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTabSize),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(CrystalTabSize.Md));

        /// <summary>Gets the size of the tabs.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalTabSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabSize)element.GetValue(SizeProperty);
        }

        /// <summary>Sets the size of the tabs.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSize(DependencyObject element, CrystalTabSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        /// <summary>Identifies the attached property that says whether tabs show a hover highlight. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether tabs show a hover highlight.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        /// <summary>Sets whether tabs show a hover highlight.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that holds the background brush of a tab while the pointer is over it.</summary>
        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the background brush of a tab while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        /// <summary>Sets the background brush of a tab while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        /// <summary>Identifies the attached property that says whether the tab strip scrolls with buttons when its tabs do not fit. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty IsScrollableProperty =
            DependencyProperty.RegisterAttached(
                "IsScrollable",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the tab strip scrolls when its tabs do not fit.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsScrollable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsScrollableProperty);
        }

        /// <summary>Sets whether the tab strip scrolls when its tabs do not fit.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsScrollable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsScrollableProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that says whether the tabs share the width of the strip equally. The default is <c>false</c>.</summary>
        public static readonly DependencyProperty IsFullWidthProperty =
            DependencyProperty.RegisterAttached(
                "IsFullWidth",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets whether the tabs share the width of the strip equally.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsFullWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsFullWidthProperty);
        }

        /// <summary>Sets whether the tabs share the width of the strip equally.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsFullWidth(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsFullWidthProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that holds the space between tabs. Default is <c>4.0</c>.</summary>
        public static readonly DependencyProperty ItemSpacingProperty =
            DependencyProperty.RegisterAttached(
                "ItemSpacing",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(4.0),
                IsValidNonNegativeDouble);

        /// <summary>Gets the space between tabs.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetItemSpacing(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ItemSpacingProperty);
        }

        /// <summary>Sets the space between tabs.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetItemSpacing(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ItemSpacingProperty, value);
        }

        #endregion Variant, Size, Hover & Layout

        #region Strip, Underline & Vertical Left Selection Indicator

        /// <summary>Identifies the attached property that holds the brush of the underline or side indicator of the selected tab.</summary>
        public static readonly DependencyProperty IndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the brush of the underline or side indicator of the selected tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndicatorBrushProperty);
        }

        /// <summary>Sets the brush of the underline or side indicator of the selected tab.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorBrushProperty, value);
        }

        /// <summary>
        /// Enables showing the side strip on the left of the active vertical tab (Left/Right)
        /// and reserves an alignment padding, like ListViewAssist.ShowSelectionIndicator.
        /// </summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the side indicator of the selected vertical tab is shown.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        /// <summary>Sets whether the side indicator of the selected vertical tab is shown.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Side indicator brush of vertical tabs. When null, <see cref="IndicatorBrushProperty"/> is used.
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the brush of the side indicator of the selected vertical tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        /// <summary>Sets the brush of the side indicator of the selected vertical tab; <c>null</c> uses the indicator brush.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        /// <summary>Identifies the attached property that holds the width of the side indicator of a vertical tab. Default is <c>4.0</c>.</summary>
        public static readonly DependencyProperty SelectionIndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorWidth",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(4.0),
                IsValidNonNegativeDouble);

        /// <summary>Gets the width of the side indicator of a vertical tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetSelectionIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorWidthProperty);
        }

        /// <summary>Sets the width of the side indicator of a vertical tab.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectionIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorWidthProperty, value);
        }

        /// <summary>
        /// Height of the side indicator of a vertical tab. Defaults to double.NaN (stretches with SelectionIndicatorMargin).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorHeight",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(double.NaN),
                IsValidLengthOrAuto);

        /// <summary>Gets the height of the side indicator of a vertical tab; <c>NaN</c> stretches it with the indicator margin.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetSelectionIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorHeightProperty);
        }

        /// <summary>Sets the height of the side indicator of a vertical tab; <c>NaN</c> stretches it with the indicator margin.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectionIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorHeightProperty, value);
        }

        /// <summary>Identifies the attached property that holds the corner radius of the side indicator of a vertical tab. Default is <c>2.0</c>.</summary>
        public static readonly DependencyProperty SelectionIndicatorCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorCornerRadius",
                typeof(CornerRadius),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(DefaultIndicatorCornerRadius));

        /// <summary>Gets the corner radius of the side indicator of a vertical tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetSelectionIndicatorCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(SelectionIndicatorCornerRadiusProperty);
        }

        /// <summary>Sets the corner radius of the side indicator of a vertical tab.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectionIndicatorCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorCornerRadiusProperty, value);
        }

        /// <summary>Identifies the attached property that holds the margin around the side indicator of a vertical tab. Default is <c>0,4,4,4</c>.</summary>
        public static readonly DependencyProperty SelectionIndicatorMarginProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorMargin",
                typeof(Thickness),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(DefaultIndicatorMargin));

        /// <summary>Gets the margin around the side indicator of a vertical tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetSelectionIndicatorMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(SelectionIndicatorMarginProperty);
        }

        /// <summary>Sets the margin around the side indicator of a vertical tab.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectionIndicatorMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorMarginProperty, value);
        }

        /// <summary>Identifies the attached property that holds the brush of the border line of the tab strip.</summary>
        public static readonly DependencyProperty StripBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "StripBorderBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the brush of the border line of the tab strip.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetStripBorderBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(StripBorderBrushProperty);
        }

        /// <summary>Sets the brush of the border line of the tab strip.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetStripBorderBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(StripBorderBrushProperty, value);
        }

        /// <summary>Identifies the attached property that says whether the border line of the tab strip is drawn. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty IsStripBorderVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsStripBorderVisible",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the border line of the tab strip is drawn.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsStripBorderVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsStripBorderVisibleProperty);
        }

        /// <summary>Sets whether the border line of the tab strip is drawn.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsStripBorderVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsStripBorderVisibleProperty, BooleanBoxes.Box(value));
        }

        #endregion Strip, Underline & Vertical Left Selection Indicator

    }
}
