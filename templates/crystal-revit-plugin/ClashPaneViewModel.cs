using System.Collections.ObjectModel;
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
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        Results.Clear();
        Progress = 0;
        IsBusy = true;

        // Long operation: keep the “Loading” notification while the check runs,
        // and close it when it finishes.
        MessageQueue.Enqueue("Checking the model…", SnackbarKind.Loading);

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

            // Show the modeless results window (created once, then reused with fresh results);
            // WindowPlacement inside it restores and saves the position. In a real plugin set
            // its Owner to the Revit main window (UIApplication.MainWindowHandle) — see
            // docs/REVIT-PLUGIN.md, "Calling the Revit API from a modeless window".
            _resultsWindow ??= new ClashResultsWindow();
            _resultsWindow.ShowResults(found);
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
            MessageQueue.Enqueue($"Clash search failed: {ex.Message}", SnackbarKind.Error);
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

