using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Event data of the opened event of the <c>DrawerHost</c>, carrying the side of the opened drawer.</summary>
    public class DrawerOpenedEventArgs(Dock dock, RoutedEvent routedEvent) : RoutedEventArgs(routedEvent)
    {
        /// <summary>Side of the <c>DrawerHost</c> the opened drawer is docked to.</summary>
        public Dock Dock => dock;
    }
}