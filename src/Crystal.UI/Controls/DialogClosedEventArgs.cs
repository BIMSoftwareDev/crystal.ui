using System.Windows;

namespace Crystal.UI.Controls
{
    public class DialogClosedEventArgs(DialogSession session, RoutedEvent routedEvent, object? source = null) : RoutedEventArgs(routedEvent, source)
    {
        public DialogSession Session { get; } = session ?? throw new ArgumentNullException(nameof(session));
        public object? Parameter => Session.CloseParameter;
    }
}