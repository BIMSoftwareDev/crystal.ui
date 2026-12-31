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
    /// <summary>
    /// Attached properties that drive the visuals and behavior of an extended <c>ComboBox</c>: its state, clear button, drop-down search, empty and loader placeholders.
    /// </summary>
    public static partial class ComboBoxAssist
    {
        #region Behavior, Clear Button & States

        /// <summary>
        /// Visual state of the combo box: neutral, error, warning or success; the template colors the border accordingly.
        /// </summary>
        public static readonly DependencyProperty StateProperty =
            DependencyProperty.RegisterAttached(
                "State",
                typeof(ComboBoxState),
                typeof(ComboBoxAssist),
                new PropertyMetadata(ComboBoxState.None));

        /// <summary>
        /// Sets the value of the <c>State</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetState(DependencyObject element, ComboBoxState value) => element.SetValue(StateProperty, value);
        /// <summary>
        /// Gets the value of the <c>State</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ComboBoxState GetState(DependencyObject element) => (ComboBoxState)element.GetValue(StateProperty);

        /// <summary>
        /// Shows a clear button at the trailing edge of the combo box while it has a value.
        /// </summary>
        public static readonly DependencyProperty HasClearButtonProperty =
            DependencyProperty.RegisterAttached(
                "HasClearButton",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>HasClearButton</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHasClearButton(DependencyObject element, bool value) => element.SetValue(HasClearButtonProperty, value);
        /// <summary>
        /// Gets the value of the <c>HasClearButton</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasClearButton(DependencyObject element) => (bool)element.GetValue(HasClearButtonProperty);

        /// <summary>
        /// Selects the editable text of the combo box as soon as it receives focus.
        /// </summary>
        public static readonly DependencyProperty SelectAllOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "SelectAllOnFocus",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>SelectAllOnFocus</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSelectAllOnFocus(DependencyObject element, bool value) => element.SetValue(SelectAllOnFocusProperty, value);
        /// <summary>
        /// Gets the value of the <c>SelectAllOnFocus</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetSelectAllOnFocus(DependencyObject element) => (bool)element.GetValue(SelectAllOnFocusProperty);

        /// <summary>
        /// Shows a check mark next to the selected item in the drop-down list. Inherited by the items of the list.
        /// </summary>
        public static readonly DependencyProperty ShowCheckMarkProperty =
            DependencyProperty.RegisterAttached(
                "ShowCheckMark",
                typeof(bool),
                typeof(ComboBoxAssist),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Sets the value of the <c>ShowCheckMark</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowCheckMark(DependencyObject element, bool value) => element.SetValue(ShowCheckMarkProperty, value);
        /// <summary>
        /// Gets the value of the <c>ShowCheckMark</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowCheckMark(DependencyObject element) => (bool)element.GetValue(ShowCheckMarkProperty);

        private static readonly DependencyPropertyKey HasValuePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasValue",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Read-only flag that reports whether the combo box currently has a value (a selected item or a non-empty text).
        /// </summary>
        public static readonly DependencyProperty HasValueProperty = HasValuePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>HasValue</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasValue(DependencyObject element) => (bool)element.GetValue(HasValueProperty);
        private static void SetHasValue(DependencyObject element, bool value) => element.SetValue(HasValuePropertyKey, value);

        #endregion Behavior, Clear Button & States
        #region Dropdown Popup, Search (shadcn Combobox), Empty & Loader States

        /// <summary>
        /// Turns the drop-down list into a searchable list with a search box in the popup.
        /// </summary>
        public static readonly DependencyProperty IsSearchEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsSearchEnabled",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, OnIsSearchEnabledChanged));

        /// <summary>
        /// Sets the value of the <c>IsSearchEnabled</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetIsSearchEnabled(DependencyObject element, bool value) => element.SetValue(IsSearchEnabledProperty, value);
        /// <summary>
        /// Gets the value of the <c>IsSearchEnabled</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetIsSearchEnabled(DependencyObject element) => (bool)element.GetValue(IsSearchEnabledProperty);

        /// <summary>
        /// Filters the drop-down list with the search text as the user types; requires <c>IsSearchEnabled</c>.
        /// </summary>
        public static readonly DependencyProperty AutoFilterProperty =
            DependencyProperty.RegisterAttached(
                "AutoFilter",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true, OnSearchConfigurationChanged));

        /// <summary>
        /// Sets the value of the <c>AutoFilter</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetAutoFilter(DependencyObject element, bool value) => element.SetValue(AutoFilterProperty, value);
        /// <summary>
        /// Gets the value of the <c>AutoFilter</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetAutoFilter(DependencyObject element) => (bool)element.GetValue(AutoFilterProperty);

        /// <summary>
        /// Text of the search box in the drop-down popup; two-way bound so the view model can also drive the filter.
        /// </summary>
        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.RegisterAttached(
                "SearchText",
                typeof(string),
                typeof(ComboBoxAssist),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnSearchTextChanged));

        /// <summary>
        /// Sets the value of the <c>SearchText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSearchText(DependencyObject element, string? value) => element.SetValue(SearchTextProperty, value ?? string.Empty);
        /// <summary>
        /// Gets the value of the <c>SearchText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string GetSearchText(DependencyObject element) => (string?)element.GetValue(SearchTextProperty) ?? string.Empty;

        /// <summary>
        /// Placeholder shown in the empty search box of the drop-down popup.
        /// </summary>
        public static readonly DependencyProperty SearchHintProperty =
            DependencyProperty.RegisterAttached(
                "SearchHint",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null, null, CoerceSearchHint));

        /// <summary>
        /// Sets the value of the <c>SearchHint</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSearchHint(DependencyObject element, object? value) => element.SetValue(SearchHintProperty, value);
        /// <summary>
        /// Gets the value of the <c>SearchHint</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetSearchHint(DependencyObject element) => element.GetValue(SearchHintProperty) ?? CrystalStrings.ComboBoxSearchHint;

        // The defaults are null and resolved on use (the getter, or the template when it binds), so a culture
        // change made after the library's types are initialized still reaches a new control.
        private static object? CoerceSearchHint(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.ComboBoxSearchHint;

        /// <summary>
        /// Clears the search text every time the drop-down popup closes.
        /// </summary>
        public static readonly DependencyProperty ClearSearchOnCloseProperty =
            DependencyProperty.RegisterAttached(
                "ClearSearchOnClose",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        /// <summary>
        /// Sets the value of the <c>ClearSearchOnClose</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetClearSearchOnClose(DependencyObject element, bool value) => element.SetValue(ClearSearchOnCloseProperty, value);
        /// <summary>
        /// Gets the value of the <c>ClearSearchOnClose</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetClearSearchOnClose(DependencyObject element) => (bool)element.GetValue(ClearSearchOnCloseProperty);

        /// <summary>
        /// Predicate that replaces the built-in item matching while filtering: the item and the search text are passed in.
        /// </summary>
        public static readonly DependencyProperty CustomFilterProperty =
            DependencyProperty.RegisterAttached(
                "CustomFilter",
                typeof(Func<object, string, bool>),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null, OnSearchConfigurationChanged));

        /// <summary>
        /// Sets the value of the <c>CustomFilter</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCustomFilter(DependencyObject element, Func<object, string, bool>? value) => element.SetValue(CustomFilterProperty, value);
        /// <summary>
        /// Gets the value of the <c>CustomFilter</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Func<object, string, bool>? GetCustomFilter(DependencyObject element) => (Func<object, string, bool>?)element.GetValue(CustomFilterProperty);

        /// <summary>
        /// Text shown inside the drop-down popup when the filter matched no items.
        /// </summary>
        public static readonly DependencyProperty NotFoundTextProperty =
            DependencyProperty.RegisterAttached(
                "NotFoundText",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null, null, CoerceNotFoundText));

        /// <summary>
        /// Sets the value of the <c>NotFoundText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetNotFoundText(DependencyObject element, string? value) => element.SetValue(NotFoundTextProperty, value);
        /// <summary>
        /// Gets the value of the <c>NotFoundText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetNotFoundText(DependencyObject element) => (string?)element.GetValue(NotFoundTextProperty) ?? CrystalStrings.ComboBoxNotFoundText;

        private static object? CoerceNotFoundText(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.ComboBoxNotFoundText;

        /// <summary>
        /// Shows the "not found" placeholder in the drop-down popup when the filter matched no items.
        /// </summary>
        public static readonly DependencyProperty ShowNotFoundTextProperty =
            DependencyProperty.RegisterAttached(
                "ShowNotFoundText",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, OnShowNotFoundTextChanged));

        private static void OnShowNotFoundTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboBox comboBox && (bool)e.NewValue)
            {
                AnnounceNotFound(comboBox);
            }
        }

        // The not-found state is a Collapsed->Visible flip with unchanged text, which screen
        // readers do not reliably announce (round-12 F12-A11Y-03): raise a notification
        // explicitly when it shows.
        internal static void AnnounceNotFound(ComboBox comboBox)
        {
            // Live-region re-announce (round-12 F12-A11Y-03): cycle the bound text through
            // empty and let the binding restore it, so the Polite live region raises a change
            // instead of relying on the Collapsed->Visible flip being announced. The restore is
            // deferred to a Background tick (round-13 F13-A11Y-02) so the empty and restored
            // values are separate automation events instead of one coalesced net-zero change.
            if (comboBox.Template?.FindName("PART_EmptyState", comboBox) is TextBlock emptyState &&
                emptyState.GetBindingExpression(TextBlock.TextProperty) is { } binding)
            {
                emptyState.Text = string.Empty;
                comboBox.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() =>
                    {
                        // Round-24 F24-CMP-03: never write restored text into an unloaded twin.
                        if (!emptyState.IsLoaded)
                        {
                            return;
                        }

                        try
                        {
                            binding.UpdateTarget();
                        }
                        catch (InvalidOperationException)
                        {
                            // The popup closed before the restore tick and the binding detached:
                            // restore the text directly as a current value (a later binding
                            // update on reopen still wins over it).
                            emptyState.SetCurrentValue(TextBlock.TextProperty, GetNotFoundText(comboBox));
                        }
                    }));
            }
        }

        /// <summary>
        /// Sets the value of the <c>ShowNotFoundText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowNotFoundText(DependencyObject element, bool value) => element.SetValue(ShowNotFoundTextProperty, value);
        /// <summary>
        /// Gets the value of the <c>ShowNotFoundText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowNotFoundText(DependencyObject element) => (bool)element.GetValue(ShowNotFoundTextProperty);

        /// <summary>
        /// Also shows the "not found" placeholder when the source item list itself is empty, not only when the filter emptied it.
        /// </summary>
        public static readonly DependencyProperty ShowNotFoundWhenEmptyProperty =
            DependencyProperty.RegisterAttached(
                "ShowNotFoundWhenEmpty",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        /// <summary>
        /// Sets the value of the <c>ShowNotFoundWhenEmpty</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowNotFoundWhenEmpty(DependencyObject element, bool value) => element.SetValue(ShowNotFoundWhenEmptyProperty, value);
        /// <summary>
        /// Gets the value of the <c>ShowNotFoundWhenEmpty</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowNotFoundWhenEmpty(DependencyObject element) => (bool)element.GetValue(ShowNotFoundWhenEmptyProperty);

        /// <summary>
        /// Replaces the drop-down content with a loader while the items are being loaded.
        /// </summary>
        public static readonly DependencyProperty ShowLoaderProperty =
            DependencyProperty.RegisterAttached(
                "ShowLoader",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        /// <summary>
        /// Sets the value of the <c>ShowLoader</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowLoader(DependencyObject element, bool value) => element.SetValue(ShowLoaderProperty, value);
        /// <summary>
        /// Gets the value of the <c>ShowLoader</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowLoader(DependencyObject element) => (bool)element.GetValue(ShowLoaderProperty);

        /// <summary>
        /// Text shown next to the loader while the drop-down items are being loaded.
        /// </summary>
        public static readonly DependencyProperty LoadingTextProperty =
            DependencyProperty.RegisterAttached(
                "LoadingText",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>LoadingText</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetLoadingText(DependencyObject element, string? value) => element.SetValue(LoadingTextProperty, value);
        /// <summary>
        /// Gets the value of the <c>LoadingText</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static string? GetLoadingText(DependencyObject element) => (string?)element.GetValue(LoadingTextProperty);

        /// <summary>
        /// Content placed in the footer area of the drop-down popup, for example a "load more" or "add new" action.
        /// </summary>
        public static readonly DependencyProperty PopupFooterContentProperty =
            DependencyProperty.RegisterAttached(
                "PopupFooterContent",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the value of the <c>PopupFooterContent</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetPopupFooterContent(DependencyObject element, object? value) => element.SetValue(PopupFooterContentProperty, value);
        /// <summary>
        /// Gets the value of the <c>PopupFooterContent</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static object? GetPopupFooterContent(DependencyObject element) => element.GetValue(PopupFooterContentProperty);

        // Round-24 F24-CMP-01: positive infinity is the documented unbounded sentinel;
        // NaN and negative widths reject at set time.
        private static bool IsValidLengthOrUnbounded(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && v >= 0.0;
        }

        // Round-25 F25-CMP-01: the drop-down gap is scaled raw into popup
        // placement; negative gaps are legal, non-finite ones reject at set time.
        private static bool IsValidFiniteDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v);
        }

        /// <summary>
        /// Largest width of the drop-down popup, in device-independent pixels; the popup never grows wider than this.
        /// </summary>
        public static readonly DependencyProperty MaxDropDownWidthProperty =
            DependencyProperty.RegisterAttached(
                "MaxDropDownWidth",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(double.PositiveInfinity),
                IsValidLengthOrUnbounded);

        /// <summary>
        /// Sets the value of the <c>MaxDropDownWidth</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetMaxDropDownWidth(DependencyObject element, double value) => element.SetValue(MaxDropDownWidthProperty, value);
        /// <summary>
        /// Gets the value of the <c>MaxDropDownWidth</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetMaxDropDownWidth(DependencyObject element) => (double)element.GetValue(MaxDropDownWidthProperty);

        /// <summary>
        /// Vertical gap between the combo box and its drop-down popup, in device-independent pixels.
        /// </summary>
        public static readonly DependencyProperty DropDownVerticalOffsetProperty =
            DependencyProperty.RegisterAttached(
                "DropDownVerticalOffset",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(4.0),
                IsValidFiniteDouble);

        /// <summary>
        /// Sets the value of the <c>DropDownVerticalOffset</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDropDownVerticalOffset(DependencyObject element, double value) => element.SetValue(DropDownVerticalOffsetProperty, value);
        /// <summary>
        /// Gets the value of the <c>DropDownVerticalOffset</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetDropDownVerticalOffset(DependencyObject element) => (double)element.GetValue(DropDownVerticalOffsetProperty);

        /// <summary>
        /// Flips the drop-down popup above the combo box when there is not enough room below it.
        /// </summary>
        public static readonly DependencyProperty UseSmartPopupPlacementProperty =
            DependencyProperty.RegisterAttached(
                "UseSmartPopupPlacement",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false, OnUseSmartPopupPlacementChanged));

        /// <summary>
        /// Sets the value of the <c>UseSmartPopupPlacement</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetUseSmartPopupPlacement(DependencyObject element, bool value) => element.SetValue(UseSmartPopupPlacementProperty, value);
        /// <summary>
        /// Gets the value of the <c>UseSmartPopupPlacement</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetUseSmartPopupPlacement(DependencyObject element) => (bool)element.GetValue(UseSmartPopupPlacementProperty);

        #endregion Dropdown Popup, Search, Empty & Loader States
    }
}
