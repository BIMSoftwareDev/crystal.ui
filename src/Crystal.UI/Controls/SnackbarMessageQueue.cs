using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Queue of toast messages shown one after another in the snackbars paired with it; supports pausing while the
    /// pointer is over a message, dropping duplicates and promoting urgent messages to the front.
    /// </summary>
    public sealed partial class SnackbarMessageQueue : ISnackbarMessageQueue
    {
        private static readonly TimeSpan _defaultDuration = TimeSpan.FromSeconds(3.5);
        private static readonly TimeSpan _timerTickInterval = TimeSpan.FromMilliseconds(50);
        private static readonly TimeSpan _postHoverMinRemaining = TimeSpan.FromSeconds(1.0);

        private readonly Dispatcher _dispatcher;
        private readonly TimeSpan _messageDuration;
        private readonly object _syncRoot = new();
        private readonly LinkedList<SnackbarMessageQueueItem> _messages = [];
        private readonly HashSet<Snackbar> _pairedSnackbars = [];

        private Snackbar? _activeSnackbar;
        private TaskCompletionSource<bool>? _currentDismissSignal;
        private TaskCompletionSource<bool>? _snackbarAvailableSignal;
        private bool _isProcessing;
        private int _pauseCounter;
        private TaskCompletionSource<bool>? _pauseReleasedSignal;
        private volatile bool _isDisposed;

        /// <summary>Initializes a new instance of the <c>SnackbarMessageQueue</c> class with the default message duration of 3.5 seconds.</summary>
        public SnackbarMessageQueue() : this(_defaultDuration)
        { }

        /// <summary>Initializes a new instance of the <c>SnackbarMessageQueue</c> class with the given message duration, using the dispatcher of the current thread.</summary>
        /// <param name="messageDuration">How long a message stays visible.</param>
        public SnackbarMessageQueue(TimeSpan messageDuration)
            : this(
                messageDuration,
                Dispatcher.FromThread(Thread.CurrentThread)
                ?? Application.Current?.Dispatcher
                ?? throw new InvalidOperationException("SnackbarMessageQueue must be created on a thread with a WPF Dispatcher or when Application.Current is available."))
        {
        }

        /// <summary>Initializes a new instance of the <c>SnackbarMessageQueue</c> class with the given message duration, using the given dispatcher.</summary>
        /// <param name="messageDuration">How long a message stays visible.</param>
        /// <param name="dispatcher">The dispatcher the queue posts its work to.</param>
        public SnackbarMessageQueue(TimeSpan messageDuration, Dispatcher dispatcher)
        {
            if (messageDuration <= TimeSpan.Zero && messageDuration != Timeout.InfiniteTimeSpan)
                throw new ArgumentOutOfRangeException(nameof(messageDuration), "Default message duration must be positive or Timeout.InfiniteTimeSpan.");

            _messageDuration = messageDuration;
            _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        }

        internal Dispatcher Dispatcher => _dispatcher;

        /// <summary>Gets or sets whether a message equal to one already queued is dropped. The default is <c>true</c>.</summary>
        public bool DiscardDuplicates { get; set; } = true;

        /// <summary>Gets a snapshot of the messages that wait in the queue.</summary>
        public IReadOnlyList<SnackbarMessageQueueItem> QueuedMessages
        {
            get
            {
                lock (_syncRoot)
                {
                    return _messages.ToList();
                }
            }
        }

        internal bool IsShowingOn(Snackbar snackbar) => ReferenceEquals(_activeSnackbar, snackbar);

        internal Action Pair(Snackbar snackbar)
        {
            if (snackbar is null)
                throw new ArgumentNullException(nameof(snackbar));

            _dispatcher.VerifyAccess();
            _pairedSnackbars.Add(snackbar);
            NotifySnackbarStateChanged();

            return () =>
            {
                if (_dispatcher.CheckAccess())
                    _pairedSnackbars.Remove(snackbar);
                else
                    _dispatcher.BeginInvoke(new Action(() => _pairedSnackbars.Remove(snackbar)));
            };
        }

        internal void NotifySnackbarStateChanged()
        {
            _snackbarAvailableSignal?.TrySetResult(true);
            ScheduleProcessing();
        }

        /// <summary>Pauses the queue until the returned scope is disposed; nested pauses are counted.</summary>
        public IDisposable PauseScope()
        {
            // Check-and-increment under _syncRoot (round-14 F14-CMP-08): a PauseScope taken
            // concurrently with Dispose either increments before the disposed flag is set
            // (and Dispose then signals the pause wait) or observes the flag and returns a
            // do-nothing scope — it can never park the loop on a signal nobody will set.
            lock (_syncRoot)
            {
                if (_isDisposed)
                    return EmptyDisposable.Instance;

                Interlocked.Increment(ref _pauseCounter);
                return new PauseToken(this);
            }
        }

        private void ReleasePause()
        {
            if (Interlocked.Decrement(ref _pauseCounter) > 0)
                return;

            Interlocked.Exchange(ref _pauseCounter, 0);

            TaskCompletionSource<bool>? released;
            lock (_syncRoot)
            {
                released = _pauseReleasedSignal;
                _pauseReleasedSignal = null;
            }

            released?.TrySetResult(true);
        }

        /// <summary>Adds a message with the given content and kind; the optional callback adjusts the options before the message is queued.</summary>
        /// <param name="content">The content shown by the message.</param>
        /// <param name="kind">The kind of the message, which selects its appearance.</param>
        /// <param name="configure">A callback that adjusts the message options before it is queued; may be <c>null</c>.</param>
        public void Enqueue(object content, SnackbarKind kind = SnackbarKind.Default, Action<SnackbarOptions>? configure = null)
        {
            if (content is null)
                throw new ArgumentNullException(nameof(content));

            if (_isDisposed)
                return;

            var options = new SnackbarOptions(kind);
            configure?.Invoke(options);

            var duration = options.Duration ?? _messageDuration;
            var item = new SnackbarMessageQueueItem(
                content: content,
                duration: duration,
                kind: options.Kind,
                title: options.Title,
                actionContent: options.ActionContent,
                actionHandler: options.ActionHandler,
                actionArgument: options.ActionArgument,
                isPromoted: options.Promote,
                alwaysShow: options.AlwaysShow,
                appearance: options.Appearance,
                placement: options.Placement,
                slideDirection: options.SlideDirection,
                actionPlacement: options.ActionPlacement,
                isClosable: options.IsClosable,
                showIcon: options.ShowIcon,
                iconKind: options.IconKind,
                fadeBackground: options.FadeBackground);

            Enqueue(item);
        }

        /// <summary>
        /// Adds a prepared queue item: a promoted item is placed before the first item that is not promoted,
        /// and a duplicate is dropped when <c>DiscardDuplicates</c> is set.
        /// </summary>
        /// <param name="item">The prepared item to add to the queue.</param>
        public void Enqueue(SnackbarMessageQueueItem item)
        {
            if (item is null)
                throw new ArgumentNullException(nameof(item));

            if (_isDisposed)
                return;

            lock (_syncRoot)
            {
                var node = _messages.First;
                var inserted = false;

                while (node is not null)
                {
                    if (DiscardDuplicates && item.IsDuplicate(node.Value))
                        return;

                    if (item.IsPromoted && !node.Value.IsPromoted)
                    {
                        _messages.AddBefore(node, item);
                        inserted = true;
                        break;
                    }

                    node = node.Next;
                }

                if (!inserted)
                    _messages.AddLast(item);
            }

            ScheduleProcessing();
        }

        /// <summary>Closes the message that is currently shown.</summary>
        public void DismissCurrent()
        {
            TaskCompletionSource<bool>? signal;
            lock (_syncRoot)
            {
                signal = _currentDismissSignal;
            }

            signal?.TrySetResult(true);
        }

        /// <summary>Removes every queued message and closes the message that is currently shown.</summary>
        public void Clear()
        {
            TaskCompletionSource<bool>? signal;
            lock (_syncRoot)
            {
                _messages.Clear();
                signal = _currentDismissSignal;
            }

            signal?.TrySetResult(true);
        }

        private static void InvokeActionCallback(SnackbarMessageQueueItem item)
        {
            try
            {
                item.ActionHandler?.Invoke(item.ActionArgument);
            }
            catch (Exception ex)
            {
                // Logged, not rethrown: the caller signals dismiss in its finally, so a faulty
                // user callback strands nothing (round-7 F7-ARCH-03).
                Trace.TraceError($"Error during Snackbar action callback: {ex}");
            }
        }

        /// <summary>Stops the loop: closes the current message and ignores further messages.</summary>
        public void Dispose()
        {
            TaskCompletionSource<bool>? pauseSignal;
            lock (_syncRoot)
            {
                if (_isDisposed)
                    return;

                _isDisposed = true;
                pauseSignal = _pauseReleasedSignal;
                _pauseReleasedSignal = null;
            }

            _snackbarAvailableSignal?.TrySetResult(false);
            // Wake a loop parked in WaitWhilePausedAsync (round-14 F14-CMP-08): it re-checks
            // _isDisposed after the wait and exits instead of stranding the loop task.
            pauseSignal?.TrySetResult(true);
            Clear();
        }

        private sealed class PauseToken(SnackbarMessageQueue owner) : IDisposable
        {
            private SnackbarMessageQueue? _owner = owner;

            /// <summary>Releases the pause that this scope took.</summary>
            public void Dispose()
            {
                Interlocked.Exchange(ref _owner, null)?.ReleasePause();
            }
        }

        private sealed class EmptyDisposable : IDisposable
        {
            /// <summary>Shared do-nothing disposable returned when the queue is already disposed.</summary>
            public static readonly EmptyDisposable Instance = new();

            /// <summary>Does nothing.</summary>
            public void Dispose()
            { }
        }
    }
}