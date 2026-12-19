using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;


namespace Crystal.UI.Controls
{
    /// <summary>TabAssist part that runs the tab close pipeline: the closing event, the close command and the automatic removal.</summary>
    public static partial class TabAssist
    {
        #region Close Execution Pipeline, Validation & Middle-Click

        internal static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        internal static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        private static void OnCloseTabCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is not TabItem { IsEnabled: true } tabItem || !TabItemAssist.GetIsClosable(tabItem))
            {
                e.CanExecute = false;
                return;
            }

            var parentTabControl = ItemsControl.ItemsControlFromItemContainer(tabItem) as TabControl;
            var dataItem = ResolveDataItem(parentTabControl, tabItem);
            var (command, parameter) = ResolveCloseCommand(parentTabControl, tabItem, dataItem);

            e.CanExecute = command is null || command.CanExecute(parameter);
        }

        private static void OnCloseTabCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is TabItem tabItem)
                RequestCloseTab(tabItem);
        }

        /// <summary>
        /// Requests closing of the tab: raises the closing event and, unless a handler cancels it, runs the close command
        /// or removes the tab when automatic removal is enabled. Returns whether the tab was closed.
        /// </summary>
        /// <param name="tabItem">The tab item to close.</param>
        public static bool RequestCloseTab(TabItem tabItem)
        {
            if (tabItem is null || !tabItem.IsEnabled || !TabItemAssist.GetIsClosable(tabItem))
                return false;

            var parentTabControl = ItemsControl.ItemsControlFromItemContainer(tabItem) as TabControl;
            var dataItem = ResolveDataItem(parentTabControl, tabItem);

            var closingArgs = new TabItemClosingEventArgs(
                TabItemClosingEvent,
                (object?)parentTabControl ?? tabItem,
                tabItem,
                dataItem);
            tabItem.RaiseEvent(closingArgs);

            if (closingArgs.Cancel)
                return false;

            var (command, parameter) = ResolveCloseCommand(parentTabControl, tabItem, dataItem);
            if (command is not null)
            {
                if (!command.CanExecute(parameter))
                    return false;

                command.Execute(parameter);
            }
            else if (parentTabControl is not null && GetAutoRemoveOnClose(parentTabControl))
            {
                RemoveTabFromControl(parentTabControl, tabItem, dataItem);
            }

            var closedArgs = new TabItemClosedEventArgs(
                TabItemClosedEvent,
                (object?)parentTabControl ?? tabItem,
                tabItem,
                dataItem);
            ((UIElement?)parentTabControl ?? tabItem).RaiseEvent(closedArgs);
            return true;
        }

        private static void RemoveTabFromControl(TabControl tabControl, TabItem closingTabItem, object? dataItem)
        {
            if (dataItem is null)
                return;

            if (closingTabItem.IsSelected && tabControl.Items.Count > 1)
                SelectAdjacentEnabledTab(tabControl, dataItem);

            if (tabControl.ItemsSource is null)
            {
                if (tabControl.Items.Contains(dataItem))
                    tabControl.Items.Remove(dataItem);
            }
            else if (tabControl.ItemsSource is IList { IsReadOnly: false, IsFixedSize: false } list && list.Contains(dataItem))
            {
                list.Remove(dataItem);
            }
        }

        private static void SelectAdjacentEnabledTab(TabControl tabControl, object closingDataItem)
        {
            var closingIndex = tabControl.Items.IndexOf(closingDataItem);
            if (closingIndex < 0)
                return;

            for (var i = closingIndex + 1; i < tabControl.Items.Count; i++)
            {
                if (IsTabIndexSelectable(tabControl, i))
                {
                    tabControl.SetCurrentValue(Selector.SelectedIndexProperty, i);
                    return;
                }
            }

            for (var i = closingIndex - 1; i >= 0; i--)
            {
                if (IsTabIndexSelectable(tabControl, i))
                {
                    tabControl.SetCurrentValue(Selector.SelectedIndexProperty, i);
                    return;
                }
            }
        }

        private static bool IsTabIndexSelectable(TabControl tabControl, int index)
        {
            var container = tabControl.ItemContainerGenerator.ContainerFromIndex(index) as UIElement
                            ?? tabControl.Items[index] as UIElement;
            return container is null || (container.IsEnabled && container.Visibility == Visibility.Visible);
        }

        private static object? ResolveDataItem(TabControl? tabControl, TabItem tabItem)
        {
            if (tabControl is null)
                return tabItem;

            var item = tabControl.ItemContainerGenerator.ItemFromContainer(tabItem);
            return item == DependencyProperty.UnsetValue ? tabItem : item;
        }

        private static (ICommand? Command, object? Parameter) ResolveCloseCommand(
            TabControl? tabControl,
            TabItem tabItem,
            object? dataItem)
        {
            var itemCommand = TabItemAssist.GetCloseCommand(tabItem);
            if (itemCommand is not null)
                return (itemCommand, TabItemAssist.GetCloseCommandParameter(tabItem) ?? dataItem);

            if (tabControl is not null)
            {
                var controlCommand = GetCloseCommand(tabControl);
                if (controlCommand is not null)
                    return (controlCommand, dataItem);
            }

            return (null, dataItem);
        }

        private static void OnTabItemMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Middle ||
                sender is not TabItem { IsEnabled: true } tabItem ||
                !TabItemAssist.GetIsClosable(tabItem))
            {
                return;
            }

            var parentTabControl = ItemsControl.ItemsControlFromItemContainer(tabItem) as TabControl;
            if (parentTabControl is not null && !GetCloseOnMiddleClick(parentTabControl))
                return;

            if (!IsWithinTabHeader(tabItem, e.OriginalSource as DependencyObject))
                return;

            _middlePressedTab.SetTarget(tabItem);
            e.Handled = true;
        }

        private static void OnTabItemMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Middle || sender is not TabItem tabItem)
                return;

            _middlePressedTab.TryGetTarget(out var pressedTab);
            _middlePressedTab.SetTarget(null);

            if (!ReferenceEquals(pressedTab, tabItem) || !IsWithinTabHeader(tabItem, e.OriginalSource as DependencyObject))
                return;

            if (RequestCloseTab(tabItem))
                e.Handled = true;
        }

        private static bool IsWithinTabHeader(TabItem tabItem, DependencyObject? source)
        {
            if (source is null)
                return false;

            var headerRoot = tabItem.Template?.FindName(HeaderRootPartName, tabItem) as DependencyObject;
            var stopAt = headerRoot ?? tabItem;

            var current = source;
            while (current is not null)
            {
                if (ReferenceEquals(current, stopAt))
                    return true;

                if (headerRoot is not null && ReferenceEquals(current, tabItem))
                    return false;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        #endregion Close Execution Pipeline, Validation & Middle-Click

    }
}
