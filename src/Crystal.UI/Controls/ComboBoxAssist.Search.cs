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

            // Если свойство изменилось программно / из ViewModel / кнопкой очистки — синхронизируем в PART_SearchTextBox.
            // Если изменение пришло из самого PART_SearchTextBox (IsSyncingSearchText == true) — НЕ трогаем TextBox и его каретку!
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

            // Если фокус уже в PART_SearchTextBox — ни в коем случае не перезаписываем CaretIndex!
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

        private static void ApplySearchFilter(ComboBox comboBox)
        {
            if (!GetAutoFilter(comboBox))
                return;

            ICollectionView view = comboBox.Items;
            if (!view.CanFilter)
                return;

            var state = GetOrCreateSearchState(comboBox);
            var query = GetSearchText(comboBox).Trim();

            var editableBox = comboBox.IsEditable
                ? FindTemplatePart<TextBox>(comboBox, EditableTextBoxPartName)
                : null;
            var savedEditableText = editableBox?.Text;
            var savedSelectionStart = editableBox?.SelectionStart ?? 0;
            var savedSelectionLength = editableBox?.SelectionLength ?? 0;

            state.IsUpdatingFilter = true;
            try
            {
                if (query.Length == 0)
                {
                    if (view.Filter is not null)
                        view.Filter = null;

                    if (!comboBox.IsEditable &&
                        !state.UserCommittedSelection &&
                        state.HasSavedSelection &&
                        comboBox.SelectedItem is null)
                    {
                        comboBox.SetCurrentValue(Selector.SelectedItemProperty, state.SavedSelectedItem);
                    }
                }
                else
                {
                    var customFilter = GetCustomFilter(comboBox);
                    var propertyPath = TextSearch.GetTextPath(comboBox);
                    if (string.IsNullOrEmpty(propertyPath))
                        propertyPath = comboBox.DisplayMemberPath;

                    view.Filter = item => MatchesSearchQuery(item, query, propertyPath, customFilter);
                }

                if (editableBox is not null && savedEditableText is not null && editableBox.Text != savedEditableText)
                {
                    comboBox.SetCurrentValue(ComboBox.TextProperty, savedEditableText);
                    editableBox.Text = savedEditableText;
                    var start = Math.Min(savedSelectionStart, savedEditableText.Length);
                    var length = Math.Min(savedSelectionLength, savedEditableText.Length - start);
                    editableBox.Select(start, length);
                }

                if (FindTemplatePart<ScrollViewer>(comboBox, PopupScrollViewerPartName) is { } scrollViewer)
                    scrollViewer.ScrollToTop();
            }
            finally
            {
                state.IsUpdatingFilter = false;
            }

            // Возвращаем фокус только если он реально потерялся из PART_SearchTextBox
            if (comboBox.IsDropDownOpen &&
                !comboBox.IsEditable &&
                FindTemplatePart<TextBox>(comboBox, SearchTextBoxPartName) is { IsVisible: true, IsKeyboardFocusWithin: false } lostFocusBox)
            {
                lostFocusBox.Focus();
                Keyboard.Focus(lostFocusBox);
            }
        }

        private static void ClearItemsFilter(ComboBox comboBox)
        {
            ICollectionView view = comboBox.Items;
            if (view.CanFilter && view.Filter is not null)
                view.Filter = null;
        }

        private static bool MatchesSearchQuery(
            object? item,
            string query,
            string? propertyPath,
            Func<object, string, bool>? customFilter)
        {
            if (item is null)
                return false;

            if (customFilter is not null)
                return customFilter(item, query);

            var candidate = ExtractItemText(item, propertyPath);
            return !string.IsNullOrEmpty(candidate) &&
                   candidate!.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private static string? ExtractItemText(object item, string? propertyPath)
        {
            if (item is string str)
                return str;

            if (item is ComboBoxItem comboBoxItem)
            {
                var attachedText = TextSearch.GetText(comboBoxItem);
                if (!string.IsNullOrEmpty(attachedText))
                    return attachedText;

                if (comboBoxItem.Content is string contentStr)
                    return contentStr;

                if (comboBoxItem.Content is DependencyObject contentDo && ExtractFirstTextBlockText(contentDo) is { Length: > 0 } tbText)
                    return tbText;

                return comboBoxItem.Content?.ToString();
            }

            if (item is XmlNode xmlNode)
            {
                if (!string.IsNullOrEmpty(propertyPath))
                {
                    var attrName = propertyPath!.TrimStart('@');
                    if (xmlNode.Attributes?[attrName] is { } attr)
                        return attr.Value;
                }

                return xmlNode.InnerText;
            }

            if (item is DependencyObject dependencyObject)
            {
                var attachedText = TextSearch.GetText(dependencyObject);
                if (!string.IsNullOrEmpty(attachedText))
                    return attachedText;
            }

            if (!string.IsNullOrEmpty(propertyPath))
            {
                var accessor = PropertyAccessorCache.GetOrAdd(
                    (item.GetType(), propertyPath!),
                    static key => BuildFastPropertyGetter(key.OwnerType, key.PropertyPath));

                if (accessor is not null)
                    return accessor(item)?.ToString();
            }

            return item.ToString();
        }

        private static string? ExtractFirstTextBlockText(DependencyObject root)
        {
            if (root is TextBlock tb)
                return tb.Text;

            foreach (var child in LogicalTreeHelper.GetChildren(root))
            {
                if (child is DependencyObject childDo && ExtractFirstTextBlockText(childDo) is { Length: > 0 } found)
                    return found;
            }

            return null;
        }

        private static Func<object, object?>? BuildFastPropertyGetter(Type ownerType, string propertyPath)
        {
            try
            {
                var param = Expression.Parameter(typeof(object), "target");
                Expression current = Expression.Convert(param, ownerType);

                foreach (var segment in propertyPath.Split('.'))
                {
                    if (string.IsNullOrEmpty(segment))
                        return null;

                    PropertyInfo? prop = current.Type.GetProperty(
                        segment,
                        BindingFlags.Instance | BindingFlags.Public);

                    if (prop is null || !prop.CanRead)
                        return null;

                    current = Expression.Property(current, prop);
                }

                Expression boxed = current.Type.IsValueType
                    ? Expression.Convert(current, typeof(object))
                    : current;

                return Expression.Lambda<Func<object, object?>>(boxed, param).Compile();
            }
            catch
            {
                return null;
            }
        }

        private static SearchSessionState GetOrCreateSearchState(ComboBox comboBox)
        {
            if (comboBox.GetValue(SearchSessionStateProperty) is not SearchSessionState state)
            {
                state = new SearchSessionState();
                comboBox.SetValue(SearchSessionStateProperty, state);
            }

            return state;
        }

        #endregion Search & Filtering Logic

    }
}
