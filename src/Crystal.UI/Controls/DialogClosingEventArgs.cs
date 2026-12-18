using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Event data of the dialog closing event: carries the dialog session and lets a handler cancel the close.
    /// </summary>
    public class DialogClosingEventArgs(DialogSession session, RoutedEvent routedEvent, object? source = null) : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>Gets whether a handler has cancelled the close of the dialog.</summary>
        public bool IsCancelled { get; private set; }
        /// <summary>Gets the session of the dialog that is being closed.</summary>
        public DialogSession Session { get; } = session ?? throw new ArgumentNullException(nameof(session));
        /// <summary>Gets the close parameter the dialog was closed with.</summary>
        public object? Parameter => Session.CloseParameter;

        /// <summary>Cancels the close of the dialog; the dialog stays open.</summary>
        public void Cancel() => IsCancelled = true;
    }
}