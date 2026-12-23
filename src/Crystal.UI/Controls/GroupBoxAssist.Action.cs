using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties of a <c>GroupBox</c> that add an action slot to its header and a divider under it.
    /// </summary>
    public static partial class GroupBoxAssist
    {
        #region HeaderAction

        private static readonly DependencyPropertyKey HasHeaderActionPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderAction",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Identifies the read-only attached property that says whether a header action is set.
        /// </summary>
        public static readonly DependencyProperty HasHeaderActionProperty =
            HasHeaderActionPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether a header action is set for the group box.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        [Browsable(false)]
        public static bool GetHasHeaderAction(DependencyObject element)
            => (bool)element.GetValue(HasHeaderActionProperty);

        private static void SetHasHeaderAction(DependencyObject element, bool value)
            => element.SetValue(HasHeaderActionPropertyKey, value);

        /// <summary>
        /// Identifies the attached property that holds the content of the header action slot.
        /// </summary>
        public static readonly DependencyProperty HeaderActionProperty =
            DependencyProperty.RegisterAttached(
                "HeaderAction",
                typeof(object),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, OnHeaderActionChanged));

        /// <summary>
        /// Gets the content of the header action slot.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static object? GetHeaderAction(DependencyObject element)
            => element.GetValue(HeaderActionProperty);

        /// <summary>
        /// Sets the content of the header action slot; a non-null value also marks the action as present.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderAction(DependencyObject element, object? value)
            => element.SetValue(HeaderActionProperty, value);

        private static void OnHeaderActionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetHasHeaderAction(d, e.NewValue is not null);

        /// <summary>
        /// Identifies the attached property that holds the data template used to present the header action.
        /// </summary>
        public static readonly DependencyProperty HeaderActionTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplate",
                typeof(DataTemplate),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets the data template used to present the header action.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static DataTemplate? GetHeaderActionTemplate(DependencyObject element)
            => (DataTemplate?)element.GetValue(HeaderActionTemplateProperty);

        /// <summary>
        /// Sets the data template used to present the header action.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderActionTemplate(DependencyObject element, DataTemplate? value)
            => element.SetValue(HeaderActionTemplateProperty, value);

        /// <summary>
        /// Identifies the attached property that holds the template selector of the header action.
        /// </summary>
        public static readonly DependencyProperty HeaderActionTemplateSelectorProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionTemplateSelector",
                typeof(DataTemplateSelector),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets the template selector of the header action.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static DataTemplateSelector? GetHeaderActionTemplateSelector(DependencyObject element)
            => (DataTemplateSelector?)element.GetValue(HeaderActionTemplateSelectorProperty);

        /// <summary>
        /// Sets the template selector of the header action.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderActionTemplateSelector(DependencyObject element, DataTemplateSelector? value)
            => element.SetValue(HeaderActionTemplateSelectorProperty, value);

        /// <summary>
        /// Identifies the attached property that holds the margin of the header action; <c>12,0,0,0</c> by default.
        /// </summary>
        public static readonly DependencyProperty HeaderActionMarginProperty =
            DependencyProperty.RegisterAttached(
                "HeaderActionMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(new Thickness(12, 0, 0, 0), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the margin of the header action.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetHeaderActionMargin(DependencyObject element)
            => (Thickness)element.GetValue(HeaderActionMarginProperty);

        /// <summary>
        /// Sets the margin of the header action.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderActionMargin(DependencyObject element, Thickness value)
            => element.SetValue(HeaderActionMarginProperty, value);

        #endregion HeaderAction
        #region Header Divider

        /// <summary>
        /// Identifies the attached property that says whether a divider is drawn under the group box header; <c>false</c> by default.
        /// </summary>
        public static readonly DependencyProperty IsHeaderDividerVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsHeaderDividerVisible",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets a value indicating whether the divider under the group box header is visible.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static bool GetIsHeaderDividerVisible(DependencyObject element)
            => (bool)element.GetValue(IsHeaderDividerVisibleProperty);

        /// <summary>
        /// Sets a value indicating whether the divider under the group box header is visible.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetIsHeaderDividerVisible(DependencyObject element, bool value)
            => element.SetValue(IsHeaderDividerVisibleProperty, value);

        /// <summary>
        /// Identifies the obsolete attached property that mirrors <c>IsHeaderDividerVisible</c>.
        /// </summary>
        [Obsolete("Use IsHeaderDividerVisible for consistency with Card. Removal in 2.0.")]
        public static readonly DependencyProperty ShowUnderlineProperty =
            DependencyProperty.RegisterAttached(
                "ShowUnderline",
                typeof(bool),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(false, OnShowUnderlineChanged));

        /// <summary>
        /// Gets the obsolete underline flag, which mirrors the divider visibility of the header.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        [Obsolete("Use GetIsHeaderDividerVisible. Removal in 2.0.")]
        public static bool GetShowUnderline(DependencyObject element)
            => (bool)element.GetValue(ShowUnderlineProperty);

        /// <summary>
        /// Sets the obsolete underline flag, which updates the divider visibility of the header.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        [Obsolete("Use SetIsHeaderDividerVisible. Removal in 2.0.")]
        public static void SetShowUnderline(DependencyObject element, bool value)
            => element.SetValue(ShowUnderlineProperty, value);

        private static void OnShowUnderlineChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetIsHeaderDividerVisible(d, (bool)e.NewValue);

        /// <summary>
        /// Identifies the attached property that holds the brush of the divider under the header.
        /// </summary>
        public static readonly DependencyProperty HeaderDividerBrushProperty =
            DependencyProperty.RegisterAttached(
                "HeaderDividerBrush",
                typeof(Brush),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// Gets the brush of the divider under the header.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Brush? GetHeaderDividerBrush(DependencyObject element)
            => (Brush?)element.GetValue(HeaderDividerBrushProperty);

        /// <summary>
        /// Sets the brush of the divider under the header.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderDividerBrush(DependencyObject element, Brush? value)
            => element.SetValue(HeaderDividerBrushProperty, value);

        /// <summary>
        /// Identifies the attached property that holds the margin of the divider under the header.
        /// </summary>
        public static readonly DependencyProperty HeaderDividerMarginProperty =
            DependencyProperty.RegisterAttached(
                "HeaderDividerMargin",
                typeof(Thickness),
                typeof(GroupBoxAssist),
                new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure));

        /// <summary>
        /// Gets the margin of the divider under the header.
        /// </summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static Thickness GetHeaderDividerMargin(DependencyObject element)
            => (Thickness)element.GetValue(HeaderDividerMarginProperty);

        /// <summary>
        /// Sets the margin of the divider under the header.
        /// </summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHeaderDividerMargin(DependencyObject element, Thickness value)
            => element.SetValue(HeaderDividerMarginProperty, value);

        #endregion Header Divider
    }
}
