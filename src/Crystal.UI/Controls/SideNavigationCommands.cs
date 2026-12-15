using System.Windows.Input;

namespace Crystal.UI.Controls
{
    public class SideNavigationCommands
    {
        private SideNavigationCommands()
        { }

        public static readonly RoutedCommand SelectNavigationItemCommand = new();
    }
}