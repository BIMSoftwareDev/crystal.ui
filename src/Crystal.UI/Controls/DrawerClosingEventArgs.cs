using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public class DrawerClosingEventArgs(Dock dock, RoutedEvent routedEvent) : RoutedEventArgs(routedEvent)
    {
        public bool IsCancelled { get; private set; }
        public Dock Dock { get; } = dock;

        public void Cancel() => IsCancelled = true;
    }
}