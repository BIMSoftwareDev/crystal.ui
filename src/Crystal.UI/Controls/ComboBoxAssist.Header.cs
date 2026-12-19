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
    /// <summary>Provides attached properties for the header, label, hint and validation state of a combo box and its text box.</summary>
    public static partial class ComboBoxAssist
    {
        #region Header (Label, Placement, IsRequired, HeaderTrailingContent)

        /// <summary>Identifies the <c>Label</c> attached property.</summary>
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>Label</c> attached property, the label shown above or beside the control.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLabel(DependencyObject element, object? value) => element.SetValue(LabelProperty, value);
        /// <summary>Gets the value of the <c>Label</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetLabel(DependencyObject element) => element.GetValue(LabelProperty);

        /// <summary>Identifies the <c>LabelPlacement</c> attached property.</summary>
        public static readonly DependencyProperty LabelPlacementProperty =
            DependencyProperty.RegisterAttached(
                "LabelPlacement",
                typeof(LabelPlacement),
                typeof(ComboBoxAssist),
                new PropertyMetadata(LabelPlacement.Top));

        /// <summary>Sets the value of the <c>LabelPlacement</c> attached property, which decides where the label is placed relative to the control.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLabelPlacement(DependencyObject element, LabelPlacement value) => element.SetValue(LabelPlacementProperty, value);
        /// <summary>Gets the value of the <c>LabelPlacement</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static LabelPlacement GetLabelPlacement(DependencyObject element) => (LabelPlacement)element.GetValue(LabelPlacementProperty);

        /// <summary>Identifies the <c>IsRequired</c> attached property.</summary>
        public static readonly DependencyProperty IsRequiredProperty =
            DependencyProperty.RegisterAttached(
                "IsRequired",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        /// <summary>Sets the value of the <c>IsRequired</c> attached property, which adds the required marker to the label.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsRequired(DependencyObject element, bool value) => element.SetValue(IsRequiredProperty, value);
        /// <summary>Gets the value of the <c>IsRequired</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsRequired(DependencyObject element) => (bool)element.GetValue(IsRequiredProperty);

        /// <summary>Identifies the <c>HeaderTrailingContent</c> attached property.</summary>
        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>HeaderTrailingContent</c> attached property, the content shown at the trailing edge of the header row.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHeaderTrailingContent(DependencyObject element, object? value) => element.SetValue(HeaderTrailingContentProperty, value);
        /// <summary>Gets the value of the <c>HeaderTrailingContent</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetHeaderTrailingContent(DependencyObject element) => element.GetValue(HeaderTrailingContentProperty);

        /// <summary>Identifies the <c>LabelMargin</c> attached property.</summary>
        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new Thickness(0, 0, 0, 6)));

        /// <summary>Sets the value of the <c>LabelMargin</c> attached property, the margin around the label.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLabelMargin(DependencyObject element, Thickness value) => element.SetValue(LabelMarginProperty, value);
        /// <summary>Gets the value of the <c>LabelMargin</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Thickness GetLabelMargin(DependencyObject element) => (Thickness)element.GetValue(LabelMarginProperty);

        /// <summary>Identifies the <c>LabelFontWeight</c> attached property.</summary>
        public static readonly DependencyProperty LabelFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "LabelFontWeight",
                typeof(FontWeight),
                typeof(ComboBoxAssist),
                new PropertyMetadata(FontWeights.Medium));

        /// <summary>Sets the value of the <c>LabelFontWeight</c> attached property, the weight of the label text.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLabelFontWeight(DependencyObject element, FontWeight value) => element.SetValue(LabelFontWeightProperty, value);
        /// <summary>Gets the value of the <c>LabelFontWeight</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FontWeight GetLabelFontWeight(DependencyObject element) => (FontWeight)element.GetValue(LabelFontWeightProperty);

        /// <summary>Identifies the <c>LabelForeground</c> attached property.</summary>
        public static readonly DependencyProperty LabelForegroundProperty =
            DependencyProperty.RegisterAttached(
                "LabelForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>LabelForeground</c> attached property, the brush of the label text.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLabelForeground(DependencyObject element, Brush? value) => element.SetValue(LabelForegroundProperty, value);
        /// <summary>Gets the value of the <c>LabelForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetLabelForeground(DependencyObject element) => (Brush?)element.GetValue(LabelForegroundProperty);

        #endregion Header
        #region Hint (Placeholder)

        /// <summary>Identifies the <c>Hint</c> attached property.</summary>
        public static readonly DependencyProperty HintProperty =
            DependencyProperty.RegisterAttached(
                "Hint",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>Hint</c> attached property, the placeholder shown while the control is empty.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHint(DependencyObject element, object? value) => element.SetValue(HintProperty, value);
        /// <summary>Gets the value of the <c>Hint</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetHint(DependencyObject element) => element.GetValue(HintProperty);

        /// <summary>Identifies the <c>HintTemplate</c> attached property.</summary>
        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HintTemplate",
                typeof(DataTemplate),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>HintTemplate</c> attached property, the template used to show the hint.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHintTemplate(DependencyObject element, DataTemplate? value) => element.SetValue(HintTemplateProperty, value);
        /// <summary>Gets the value of the <c>HintTemplate</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static DataTemplate? GetHintTemplate(DependencyObject element) => (DataTemplate?)element.GetValue(HintTemplateProperty);

        /// <summary>Identifies the <c>HintForeground</c> attached property.</summary>
        public static readonly DependencyProperty HintForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HintForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>HintForeground</c> attached property, the brush of the hint text.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHintForeground(DependencyObject element, Brush? value) => element.SetValue(HintForegroundProperty, value);
        /// <summary>Gets the value of the <c>HintForeground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHintForeground(DependencyObject element) => (Brush?)element.GetValue(HintForegroundProperty);

        /// <summary>Identifies the <c>HintOpacity</c> attached property.</summary>
        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.RegisterAttached(
                "HintOpacity",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(1.0));

        /// <summary>Sets the value of the <c>HintOpacity</c> attached property, the opacity of the hint.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHintOpacity(DependencyObject element, double value) => element.SetValue(HintOpacityProperty, value);
        /// <summary>Gets the value of the <c>HintOpacity</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetHintOpacity(DependencyObject element) => (double)element.GetValue(HintOpacityProperty);

        /// <summary>Identifies the <c>HideHintOnFocus</c> attached property.</summary>
        public static readonly DependencyProperty HideHintOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "HideHintOnFocus",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        /// <summary>Sets the value of the <c>HideHintOnFocus</c> attached property, which hides the hint while the control has the keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHideHintOnFocus(DependencyObject element, bool value) => element.SetValue(HideHintOnFocusProperty, value);
        /// <summary>Gets the value of the <c>HideHintOnFocus</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHideHintOnFocus(DependencyObject element) => (bool)element.GetValue(HideHintOnFocusProperty);

        #endregion Hint (Placeholder)
    }
}
