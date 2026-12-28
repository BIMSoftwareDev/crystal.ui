namespace CrystalRevitPlugin;

/// <summary>The phase-1 snapshot: everything the async phase needs, collected inside the
/// ExternalEvent handler. Real Revit API reads belong to that collect step — never after an await.</summary>
public sealed record ClashScanInput(string SetA, string SetB, double Tolerance);

/// <summary>
/// Clash search stub. In a real plugin the Revit API does the collecting in the
/// handler's phase 1 (FilteredElementCollector) and the testing here works on the
/// collected snapshot: pairs via ElementIntersectsElementFilter / clearance on
/// plain data. Revit API calls must run on the Revit UI thread inside an
/// ExternalEvent handler (docs/REVIT-PLUGIN.md, "Calling the Revit API from a
/// modeless window") — never in Task.Run. Only pure computation between API calls
/// may go to a background thread; report progress through <see cref="IProgress{T}"/>.
/// The stub ignores <c>Tolerance</c> and returns simulated pairs; the pane labels
/// completed results as simulated until this service is replaced.
/// <para>Severity contract (round-20 F20-UXW-09): return exactly <c>"Critical"</c> or
/// <c>"Minor"</c> \u2014 the pane colours those two (destructive / warning) and renders any
/// other value Neutral, so a new severity string never silently borrows the critical colour.</para>
/// </summary>
public sealed class ClashScanService
{
    private static readonly (string Severity, string A, string B)[] _demo =
    [
        ("Critical", "Pipe Ø 110", "Wall 220 mm"),
        ("Critical", "Duct 400 × 200", "Beam B2"),
        ("Minor", "Cable tray 200", "Floor +3.600 m"),
        ("Minor", "Column K1", "Partition 120 mm"),
        ("Minor", "Window W-3", "Storefront"),
    ];

    public async Task<IReadOnlyList<ClashResult>> FindClashesAsync(
        ClashScanInput input,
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
            results.Add(new ClashResult($"C-{i + 1:000}", severity, $"{input.SetA}: {a}", $"{input.SetB}: {b}"));
        }

        return results;
    }
}
