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
    public static partial class DataGridAssist
    {
        #region Density, Geometry & Padding Tokens

        public static readonly DependencyProperty DensityProperty =
            DependencyProperty.RegisterAttached(
                "Density",
                typeof(DataGridDensity),
                typeof(DataGridAssist),
                new PropertyMetadata(DataGridDensity.Standard));

        public static DataGridDensity GetDensity(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataGridDensity)element.GetValue(DensityProperty);
        }

        public static void SetDensity(DependencyObject element, DataGridDensity value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DensityProperty, value);
        }

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "UniformCornerRadius",
                typeof(double),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(
                    _uniformCornerRadiusDefault,
                    FrameworkPropertyMetadataOptions.AffectsRender),
                IsValidNonNegativeDouble);

        public static double GetUniformCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(UniformCornerRadiusProperty);
        }

        public static void SetUniformCornerRadius(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(UniformCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty ColumnHeaderMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "ColumnHeaderMinHeight",
                typeof(double),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(36.0, FrameworkPropertyMetadataOptions.Inherits),
                IsValidNonNegativeDouble);

        public static double GetColumnHeaderMinHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ColumnHeaderMinHeightProperty);
        }

        public static void SetColumnHeaderMinHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ColumnHeaderMinHeightProperty, value);
        }

        public static readonly DependencyProperty ColumnHeaderPaddingProperty =
            DependencyProperty.RegisterAttached(
                "ColumnHeaderPadding",
                typeof(Thickness),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(new Thickness(12, 8, 12, 8), FrameworkPropertyMetadataOptions.Inherits));

        public static Thickness GetColumnHeaderPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(ColumnHeaderPaddingProperty);
        }

        public static void SetColumnHeaderPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ColumnHeaderPaddingProperty, value);
        }

        public static readonly DependencyProperty CellPaddingProperty =
            DependencyProperty.RegisterAttached(
                "CellPadding",
                typeof(Thickness),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(new Thickness(12, 6, 12, 6), FrameworkPropertyMetadataOptions.Inherits));

        public static Thickness GetCellPadding(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(CellPaddingProperty);
        }

        public static void SetCellPadding(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CellPaddingProperty, value);
        }

        #endregion Density, Geometry & Padding Tokens

        #region Interactive Brushes & Selection Indicator

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HeaderBackground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetHeaderBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HeaderBackgroundProperty);
        }

        public static void SetHeaderBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderBackgroundProperty, value);
        }

        public static readonly DependencyProperty ShowRowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowRowHover",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(_trueBox, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetShowRowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowRowHoverProperty);
        }

        public static void SetShowRowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowRowHoverProperty, value ? _trueBox : _falseBox);
        }

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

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

        public static readonly DependencyProperty SelectedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedBackground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetSelectedBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedBackgroundProperty);
        }

        public static void SetSelectedBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedBackgroundProperty, value);
        }

        public static readonly DependencyProperty SelectedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "SelectedForeground",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetSelectedForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedForegroundProperty);
        }

        public static void SetSelectedForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedForegroundProperty, value);
        }

        public static readonly DependencyProperty SelectedCellBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectedCellBorderBrush",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush? GetSelectedCellBorderBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectedCellBorderBrushProperty);
        }

        public static void SetSelectedCellBorderBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectedCellBorderBrushProperty, value);
        }

        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(_falseBox, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, value ? _trueBox : _falseBox);
        }

        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(DataGridAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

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

        #endregion Interactive Brushes & Selection Indicator

    }
}
