using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>Represents the method that handles routed events that carry a <c>SnackbarMessage</c>.</summary>
    public delegate void SnackbarMessageEventHandler(object sender, SnackbarMessageEventArgs e);

    /// <summary>Provides data for routed events that are raised for a snackbar message.</summary>
    public class SnackbarMessageEventArgs : RoutedEventArgs
    {
        /// <summary>Gets the snackbar message the event belongs to.</summary>
        public SnackbarMessage? Message { get; }

        /// <summary>Initializes a new instance of the <c>SnackbarMessageEventArgs</c> class with the given message and no routed event.</summary>
        public SnackbarMessageEventArgs(SnackbarMessage? message)
        {
            Message = message;
        }

        /// <summary>Initializes a new instance of the <c>SnackbarMessageEventArgs</c> class for the given routed event and message.</summary>
        public SnackbarMessageEventArgs(RoutedEvent routedEvent, SnackbarMessage? message)
            : base(routedEvent)
        {
            Message = message;
        }

        /// <summary>Initializes a new instance of the <c>SnackbarMessageEventArgs</c> class for the given routed event, source and message.</summary>
        public SnackbarMessageEventArgs(RoutedEvent routedEvent, object source, SnackbarMessage? message)
            : base(routedEvent, source)
        {
            Message = message;
        }
    }
}