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
    /// <summary>
    /// Toast notification surface: the message it shows, the queue it takes messages from and the active state driven by that queue.
    /// </summary>
    public partial class Snackbar : Control
    {
        #region Message & MessageQueue

        /// <summary>
        /// Identifies the <c>Message</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(SnackbarMessage),
                typeof(Snackbar),
                new PropertyMetadata(null));

        /// <summary>
        /// Message currently shown by the notification.
        /// </summary>
        public SnackbarMessage? Message
        {
            get => (SnackbarMessage?)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        /// <summary>
        /// Identifies the <c>MessageQueue</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MessageQueueProperty =
            DependencyProperty.Register(
                nameof(MessageQueue),
                typeof(SnackbarMessageQueue),
                typeof(Snackbar),
                new PropertyMetadata(null, OnMessageQueueChanged),
                ValidateMessageQueueValue);

        /// <summary>
        /// Queue the notification takes its messages from; the control subscribes to it while the property is set.
        /// </summary>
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

        /// <summary>
        /// Identifies the <c>IsActive</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(
                nameof(IsActive),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false, OnIsActivePropertyChanged));

        /// <summary>
        /// Whether the notification is currently shown; driven by the queue as it moves between messages.
        /// </summary>
        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsActiveChanged</c> routed event.
        /// </summary>
        public static readonly RoutedEvent IsActiveChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(IsActiveChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<bool>),
                typeof(Snackbar));

        /// <summary>
        /// Occurs when <c>IsActive</c> changes, that is when the notification appears or disappears.
        /// </summary>
        public event RoutedPropertyChangedEventHandler<bool> IsActiveChanged
        {
            add => AddHandler(IsActiveChangedEvent, value);
            remove => RemoveHandler(IsActiveChangedEvent, value);
        }

        /// <summary>
        /// Identifies the <c>DeactivateStoryboardCompleted</c> routed event.
        /// </summary>
        public static readonly RoutedEvent DeactivateStoryboardCompletedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DeactivateStoryboardCompleted),
                RoutingStrategy.Bubble,
                typeof(SnackbarMessageEventHandler),
                typeof(Snackbar));

        /// <summary>
        /// Occurs when the hide animation of the notification has finished.
        /// </summary>
        public event SnackbarMessageEventHandler DeactivateStoryboardCompleted
        {
            add => AddHandler(DeactivateStoryboardCompletedEvent, value);
            remove => RemoveHandler(DeactivateStoryboardCompletedEvent, value);
        }

        #endregion IsActive & Events
    }
}
