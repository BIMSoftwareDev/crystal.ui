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
        // Inside Revit the API part must run in an ExternalEvent (docs/REVIT-PLUGIN.md):
        // raise it and the handler calls ExecuteSearch on the Revit UI thread inside
        // an API context. Outside Revit (tests, design time) there is no event — run directly.
        try
        {
            if (ExternalSearchRaiser?.Invoke(this) == true)
                return;
        }
        catch (Exception)
        {
            // No Revit runtime here: fall through to the direct run.
        }

        await ExecuteSearchAsync();
    }

    /// <summary>
    /// Set by PluginApplication inside Revit: raises the ClashSearchHandler ExternalEvent for this
    /// ViewModel and reports whether Revit accepted it. Null outside Revit (tests, design time),
    /// where the search runs directly. A delegate (not a Revit type) keeps this file compilable
    /// in the Revit-less TemplateHost.
    /// </summary>
    internal static Func<ClashPaneViewModel, bool>? ExternalSearchRaiser { get; set; }

    /// <summary>Entry from <see cref="ClashSearchHandler"/>: already on the Revit UI thread inside
    /// an API context. <see cref="ExecuteSearchAsync"/> handles its own errors.</summary>
    internal Task ExecuteSearch() => ExecuteSearchAsync();

    private async Task ExecuteSearchAsync()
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
            var tolerance = double.TryParse(Tolerance, out var t) ? t : 10;

            var progress = new Progress<double>(value =>
            {
                Progress = value;
                Status = $"Searching… {value:0}%";
            });

            var found = await _service.FindClashesAsync(SetA, SetB, tolerance, progress, token);

            foreach (var result in found)
                Results.Add(result);

            Progress = 100;
            Status = $"Clashes found: {found.Count}";

            // Show the modeless results window owned by the Revit main window (so it stays above
            // Revit and closes with it); recreated after the user closes it (Closed clears the field).
            if (_resultsWindow is null)
            {
                _resultsWindow = new ClashResultsWindow();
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
            Status = "Clash search failed";
            MessageQueue.DismissCurrent();
            MessageQueue.Enqueue("Clash search failed. See the Revit Output window for details.", SnackbarKind.Error);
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

