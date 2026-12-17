using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class SnackbarMessageQueue : ISnackbarMessageQueue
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
        private volatile bool _isDisposed;

        public SnackbarMessageQueue() : this(_defaultDuration)
        { }

        public SnackbarMessageQueue(TimeSpan messageDuration)
            : this(
                messageDuration,
                Dispatcher.FromThread(Thread.CurrentThread)
                ?? Application.Current?.Dispatcher
                ?? throw new InvalidOperationException("SnackbarMessageQueue must be created on a thread with a WPF Dispatcher or when Application.Current is available."))
        {
        }

        public SnackbarMessageQueue(TimeSpan messageDuration, Dispatcher dispatcher)
        {
            if (messageDuration <= TimeSpan.Zero && messageDuration != Timeout.InfiniteTimeSpan)
                throw new ArgumentOutOfRangeException(nameof(messageDuration), "Default message duration must be positive or Timeout.InfiniteTimeSpan.");

            _messageDuration = messageDuration;
            _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        }

        internal Dispatcher Dispatcher => _dispatcher;

        public bool DiscardDuplicates { get; set; } = true;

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

        public IDisposable PauseScope()
        {
            if (_isDisposed)
                return EmptyDisposable.Instance;

            Interlocked.Increment(ref _pauseCounter);
            return new PauseToken(this);
        }

        private void ReleasePause()
        {
            if (Interlocked.Decrement(ref _pauseCounter) < 0)
                Interlocked.Exchange(ref _pauseCounter, 0);
        }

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

        public void DismissCurrent()
        {
            TaskCompletionSource<bool>? signal;
            lock (_syncRoot)
            {
                signal = _currentDismissSignal;
            }

            signal?.TrySetResult(true);
        }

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
                Trace.TraceError($"Error during Snackbar action callback: {ex}");
                throw;
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _snackbarAvailableSignal?.TrySetResult(false);
            Clear();
        }

        private sealed class PauseToken(SnackbarMessageQueue owner) : IDisposable
        {
            private SnackbarMessageQueue? _owner = owner;

            public void Dispose()
            {
                Interlocked.Exchange(ref _owner, null)?.ReleasePause();
            }
        }

        private sealed class EmptyDisposable : IDisposable
        {
            public static readonly EmptyDisposable Instance = new();

            public void Dispose()
            { }
        }
    }
}