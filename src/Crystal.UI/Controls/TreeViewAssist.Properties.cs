using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;


namespace Crystal.UI.Controls
{
    public static partial class TreeViewAssist
    {
        #region Variant, Size & Container Geometry

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTreeVariant),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(CrystalTreeVariant.Subtle));

        public static CrystalTreeVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTreeVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTreeSize),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(CrystalTreeSize.Md));

        public static CrystalTreeSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTreeSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(default(CornerRadius)));

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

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

        public static void SetTreeViewItemPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TreeViewItemPaddingProperty, value);
        }

        public static Thickness GetTreeViewItemPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(TreeViewItemPaddingProperty);
        }

        public static readonly DependencyProperty RowMarginProperty =
            DependencyProperty.RegisterAttached(
                "RowMargin",
                typeof(Thickness),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(new Thickness(0, 1, 0, 1)));

        public static Thickness GetRowMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(RowMarginProperty);
        }

        public static void SetRowMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RowMarginProperty, value);
        }

        #endregion Variant, Size & Container Geometry

        #region Indentation & Hierarchy Guides

        public static readonly DependencyProperty IndentSizeProperty =
            DependencyProperty.RegisterAttached(
                "IndentSize",
                typeof(double),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(16.0),
                IsValidNonNegativeDouble);

        public static double GetIndentSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndentSizeProperty);
        }

        public static void SetIndentSize(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentSizeProperty, value);
        }

        public static readonly DependencyProperty ShowIndentGuidesProperty =
            DependencyProperty.RegisterAttached(
                "ShowIndentGuides",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowIndentGuides(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowIndentGuidesProperty);
        }

        public static void SetShowIndentGuides(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowIndentGuidesProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IndentGuideBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndentGuideBrush",
                typeof(Brush),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetIndentGuideBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndentGuideBrushProperty);
        }

        public static void SetIndentGuideBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndentGuideBrushProperty, value);
        }

        public static readonly DependencyProperty IndentGuideThicknessProperty =
            DependencyProperty.RegisterAttached(
                "IndentGuideThickness",
                typeof(double),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(1.0),
                IsValidNonNegativeDouble);

        public static double GetIndentGuideThickness(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(IndentGuideThicknessProperty);
        }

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

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, BooleanBoxes.Box(value));
        }

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static readonly DependencyProperty ShowSelectedProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelected",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static void SetShowSelected(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectedProperty, BooleanBoxes.Box(value));
        }

        public static bool GetShowSelected(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectedProperty);
        }

        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorBrush",
                typeof(Brush),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndicatorBrushProperty);
        }

        public static void SetIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorBrushProperty, value);
        }

        public static readonly DependencyProperty SelectedFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectedFontWeight",
                typeof(FontWeight),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(FontWeights.Medium));

        public static FontWeight GetSelectedFontWeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FontWeight)element.GetValue(SelectedFontWeightProperty);
        }

        public static void SetSelectedFontWeight(DependencyObject element, FontWeight value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedFontWeightProperty, value);
        }

        public static readonly DependencyProperty ShowExpanderProperty =
            DependencyProperty.RegisterAttached(
                "ShowExpander",
                typeof(bool),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowExpander(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowExpanderProperty);
        }

        public static void SetShowExpander(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowExpanderProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingContentDisplayProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentDisplay",
                typeof(TreeTrailingContentDisplay),
                typeof(TreeViewAssist),
                new FrameworkPropertyMetadata(TreeTrailingContentDisplay.Always));

        public static TreeTrailingContentDisplay GetTrailingContentDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TreeTrailingContentDisplay)element.GetValue(TrailingContentDisplayProperty);
        }

        public static void SetTrailingContentDisplay(DependencyObject element, TreeTrailingContentDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentDisplayProperty, value);
        }

        #endregion Visual Feedback (Hover, Selection, Indicator, Expander)

    }
}
