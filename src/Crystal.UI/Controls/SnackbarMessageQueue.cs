using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public class SnackbarMessageQueue : ISnackbarMessageQueue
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

        private void ScheduleProcessing()
        {
            if (_isDisposed || _dispatcher.HasShutdownStarted || _dispatcher.HasShutdownFinished)
                return;

            if (_dispatcher.CheckAccess())
                StartProcessingLoopIfIdle();
            else
                _dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(StartProcessingLoopIfIdle));
        }

        private void StartProcessingLoopIfIdle()
        {
            if (_isProcessing || _isDisposed)
                return;

            lock (_syncRoot)
            {
                if (_messages.Count == 0)
                    return;
            }

            _isProcessing = true;
            _ = ProcessQueueLoopAsync();
        }

        private async Task ProcessQueueLoopAsync()
        {
            try
            {
                while (!_isDisposed && !_dispatcher.HasShutdownStarted)
                {
                    SnackbarMessageQueueItem? nextItem;
                    lock (_syncRoot)
                    {
                        nextItem = _messages.First?.Value;
                    }

                    if (nextItem is null)
                        break;

                    var snackbar = await WaitForAvailableSnackbarAsync();
                    if (snackbar is null || _isDisposed)
                        break;

                    LinkedListNode<SnackbarMessageQueueItem>? activeNode;
                    var dismissTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

                    lock (_syncRoot)
                    {
                        activeNode = _messages.First;
                        if (activeNode is null)
                            break;

                        _currentDismissSignal = dismissTcs;
                    }

                    try
                    {
                        _activeSnackbar = snackbar;
                        await ShowMessageItemAsync(snackbar, activeNode.Value, dismissTcs);
                    }
                    finally
                    {
                        _activeSnackbar = null;
                        lock (_syncRoot)
                        {
                            if (activeNode.List == _messages)
                                _messages.Remove(activeNode);

                            if (ReferenceEquals(_currentDismissSignal, dismissTcs))
                                _currentDismissSignal = null;
                        }
                    }
                }
            }
            finally
            {
                _isProcessing = false;

                var hasRemaining = false;
                if (!_isDisposed)
                {
                    lock (_syncRoot)
                    {
                        hasRemaining = _messages.Count > 0;
                    }
                }

                if (hasRemaining)
                    StartProcessingLoopIfIdle();
            }
        }

        private async Task<Snackbar?> WaitForAvailableSnackbarAsync()
        {
            while (!_isDisposed && !_dispatcher.HasShutdownStarted)
            {
                var found = FindReadySnackbar();
                if (found is not null)
                    return found;

                lock (_syncRoot)
                {
                    if (_messages.Count == 0)
                        return null;
                }

                var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                _snackbarAvailableSignal = tcs;

                found = FindReadySnackbar();
                if (found is not null)
                {
                    _snackbarAvailableSignal = null;
                    return found;
                }

                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(2));
                await Task.WhenAny(tcs.Task, timeoutTask);
                _snackbarAvailableSignal = null;
            }

            return null;
        }

        private Snackbar? FindReadySnackbar()
        {
            foreach (var sb in _pairedSnackbars)
            {
                if (!sb.IsLoaded || sb.Visibility != Visibility.Visible)
                    continue;

                var window = Window.GetWindow(sb);
                if (window is not null && window.WindowState == WindowState.Minimized)
                    continue;

                return sb;
            }

            return null;
        }

        private async Task ShowMessageItemAsync(
            Snackbar snackbar,
            SnackbarMessageQueueItem item,
            TaskCompletionSource<bool> dismissSignal)
        {
            var prevKind = snackbar.Kind;
            var prevAppearance = snackbar.Appearance;
            var prevPlacement = snackbar.Placement;
            var prevSlideDirection = snackbar.SlideDirection;
            var prevFade = snackbar.FadeBackground;

            var effectiveAppearance = item.Appearance ?? prevAppearance;
            var effectivePlacement = item.Placement ?? prevPlacement;
            var effectiveSlideDirection = item.SlideDirection ?? prevSlideDirection;
            var effectiveClosable = item.IsClosable ?? (item.IsPersistent && item.Kind != SnackbarKind.Loading) || snackbar.IsClosable;
            var effectiveShowIcon = item.ShowIcon ?? (item.IconKind.HasValue || (snackbar.ShowIcon && item.Kind != SnackbarKind.Default));

            var actionInvokeCount = 0;
            var messageControl = new SnackbarMessage
            {
                Title = item.Title,
                Content = item.Content,
                Kind = item.Kind,
                Appearance = effectiveAppearance,
                ActionContent = item.ActionContent,
                ActionButtonPlacement = item.ActionPlacement ?? snackbar.ActionButtonPlacement,
                IsClosable = effectiveClosable,
                ShowIcon = effectiveShowIcon,
                IconKind = item.IconKind
            };

            RoutedEventHandler onActionClick = (_, _) =>
            {
                if (Interlocked.Increment(ref actionInvokeCount) == 1)
                {
                    InvokeActionCallback(item);
                }

                dismissSignal.TrySetResult(true);
            };

            RoutedEventHandler onCloseClick = (_, _) => dismissSignal.TrySetResult(true);
            RoutedEventHandler onUnloaded = (_, _) => dismissSignal.TrySetResult(true);

            messageControl.ActionClick += onActionClick;
            messageControl.CloseClick += onCloseClick;
            snackbar.Unloaded += onUnloaded;

            try
            {
                // Сначала устанавливаем позицию, ось выезда и контент, и только затем IsActive = true
                snackbar.SetCurrentValue(Snackbar.PlacementProperty, effectivePlacement);
                snackbar.SetCurrentValue(Snackbar.SlideDirectionProperty, effectiveSlideDirection);
                snackbar.SetCurrentValue(Snackbar.KindProperty, item.Kind);
                snackbar.SetCurrentValue(Snackbar.AppearanceProperty, effectiveAppearance);
                snackbar.SetCurrentValue(Snackbar.FadeBackgroundProperty, item.FadeBackground);
                snackbar.SetCurrentValue(Snackbar.MessageProperty, messageControl);
                snackbar.SetCurrentValue(Snackbar.IsActiveProperty, true);

                await WaitForDurationOrSignalAsync(snackbar, item, dismissSignal);

                snackbar.SetCurrentValue(Snackbar.IsActiveProperty, false);

                if (!_isDisposed && snackbar.IsLoaded && snackbar.DeactivateDuration > TimeSpan.Zero)
                {
                    await Task.Delay(snackbar.DeactivateDuration);
                }
            }
            finally
            {
                messageControl.ActionClick -= onActionClick;
                messageControl.CloseClick -= onCloseClick;
                snackbar.Unloaded -= onUnloaded;

                if (!_dispatcher.HasShutdownStarted)
                {
                    snackbar.SetCurrentValue(Snackbar.MessageProperty, null);
                    snackbar.SetCurrentValue(Snackbar.KindProperty, prevKind);
                    snackbar.SetCurrentValue(Snackbar.AppearanceProperty, prevAppearance);
                    snackbar.SetCurrentValue(Snackbar.PlacementProperty, prevPlacement);
                    snackbar.SetCurrentValue(Snackbar.SlideDirectionProperty, prevSlideDirection);
                    snackbar.SetCurrentValue(Snackbar.FadeBackgroundProperty, prevFade);
                }
            }
        }

        private async Task WaitForDurationOrSignalAsync(
            Snackbar snackbar,
            SnackbarMessageQueueItem item,
            TaskCompletionSource<bool> dismissSignal)
        {
            if (item.IsPersistent)
            {
                await dismissSignal.Task;
                return;
            }

            var targetDuration = item.Duration + snackbar.ActivateDuration;
            var stopwatch = Stopwatch.StartNew();
            var wasInteractivePaused = false;

            var timer = new DispatcherTimer(DispatcherPriority.Normal, _dispatcher)
            {
                Interval = _timerTickInterval
            };

            void OnTick(object? s, EventArgs e)
            {
                if (_isDisposed || !snackbar.IsLoaded)
                {
                    dismissSignal.TrySetResult(true);
                    return;
                }

                var isPausedNow =
                    Volatile.Read(ref _pauseCounter) > 0 ||
                    snackbar.IsMouseOver ||
                    snackbar.IsKeyboardFocusWithin;

                if (isPausedNow)
                {
                    wasInteractivePaused = true;
                    if (stopwatch.IsRunning)
                        stopwatch.Stop();
                    return;
                }

                if (wasInteractivePaused)
                {
                    wasInteractivePaused = false;
                    var remaining = targetDuration - stopwatch.Elapsed;
                    if (remaining < _postHoverMinRemaining)
                    {
                        targetDuration = stopwatch.Elapsed + _postHoverMinRemaining;
                    }
                }

                if (!stopwatch.IsRunning)
                    stopwatch.Start();

                if (stopwatch.Elapsed >= targetDuration)
                    dismissSignal.TrySetResult(true);
            }

            timer.Tick += OnTick;
            timer.Start();

            try
            {
                await dismissSignal.Task;
            }
            finally
            {
                timer.Stop();
                timer.Tick -= OnTick;
            }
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