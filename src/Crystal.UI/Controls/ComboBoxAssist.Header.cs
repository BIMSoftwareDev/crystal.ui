using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using System.Xml;
using Expression = System.Linq.Expressions.Expression;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public static partial class ComboBoxAssist
    {
        #region Header (Label, Placement, IsRequired, HeaderTrailingContent)

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLabel(DependencyObject element, object? value) => element.SetValue(LabelProperty, value);
        public static object? GetLabel(DependencyObject element) => element.GetValue(LabelProperty);

        public static readonly DependencyProperty LabelPlacementProperty =
            DependencyProperty.RegisterAttached(
                "LabelPlacement",
                typeof(LabelPlacement),
                typeof(ComboBoxAssist),
                new PropertyMetadata(LabelPlacement.Top));

        public static void SetLabelPlacement(DependencyObject element, LabelPlacement value) => element.SetValue(LabelPlacementProperty, value);
        public static LabelPlacement GetLabelPlacement(DependencyObject element) => (LabelPlacement)element.GetValue(LabelPlacementProperty);

        public static readonly DependencyProperty IsRequiredProperty =
            DependencyProperty.RegisterAttached(
                "IsRequired",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetIsRequired(DependencyObject element, bool value) => element.SetValue(IsRequiredProperty, value);
        public static bool GetIsRequired(DependencyObject element) => (bool)element.GetValue(IsRequiredProperty);

        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHeaderTrailingContent(DependencyObject element, object? value) => element.SetValue(HeaderTrailingContentProperty, value);
        public static object? GetHeaderTrailingContent(DependencyObject element) => element.GetValue(HeaderTrailingContentProperty);

        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new Thickness(0, 0, 0, 6)));

        public static void SetLabelMargin(DependencyObject element, Thickness value) => element.SetValue(LabelMarginProperty, value);
        public static Thickness GetLabelMargin(DependencyObject element) => (Thickness)element.GetValue(LabelMarginProperty);

        public static readonly DependencyProperty LabelFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "LabelFontWeight",
                typeof(FontWeight),
                typeof(ComboBoxAssist),
                new PropertyMetadata(FontWeights.Medium));

        public static void SetLabelFontWeight(DependencyObject element, FontWeight value) => element.SetValue(LabelFontWeightProperty, value);
        public static FontWeight GetLabelFontWeight(DependencyObject element) => (FontWeight)element.GetValue(LabelFontWeightProperty);

        public static readonly DependencyProperty LabelForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LabelForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLabelForeground(DependencyObject element, Brush? value) => element.SetValue(LabelForegroundProperty, value);
        public static Brush? GetLabelForeground(DependencyObject element) => (Brush?)element.GetValue(LabelForegroundProperty);

        #endregion Header
        #region Hint (Placeholder)

        public static readonly DependencyProperty HintProperty =
            DependencyProperty.RegisterAttached(
                "Hint",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHint(DependencyObject element, object? value) => element.SetValue(HintProperty, value);
        public static object? GetHint(DependencyObject element) => element.GetValue(HintProperty);

        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HintTemplate",
                typeof(DataTemplate),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintTemplate(DependencyObject element, DataTemplate? value) => element.SetValue(HintTemplateProperty, value);
        public static DataTemplate? GetHintTemplate(DependencyObject element) => (DataTemplate?)element.GetValue(HintTemplateProperty);

        public static readonly DependencyProperty HintForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HintForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintForeground(DependencyObject element, Brush? value) => element.SetValue(HintForegroundProperty, value);
        public static Brush? GetHintForeground(DependencyObject element) => (Brush?)element.GetValue(HintForegroundProperty);

        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.RegisterAttached(
                "HintOpacity",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(1.0));

        public static void SetHintOpacity(DependencyObject element, double value) => element.SetValue(HintOpacityProperty, value);
        public static double GetHintOpacity(DependencyObject element) => (double)element.GetValue(HintOpacityProperty);

        public static readonly DependencyProperty HideHintOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "HideHintOnFocus",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetHideHintOnFocus(DependencyObject element, bool value) => element.SetValue(HideHintOnFocusProperty, value);
        public static bool GetHideHintOnFocus(DependencyObject element) => (bool)element.GetValue(HideHintOnFocusProperty);

        #endregion Hint (Placeholder)
    }
}
