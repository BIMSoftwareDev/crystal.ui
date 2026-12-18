using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Arguments of the event raised when a dialog has opened.
    /// </summary>
    public class DialogOpenedEventArgs(DialogSession session, RoutedEvent routedEvent, object? source = null) : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>
        /// Session of the dialog that opened.
        /// </summary>
        public DialogSession Session { get; } = session ?? throw new ArgumentNullException(nameof(session));
    }
}