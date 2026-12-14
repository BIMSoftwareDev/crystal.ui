using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public class DrawerOpenedEventArgs(Dock dock, RoutedEvent routedEvent) : RoutedEventArgs(routedEvent)
    {
        public Dock Dock => dock;
    }
}