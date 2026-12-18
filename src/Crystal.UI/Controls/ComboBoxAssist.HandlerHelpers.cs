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
    /// Attached properties and helpers that extend a <c>ComboBox</c> with search, placeholders and custom chrome.
    /// </summary>
    public static partial class ComboBoxAssist
    {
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
    }
}
