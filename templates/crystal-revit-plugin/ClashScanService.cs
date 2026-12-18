namespace CrystalRevitPlugin;

/// <summary>
/// Заглушка поиска коллизий. В реальном плагине здесь работают Revit API:
/// сбор элементов через FilteredElementCollector и проверка пар
/// (ElementIntersectsElementFilter / зазор). Тяжёлую часть выполняйте в Task.Run
/// и сообщайте прогресс через <see cref="IProgress{T}"/>.
/// </summary>
public sealed class ClashScanService
{
    private static readonly (string Severity, string A, string B)[] _demo =
    [
        ("Критично", "Труба Ø110", "Стена 220 мм"),
        ("Критично", "Воздуховод 400×200", "Балка Б2"),
        ("Внимание", "Кабельный лоток 200", "Перекрытие +3.600"),
        ("Внимание", "Колонна К1", "Перегородка 120 мм"),
        ("Инфо", "Окно ОК-3", "Витрина"),
    ];

    public async Task<IReadOnlyList<ClashResult>> FindClashesAsync(
        string setA,
        string setB,
        double toleranceMm,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        // Имитация долгой работы: 10 шагов по 200 мс.
        for (var i = 1; i <= 10; i++)
        {
            await Task.Delay(200, cancellationToken).ConfigureAwait(false);
            progress?.Report(i * 10);
        }

        await Task.Delay(150, cancellationToken).ConfigureAwait(false);

        var results = new List<ClashResult>(_demo.Length);
        for (var i = 0; i < _demo.Length; i++)
        {
            var (severity, a, b) = _demo[i];
            results.Add(new ClashResult($"C-{i + 1:000}", severity, $"{setA}: {a}", $"{setB}: {b}"));
        }

        return results;
    }
}
