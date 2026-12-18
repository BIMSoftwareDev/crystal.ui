using System.Windows.Input;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Routed commands of a <c>SideNavigation</c>.
    /// </summary>
    public class SideNavigationCommands
    {
        private SideNavigationCommands()
        { }

        /// <summary>
        /// Command that selects the navigation item it is invoked on.
        /// </summary>
        public static readonly RoutedCommand SelectNavigationItemCommand = new();
    }
}