using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Crystal.UI.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// ViewModel панели поиска коллизий.
/// Показывает рецепт долгой операции: Snackbar(Loading) → прогресс → Snackbar(Success/Error).
/// </summary>
public sealed class ClashPaneViewModel : INotifyPropertyChanged
{
    private readonly ClashScanService _service = new();
    private CancellationTokenSource? _cts;
    private string _setA = "Стены и перекрытия";
    private string _setB = "Трубы и воздуховоды";
    private string _tolerance = "10";
    private double _progress;
    private string _status = "Готово к проверке";
    private bool _isBusy;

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
    public bool IsBusy { get => _isBusy; private set => SetField(ref _isBusy, value); }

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

        // Долгая операция: держим «Loading»-уведомление, пока идёт проверка,
        // и закрываем его по её окончании.
        MessageQueue.Enqueue("Проверка модели…", SnackbarKind.Loading);

        try
        {
            var tolerance = double.TryParse(Tolerance, out var t) ? t : 10;

            var progress = new Progress<double>(value =>
            {
                Progress = value;
                Status = $"Проверено {value:0}%…";
            });

            var found = await _service.FindClashesAsync(SetA, SetB, tolerance, progress, token);

            foreach (var result in found)
                Results.Add(result);

            Progress = 100;
            Status = $"Найдено коллизий: {found.Count}";

            MessageQueue.DismissCurrent();
            MessageQueue.Enqueue($"Проверка завершена: {found.Count} коллизий", SnackbarKind.Success);
        }
        catch (OperationCanceledException)
        {
            Status = "Проверка отменена";
            MessageQueue.DismissCurrent();
            MessageQueue.Enqueue("Проверка отменена", SnackbarKind.Warning);
        }
        catch (Exception ex)
        {
            Status = "Ошибка проверки";
            MessageQueue.DismissCurrent();
            MessageQueue.Enqueue($"Ошибка проверки: {ex.Message}", SnackbarKind.Error);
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

/// <summary>Пара пересекающихся элементов.</summary>
public sealed record ClashResult(string Id, string Severity, string ElementA, string ElementB)
{
    public string Pair => $"{ElementA} × {ElementB}";
}

/// <summary>Минимальный ICommand, чтобы шаблон не тянул MVVM-фреймворк.</summary>
internal sealed class RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => execute(parameter);
}
