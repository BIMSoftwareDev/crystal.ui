using System.Collections.ObjectModel;
using Crystal.UI.Controls;

namespace Crystal.UI.Demo.Views
{
    public partial class WindowView
    {
        public WindowView()
        {
            InitializeComponent();

            var items = new ObservableCollection<INavigationItem>
            {
                new FirstLevelNavigationItem { Label = "Overview", IsSelected = true },
                new FirstLevelNavigationItem { Label = "Clashes" },
                new FirstLevelNavigationItem { Label = "Exports" },
            };
            DemoSideNavigation.Items = items;
            DemoNavigationRail.Items = items;
        }
    }
}