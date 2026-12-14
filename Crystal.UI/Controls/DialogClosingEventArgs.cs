using System.Windows;

namespace Crystal.UI.Controls
{
    public class DialogClosingEventArgs(DialogSession session, RoutedEvent routedEvent, object? source = null) : RoutedEventArgs(routedEvent, source)
    {
        public bool IsCancelled { get; private set; }
        public DialogSession Session { get; } = session ?? throw new ArgumentNullException(nameof(session));
        public object? Parameter => Session.CloseParameter;

        public void Cancel() => IsCancelled = true;
    }
}