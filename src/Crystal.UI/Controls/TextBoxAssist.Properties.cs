using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TextBoxAssist
    {
        #region Size & Geometry

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(TextBoxSize),
                typeof(TextBoxAssist),
                new PropertyMetadata(TextBoxSize.Md));

        public static void SetSize(DependencyObject element, TextBoxSize value) => element.SetValue(SizeProperty, value);

        public static TextBoxSize GetSize(DependencyObject element) => (TextBoxSize)element.GetValue(SizeProperty);

        public static readonly DependencyProperty FieldMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "FieldMinHeight",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(32.0));

        public static void SetFieldMinHeight(DependencyObject element, double value) => element.SetValue(FieldMinHeightProperty, value);

        public static double GetFieldMinHeight(DependencyObject element) => (double)element.GetValue(FieldMinHeightProperty);

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TextBoxAssist),
                new PropertyMetadata(new CornerRadius(6.0)));

        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);

        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        /// <summary>
        /// Сохранено для обратной совместимости: синхронизируется с <see cref="CornerRadiusProperty"/>.
        /// </summary>
        public static readonly DependencyProperty TextFieldCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "TextFieldCornerRadius",
                typeof(CornerRadius),
                typeof(TextBoxAssist),
                new PropertyMetadata(new CornerRadius(0.0), OnTextFieldCornerRadiusChanged));

        public static void SetTextFieldCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(TextFieldCornerRadiusProperty, value);

        public static CornerRadius GetTextFieldCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(TextFieldCornerRadiusProperty);

        private static void OnTextFieldCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetCornerRadius(d, (CornerRadius)e.NewValue);

        #endregion Size & Geometry
        #region Interactive Brushes

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);

        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        public static readonly DependencyProperty HoverBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "HoverBorderBrush",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBorderBrush(DependencyObject element, Brush? value) => element.SetValue(HoverBorderBrushProperty, value);

        public static Brush? GetHoverBorderBrush(DependencyObject element) => (Brush?)element.GetValue(HoverBorderBrushProperty);

        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBackground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBackground(DependencyObject element, Brush? value) => element.SetValue(FocusedBackgroundProperty, value);

        public static Brush? GetFocusedBackground(DependencyObject element) => (Brush?)element.GetValue(FocusedBackgroundProperty);

        public static readonly DependencyProperty FocusedBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBorderBrush",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBorderBrush(DependencyObject element, Brush? value) => element.SetValue(FocusedBorderBrushProperty, value);

        public static Brush? GetFocusedBorderBrush(DependencyObject element) => (Brush?)element.GetValue(FocusedBorderBrushProperty);

        #endregion Interactive Brushes
        #region Header (Label, IsRequired, HeaderTrailingContent)

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetLabel(DependencyObject element, object? value) => element.SetValue(LabelProperty, value);

        public static object? GetLabel(DependencyObject element) => element.GetValue(LabelProperty);

        public static readonly DependencyProperty IsRequiredProperty =
            DependencyProperty.RegisterAttached(
                "IsRequired",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetIsRequired(DependencyObject element, bool value) => element.SetValue(IsRequiredProperty, value);

        public static bool GetIsRequired(DependencyObject element) => (bool)element.GetValue(IsRequiredProperty);

        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHeaderTrailingContent(DependencyObject element, object? value) => element.SetValue(HeaderTrailingContentProperty, value);

        public static object? GetHeaderTrailingContent(DependencyObject element) => element.GetValue(HeaderTrailingContentProperty);

        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(TextBoxAssist),
                new PropertyMetadata(new Thickness(0, 0, 0, 6)));

        public static void SetLabelMargin(DependencyObject element, Thickness value) => element.SetValue(LabelMarginProperty, value);

        public static Thickness GetLabelMargin(DependencyObject element) => (Thickness)element.GetValue(LabelMarginProperty);

        public static readonly DependencyProperty LabelFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "LabelFontWeight",
                typeof(FontWeight),
                typeof(TextBoxAssist),
                new PropertyMetadata(FontWeights.Medium));

        public static void SetLabelFontWeight(DependencyObject element, FontWeight value) => element.SetValue(LabelFontWeightProperty, value);

        public static FontWeight GetLabelFontWeight(DependencyObject element) => (FontWeight)element.GetValue(LabelFontWeightProperty);

        #endregion Header (Label, IsRequired, HeaderTrailingContent)
        #region Hint (Placeholder)

        public static readonly DependencyProperty HintProperty =
            DependencyProperty.RegisterAttached(
                "Hint",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHint(DependencyObject element, object? value) => element.SetValue(HintProperty, value);

        public static object? GetHint(DependencyObject element) => element.GetValue(HintProperty);

        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HintTemplate",
                typeof(DataTemplate),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintTemplate(DependencyObject element, DataTemplate? value) => element.SetValue(HintTemplateProperty, value);

        public static DataTemplate? GetHintTemplate(DependencyObject element) => (DataTemplate?)element.GetValue(HintTemplateProperty);

        public static readonly DependencyProperty HintForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HintForeground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintForeground(DependencyObject element, Brush? value) => element.SetValue(HintForegroundProperty, value);

        public static Brush? GetHintForeground(DependencyObject element) => (Brush?)element.GetValue(HintForegroundProperty);

        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.RegisterAttached(
                "HintOpacity",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(1.0));

        public static void SetHintOpacity(DependencyObject element, double value) => element.SetValue(HintOpacityProperty, value);

        public static double GetHintOpacity(DependencyObject element) => (double)element.GetValue(HintOpacityProperty);

        public static readonly DependencyProperty HideHintOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "HideHintOnFocus",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetHideHintOnFocus(DependencyObject element, bool value) => element.SetValue(HideHintOnFocusProperty, value);

        public static bool GetHideHintOnFocus(DependencyObject element) => (bool)element.GetValue(HideHintOnFocusProperty);

        #endregion Hint (Placeholder)
    }
}
