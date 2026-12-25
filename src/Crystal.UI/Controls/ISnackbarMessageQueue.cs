namespace Crystal.UI.Controls
{
    /// <summary>Queue of toast notifications that a <c>Snackbar</c> shows one message after another.</summary>
    public interface ISnackbarMessageQueue : IDisposable
    {
        /// <summary>Messages in the queue, starting with the one currently on screen.</summary>
        IReadOnlyList<SnackbarMessageQueueItem> QueuedMessages { get; }

        /// <summary>Whether a message equal to one already queued is dropped instead of shown again.</summary>
        bool DiscardDuplicates { get; set; }

        /// <summary>Adds a message with the given content and kind to the end of the queue, optionally configuring its options.</summary>
        void Enqueue(object content, SnackbarKind kind = SnackbarKind.Default, Action<SnackbarOptions>? configure = null);

        /// <summary>Adds an already prepared item to the end of the queue.</summary>
        void Enqueue(SnackbarMessageQueueItem item);

        /// <summary>Hides the message on screen and continues with the next one in the queue.</summary>
        void DismissCurrent();

        /// <summary>Removes every queued message and hides the one on screen.</summary>
        void Clear();

        /// <summary>Pauses the queue until the returned scope is disposed; nested pauses are counted.</summary>
        IDisposable PauseScope();
    }
}