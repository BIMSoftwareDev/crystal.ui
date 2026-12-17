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
        #region Size & Geometry

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ComboBoxSize),
                typeof(ComboBoxAssist),
                new PropertyMetadata(ComboBoxSize.Md));

        public static void SetSize(DependencyObject element, ComboBoxSize value) => element.SetValue(SizeProperty, value);
        public static ComboBoxSize GetSize(DependencyObject element) => (ComboBoxSize)element.GetValue(SizeProperty);

        public static readonly DependencyProperty FieldMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "FieldMinHeight",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(32.0));

        public static void SetFieldMinHeight(DependencyObject element, double value) => element.SetValue(FieldMinHeightProperty, value);
        public static double GetFieldMinHeight(DependencyObject element) => (double)element.GetValue(FieldMinHeightProperty);

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new CornerRadius(6.0)));

        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);
        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        #endregion Size & Geometry

        #region Interactive Brushes & Focus Ring

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);
        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        public static readonly DependencyProperty HoverBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "HoverBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBorderBrush(DependencyObject element, Brush? value) => element.SetValue(HoverBorderBrushProperty, value);
        public static Brush? GetHoverBorderBrush(DependencyObject element) => (Brush?)element.GetValue(HoverBorderBrushProperty);

        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBackground(DependencyObject element, Brush? value) => element.SetValue(FocusedBackgroundProperty, value);
        public static Brush? GetFocusedBackground(DependencyObject element) => (Brush?)element.GetValue(FocusedBackgroundProperty);

        public static readonly DependencyProperty FocusedBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBorderBrush(DependencyObject element, Brush? value) => element.SetValue(FocusedBorderBrushProperty, value);
        public static Brush? GetFocusedBorderBrush(DependencyObject element) => (Brush?)element.GetValue(FocusedBorderBrushProperty);

        public static readonly DependencyProperty ShowFocusRingProperty =
            DependencyProperty.RegisterAttached(
                "ShowFocusRing",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowFocusRing(DependencyObject element, bool value) => element.SetValue(ShowFocusRingProperty, value);
        public static bool GetShowFocusRing(DependencyObject element) => (bool)element.GetValue(ShowFocusRingProperty);

        #endregion Interactive Brushes & Focus Ring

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

        #region Icons & Addons (+ Backward-Compatible Aliases)

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value);
        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value) => element.SetValue(LeadingIconProperty, value);
        public static PackIconKind GetLeadingIcon(DependencyObject element) => (PackIconKind)element.GetValue(LeadingIconProperty);

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                SetHasLeadingIcon(d, true);
        }

        public static readonly DependencyProperty LeadingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(16.0));

        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);
        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        public static readonly DependencyProperty ChevronIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "ChevronIconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(14.0));

        public static void SetChevronIconSize(DependencyObject element, double value) => element.SetValue(ChevronIconSizeProperty, value);
        public static double GetChevronIconSize(DependencyObject element) => (double)element.GetValue(ChevronIconSizeProperty);

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);
        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLeadingContent(DependencyObject element, object? value) => element.SetValue(LeadingContentProperty, value);
        public static object? GetLeadingContent(DependencyObject element) => element.GetValue(LeadingContentProperty);

        public static readonly DependencyProperty HasIconProperty =
            DependencyProperty.RegisterAttached(
                "HasIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, static (d, e) => SetHasLeadingIcon(d, (bool)e.NewValue)));

        public static void SetHasIcon(DependencyObject element, bool value) => element.SetValue(HasIconProperty, value);
        public static bool GetHasIcon(DependencyObject element) => GetHasLeadingIcon(element);

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(PackIconKind),
                typeof(ComboBoxAssist),
                new PropertyMetadata(default(PackIconKind), static (d, e) => SetLeadingIcon(d, (PackIconKind)e.NewValue)));

        public static void SetIcon(DependencyObject element, PackIconKind value) => element.SetValue(IconProperty, value);
        public static PackIconKind GetIcon(DependencyObject element) => GetLeadingIcon(element);

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.RegisterAttached(
                "IconSize",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(16.0, static (d, e) => SetLeadingIconSize(d, (double)e.NewValue)));

        public static void SetIconSize(DependencyObject element, double value) => element.SetValue(IconSizeProperty, value);
        public static double GetIconSize(DependencyObject element) => GetLeadingIconSize(element);

        #endregion Icons & Addons

        #region Footer (HelperText & Validation)

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHelperText(DependencyObject element, object? value) => element.SetValue(HelperTextProperty, value);
        public static object? GetHelperText(DependencyObject element) => element.GetValue(HelperTextProperty);

        public static readonly DependencyProperty HelperTextMarginProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextMargin",
                typeof(Thickness),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new Thickness(0, 4, 0, 0)));

        public static void SetHelperTextMargin(DependencyObject element, Thickness value) => element.SetValue(HelperTextMarginProperty, value);
        public static Thickness GetHelperTextMargin(DependencyObject element) => (Thickness)element.GetValue(HelperTextMarginProperty);

        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(ComboBoxAssist),
                new PropertyMetadata(FontWeights.Regular));

        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value) => element.SetValue(HelperTextFontWeightProperty, value);
        public static FontWeight GetHelperTextFontWeight(DependencyObject element) => (FontWeight)element.GetValue(HelperTextFontWeightProperty);

        public static readonly DependencyProperty ShowValidationErrorProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationError",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowValidationError(DependencyObject element, bool value) => element.SetValue(ShowValidationErrorProperty, value);
        public static bool GetShowValidationError(DependencyObject element) => (bool)element.GetValue(ShowValidationErrorProperty);

        public static readonly DependencyProperty ShowValidationIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationIcon",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowValidationIcon(DependencyObject element, bool value) => element.SetValue(ShowValidationIconProperty, value);
        public static bool GetShowValidationIcon(DependencyObject element) => (bool)element.GetValue(ShowValidationIconProperty);

        #endregion Footer

        #region Behavior, Clear Button & States

        public static readonly DependencyProperty StateProperty =
            DependencyProperty.RegisterAttached(
                "State",
                typeof(ComboBoxState),
                typeof(ComboBoxAssist),
                new PropertyMetadata(ComboBoxState.None));

        public static void SetState(DependencyObject element, ComboBoxState value) => element.SetValue(StateProperty, value);
        public static ComboBoxState GetState(DependencyObject element) => (ComboBoxState)element.GetValue(StateProperty);

        public static readonly DependencyProperty HasClearButtonProperty =
            DependencyProperty.RegisterAttached(
                "HasClearButton",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasClearButton(DependencyObject element, bool value) => element.SetValue(HasClearButtonProperty, value);
        public static bool GetHasClearButton(DependencyObject element) => (bool)element.GetValue(HasClearButtonProperty);

        public static readonly DependencyProperty SelectAllOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "SelectAllOnFocus",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetSelectAllOnFocus(DependencyObject element, bool value) => element.SetValue(SelectAllOnFocusProperty, value);
        public static bool GetSelectAllOnFocus(DependencyObject element) => (bool)element.GetValue(SelectAllOnFocusProperty);

        public static readonly DependencyProperty ShowCheckMarkProperty =
            DependencyProperty.RegisterAttached(
                "ShowCheckMark",
                typeof(bool),
                typeof(ComboBoxAssist),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

        public static void SetShowCheckMark(DependencyObject element, bool value) => element.SetValue(ShowCheckMarkProperty, value);
        public static bool GetShowCheckMark(DependencyObject element) => (bool)element.GetValue(ShowCheckMarkProperty);

        private static readonly DependencyPropertyKey HasValuePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasValue",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasValueProperty = HasValuePropertyKey.DependencyProperty;

        public static bool GetHasValue(DependencyObject element) => (bool)element.GetValue(HasValueProperty);
        private static void SetHasValue(DependencyObject element, bool value) => element.SetValue(HasValuePropertyKey, value);

        #endregion Behavior, Clear Button & States

        #region Dropdown Popup, Search (shadcn Combobox), Empty & Loader States

        public static readonly DependencyProperty IsSearchEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsSearchEnabled",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, OnIsSearchEnabledChanged));

        public static void SetIsSearchEnabled(DependencyObject element, bool value) => element.SetValue(IsSearchEnabledProperty, value);
        public static bool GetIsSearchEnabled(DependencyObject element) => (bool)element.GetValue(IsSearchEnabledProperty);

        public static readonly DependencyProperty AutoFilterProperty =
            DependencyProperty.RegisterAttached(
                "AutoFilter",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true, OnSearchConfigurationChanged));

        public static void SetAutoFilter(DependencyObject element, bool value) => element.SetValue(AutoFilterProperty, value);
        public static bool GetAutoFilter(DependencyObject element) => (bool)element.GetValue(AutoFilterProperty);

        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.RegisterAttached(
                "SearchText",
                typeof(string),
                typeof(ComboBoxAssist),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnSearchTextChanged));

        public static void SetSearchText(DependencyObject element, string? value) => element.SetValue(SearchTextProperty, value ?? string.Empty);
        public static string GetSearchText(DependencyObject element) => (string?)element.GetValue(SearchTextProperty) ?? string.Empty;

        public static readonly DependencyProperty SearchHintProperty =
            DependencyProperty.RegisterAttached(
                "SearchHint",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(CrystalStrings.ComboBoxSearchHint));

        public static void SetSearchHint(DependencyObject element, object? value) => element.SetValue(SearchHintProperty, value);
        public static object? GetSearchHint(DependencyObject element) => element.GetValue(SearchHintProperty);

        public static readonly DependencyProperty ClearSearchOnCloseProperty =
            DependencyProperty.RegisterAttached(
                "ClearSearchOnClose",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetClearSearchOnClose(DependencyObject element, bool value) => element.SetValue(ClearSearchOnCloseProperty, value);
        public static bool GetClearSearchOnClose(DependencyObject element) => (bool)element.GetValue(ClearSearchOnCloseProperty);

        public static readonly DependencyProperty CustomFilterProperty =
            DependencyProperty.RegisterAttached(
                "CustomFilter",
                typeof(Func<object, string, bool>),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null, OnSearchConfigurationChanged));

        public static void SetCustomFilter(DependencyObject element, Func<object, string, bool>? value) => element.SetValue(CustomFilterProperty, value);
        public static Func<object, string, bool>? GetCustomFilter(DependencyObject element) => (Func<object, string, bool>?)element.GetValue(CustomFilterProperty);

        public static readonly DependencyProperty NotFoundTextProperty =
            DependencyProperty.RegisterAttached(
                "NotFoundText",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata(CrystalStrings.ComboBoxNotFoundText));

        public static void SetNotFoundText(DependencyObject element, string? value) => element.SetValue(NotFoundTextProperty, value);
        public static string? GetNotFoundText(DependencyObject element) => (string?)element.GetValue(NotFoundTextProperty);

        public static readonly DependencyProperty ShowNotFoundTextProperty =
            DependencyProperty.RegisterAttached(
                "ShowNotFoundText",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowNotFoundText(DependencyObject element, bool value) => element.SetValue(ShowNotFoundTextProperty, value);
        public static bool GetShowNotFoundText(DependencyObject element) => (bool)element.GetValue(ShowNotFoundTextProperty);

        public static readonly DependencyProperty ShowNotFoundWhenEmptyProperty =
            DependencyProperty.RegisterAttached(
                "ShowNotFoundWhenEmpty",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowNotFoundWhenEmpty(DependencyObject element, bool value) => element.SetValue(ShowNotFoundWhenEmptyProperty, value);
        public static bool GetShowNotFoundWhenEmpty(DependencyObject element) => (bool)element.GetValue(ShowNotFoundWhenEmptyProperty);

        public static readonly DependencyProperty ShowLoaderProperty =
            DependencyProperty.RegisterAttached(
                "ShowLoader",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowLoader(DependencyObject element, bool value) => element.SetValue(ShowLoaderProperty, value);
        public static bool GetShowLoader(DependencyObject element) => (bool)element.GetValue(ShowLoaderProperty);

        public static readonly DependencyProperty LoadingTextProperty =
            DependencyProperty.RegisterAttached(
                "LoadingText",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetLoadingText(DependencyObject element, string? value) => element.SetValue(LoadingTextProperty, value);
        public static string? GetLoadingText(DependencyObject element) => (string?)element.GetValue(LoadingTextProperty);

        public static readonly DependencyProperty PopupFooterContentProperty =
            DependencyProperty.RegisterAttached(
                "PopupFooterContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetPopupFooterContent(DependencyObject element, object? value) => element.SetValue(PopupFooterContentProperty, value);
        public static object? GetPopupFooterContent(DependencyObject element) => element.GetValue(PopupFooterContentProperty);

        public static readonly DependencyProperty MaxDropDownWidthProperty =
            DependencyProperty.RegisterAttached(
                "MaxDropDownWidth",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(double.PositiveInfinity));

        public static void SetMaxDropDownWidth(DependencyObject element, double value) => element.SetValue(MaxDropDownWidthProperty, value);
        public static double GetMaxDropDownWidth(DependencyObject element) => (double)element.GetValue(MaxDropDownWidthProperty);

        public static readonly DependencyProperty DropDownVerticalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "DropDownVerticalOffset",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(4.0));

        public static void SetDropDownVerticalOffset(DependencyObject element, double value) => element.SetValue(DropDownVerticalOffsetProperty, value);
        public static double GetDropDownVerticalOffset(DependencyObject element) => (double)element.GetValue(DropDownVerticalOffsetProperty);

        public static readonly DependencyProperty UseSmartPopupPlacementProperty =
            DependencyProperty.RegisterAttached(
                "UseSmartPopupPlacement",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, OnUseSmartPopupPlacementChanged));

        public static void SetUseSmartPopupPlacement(DependencyObject element, bool value) => element.SetValue(UseSmartPopupPlacementProperty, value);
        public static bool GetUseSmartPopupPlacement(DependencyObject element) => (bool)element.GetValue(UseSmartPopupPlacementProperty);

        #endregion Dropdown Popup, Search, Empty & Loader States

    }
}
