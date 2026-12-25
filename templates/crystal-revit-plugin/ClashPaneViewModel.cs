using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading;
using System.Windows.Threading;
using System.Windows.Interop;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Crystal.UI.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// ViewModel of the clash search pane.
/// Shows the long-operation recipe: Snackbar(Loading) → progress → Snackbar(Success/Error).
/// </summary>
public sealed class ClashPaneViewModel : INotifyPropertyChanged
{
    private readonly ClashScanService _service = new();
    private CancellationTokenSource? _cts;
    private readonly object _ctsLock = new();

    // Dispatcher captured at construction (round-13 F13-CON-04): the pane creates the
    // ViewModel on the UI thread, so a phase-2 entry from a background continuation can
    // hop back instead of touching UI-bound state or stranding the busy flag.
    private readonly Dispatcher? _uiDispatcher;
    private int _phase2RunningFlag;
    private bool _tornDown;
    private string _setA = "Walls and floors";
    private string _setB = "Pipes and ducts";
    private string _tolerance = "10";
    private double _progress;
    private string _status = "Ready";
    private bool _isBusy;
    private ClashResultsWindow? _resultsWindow;
    private bool _cancelRequested;

    /// <summary>Failure sentence shared by the handler (phase 1) and phase 2. The cause is
    /// deliberately not guessed here: the exception goes to Trace (see PluginApplication's
    /// log listener), and the sentence names that log only when logging actually started
    /// (<see cref="SearchLogPath"/>), instead of promising details that were never written.</summary>
    internal static string ScanFailedStatus => SearchLogPath is { } logPath
        ? $"Clash search failed \u2014 no results were updated. Check the selected sets and try the search again. Details were written to the clash search log ({logPath})."
        : "Clash search failed \u2014 no results were updated. Check the selected sets and try the search again.";

    /// <summary>Path of the Trace log file when registration succeeded; set by
    /// PluginApplication at startup, null when the log could not be opened.</summary>
    internal static string? SearchLogPath { get; set; }

    /// <summary>Snackbar sentence for a cancelled search (the Status line stays the short fragment).</summary>
    internal const string CancelledSnackbarText = "Clash search cancelled — no results were updated. Run the search again when you need updated results.";

    /// <summary>Composition hook invoked from the constructor (round-12 F12-ARCH-04): set once
    /// by PluginApplication at startup inside Revit to wire each new ViewModel instance's
    /// <see cref="ExternalSearchRaiser"/>/<see cref="PendingRemover"/> to the handler. The
    /// delegates themselves are instance state — panes never overwrite each other's wiring
    /// through a process-global slot. Null outside Revit (tests, design time, goldens).</summary>
    private static volatile Action<ClashPaneViewModel>? _searchWiring;

    internal static Action<ClashPaneViewModel>? SearchWiring
    {
        get => _searchWiring;
        set => _searchWiring = value;
    }

    public ClashPaneViewModel()
    {
        _uiDispatcher = Dispatcher.FromThread(Thread.CurrentThread);
        var wiring = SearchWiring;
        if (wiring is null)
        {
            // Loud by trace, not silent (round-14 F14-ARCH-11): without PluginApplication's
            // startup wiring this instance has no raiser. Outside Revit (tests, design time,
            // goldens) that is legitimate and the direct path runs instead.
            System.Diagnostics.Trace.TraceWarning("ClashPaneViewModel created without SearchWiring: clash searches run on the direct path; inside Revit, PluginApplication.OnStartup must set SearchWiring before creating panes.");
        }
        else
        {
            wiring.Invoke(this);
        }
        ScanCommand = new RelayCommand(_ => _ = RunScanObservedAsync(), _ => !IsBusy);
        CancelCommand = new RelayCommand(_ => CancelSearch(), _ => IsBusy);
    }

    public ObservableCollection<ClashResult> Results { get; } = [];

    public SnackbarMessageQueue MessageQueue { get; } = new(TimeSpan.FromSeconds(4));

    public string SetA { get => _setA; set => SetField(ref _setA, value); }
    public string SetB { get => _setB; set => SetField(ref _setB, value); }
    public string Tolerance { get => _tolerance; set => SetField(ref _tolerance, value); }
    public double Progress { get => _progress; set => SetField(ref _progress, value); }
    public string Status { get => _status; set => SetField(ref _status, value); }
    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            SetField(ref _isBusy, value);
            // Inputs disable while busy (round-13 F13-CON-09): the pane must show the values
            // that are being searched, not edits made while the raise was queued.
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanEditInputs)));
            // The library RelayCommand takes CanExecuteChanged from CommandManager: re-ask.
            CommandManager.InvalidateRequerySuggested();
            _resultsWindow?.SetActionButtonsEnabled(!_isBusy);
        }
    }

    /// <summary>Whether the pane inputs accept edits: disabled while a search is queued or
    /// running, so the pane cannot display different sets than the ones being searched
    /// (round-13 F13-CON-09). The click-time snapshot stays regardless.</summary>
    public bool CanEditInputs => !IsBusy;

    public ICommand ScanCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task ScanAsync()
    {
        if (_tornDown)
        {
            // The pane is gone (teardown already ran): a late rescan click on a detached
            // results window must not start a search on a dead ViewModel.
            System.Diagnostics.Trace.TraceWarning("Clash search ignored: the pane was already torn down.");
            return;
        }

        if (IsBusy)
        {
            Status = "A clash search is already running";
            MessageQueue.Enqueue("A clash search is already running \u2014 wait for it to finish or cancel it first.", SnackbarKind.Warning);
            return;
        }

        if (!TryValidateInput())
        {
            return;
        }

        // Inside Revit the API collect step must run in an ExternalEvent (docs/REVIT-PLUGIN.md):
        // raise it and the handler collects a snapshot on the Revit UI thread, then hands it
        // to the async phase. Outside Revit (tests, design time) there is no event — run directly.
        if (ExternalSearchRaiser is { } raiser)
        {
            // Snapshot the validated input at click time, not when the handler eventually
            // runs: edits made while the raise sits in the Revit queue must not change (or
            // silently un-validate) the search the user asked for (round-12 F12-CON-02).
            ClashScanInput input;
            try
            {
                input = CaptureInput();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                Status = "Clash search failed";
                MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
                return;
            }

            _cancelRequested = false;

            // Busy from the moment of the raise: the handler runs later, and a second click
            // in between must not queue a second concurrent search.
            IsBusy = true;
            bool accepted;
            var handlerUnavailable = false;
            try
            {
                accepted = raiser(this, input);
            }
            catch (InvalidOperationException ex) when (ex.Message.IndexOf("not initialized", System.StringComparison.Ordinal) >= 0
                                                        || ex.Message.IndexOf("disposed", System.StringComparison.Ordinal) >= 0)
            {
                // The handler itself is gone (plugin stopped / restarted without a new
                // handler): retrying can never succeed, so this must not be reported as
                // "Revit is busy" (round-14 F14-CON-05).
                System.Diagnostics.Trace.TraceWarning($"The clash search handler is not available: {ex.Message}");
                handlerUnavailable = true;
                accepted = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning($"The clash search raise faulted: {ex.Message}");
                accepted = false;
            }

            if (!accepted)
            {
                IsBusy = false;
                if (handlerUnavailable)
                {
                    Status = "Search handler is not available";
                    MessageQueue.Enqueue("The clash search handler is not available (the plugin may have stopped). Restart the plugin in Revit, then run the search again.", SnackbarKind.Error);
                }
                else
                {
                    // Denied (an event is already pending): say so instead of running outside
                    // the API context on a direct fallback.
                    Status = "Revit is busy right now";
                    MessageQueue.Enqueue("Revit is busy right now \u2014 try the search again in a moment.", SnackbarKind.Warning);
                }
            }

            return;
        }

        await ExecuteSearchAsync(CaptureInput());
    }

    // Observed launch (round-13 F13-CON-05): ScanAsync has no top-level guard of its own, and
    // the direct path evaluates CaptureInput() as an argument before ExecuteSearchAsync's own
    // try block \u2014 route both launches (command, rescan) through here so a fault in validation,
    // capture or queue work is traced and announces an outcome instead of becoming a discarded
    // faulted task (mirrors the handler's ObserveSearchAsync).
    private async Task RunScanObservedAsync()
    {
        try
        {
            await ScanAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            var wasBusy = IsBusy;
            AbortSearch("Clash search failed", SnackbarKind.Error, ScanFailedStatus);
            if (!wasBusy)
            {
                // AbortSearch releases a raise-time busy flag; when the fault happened before
                // busy was ever set it early-returns, so still announce the outcome here.
                Status = "Clash search failed";
                try
                {
                    MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
                }
                catch (Exception enqueueEx)
                {
                    System.Diagnostics.Trace.TraceError(enqueueEx.ToString());
                }
            }
        }
    }

    /// <summary>Validates the pane inputs before a raise; internal so the template
    /// behaviour tests can execute it (the pure rules live in <see cref="ToleranceValidation"/>).</summary>
    internal bool TryValidateInput()
    {
        if (string.IsNullOrWhiteSpace(SetA) || string.IsNullOrWhiteSpace(SetB))
        {
            Status = "Select both element sets";
            MessageQueue.Enqueue("Select both element sets (A and B) before running the clash search.", SnackbarKind.Error);
            return false;
        }

        if (string.Equals(SetA.Trim(), SetB.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            Status = "Select two different element sets";
            MessageQueue.Enqueue("Element sets A and B must be different \u2014 a set cannot be clashed against itself.", SnackbarKind.Error);
            return false;
        }

        if (!ToleranceValidation.TryParseTolerance(Tolerance, out var tolerance))
        {
            Status = "Invalid tolerance";
            MessageQueue.Enqueue($"Tolerance must be a finite non-negative number in millimetres, got \"{Tolerance}\".", SnackbarKind.Error);
            return false;
        }

        // Show the parsed value back in invariant form only when the formatted text parses
        // back to the same value: "0.###" would silently change e.g. 10.00004 to 10, and the
        // search must run with the tolerance the user typed (round-12 F12-CON-13). A value the
        // display format cannot represent exactly keeps its typed text (still valid input).
        var formatted = ToleranceValidation.FormatTolerance(tolerance);
        if (ToleranceValidation.TryParseTolerance(formatted, out var roundTripped) && roundTripped == tolerance)
        {
            Tolerance = formatted;
        }

        return true;
    }

    /// <summary>Requests cancellation. While the ExternalEvent is still queued there is no
    /// token yet, so the request is remembered and the handler aborts before phase 2.</summary>
    internal void CancelSearch()
    {
        _cancelRequested = true;
        lock (_ctsLock)
        {
            _cts?.Cancel();
        }
    }

    /// <summary>Consumes a cancel requested while the raise was queued (handler phase 1).</summary>
    internal bool ConsumeCancelRequested()
    {
        var requested = _cancelRequested;
        _cancelRequested = false;
        return requested;
    }

    /// <summary>Snapshots the pane settings for the async phase (the template's collect step;
    /// a real plugin collects model data in the handler instead).</summary>
    internal ClashScanInput CaptureInput()
    {
        // Invariant parse (ScanAsync validated already). No silent fallback: an invalid
        // tolerance reaching the collect step is a programming error \u2014 fail fast here;
        // the handler's catch traces it and aborts the search.
        if (!ToleranceValidation.TryParseTolerance(Tolerance, out var tolerance))
        {
            throw new InvalidOperationException($"Invalid tolerance \"{Tolerance}\" reached the collect step; run TryValidateInput first.");
        }

        return new(SetA, SetB, tolerance);
    }

    /// <summary>Releases the busy state set at raise time when the handler faults before the
    /// async phase starts, so the pane does not stick in the busy state.</summary>
    internal void AbortSearch(string status, SnackbarKind kind, string snackbarStatus)
    {
        // Guarded end to end: this runs from the ExternalEvent handler and from fault
        // continuations — a fault here must never escape into Revit or strand the pane.
        // After teardown the busy/status part still runs (flags must not strand), but the
        // snackbar part is skipped: the pane (and its queue) is already gone.
        try
        {
            if (!IsBusy)
            {
                return;
            }

            IsBusy = false;
            Status = status;
        }
        catch (Exception)
        {
            // Best effort only.
        }

        if (_tornDown)
        {
            return;
        }

        try
        {
            MessageQueue.DismissCurrent();
        }
        catch (Exception)
        {
            // Best effort only.
        }

        try
        {
            MessageQueue.Enqueue(snackbarStatus, kind);
        }
        catch (Exception)
        {
            // Best effort only.
        }
    }

    /// <summary>
    /// Set by PluginApplication at startup (applied per instance): raises the ClashSearchHandler ExternalEvent for this
    /// ViewModel and reports whether Revit accepted it. Null outside Revit (tests, design time),
    /// where the search runs directly. A delegate (not a Revit type) keeps this file compilable
    /// in the Revit-less TemplateHost.
    /// </summary>
    internal Func<ClashPaneViewModel, ClashScanInput, bool>? ExternalSearchRaiser { get; set; }

    /// <summary>Set by PluginApplication at startup (applied per instance): drops this ViewModel's queued
    /// ExternalEvent entries (pane teardown). Null outside Revit, where nothing is queued.
    /// A delegate (not the handler type) keeps this file compilable in the TemplateHost.</summary>
    internal Action<ClashPaneViewModel>? PendingRemover { get; set; }

    /// <summary>Drops this ViewModel's queued handler entries via <see cref="PendingRemover"/>
    /// and releases the busy state when the search was still queued (the entry is gone, so the
    /// handler will never run it and nobody else would clear busy).</summary>
    internal void RemoveFromHandlerQueue()
    {
        PendingRemover?.Invoke(this);
        if (IsBusy && Volatile.Read(ref _phase2RunningFlag) == 0)
        {
            AbortSearch("Clash search cancelled", SnackbarKind.Warning, CancelledSnackbarText);
        }
    }

    /// <summary>Whether teardown already ran (the pane re-arms a fresh ViewModel on reload,
    /// round-13 F13-CON-02).</summary>
    internal bool IsTornDown => _tornDown;

    /// <summary>Pane teardown (round-12 F12-CON-08): marks the ViewModel dead FIRST (so a
    /// finishing phase 2 discards its outcome instead of resurrecting the results window on a
    /// closed pane), detaches the results window, drops queued handler entries, cancels any
    /// running search and disposes the snackbar queue. Returns the detached results window
    /// (subscriptions already removed) for the pane to close, or null. Idempotent.</summary>
    /// <summary>Carries the user-visible state over a pane re-arm (round-14 F14-CON-03):
    /// hide/show or dock/float cycles replace a torn-down ViewModel with a fresh one, and
    /// the user's sets, tolerance, last status and results must survive the swap. The
    /// snackbar queue and cancellation machinery stay fresh (the old queue was disposed).</summary>
    internal void RestoreStateFrom(ClashPaneViewModel other)
    {
        SetA = other.SetA;
        SetB = other.SetB;
        Tolerance = other.Tolerance;
        Status = other.Status;
        Results.Clear();
        foreach (var result in other.Results)
        {
            Results.Add(result);
        }
    }

    internal ClashResultsWindow? Teardown()
    {
        if (_tornDown)
        {
            return null;
        }

        _tornDown = true;

        var window = _resultsWindow;
        if (window is not null)
        {
            window.RescanRequested -= OnRescanRequested;
            window.Closed -= OnResultsWindowClosed;
            _resultsWindow = null;
        }

        RemoveFromHandlerQueue();
        CancelSearch();

        try
        {
            MessageQueue.Dispose();
        }
        catch (Exception)
        {
            // Best effort only: teardown must not throw into the pane's Unloaded handler.
        }

        return window;
    }

    /// <summary>Phase 2 of the two-phase recipe: the handler collected the snapshot in the
    /// API context; this method must not touch the Revit API. Handles its own errors.</summary>

    internal async Task ExecuteSearchAsync(ClashScanInput input)
    {
        // Dispatcher captured at entry, falling back to the one captured at construction
        // (round-13 F13-CON-04): entry points are UI threads by contract, but a background
        // continuation must hop to the captured dispatcher instead of touching UI-bound
        // state from this thread or stranding the busy flag the raise set on the UI thread.
        var entryDispatcher = Dispatcher.FromThread(Thread.CurrentThread) ?? _uiDispatcher;
        if (entryDispatcher is { } captured && !captured.CheckAccess())
        {
            await captured.InvokeAsync(() => ExecuteSearchAsync(input));
            return;
        }

        if (entryDispatcher is null)
        {
            // No dispatcher was ever captured: there is no UI thread to marshal to, but a
            // raise-time busy flag must still be released here rather than stranded busy
            // (round-13 F13-CON-04).
            System.Diagnostics.Trace.TraceError("Clash search aborted: ExecuteSearchAsync was entered without a UI-thread dispatcher.");
            var wasBusy = IsBusy;
            AbortSearch("Clash search failed", SnackbarKind.Error, ScanFailedStatus);
            if (!wasBusy)
            {
                Status = "Clash search failed";
                try
                {
                    MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
                }
                catch (Exception enqueueEx)
                {
                    System.Diagnostics.Trace.TraceError(enqueueEx.ToString());
                }
            }

            return;
        }

        if (Interlocked.CompareExchange(ref _phase2RunningFlag, 1, 0) != 0)
        {
            // A duplicate raise slipped past the busy guard: IGNORE it (round-12 F12-CON-01).
            // The running phase 2 owns the outcome and clears the busy state itself; aborting
            // here would cancel the user's running search (busy flag + snackbar) instead.
            System.Diagnostics.Trace.TraceWarning("Clash search re-entered while phase 2 is already running; the duplicate entry is ignored.");
            return;
        }

        _cancelRequested = false;
        Dispatcher? dispatcher = entryDispatcher;
        CancellationTokenSource? cts = null;
        try
        {
            lock (_ctsLock)
            {
                var previous = _cts;
                _cts = cts = new CancellationTokenSource();
                previous?.Dispose();
            }

            var token = cts.Token;

            Results.Clear();
            Progress = 0;
            IsBusy = true;

            // Long operation: keep the "Loading" notification while the check runs,
            // and close it when it finishes.
            MessageQueue.Enqueue("Searching the model\u2026", SnackbarKind.Loading);

            // Progress<T> would capture whatever SynchronizationContext is ambient here
            // (possibly none on the Revit host thread): report through the dispatcher
            // captured at entry instead, so Progress/Status bindings stay on the UI thread.
            IProgress<double> progress = new DispatcherProgress(dispatcher, value =>
            {
                Progress = value;
                Status = $"Searching\u2026 {(value / 100.0).ToString("P0", CultureInfo.CurrentCulture)}";
            });

            IReadOnlyList<ClashResult>? found = null;
            Exception? failure = null;
            var cancelled = false;
            try
            {
                found = await _service.FindClashesAsync(input, progress, token);
            }
            catch (OperationCanceledException)
            {
                cancelled = true;
            }
            catch (Exception ex)
            {
                failure = ex;
            }

            // The compute continuation runs off the Revit UI thread (the service awaits with
            // ConfigureAwait(false)): apply the outcome on the dispatcher captured at entry.
            // Every entry point (pane button, ExternalEvent handler, tests) is a UI thread.
            void Apply()
            {
                // Teardown wins over every outcome (round-12 F12-CON-03): a search finishing
                // after the pane closed must not resurrect the results window or enqueue onto
                // the disposed queue; its results are discarded.
                if (_tornDown)
                {
                    System.Diagnostics.Trace.TraceWarning("Clash search finished after the pane closed; its results were discarded.");
                    return;
                }

                // A cancel landing between the service returning and this Apply running still
                // counts as cancelled, even though the service itself completed.
                if (!cancelled && failure is null && token.IsCancellationRequested)
                {
                    cancelled = true;
                }

                if (cancelled)
                {
                    Status = "Clash search cancelled";
                    MessageQueue.DismissCurrent();
                    MessageQueue.Enqueue(CancelledSnackbarText, SnackbarKind.Warning);
                    return;
                }

                if (failure is not null)
                {
                    System.Diagnostics.Trace.TraceError(failure.ToString());
                    Status = "Clash search failed";
                    MessageQueue.DismissCurrent();
                    MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
                    return;
                }

                foreach (var result in found!)
                {
                    Results.Add(result);
                }

                Progress = 100;
                // Binary English plural by design in the shipped template (round-12
                // F12-I18N-02): localized builds must select the plural form for their
                // culture — see "Localizing the template" in docs/REVIT-PLUGIN.md.
                var completeStatus = $"Clash search complete: {found!.Count.ToString(CultureInfo.CurrentCulture)} {(found.Count == 1 ? "clash" : "clashes")}";
                Status = completeStatus + ".";

                // Show the modeless results window owned by the Revit main window (so it stays above
                // Revit and closes with it); recreated after the user closes it (Closed clears the field).
                if (_resultsWindow is null)
                {
                    _resultsWindow = new ClashResultsWindow();
                    _resultsWindow.RescanRequested += OnRescanRequested;
                    if (UiTheme.MainWindowHandle != IntPtr.Zero)
                        new WindowInteropHelper(_resultsWindow).Owner = UiTheme.MainWindowHandle;
                    _resultsWindow.Closed += OnResultsWindowClosed;
                }

                _resultsWindow.ShowResults(found!);
                _resultsWindow.SetActionButtonsEnabled(false);
                if (_resultsWindow.IsVisible)
                    _resultsWindow.Activate();
                else
                    _resultsWindow.Show();

                MessageQueue.DismissCurrent();
                MessageQueue.Enqueue(completeStatus + " (simulated results).", SnackbarKind.Success);
            }

            if (dispatcher is not null && !dispatcher.CheckAccess())
            {
                await dispatcher.InvokeAsync(Apply);
            }
            else
            {
                Apply();
            }
        }
        catch (Exception ex)
        {
            // Faults in the setup above (queue/CTS) and in Apply land here, so the pane never
            // strands busy. This continuation may be off the UI thread: marshal the failure
            // announcement through the captured dispatcher instead of touching UI state here
            // (round-12 F12-CON-04).
            System.Diagnostics.Trace.TraceError(ex.ToString());
            void Fail()
            {
                Status = "Clash search failed";
                MessageQueue.DismissCurrent();
                MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
            }

            try
            {
                if (dispatcher is not null && !dispatcher.CheckAccess())
                {
                    await dispatcher.InvokeAsync(Fail);
                }
                else
                {
                    Fail();
                }
            }
            catch (Exception failEx)
            {
                System.Diagnostics.Trace.TraceError(failEx.ToString());
            }
        }

        // Finish on the dispatcher captured at entry (IsBusy=false touches CommandManager and
        // the results window), and OBSERVE the invocation (round-12 F12-CON-07): a faulted
        // finish must not silently strand the busy state; the gate reset runs either way.
        void Finish()
        {
            Interlocked.Exchange(ref _phase2RunningFlag, 0);
            IsBusy = false;
        }

        try
        {
            if (dispatcher is not null && !dispatcher.CheckAccess())
            {
                await dispatcher.InvokeAsync(Finish);
            }
            else
            {
                Finish();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            Interlocked.Exchange(ref _phase2RunningFlag, 0);

            // Round-13 F13-CON-04: a faulted Finish must not strand IsBusy either; clear it
            // best-effort (the setter re-queries commands; touching the results window is
            // guarded because this continuation may be off the UI thread).
            try
            {
                IsBusy = false;
            }
            catch (Exception clearEx)
            {
                System.Diagnostics.Trace.TraceError(clearEx.ToString());
            }
        }

        lock (_ctsLock)
        {
            if (ReferenceEquals(_cts, cts))
            {
                _cts = null;
            }
        }

        cts?.Dispose();
    }

    /// <summary>Reports progress through a captured Dispatcher instead of the ambient
    /// SynchronizationContext (which the Revit host thread may not have).</summary>
    private sealed class DispatcherProgress(Dispatcher? dispatcher, Action<double> report) : IProgress<double>
    {
        public void Report(double value)
        {
            if (dispatcher is not null && !dispatcher.CheckAccess())
            {
                // Observed, not fire-and-forget (round-12 F12-CON-07): a faulted progress
                // update (e.g. the pane tore down mid-report) lands in Trace, not in a void.
                var operation = dispatcher.InvokeAsync(() => report(value));
                _ = operation.Task.ContinueWith(
                    faulted => System.Diagnostics.Trace.TraceWarning($"Clash search progress report faulted: {faulted.Exception?.GetBaseException().Message}"),
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted,
                    TaskScheduler.Default);
            }
            else
            {
                report(value);
            }
        }
    }

    private void OnRescanRequested(object? sender, EventArgs e)
    {
        if (_tornDown)
        {
            return;
        }

        _ = RunScanObservedAsync();
    }

    private void OnResultsWindowClosed(object? sender, EventArgs e)
    {
        if (_resultsWindow is not null)
        {
            _resultsWindow.RescanRequested -= OnRescanRequested;
            _resultsWindow.Closed -= OnResultsWindowClosed;
            _resultsWindow = null;
        }
    }

    /// <summary>Closes the results window if it is open (pane teardown).</summary>
    internal void CloseResultsWindow()
    {
        var window = _resultsWindow;
        if (window is not null)
        {
            // Detach first: a faulting Close must not leave a live window whose rescan can
            // still launch a search on this ViewModel (round-12 F12-CON-08).
            window.RescanRequested -= OnRescanRequested;
            window.Closed -= OnResultsWindowClosed;
            _resultsWindow = null;
            window.Close();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>A pair of intersecting elements.</summary>
public sealed record ClashResult(string Id, string Severity, string ElementA, string ElementB)
{
    public string Pair => $"{ElementA} × {ElementB}";
}

