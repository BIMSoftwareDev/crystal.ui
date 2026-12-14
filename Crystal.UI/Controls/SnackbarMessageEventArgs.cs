using System.Windows;

namespace Crystal.UI.Controls
{
    public delegate void SnackbarMessageEventHandler(object sender, SnackbarMessageEventArgs e);

    public class SnackbarMessageEventArgs : RoutedEventArgs
    {
        public SnackbarMessage? Message { get; }

        public SnackbarMessageEventArgs(SnackbarMessage? message)
        {
            Message = message;
        }

        public SnackbarMessageEventArgs(RoutedEvent routedEvent, SnackbarMessage? message)
            : base(routedEvent)
        {
            Message = message;
        }

        public SnackbarMessageEventArgs(RoutedEvent routedEvent, object source, SnackbarMessage? message)
            : base(routedEvent, source)
        {
            Message = message;
        }
    }
}