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
    /// <summary>Attached properties, commands and events for the ComboBox drop-down: the search box that filters the items as the user types.</summary>
    public static partial class ComboBoxAssist
    {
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

            // Typed-to-zero (round-14 F14-CMP-09): the template flips PART_EmptyState visible
            // on HasItems=False, but no path cycled its live text when typing filtered the
            // view to zero — announce it here, the same transition the template uses.
            if (!comboBox.HasItems)
            {
                AnnounceNotFound(comboBox);
            }

            // Restore focus only if it was actually lost from PART_SearchTextBox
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
                var cacheKey = (OwnerType: item.GetType(), PropertyPath: propertyPath!);
                if (!PropertyAccessorCache.TryGetValue(cacheKey, out var accessor))
                {
                    accessor = BuildFastPropertyGetter(cacheKey.OwnerType, cacheKey.PropertyPath);
                    if (accessor is not null)
                    {
                        // Bounded, nulls never cached (round-15 F15-ARCH-07): a miss is
                        // rebuilt next time instead of pinning a null forever, and past
                        // the cap one arbitrary entry is evicted.
                        if (PropertyAccessorCache.Count >= MaxPropertyAccessors)
                        {
                            foreach (var stale in PropertyAccessorCache.Keys)
                            {
                                PropertyAccessorCache.TryRemove(stale, out _);
                                break;
                            }
                        }

                        PropertyAccessorCache.TryAdd(cacheKey, accessor);
                    }
                }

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
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                // A bad property path disables filtering for this combo only (round-7 F7-ARCH-09).
                _ = ex;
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
    }
}
