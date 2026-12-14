namespace Crystal.UI.Controls
{
    public interface ISnackbarMessageQueue : IDisposable
    {
        IReadOnlyList<SnackbarMessageQueueItem> QueuedMessages { get; }

        bool DiscardDuplicates { get; set; }

        void Enqueue(object content, SnackbarKind kind = SnackbarKind.Default, Action<SnackbarOptions>? configure = null);

        void Enqueue(SnackbarMessageQueueItem item);

        void DismissCurrent();

        void Clear();
    }
}