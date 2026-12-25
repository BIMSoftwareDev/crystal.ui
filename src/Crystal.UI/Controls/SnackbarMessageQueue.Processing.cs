using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Queue of messages shown one after another in a <c>Snackbar</c>; this part runs the dispatcher loop that pops and displays them.</summary>
    public sealed partial class SnackbarMessageQueue : ISnackbarMessageQueue
    {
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

        // Pauses the queue while a PauseScope is alive (round-12 F12-CMP-10): the loop waits
        // here instead of showing the next message; ReleasePause signals the waiters.
        private async Task WaitWhilePausedAsync()
        {
            while (!_isDisposed && System.Threading.Volatile.Read(ref _pauseCounter) > 0)
            {
                Task waitTask;
                lock (_syncRoot)
                {
                    if (_pauseCounter <= 0)
                    {
                        break;
                    }

                    _pauseReleasedSignal ??= new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    waitTask = _pauseReleasedSignal.Task;
                }

                await waitTask;
            }
        }

        private async Task ProcessQueueLoopAsync()
        {
            try
            {
                while (!_isDisposed && !_dispatcher.HasShutdownStarted)
                {
                    await WaitWhilePausedAsync();
                    if (_isDisposed)
                        break;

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

                    // Re-check the pause after the snackbar wait (round-14 F14-CMP-08): a
                    // PauseScope taken while waiting for a snackbar to pair must still hold
                    // the next message back. Loop back through the pause gate at the top.
                    if (System.Threading.Volatile.Read(ref _pauseCounter) > 0)
                    {
                        continue;
                    }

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
            catch (Exception ex)
            {
                // A faulty message or snackbar must not kill the fire-and-forget loop (F7-ARCH-03);
                // the finally below resets the state and restarts for the remaining messages.
                Debug.WriteLine($"Snackbar queue loop fault: {ex}");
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
                lock (_syncRoot)
                {
                    _snackbarAvailableSignal = tcs;
                }

                found = FindReadySnackbar();
                if (found is not null)
                {
                    lock (_syncRoot)
                    {
                        if (ReferenceEquals(_snackbarAvailableSignal, tcs))
                            _snackbarAvailableSignal = null;
                    }

                    return found;
                }

                var timeoutTask = Task.Delay(TimeSpan.FromSeconds(2));
                await Task.WhenAny(tcs.Task, timeoutTask);
                lock (_syncRoot)
                {
                    if (ReferenceEquals(_snackbarAvailableSignal, tcs))
                        _snackbarAvailableSignal = null;
                }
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
                // Set position, slide axis and content first, and only then IsActive = true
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
    }
}
