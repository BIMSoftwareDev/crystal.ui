using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public class DrawerClosedEventArgs(Dock dock, RoutedEvent routedEvent) : RoutedEventArgs(routedEvent)
    {
        public Dock Dock { get; } = dock;
    }
}