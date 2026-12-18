using System.Collections;

namespace Crystal.UI.Controls
{
    public class NavigationRail : SideNavigation
    {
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