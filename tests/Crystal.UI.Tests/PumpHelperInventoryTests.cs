using System.IO;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-19 F19-QA-03, widened round-20 F20-QA-10: every Dispatcher pump helper
/// lives in StaRunner - no test file may reintroduce a local pump helper under any name
/// (void Pump...), drive frames directly (DispatcherFrame/PushFrame), or use a
/// frame-count-only pump loop (250 instantly-pumped frames elapse in ~0 ms of
/// wall-clock time and outrun timer/Task.Delay-gated conditions). The one measured
/// exception is StartupPerformanceTests, whose single-frame pumps are the probe itself.</summary>
public class PumpHelperInventoryTests
{
    [Fact]
    public void Pump_helpers_are_centralized_in_StaRunner()
    {
        var root = Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests");
        var offenders = new List<string>();
        var enumerated = 0;
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            enumerated++;
            var fileName = Path.GetFileName(file);
            if (string.Equals(fileName, "StaRunner.cs", StringComparison.Ordinal)
                || string.Equals(fileName, "PumpHelperInventoryTests.cs", StringComparison.Ordinal))
                continue;

            var measuredException = string.Equals(fileName, "StartupPerformanceTests.cs", StringComparison.Ordinal);
            var lineNo = 0;
            foreach (var line in File.ReadLines(file))
            {
                lineNo++;
                if (line.Contains("void PumpUntil")
                    || line.Contains("void PumpFrames")
                    || line.Contains("void PumpBackgroundPasses")
                    || line.Contains("i < 250 && !condition()")
                    || (!measuredException
                        && (line.Contains("void Pump")
                            || line.Contains("DispatcherFrame")
                            || line.Contains("PushFrame"))))
                {
                    offenders.Add($"{Path.GetFileName(file)}:{lineNo}");
                }
            }
        }

        Assert.True(enumerated >= 64, $"Pump-helper scan enumerated only {enumerated} test files - an emptied or moved tree must fail loud, not pass vacuously (round-21 F21-QA-08)");
        Assert.True(offenders.Count == 0, "Per-file pump helpers reappeared: " + string.Join(", ", offenders));
    }
}

