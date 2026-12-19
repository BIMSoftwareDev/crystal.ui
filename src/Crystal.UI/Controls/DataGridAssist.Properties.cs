using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties that customize the density, geometry, padding and brushes of a <c>DataGrid</c>.
    /// </summary>
    public static partial class DataGridAssist
    {
        #region Density, Geometry & Padding Tokens

        /// <summary>
        /// Identifies the <c>Density</c> attached property.
        /// Default is <c>DataGridDensity.Standard</c>.
        /// </summary>
        public static readonly DependencyProperty DensityProperty =
            DependencyProperty.RegisterAttached(
                "Density",
                typeof(DataGridDensity),
                typeof(DataGridAssist),
                new PropertyMetadata(DataGridDensity.Standard));

        /// <summary>
        /// Gets the value of the <c>Density</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataGridDensity GetDensity(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataGridDensity)element.GetValue(DensityProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Density</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDensity(DependencyObject element, DataGridDensity value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DensityProperty, value);
        }

        /// <summary>
        /// Identifies the <c>UniformCornerRadius</c> attached property.
        /// Default is <c>8.4</c>; negative values are rejected.
        /// </summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "UniformCornerRadius",
                typeof(double),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(
                    _uniformCornerRadiusDefault,
                    FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Gets the value of the <c>UniformCornerRadius</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetUniformCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(UniformCornerRadiusProperty);
        }

        /// <summary>
        /// Sets the value of the <c>UniformCornerRadius</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetUniformCornerRadius(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(UniformCornerRadiusProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ColumnHeaderMinHeight</c> attached property.
        /// Default is <c>36</c>; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty ColumnHeaderMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "ColumnHeaderMinHeight",
                typeof(double),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(36.0, FrameworkPropertyMetadataOptions.Inherits),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Gets the value of the <c>ColumnHeaderMinHeight</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetColumnHeaderMinHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ColumnHeaderMinHeightProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ColumnHeaderMinHeight</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetColumnHeaderMinHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ColumnHeaderMinHeightProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ColumnHeaderPadding</c> attached property.
        /// Default is <c>12,8,12,8</c>; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty ColumnHeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "ColumnHeaderPadding",
                typeof(Thickness),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(new Thickness(12, 8, 12, 8), FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>ColumnHeaderPadding</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetColumnHeaderPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(ColumnHeaderPaddingProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ColumnHeaderPadding</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetColumnHeaderPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ColumnHeaderPaddingProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CellPadding</c> attached property.
        /// Default is <c>12,6,12,6</c>; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty CellPaddingProperty =
            DependencyProperty.RegisterAttached(
                "CellPadding",
                typeof(Thickness),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(new Thickness(12, 6, 12, 6), FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>CellPadding</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetCellPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(CellPaddingProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CellPadding</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetCellPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CellPaddingProperty, value);
        }

        #endregion Density, Geometry & Padding Tokens

        #region Interactive Brushes & Selection Indicator

        /// <summary>
        /// Identifies the <c>HeaderBackground</c> attached property.
        /// Brush of the column headers; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderBackground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>HeaderBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHeaderBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderBackgroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>HeaderBackground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderBackgroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowRowHover</c> attached property.
        /// Indicates whether rows are highlighted under the mouse. Default is <c>true</c>; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty ShowRowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowRowHover",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(_trueBox, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>ShowRowHover</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowRowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowRowHoverProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ShowRowHover</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowRowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowRowHoverProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Identifies the <c>HoverBackground</c> attached property.
        /// Brush of a row under the mouse; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>HoverBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>HoverBackground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>SelectedBackground</c> attached property.
        /// Brush of selected rows and cells; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty SelectedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedBackground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>SelectedBackground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetSelectedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedBackgroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>SelectedBackground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedBackgroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>SelectedForeground</c> attached property.
        /// Text brush of selected rows and cells; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty SelectedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedForeground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>SelectedForeground</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetSelectedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedForegroundProperty);
        }

        /// <summary>
        /// Sets the value of the <c>SelectedForeground</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>SelectedCellBorderBrush</c> attached property.
        /// Border brush of a cell highlighted as the current cell; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty SelectedCellBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectedCellBorderBrush",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>SelectedCellBorderBrush</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetSelectedCellBorderBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedCellBorderBrushProperty);
        }

        /// <summary>
        /// Sets the value of the <c>SelectedCellBorderBrush</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectedCellBorderBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedCellBorderBrushProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowSelectionIndicator</c> attached property.
        /// Indicates whether the selection indicator bar is drawn. Default is <c>false</c>; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(_falseBox, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>ShowSelectionIndicator</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ShowSelectionIndicator</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, value ? _trueBox : _falseBox);
        }

        /// <summary>
        /// Identifies the <c>SelectionIndicatorBrush</c> attached property.
        /// Brush of the selection indicator bar; the value is inherited down the visual tree.
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the value of the <c>SelectionIndicatorBrush</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        /// <summary>
        /// Sets the value of the <c>SelectionIndicatorBrush</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        #endregion Interactive Brushes & Selection Indicator

    }
}
