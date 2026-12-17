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
    public static partial class TabAssist
    {
        #region Variant, Size, Hover & Layout

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTabVariant),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(CrystalTabVariant.Underlined));

        public static CrystalTabVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTabVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTabSize),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(CrystalTabSize.Md));

        public static CrystalTabSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTabSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        public static readonly DependencyProperty IsScrollableProperty =
            DependencyProperty.RegisterAttached(
                "IsScrollable",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetIsScrollable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsScrollableProperty);
        }

        public static void SetIsScrollable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsScrollableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsFullWidthProperty =
            DependencyProperty.RegisterAttached(
                "IsFullWidth",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsFullWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsFullWidthProperty);
        }

        public static void SetIsFullWidth(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsFullWidthProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ItemSpacingProperty =
            DependencyProperty.RegisterAttached(
                "ItemSpacing",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(4.0),
                IsValidNonNegativeDouble);

        public static double GetItemSpacing(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ItemSpacingProperty);
        }

        public static void SetItemSpacing(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ItemSpacingProperty, value);
        }

        #endregion Variant, Size, Hover & Layout

        #region Strip, Underline & Vertical Left Selection Indicator

        public static readonly DependencyProperty IndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorBrush",
                typeof(Brush),
                typeof(TabAssist),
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

        /// <summary>
        /// Включает отображение боковой полоски слева у активного вертикального таба (Left/Right)
        /// и резервирует выравнивающий отступ по аналогии с ListViewAssist.ShowSelectionIndicator.
        /// </summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TabAssist),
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

        /// <summary>
        /// Кисть бокового индикатора вертикальных вкладок. Если равна null, используется <see cref="IndicatorBrushProperty"/>.
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorWidth",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(4.0),
                IsValidNonNegativeDouble);

        public static double GetSelectionIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorWidthProperty);
        }

        public static void SetSelectionIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorWidthProperty, value);
        }

        /// <summary>
        /// Высота бокового индикатора вертикальной вкладки. По умолчанию double.NaN (растягивается с учетом SelectionIndicatorMargin).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorHeight",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(double.NaN),
                IsValidLengthOrAuto);

        public static double GetSelectionIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorHeightProperty);
        }

        public static void SetSelectionIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorHeightProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorCornerRadius",
                typeof(CornerRadius),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(DefaultIndicatorCornerRadius));

        public static CornerRadius GetSelectionIndicatorCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(SelectionIndicatorCornerRadiusProperty);
        }

        public static void SetSelectionIndicatorCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorMarginProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorMargin",
                typeof(Thickness),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(DefaultIndicatorMargin));

        public static Thickness GetSelectionIndicatorMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(SelectionIndicatorMarginProperty);
        }

        public static void SetSelectionIndicatorMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorMarginProperty, value);
        }

        public static readonly DependencyProperty StripBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "StripBorderBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetStripBorderBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(StripBorderBrushProperty);
        }

        public static void SetStripBorderBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(StripBorderBrushProperty, value);
        }

        public static readonly DependencyProperty IsStripBorderVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsStripBorderVisible",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetIsStripBorderVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsStripBorderVisibleProperty);
        }

        public static void SetIsStripBorderVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsStripBorderVisibleProperty, BooleanBoxes.Box(value));
        }

        #endregion Strip, Underline & Vertical Left Selection Indicator

    }
}
