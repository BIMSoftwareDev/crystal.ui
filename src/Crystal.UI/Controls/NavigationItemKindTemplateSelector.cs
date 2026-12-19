using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    internal class NavigationItemKindTemplateSelector : DataTemplateSelector
    {
        /// <summary>Returns the selectable or the non selectable template of a navigation item depending on whether the item can be selected.</summary>
        /// <param name="item">The navigation item to choose a template for.</param>
        /// <param name="container">The element that chooses the template.</param>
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