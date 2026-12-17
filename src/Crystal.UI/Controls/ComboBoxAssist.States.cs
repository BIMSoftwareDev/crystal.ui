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
