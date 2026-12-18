using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Provides data for the event raised while a drawer is closing, which a handler can cancel.</summary>
    public class DrawerClosingEventArgs(Dock dock, RoutedEvent routedEvent) : RoutedEventArgs(routedEvent)
    {
        /// <summary>Gets a value indicating whether the closing of the drawer has been cancelled.</summary>
        public bool IsCancelled { get; private set; }
        /// <summary>Gets the side of the host the drawer is docked to.</summary>
        public Dock Dock { get; } = dock;

        /// <summary>Cancels the closing of the drawer so that it stays open.</summary>
        public void Cancel() => IsCancelled = true;
    }
}