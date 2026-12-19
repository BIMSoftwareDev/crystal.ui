using System.Collections;

namespace Crystal.UI.Controls
{
    /// <summary>Vertical navigation rail: a narrow <c>SideNavigation</c> whose items are <c>FirstLevelNavigationItem</c> entries shown as icons.</summary>
    public class NavigationRail : SideNavigation
    {
        /// <summary>
        /// Fills the items control with the given first level navigation items and restores the selection,
        /// throwing a <c>NotSupportedException</c> for any other item type.
        /// </summary>
        /// <param name="values">The first level navigation items to fill the control with.</param>
        protected override void InitItems(IList? values)
        {
            if (NavigationItemsControl == null)
                return;

            var navigationItems = new List<FirstLevelNavigationItem>();

            if (values != null)
            {
                foreach (var item in values)
                {
                    if (item is FirstLevelNavigationItem navigationItem)
                    {
                        navigationItems.Add(navigationItem);
                    }
                    else
                    {
                        throw new NotSupportedException($"Not supported item type {item?.GetType().FullName ?? "null"}");
                    }
                }
            }

            NavigationItemsControl.ItemsSource = navigationItems;

            var selectedItem = navigationItems.FirstOrDefault(item => item.IsSelected);
            if (selectedItem != null)
            {
                if (SelectedItem != selectedItem)
                {
                    SelectedItem = selectedItem;
                }
            }
            else
            {
                SelectedItem = null;
            }
        }
    }
}