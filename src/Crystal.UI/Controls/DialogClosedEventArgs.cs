using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Arguments of the event raised when a dialog has closed.
    /// </summary>
    public class DialogClosedEventArgs(DialogSession session, RoutedEvent routedEvent, object? source = null) : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>
        /// Session of the dialog that closed.
        /// </summary>
        public DialogSession Session { get; } = session ?? throw new ArgumentNullException(nameof(session));
        /// <summary>
        /// Parameter the dialog was closed with, as stored in the session.
        /// </summary>
        public object? Parameter => Session.CloseParameter;
    }
}