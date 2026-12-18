using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Event data of the drawer closed event: carries the dock side the close came from.
    /// </summary>
    public class DrawerClosedEventArgs(Dock dock, RoutedEvent routedEvent) : RoutedEventArgs(routedEvent)
    {
        /// <summary>Gets the side of the host the drawer was shown on.</summary>
        public Dock Dock { get; } = dock;
    }
}