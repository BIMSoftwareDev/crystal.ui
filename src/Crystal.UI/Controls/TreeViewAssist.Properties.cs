using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties, routed events and handlers at the <c>TreeView</c> level;
    /// this part covers the variant, the row geometry, the indentation guides and the visual feedback of the rows.
    /// </summary>
    public static partial class TreeViewAssist
    {
        #region Variant, Size & Container Geometry

        /// <summary>Identifies the <c>Variant</c> attached property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTreeVariant),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(CrystalTreeVariant.Subtle));

        /// <summary>Gets the visual variant of the tree rows for the specified element; <c>Subtle</c> by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CrystalTreeVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeVariant)element.GetValue(VariantProperty);
        }

        /// <summary>Sets the visual variant of the tree rows.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetVariant(DependencyObject element, CrystalTreeVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        /// <summary>Identifies the <c>Size</c> attached property.</summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTreeSize),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(CrystalTreeSize.Md));

        /// <summary>Gets the size of the tree rows for the specified element; <c>Md</c> by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CrystalTreeSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeSize)element.GetValue(SizeProperty);
        }

        /// <summary>Sets the size of the tree rows.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSize(DependencyObject element, CrystalTreeSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        /// <summary>Identifies the <c>CornerRadius</c> attached property.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(default(CornerRadius)));

        /// <summary>Gets the corner radius of a tree row for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        /// <summary>Sets the corner radius of a tree row.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        /// <summary>
        /// Inner padding of the node row (the name is kept for full backward compatibility).
        /// </summary>
        public static readonly DependencyProperty TreeViewItemPaddingProperty =
            DependencyProperty.RegisterAttached(
                "TreeViewItemPadding",
                typeof(Thickness),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(new Thickness(6, 4, 8, 4)));

        /// <summary>Sets the inner padding of a tree row: 6, 4, 8, 4 by default.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTreeViewItemPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TreeViewItemPaddingProperty, value);
        }

        /// <summary>Gets the inner padding of a tree row, where the name is kept for backward compatibility.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetTreeViewItemPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(TreeViewItemPaddingProperty);
        }

        /// <summary>Identifies the <c>RowMargin</c> attached property.</summary>
        public static readonly DependencyProperty RowMarginProperty =
            DependencyProperty.RegisterAttached(
                "RowMargin",
                typeof(Thickness),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 1, 0, 1)));

        /// <summary>Gets the outer margin of a tree row; one unit above and below by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetRowMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(RowMarginProperty);
        }

        /// <summary>Sets the outer margin of a tree row.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetRowMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RowMarginProperty, value);
        }

        #endregion Variant, Size & Container Geometry

        #region Indentation & Hierarchy Guides

        /// <summary>Identifies the <c>IndentSize</c> attached property.</summary>
        public static readonly DependencyProperty IndentSizeProperty =
            DependencyProperty.RegisterAttached(
                "IndentSize",
                typeof(double),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(16.0),
                IsValidNonNegativeDouble);

        /// <summary>Gets the width one level of the tree hierarchy is indented by; 16 by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetIndentSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndentSizeProperty);
        }

        /// <summary>Sets the width one level of the tree hierarchy is indented by.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIndentSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentSizeProperty, value);
        }

        /// <summary>Identifies the <c>ShowIndentGuides</c> attached property.</summary>
        public static readonly DependencyProperty ShowIndentGuidesProperty =
            DependencyProperty.RegisterAttached(
                "ShowIndentGuides",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the vertical guides of the tree hierarchy are drawn; on by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetShowIndentGuides(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowIndentGuidesProperty);
        }

        /// <summary>Sets whether the vertical guides of the tree hierarchy are drawn.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowIndentGuides(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowIndentGuidesProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IndentGuideBrush</c> attached property.</summary>
        public static readonly DependencyProperty IndentGuideBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndentGuideBrush",
                typeof(Brush),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the brush of the vertical guides of the tree hierarchy.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetIndentGuideBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndentGuideBrushProperty);
        }

        /// <summary>Sets the brush of the vertical guides of the tree hierarchy.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIndentGuideBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentGuideBrushProperty, value);
        }

        /// <summary>Identifies the <c>IndentGuideThickness</c> attached property.</summary>
        public static readonly DependencyProperty IndentGuideThicknessProperty =
            DependencyProperty.RegisterAttached(
                "IndentGuideThickness",
                typeof(double),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(1.0),
                IsValidNonNegativeDouble);

        /// <summary>Gets the thickness of the vertical guides of the tree hierarchy; 1 by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetIndentGuideThickness(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndentGuideThicknessProperty);
        }

        /// <summary>Sets the thickness of the vertical guides of the tree hierarchy.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIndentGuideThickness(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentGuideThicknessProperty, value);
        }

        private static bool IsValidNonNegativeDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        #endregion Indentation & Hierarchy Guides

        #region Visual Feedback (Hover, Selection, Indicator, Expander)

        /// <summary>Identifies the <c>ShowHover</c> attached property.</summary>
        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Sets whether a tree row shows a background while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Gets whether a tree row shows a background while the pointer is over it; on by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        /// <summary>Identifies the <c>ShowSelected</c> attached property.</summary>
        public static readonly DependencyProperty ShowSelectedProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelected",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Sets whether the selected tree row is highlighted.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowSelected(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectedProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Gets whether the selected tree row is highlighted; on by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetShowSelected(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectedProperty);
        }

        /// <summary>Identifies the <c>ShowSelectionIndicator</c> attached property.</summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the selected tree row shows the accent indicator on its left edge; on by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        /// <summary>Sets whether the selected tree row shows the accent indicator on its left edge.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IndicatorBrush</c> attached property.</summary>
        public static readonly DependencyProperty IndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorBrush",
                typeof(Brush),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the brush of the selection indicator of a tree row.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndicatorBrushProperty);
        }

        /// <summary>Sets the brush of the selection indicator of a tree row.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorBrushProperty, value);
        }

        /// <summary>Identifies the <c>SelectedFontWeight</c> attached property.</summary>
        public static readonly DependencyProperty SelectedFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectedFontWeight",
                typeof(FontWeight),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(FontWeights.Medium));

        /// <summary>Gets the font weight of the text of the selected tree row; medium by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static FontWeight GetSelectedFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(SelectedFontWeightProperty);
        }

        /// <summary>Sets the font weight of the text of the selected tree row.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectedFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedFontWeightProperty, value);
        }

        /// <summary>Identifies the <c>ShowExpander</c> attached property.</summary>
        public static readonly DependencyProperty ShowExpanderProperty =
            DependencyProperty.RegisterAttached(
                "ShowExpander",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets whether the expand and collapse toggle is shown on the nodes of the tree; on by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetShowExpander(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowExpanderProperty);
        }

        /// <summary>Sets whether the expand and collapse toggle is shown on the nodes of the tree.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowExpander(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowExpanderProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>TrailingContentDisplay</c> attached property.</summary>
        public static readonly DependencyProperty TrailingContentDisplayProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentDisplay",
                typeof(TreeTrailingContentDisplay),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(TreeTrailingContentDisplay.Always));

        /// <summary>Gets when the trailing action slot of a tree row is visible; always by default.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static TreeTrailingContentDisplay GetTrailingContentDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TreeTrailingContentDisplay)element.GetValue(TrailingContentDisplayProperty);
        }

        /// <summary>Sets when the trailing action slot of a tree row is visible.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetTrailingContentDisplay(DependencyObject element, TreeTrailingContentDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentDisplayProperty, value);
        }

        #endregion Visual Feedback (Hover, Selection, Indicator, Expander)

    }
}
