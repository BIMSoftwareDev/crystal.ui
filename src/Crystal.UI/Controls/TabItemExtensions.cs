using System.Windows.Controls;
using System.Windows.Input;

namespace Crystal.UI.Controls
{
    internal static class TabItemExtensions
    {
        internal static bool SetFocus(this TabItem? tabItem)
        {
            if (tabItem is null || !tabItem.IsEnabled || !tabItem.IsVisible)
                return false;

            if (tabItem.Focusable && tabItem.Focus())
                return true;

            return tabItem.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
        }
    }
}