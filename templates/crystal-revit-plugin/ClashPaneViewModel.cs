using System.Collections.ObjectModel;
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
    private string _status = "Ready: run the clash search";
    private bool _isBusy;
    private ClashResultsWindow? _resultsWindow;

    public ClashPaneViewModel()
    {
        ScanCommand = new RelayCommand(_ => _ = ScanAsync(), _ => !IsBusy);
        CancelCommand = new RelayCommand(_ => _cts?.Cancel(), _ => IsBusy);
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
        }
    }

    public ICommand ScanCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task ScanAsync()
    {
        // Inside Revit the API collect step must run in an ExternalEvent (docs/REVIT-PLUGIN.md):
        // raise it and the handler collects a snapshot on the Revit UI thread, then hands it
        // to the async phase. Outside Revit (tests, design time) there is no event — run directly.
        if (ExternalSearchRaiser is { } raiser)
        {
            if (IsBusy)
                return;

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
                MessageQueue.Enqueue("Revit is busy right now — try the search again in a moment.", SnackbarKind.Warning);
            }

            return;
        }

        await ExecuteSearchAsync(CaptureInput());
    }

    /// <summary>Snapshots the pane settings for the async phase (the template's collect step;
    /// a real plugin collects model data in the handler instead).</summary>
    internal ClashScanInput CaptureInput()
        => new(SetA, SetB, double.TryParse(Tolerance, out var tolerance) ? tolerance : 10);

    /// <summary>Releases the busy state set at raise time when the handler faults before the
    /// async phase starts, so the pane does not stick in the busy state.</summary>
    internal void AbortSearch(string status)
    {
        if (!IsBusy)
            return;

        IsBusy = false;
        Status = status;
        MessageQueue.DismissCurrent();
        MessageQueue.Enqueue(status, SnackbarKind.Error);
    }

    /// <summary>
    /// Set by PluginApplication inside Revit: raises the ClashSearchHandler ExternalEvent for this
    /// ViewModel and reports whether Revit accepted it. Null outside Revit (tests, design time),
    /// where the search runs directly. A delegate (not a Revit type) keeps this file compilable
    /// in the Revit-less TemplateHost.
    /// </summary>
    internal static Func<ClashPaneViewModel, bool>? ExternalSearchRaiser { get; set; }

    /// <summary>Phase 2 of the two-phase recipe: the handler collected the snapshot in the
    /// API context; this method must not touch the Revit API. Handles its own errors.</summary>

    internal async Task ExecuteSearchAsync(ClashScanInput input)
    {
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        Results.Clear();
        Progress = 0;
        IsBusy = true;

        // Long operation: keep the “Loading” notification while the check runs,
        // and close it when it finishes.
        MessageQueue.Enqueue("Searching the model…", SnackbarKind.Loading);

        try
        {

            var progress = new Progress<double>(value =>
            {
                Progress = value;
                Status = $"Searching… {value:0}%";
            });

            var found = await _service.FindClashesAsync(input, progress, token);

            foreach (var result in found)
                Results.Add(result);

            Progress = 100;
            Status = $"Clashes found: {found.Count}";

            // Show the modeless results window owned by the Revit main window (so it stays above
            // Revit and closes with it); recreated after the user closes it (Closed clears the field).
            if (_resultsWindow is null)
            {
                _resultsWindow = new ClashResultsWindow();
                _resultsWindow.RescanRequested += (_, _) => _ = ScanAsync();
                if (UiTheme.MainWindowHandle != IntPtr.Zero)
                    new WindowInteropHelper(_resultsWindow).Owner = UiTheme.MainWindowHandle;
                _resultsWindow.Closed += (_, _) => _resultsWindow = null;
            }

            _resultsWindow.ShowResults(found);
            if (_resultsWindow.IsVisible)
                _resultsWindow.Activate();
            else
                _resultsWindow.Show();

            MessageQueue.DismissCurrent();
            MessageQueue.Enqueue($"Clash search complete: {found.Count} clashes", SnackbarKind.Success);
        }
        catch (OperationCanceledException)
        {
            Status = "Clash search cancelled";
            MessageQueue.DismissCurrent();
            MessageQueue.Enqueue("Clash search cancelled", SnackbarKind.Warning);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            Status = "Clash search failed";
            MessageQueue.DismissCurrent();
            MessageQueue.Enqueue("Clash search failed — no results were updated. Check the selected sets and try again.", SnackbarKind.Error);
        }
        finally
        {
            IsBusy = false;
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

