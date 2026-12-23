namespace CrystalRevitPlugin;

/// <summary>
/// Clash search stub. In a real plugin the Revit API does the work here:
/// collecting elements via FilteredElementCollector and testing pairs
/// (ElementIntersectsElementFilter / clearance). Revit API calls must run on the
/// Revit UI thread inside an ExternalEvent handler (docs/REVIT-PLUGIN.md, "Calling
/// the Revit API from a modeless window") — never in Task.Run. Only pure
/// computation between API calls may go to a background thread; report progress
/// through <see cref="IProgress{T}"/>.
/// </summary>
public sealed class ClashScanService
{
    private static readonly (string Severity, string A, string B)[] _demo =
    [
        ("Critical", "Pipe Ø110", "Wall 220 mm"),
        ("Critical", "Duct 400×200", "Beam B2"),
        ("Warning", "Cable tray 200", "Floor +3.600"),
        ("Warning", "Column K1", "Partition 120 mm"),
        ("Info", "Window W-3", "Storefront"),
    ];

    public async Task<IReadOnlyList<ClashResult>> FindClashesAsync(
        string setA,
        string setB,
        double toleranceMm,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        // Simulating long work: 10 steps of 200 ms.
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
