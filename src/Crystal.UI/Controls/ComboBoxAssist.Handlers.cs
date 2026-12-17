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

                    // Сохраняем позицию каретки ДО открытия Popup, т.к. нативный ComboBox при открытии вызывает SelectAll()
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
            e.CanExecute = sender is ComboBox comboBox && GetSearchText(comboBox).Length > 0;
        }

        private static void OnClearSearchCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            comboBox.SetCurrentValue(SearchTextProperty, string.Empty);
            comboBox.GetBindingExpression(SearchTextProperty)?.UpdateSource();

            if (FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { } searchBox)
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
            }
        }

        private static void OnComboBoxPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox comboBox || !GetIsSearchEnabled(comboBox))
                return;

            if (comboBox.IsEditable &&
                e.Key is Key.Back or Key.Delete &&
                e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                GetOrCreateSearchState(comboBox).UserEditingEditableText = true;
                return;
            }

            if (!comboBox.IsDropDownOpen || comboBox.IsEditable)
                return;

            if (FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is not { IsVisible: true } searchBox)
                return;

            if (e.Key == Key.Up &&
                e.OriginalSource is ComboBoxItem currentItem &&
                ItemsControl.ItemsControlFromItemContainer(currentItem) == comboBox &&
                comboBox.ItemContainerGenerator.IndexFromContainer(currentItem) == 0)
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
                searchBox.CaretIndex = searchBox.Text.Length;
                e.Handled = true;
                return;
            }

            if (!ReferenceEquals(e.OriginalSource, searchBox))
            {
                if (e.Key == Key.Back)
                {
                    searchBox.Focus();
                    Keyboard.Focus(searchBox);
                    if (searchBox.SelectionLength > 0)
                    {
                        ReplaceSelectionWithText(searchBox, string.Empty);
                    }
                    else if (searchBox.CaretIndex > 0)
                    {
                        var caret = searchBox.CaretIndex;
                        searchBox.Text = searchBox.Text.Remove(caret - 1, 1);
                        searchBox.CaretIndex = caret - 1;
                    }

                    e.Handled = true;
                }
                else if (e.Key == Key.Space)
                {
                    searchBox.Focus();
                    Keyboard.Focus(searchBox);
                    ReplaceSelectionWithText(searchBox, " ");
                    e.Handled = true;
                }
            }
        }

        private static void OnComboBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox comboBox || e.Handled)
                return;

            if (e.OriginalSource is TextBox { Name: SearchTextBoxPartName } searchBox &&
                ReferenceEquals(searchBox.TemplatedParent, comboBox))
            {
                var key = e.Key == Key.System ? e.SystemKey : e.Key;

                if ((Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt && key is Key.Up or Key.Down)
                {
                    comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, false);
                    comboBox.Focus();
                    e.Handled = true;
                    return;
                }

                switch (key)
                {
                    case Key.Escape:
                    case Key.F4:
                        comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, false);
                        comboBox.Focus();
                        e.Handled = true;
                        return;

                    case Key.Down:
                        FocusFirstOrSelectedDropDownItem(comboBox);
                        e.Handled = true;
                        return;

                    case Key.Up:
                        e.Handled = true;
                        return;

                    case Key.Enter:
                        CommitSearchSelection(comboBox);
                        e.Handled = true;
                        return;

                    case Key.Left:
                    case Key.Right:
                    case Key.Home:
                    case Key.End:
                    case Key.PageUp:
                    case Key.PageDown:
                        e.Handled = true;
                        return;

                    default:
                        return;
                }
            }

            if (!comboBox.IsDropDownOpen &&
                !comboBox.IsEditable &&
                comboBox.IsEnabled &&
                e.Key is Key.Space or Key.Enter)
            {
                comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, true);
                e.Handled = true;
            }
        }

        private static void CommitSearchSelection(ComboBox comboBox)
        {
            if (comboBox.Items.Count > 0)
            {
                var hasActiveQuery = GetSearchText(comboBox).Trim().Length > 0;
                var targetItem = !hasActiveQuery && comboBox.SelectedItem is not null
                    ? comboBox.SelectedItem
                    : comboBox.Items[0]!;

                var state = GetOrCreateSearchState(comboBox);
                state.UserCommittedSelection = true;
                state.SavedSelectedItem = targetItem;
                state.HasSavedSelection = true;

                comboBox.SetCurrentValue(Selector.SelectedItemProperty, targetItem);
                comboBox.SetCurrentValue(ComboBox.IsDropDownOpenProperty, false);
                comboBox.Focus();
            }
        }

        private static void FocusFirstOrSelectedDropDownItem(ComboBox comboBox)
        {
            if (comboBox.Items.Count == 0)
                return;

            var hasActiveQuery = GetSearchText(comboBox).Trim().Length > 0;
            var targetIndex = !hasActiveQuery && comboBox.SelectedIndex >= 0 ? comboBox.SelectedIndex : 0;

            var state = GetOrCreateSearchState(comboBox);
            state.AllowItemKeyboardFocus = true;
            try
            {
                if (comboBox.ItemContainerGenerator.ContainerFromIndex(targetIndex) is ComboBoxItem container)
                {
                    container.Focus();
                    Keyboard.Focus(container);
                    return;
                }

                if (FindVisualChild<VirtualizingStackPanel>(comboBox) is { } vsp)
                    vsp.BringIndexIntoViewPublic(targetIndex);

                comboBox.UpdateLayout();
                if (comboBox.ItemContainerGenerator.ContainerFromIndex(targetIndex) is ComboBoxItem realized)
                {
                    realized.Focus();
                    Keyboard.Focus(realized);
                }
            }
            finally
            {
                state.AllowItemKeyboardFocus = false;
            }
        }

        private static void ReplaceSelectionWithText(TextBox textBox, string text)
        {
            var start = textBox.SelectionStart;
            var length = textBox.SelectionLength;
            var current = textBox.Text ?? string.Empty;

            if (length > 0 && start + length <= current.Length)
                current = current.Remove(start, length);

            start = Math.Min(start, current.Length);
            textBox.Text = current.Insert(start, text);
            textBox.CaretIndex = start + text.Length;
        }

        private static void OnComboBoxGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is not ComboBox { IsEditable: true } comboBox || !GetSelectAllOnFocus(comboBox))
                return;

            if (e.OriginalSource is TextBox { Name: EditableTextBoxPartName } editableBox &&
                ReferenceEquals(editableBox.TemplatedParent, comboBox))
            {
                editableBox.SelectAll();
            }
        }

        private static void OnComboBoxPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            var source = e.OriginalSource as DependencyObject;

            if (!comboBox.IsEditable &&
                comboBox.IsDropDownOpen &&
                GetIsSearchEnabled(comboBox) &&
                FindTemplatePart<FrameworkElement>(comboBox, SearchHeaderPartName) is { } searchHeader &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { } searchBox &&
                IsDescendantOf(source, searchHeader) &&
                !IsDescendantOf(source, searchBox) &&
                !IsDescendantOfInteractiveControl(source, searchHeader))
            {
                searchBox.Focus();
                Keyboard.Focus(searchBox);
                searchBox.CaretIndex = searchBox.Text.Length;
                e.Handled = true;
                return;
            }

            if (!comboBox.IsEditable)
                return;

            if (IsDescendantOfInteractiveControl(source, comboBox))
                return;

            if (FindTemplatePart<FrameworkElement>(comboBox, FieldRootPartName) is not { } fieldRoot ||
                !IsDescendantOf(source, fieldRoot))
            {
                return;
            }

            if (FindTemplatePart<TextBox>(comboBox, EditableTextBoxPartName) is not { } editableBox)
                return;

            if (!IsDescendantOf(source, editableBox))
            {
                editableBox.Focus();
                e.Handled = true;
                return;
            }

            if (GetSelectAllOnFocus(comboBox) && !editableBox.IsKeyboardFocusWithin)
            {
                editableBox.Focus();
                e.Handled = true;
            }
        }

        private static void UpdateHasValue(ComboBox comboBox)
        {
            var hasValue = comboBox.SelectedItem is not null ||
                           comboBox.SelectedIndex >= 0 ||
                           (comboBox.IsEditable && !string.IsNullOrEmpty(comboBox.Text));

            SetHasValue(comboBox, hasValue);
        }

        private static T? FindTemplatePart<T>(Control control, string partName) where T : class
            => control.Template?.FindName(partName, control) as T;

        private static T? FindVisualChild<T>(DependencyObject? root) where T : DependencyObject
        {
            if (root is null)
                return null;

            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T match)
                    return match;

                if (FindVisualChild<T>(child) is { } nested)
                    return nested;
            }

            return null;
        }

        private static bool IsDescendantOfInteractiveControl(DependencyObject? current, DependencyObject stopAt)
        {
            while (current is not null && !ReferenceEquals(current, stopAt))
            {
                if (current is ButtonBase or Thumb or ScrollBar)
                    return true;

                current = GetParent(current);
            }

            return false;
        }

        private static bool IsDescendantOf(DependencyObject? current, DependencyObject targetAncestor)
        {
            while (current is not null)
            {
                if (ReferenceEquals(current, targetAncestor))
                    return true;

                current = GetParent(current);
            }

            return false;
        }

        private static DependencyObject? GetParent(DependencyObject current)
            => current is Visual or Visual3D
                ? VisualTreeHelper.GetParent(current)
                : LogicalTreeHelper.GetParent(current);

        #endregion Class Event & Command Handlers

    }
}
