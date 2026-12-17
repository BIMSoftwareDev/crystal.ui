using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class Snackbar : Control
    {
        #region Message & MessageQueue

        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(SnackbarMessage),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public SnackbarMessage? Message
        {
            get => (SnackbarMessage?)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        public static readonly DependencyProperty MessageQueueProperty =
            DependencyProperty.Register(
                nameof(MessageQueue),
                typeof(SnackbarMessageQueue),
                typeof(Snackbar),
                new PropertyMetadata(null, OnMessageQueueChanged),
                ValidateMessageQueueValue);

        public SnackbarMessageQueue? MessageQueue
        {
            get => (SnackbarMessageQueue?)GetValue(MessageQueueProperty);
            set => SetValue(MessageQueueProperty, value);
        }

        private static bool ValidateMessageQueueValue(object? value)
        {
            return value is null ||
                   (value is SnackbarMessageQueue queue && queue.Dispatcher == Dispatcher.CurrentDispatcher);
        }

        private static void OnMessageQueueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var snackbar = (Snackbar)d;
            snackbar.DetachFromQueue();

            if (snackbar.IsLoaded && e.NewValue is SnackbarMessageQueue queue)
            {
                snackbar.AttachToQueue(queue);
            }
        }

        #endregion Message & MessageQueue
        #region IsActive & Events

        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(
                nameof(IsActive),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false, OnIsActivePropertyChanged));

        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }

        public static readonly RoutedEvent IsActiveChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(IsActiveChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<bool>),
                typeof(Snackbar));

        public event RoutedPropertyChangedEventHandler<bool> IsActiveChanged
        {
            add => AddHandler(IsActiveChangedEvent, value);
            remove => RemoveHandler(IsActiveChangedEvent, value);
        }

        public static readonly RoutedEvent DeactivateStoryboardCompletedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DeactivateStoryboardCompleted),
                RoutingStrategy.Bubble,
                typeof(SnackbarMessageEventHandler),
                typeof(Snackbar));

        public event SnackbarMessageEventHandler DeactivateStoryboardCompleted
        {
            add => AddHandler(DeactivateStoryboardCompletedEvent, value);
            remove => RemoveHandler(DeactivateStoryboardCompletedEvent, value);
        }

        #endregion IsActive & Events
    }
}
