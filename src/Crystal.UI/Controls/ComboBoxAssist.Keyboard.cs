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
    /// Attached properties and behaviors of a <c>ComboBox</c>: field sizes, validation states, the placeholder hint,
    /// search inside the drop-down, the clear commands and smart popup placement.
    /// </summary>
    public static partial class ComboBoxAssist
    {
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
    }
}
