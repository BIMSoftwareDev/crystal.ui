using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    internal class NavigationItemKindTemplateSelector : DataTemplateSelector
    {
        public override DataTemplate? SelectTemplate(object? item, DependencyObject container)
        {
            if (container is not FrameworkElement element || item is not INavigationItem navigationItem)
                return null;

            if (navigationItem.IsSelectable)
            {
                return element.FindResource("SelectableNavigationItemTemplate") as DataTemplate;
            }
            else
            {
                return element.FindResource("NotSelectableNavigationItemTemplate") as DataTemplate;
            }
        }
    }
}