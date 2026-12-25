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
    /// Attached properties that add a search field to the drop-down of a <c>ComboBox</c>.
    /// </summary>
    public static partial class ComboBoxAssist
    {
        #region Search & Filtering Logic

        private static void OnIsSearchEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ComboBox comboBox)
                return;

            var enabled = (bool)e.NewValue;
            AttachDropDownHandlers(comboBox, enabled);

            if (!enabled)
            {
                DetachPopupOpenedHandler(comboBox);
                ClearItemsFilter(comboBox);
                comboBox.ClearValue(SearchSessionStateProperty);
            }
        }

        private static void AttachDropDownHandlers(ComboBox comboBox, bool subscribe)
        {
            comboBox.DropDownOpened -= OnSearchableDropDownOpened;
            comboBox.DropDownClosed -= OnSearchableDropDownClosed;

            if (subscribe)
            {
                comboBox.DropDownOpened += OnSearchableDropDownOpened;
                comboBox.DropDownClosed += OnSearchableDropDownClosed;
            }
            else
            {
                DetachPopupOpenedHandler(comboBox);
            }
        }

        private static void EnsurePopupOpenedSubscription(ComboBox comboBox, SearchSessionState state)
        {
            if (FindTemplatePart<Popup>(comboBox, PopupPartName) is not { } popup)
                return;

            if (ReferenceEquals(state.SubscribedPopup, popup))
                return;

            DetachPopupOpenedHandler(comboBox);

            EventHandler handler = (_, _) => ScheduleFocusSearchTextBox(comboBox);
            popup.Opened += handler;
            state.SubscribedPopup = popup;
            state.PopupOpenedHandler = handler;
        }

        private static void DetachPopupOpenedHandler(ComboBox comboBox)
        {
            if (comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState { SubscribedPopup: { } popup, PopupOpenedHandler: { } handler } state)
            {
                popup.Opened -= handler;
                state.SubscribedPopup = null;
                state.PopupOpenedHandler = null;
            }
        }

        private static void OnSearchConfigurationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboBox { IsLoaded: true } comboBox && GetIsSearchEnabled(comboBox))
                ApplySearchFilter(comboBox);
        }

        private static void OnSearchTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ComboBox comboBox)
                return;

            var state = GetOrCreateSearchState(comboBox);

            // If the property changed programmatically / from the ViewModel / via the clear button — sync it into PART_SearchTextBox.
            // If the change came from PART_SearchTextBox itself (IsSyncingSearchText == true) — do NOT touch the TextBox or its caret!
            if (!state.IsSyncingSearchText &&
                !comboBox.IsEditable &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { } searchBox)
            {
                var targetText = (e.NewValue as string) ?? string.Empty;
                if (!string.Equals(searchBox.Text, targetText, StringComparison.Ordinal))
                {
                    state.IsSyncingSearchText = true;
                    try
                    {
                        searchBox.Text = targetText;
                        searchBox.CaretIndex = targetText.Length;
                    }
                    finally
                    {
                        state.IsSyncingSearchText = false;
                    }
                }
            }

            CommandManager.InvalidateRequerySuggested();

            if (GetIsSearchEnabled(comboBox) && !state.IsUpdatingFilter)
                ApplySearchFilter(comboBox);
        }

        private static void SyncSearchBoxFromProperty(ComboBox comboBox, SearchSessionState state)
        {
            if (comboBox.IsEditable || FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is not { } searchBox)
                return;

            var currentQuery = GetSearchText(comboBox);
            if (!string.Equals(searchBox.Text, currentQuery, StringComparison.Ordinal))
            {
                state.IsSyncingSearchText = true;
                try
                {
                    searchBox.Text = currentQuery;
                }
                finally
                {
                    state.IsSyncingSearchText = false;
                }
            }
        }

        private static void OnSearchableDropDownOpened(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox || !GetIsSearchEnabled(comboBox))
                return;

            var state = GetOrCreateSearchState(comboBox);
            state.SavedSelectedItem = comboBox.SelectedItem;
            state.HasSavedSelection = comboBox.SelectedItem is not null;
            state.UserCommittedSelection = false;
            state.AllowItemKeyboardFocus = false;

            if (!comboBox.HasItems && GetShowNotFoundWhenEmpty(comboBox))
            {
                AnnounceNotFound(comboBox);
            }

            if (!comboBox.IsEditable)
            {
                EnsurePopupOpenedSubscription(comboBox, state);
                SyncSearchBoxFromProperty(comboBox, state);

                if (GetAutoFilter(comboBox) && !string.IsNullOrEmpty(GetSearchText(comboBox)))
                    ApplySearchFilter(comboBox);

                ScheduleFocusSearchTextBox(comboBox);
            }
        }

        private static void ScheduleFocusSearchTextBox(ComboBox comboBox)
        {
            comboBox.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(() => FocusSearchTextBox(comboBox)));
        }

        private static void FocusSearchTextBox(ComboBox comboBox)
        {
            if (!comboBox.IsDropDownOpen || !GetIsSearchEnabled(comboBox) || comboBox.IsEditable)
                return;

            if (FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is not { IsVisible: true } searchBox)
                return;

            // If focus is already in PART_SearchTextBox — never overwrite CaretIndex!
            if (searchBox.IsKeyboardFocusWithin)
                return;

            searchBox.Focus();
            Keyboard.Focus(searchBox);
            searchBox.CaretIndex = searchBox.Text.Length;
        }

        private static void OnSearchableDropDownClosed(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox || !GetIsSearchEnabled(comboBox))
                return;

            var state = (SearchSessionState?)comboBox.GetValue(SearchSessionStateProperty);
            if (state is not null)
            {
                state.AllowItemKeyboardFocus = false;
                state.UserEditingEditableText = false;
            }

            if (GetClearSearchOnClose(comboBox))
            {
                if (state is not null)
                    state.IsUpdatingFilter = true;

                try
                {
                    if (!string.IsNullOrEmpty(GetSearchText(comboBox)))
                    {
                        comboBox.SetCurrentValue(SearchTextProperty, string.Empty);
                        comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                    }
                    else if (!comboBox.IsEditable &&
                             FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { Text.Length: > 0 } searchBox)
                    {
                        if (state is not null)
                            state.IsSyncingSearchText = true;
                        try
                        {
                            searchBox.Text = string.Empty;
                        }
                        finally
                        {
                            if (state is not null)
                                state.IsSyncingSearchText = false;
                        }
                    }

                    ClearItemsFilter(comboBox);
                }
                finally
                {
                    if (state is not null)
                        state.IsUpdatingFilter = false;
                }
            }

            if (!comboBox.IsEditable &&
                state is { UserCommittedSelection: false, HasSavedSelection: true } &&
                comboBox.SelectedItem is null)
            {
                comboBox.SetCurrentValue(Selector.SelectedItemProperty, state.SavedSelectedItem);
            }

            UpdateHasValue(comboBox);
        }

        #endregion Search & Filtering Logic

    }
}
