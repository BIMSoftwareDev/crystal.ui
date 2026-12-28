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
    /// <summary>ComboBoxAssist part that holds the class event and command handlers of the combo box.</summary>
    public static partial class ComboBoxAssist
    {
        #region Class Event & Command Handlers

        private static void OnComboBoxLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            UpdateHasValue(comboBox);

            if (GetIsSearchEnabled(comboBox))
                AttachDropDownHandlers(comboBox, subscribe: true);
        }

        private static void OnComboBoxUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (GetIsSearchEnabled(comboBox))
            {
                AttachDropDownHandlers(comboBox, subscribe: false);
                if (GetAutoFilter(comboBox))
                    ClearItemsFilter(comboBox);
            }
        }

        private static void OnComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState { IsUpdatingFilter: false } state &&
                e.AddedItems.Count > 0)
            {
                state.UserCommittedSelection = true;
                state.SavedSelectedItem = comboBox.SelectedItem;
                state.HasSavedSelection = comboBox.SelectedItem is not null;
            }

            UpdateHasValue(comboBox);
        }

        private static void OnComboBoxInnerTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                UpdateHasValue(comboBox);

                if (comboBox.IsEditable &&
                    GetIsSearchEnabled(comboBox) &&
                    comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState { IsUpdatingFilter: false, UserEditingEditableText: true } state)
                {
                    state.UserEditingEditableText = false;

                    // Save the caret position BEFORE opening the Popup, because the native ComboBox calls SelectAll() when it opens
                    var currentText = editableBox.Text;
                    var selectionStart = editableBox.SelectionStart;
                    var selectionLength = editableBox.SelectionLength;

                    if (!comboBox.IsDropDownOpen && editableBox.IsKeyboardFocusWithin)
                        comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, true);

                    state.IsSyncingSearchText = true;
                    try
                    {
                        comboBox.SetCurrentValue(SearchTextProperty, currentText);
                        comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                    }
                    finally
                    {
                        state.IsSyncingSearchText = false;
                    }

                    var restoredStart = Math.Min(selectionStart, editableBox.Text.Length);
                    var restoredLength = Math.Min(selectionLength, editableBox.Text.Length - restoredStart);
                    if (editableBox.SelectionStart != restoredStart || editableBox.SelectionLength != restoredLength)
                        editableBox.Select(restoredStart, restoredLength);
                }

                return;
            }

            if (e.OriginalSource is TextBox { Name: SearchTextBoxPartName } searchBox &&
                ReferenceEquals(searchBox.TemplatedParent, comboBox))
            {
                var state = GetOrCreateSearchState(comboBox);
                if (state.IsSyncingSearchText)
                    return;

                state.IsSyncingSearchText = true;
                try
                {
                    comboBox.SetCurrentValue(SearchTextProperty, searchBox.Text);
                    comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                }
                finally
                {
                    state.IsSyncingSearchText = false;
                }
            }
        }

        private static void OnComboBoxPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not ComboBox comboBox || string.IsNullOrEmpty(e.Text))
                return;

            if (comboBox.IsEditable &&
                GetIsSearchEnabled(comboBox) &&
                e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                GetOrCreateSearchState(comboBox).UserEditingEditableText = true;
                return;
            }

            if (!comboBox.IsEditable &&
                comboBox.IsDropDownOpen &&
                GetIsSearchEnabled(comboBox) &&
                !char.IsControl(e.Text[0]) &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { IsVisible: true } searchBox &&
                !ReferenceEquals(e.OriginalSource, searchBox))
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
                ReplaceSelectionWithText(searchBox, e.Text);
                e.Handled = true;
            }
        }

        private static void OnComboBoxPasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is ComboBox { IsEditable: true } comboBox &&
                GetIsSearchEnabled(comboBox) &&
                e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                GetOrCreateSearchState(comboBox).UserEditingEditableText = true;
            }
        }

        private static void OnComboBoxPreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox ||
                comboBox.IsEditable ||
                !comboBox.IsDropDownOpen ||
                !GetIsSearchEnabled(comboBox))
            {
                return;
            }

            if (e.NewFocus is ComboBoxItem item &&
                ItemsControl.ItemsControlFromItemContainer(item) == comboBox &&
                Mouse.LeftButton != MouseButtonState.Pressed &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { IsKeyboardFocusWithin: true })
            {
                var state = GetOrCreateSearchState(comboBox);
                if (!state.AllowItemKeyboardFocus)
                {
                    e.Handled = true;
                }
            }
        }

        private static void OnClearCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is ComboBox { IsEnabled: true, IsReadOnly: false } comboBox && GetHasValue(comboBox);
        }

        private static void OnClearCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not ComboBox { IsEnabled: true, IsReadOnly: false } comboBox)
                return;

            if (comboBox.GetValue(SearchSessionStateProperty) is SearchSessionState state)
            {
                state.SavedSelectedItem = null;
                state.HasSavedSelection = false;
                state.UserCommittedSelection = true;
                state.UserEditingEditableText = false;
            }

            if (comboBox.IsEditable)
            {
                comboBox.SetCurrentValue(ComboBox.TextProperty, string.Empty);
                comboBox.GetBindingExpression(ComboBox.TextProperty)?.UpdateSource();
            }

            comboBox.SetCurrentValue(Selector.SelectedItemProperty, null);
            comboBox.SetCurrentValue(Selector.SelectedIndexProperty, -1);
            comboBox.SetCurrentValue(Selector.SelectedValueProperty, null);

            comboBox.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
            comboBox.GetBindingExpression(Selector.SelectedValueProperty)?.UpdateSource();
            comboBox.GetBindingExpression(Selector.SelectedIndexProperty)?.UpdateSource();

            if (GetIsSearchEnabled(comboBox))
            {
                comboBox.SetCurrentValue(SearchTextProperty, string.Empty);
                comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();
                ClearItemsFilter(comboBox);
            }

            UpdateHasValue(comboBox);

            if (comboBox.IsEditable && FindTemplatePart<TextBox>(comboBox, EditableTextBoxPartName) is { } editableTextBox)
                editableTextBox.Focus();
            else
                comboBox.Focus();
        }

        private static void OnClearSearchCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            // Round-20 F20-CMP-08: mirror the clear command's enabled/readonly gating.
            e.CanExecute = sender is ComboBox { IsEnabled: true, IsReadOnly: false } comboBox && GetSearchText(comboBox).Length > 0;
        }

        private static void OnClearSearchCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not ComboBox { IsEnabled: true, IsReadOnly: false } comboBox)
                return;

            comboBox.SetCurrentValue(SearchTextProperty, string.Empty);
            comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();

            if (FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { } searchBox)
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
            }
        }

        #endregion Class Event & Command Handlers

    }
}
