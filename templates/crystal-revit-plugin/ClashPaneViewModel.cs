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
    private string _setA = "Walls and floors";
    private string _setB = "Pipes and ducts";
    private string _tolerance = "10";
    private double _progress;
    private string _status = "Ready";
    private bool _isBusy;
    private ClashResultsWindow? _resultsWindow;
    private bool _cancelRequested;
    private bool _phase2Running;

    /// <summary>Failure sentence shared by the handler (phase 1) and phase 2. The cause is
    /// deliberately not guessed here — the exception goes to Trace (see PluginApplication's
    /// log listener), and the sentence points at that log.</summary>
    internal const string ScanFailedStatus = "Clash search failed — no results were updated. Check the selected sets and try the search again. Details were written to the clash search log.";

    public ClashPaneViewModel()
    {
        ScanCommand = new RelayCommand(_ => _ = ScanAsync(), _ => !IsBusy);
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
            // The library RelayCommand takes CanExecuteChanged from CommandManager: re-ask.
            CommandManager.InvalidateRequerySuggested();
            _resultsWindow?.SetActionButtonsEnabled(!_isBusy);
        }
    }

    public ICommand ScanCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task ScanAsync()
    {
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
            _cancelRequested = false;

            // Busy from the moment of the raise: the handler runs later, and a second click
            // in between must not queue a second concurrent search.
            IsBusy = true;
            bool accepted;
            try
            {
                accepted = raiser(this);
            }
            catch (Exception)
            {
                accepted = false;
            }

            if (!accepted)
            {
                // Denied (an event is already pending): say so instead of running outside
                // the API context on a direct fallback.
                IsBusy = false;
                Status = "Revit is busy right now";
                MessageQueue.Enqueue("Revit is busy right now \u2014 try the search again in a moment.", SnackbarKind.Warning);
            }

            return;
        }

        await ExecuteSearchAsync(CaptureInput());
    }

    private bool TryValidateInput()
    {
        if (string.IsNullOrWhiteSpace(SetA) || string.IsNullOrWhiteSpace(SetB))
        {
            Status = "Select both element sets";
            MessageQueue.Enqueue("Select both element sets (A and B) before running the clash search.", SnackbarKind.Error);
            return false;
        }

        if (!double.TryParse(Tolerance, NumberStyles.Float, CultureInfo.InvariantCulture, out var tolerance) || tolerance < 0)
        {
            Status = "Invalid tolerance";
            MessageQueue.Enqueue($"Tolerance must be a non-negative number in millimetres, got \"{Tolerance}\".", SnackbarKind.Error);
            return false;
        }

        // Show the parsed value back in invariant form, so the pane never silently
        // searches with a different tolerance than the one displayed.
        Tolerance = tolerance.ToString("0.###", CultureInfo.InvariantCulture);
        return true;
    }

    /// <summary>Requests cancellation. While the ExternalEvent is still queued there is no
    /// token yet, so the request is remembered and the handler aborts before phase 2.</summary>
    internal void CancelSearch()
    {
        _cancelRequested = true;
        _cts?.Cancel();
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
        // Invariant parse (ScanAsync validated already; the fallback is defensive only).
        => new(SetA, SetB, double.TryParse(Tolerance, NumberStyles.Float, CultureInfo.InvariantCulture, out var tolerance) ? tolerance : 10);

    /// <summary>Releases the busy state set at raise time when the handler faults before the
    /// async phase starts, so the pane does not stick in the busy state.</summary>
    internal void AbortSearch(string status, SnackbarKind kind = SnackbarKind.Error)
    {
        // Guarded end to end: this runs from the ExternalEvent handler and from fault
        // continuations — a fault here must never escape into Revit or strand the pane.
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
            MessageQueue.Enqueue(status, kind);
        }
        catch (Exception)
        {
            // Best effort only.
        }
    }

    /// <summary>
    /// Set by PluginApplication inside Revit: raises the ClashSearchHandler ExternalEvent for this
    /// ViewModel and reports whether Revit accepted it. Null outside Revit (tests, design time),
    /// where the search runs directly. A delegate (not a Revit type) keeps this file compilable
    /// in the Revit-less TemplateHost.
    /// </summary>
    internal static Func<ClashPaneViewModel, bool>? ExternalSearchRaiser { get; set; }

    /// <summary>Set by PluginApplication inside Revit: drops this ViewModel's queued
    /// ExternalEvent entries (pane teardown). Null outside Revit, where nothing is queued.
    /// A delegate (not the handler type) keeps this file compilable in the TemplateHost.</summary>
    internal static Action<ClashPaneViewModel>? PendingRemover { get; set; }

    /// <summary>Drops this ViewModel's queued handler entries via <see cref="PendingRemover"/>.</summary>
    internal void RemoveFromHandlerQueue() => PendingRemover?.Invoke(this);

    /// <summary>Phase 2 of the two-phase recipe: the handler collected the snapshot in the
    /// API context; this method must not touch the Revit API. Handles its own errors.</summary>

    internal async Task ExecuteSearchAsync(ClashScanInput input)
    {
        if (_phase2Running)
        {
            return;
        }

        _phase2Running = true;
        _cancelRequested = false;
        var dispatcher = Dispatcher.FromThread(Thread.CurrentThread);
        try
        {
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            Results.Clear();
            Progress = 0;
            IsBusy = true;

            // Long operation: keep the \u201cLoading\u201d notification while the check runs,
            // and close it when it finishes.
            MessageQueue.Enqueue("Searching the model\u2026", SnackbarKind.Loading);

            var progress = new Progress<double>(value =>
            {
                Progress = value;
                Status = $"Searching\u2026 {value:0}%";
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
                if (cancelled)
                {
                    Status = "Clash search cancelled";
                    MessageQueue.DismissCurrent();
                    MessageQueue.Enqueue("Clash search cancelled", SnackbarKind.Warning);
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
                var completeStatus = $"Clash search complete: {found!.Count} clashes";
                Status = completeStatus;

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
                MessageQueue.Enqueue(completeStatus, SnackbarKind.Success);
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
            // Faults in the setup above (queue/CTS) land here, so the pane never strands busy.
            System.Diagnostics.Trace.TraceError(ex.ToString());
            try
            {
                Status = "Clash search failed";
                MessageQueue.DismissCurrent();
                MessageQueue.Enqueue(ScanFailedStatus, SnackbarKind.Error);
            }
            catch (Exception)
            {
                // Best effort only.
            }
        }
        finally
        {
            _phase2Running = false;
            IsBusy = false;
        }
    }

    private void OnRescanRequested(object? sender, EventArgs e) => _ = ScanAsync();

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
    internal void CloseResultsWindow() => _resultsWindow?.Close();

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

