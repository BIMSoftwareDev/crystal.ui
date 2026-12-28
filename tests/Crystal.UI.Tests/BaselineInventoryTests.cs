#if CRYSTAL_GOLDENS
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Crystal.UI.Tests.Visual;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Guards the golden image folders against stale files (round-5 F5-QA-08): every PNG under VisualBaselines has
/// to be the baseline of a test case of this target framework, and every test case has to have its PNG (the
/// golden test itself fails when the file is missing). Without this guard a golden of a renamed or removed
/// test stays in the repository forever.
/// </summary>
public class BaselineInventoryTests
{
    private static string BaselinesDir =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines");

    /// <summary>The baseline names a golden folder is expected to hold (without the extension),
    /// derived from the same code the golden cases use (never from the folder itself).</summary>
    private static string[] ExpectedFor(string folder) => folder switch
    {
        "" => VisualRegressionTests.Scenes
            .Select(c => VisualRegressionTests.CaseName((string)c[0], (CrystalThemeVariant)c[1], (int)c[2]))
            .ToArray(),
        "views" => DemoViewGoldenTests.Views.Select(v => ((string)v[0]).ToLowerInvariant()).ToArray(),
        "views-dark" => DemoViewGoldenTests.DarkViews.Select(v => ((string)v[0]).ToLowerInvariant()).ToArray(),
        "samples" => SampleWindowGoldenTests.BaselineNames,
        "template" => TemplateViewGoldenTests.Baselines,
        "net10" => VisualRegressionTests.Scenes
            .Select(c => VisualRegressionTests.CaseName((string)c[0], (CrystalThemeVariant)c[1], (int)c[2]))
            .ToArray(),
        "views-narrow" => new[] { "input-narrow" },
        "chrome" => CrystalWindowChromeGoldenTests.CaseNames,
        "net10/views" => DemoViewGoldenTests.Views.Select(v => ((string)v[0]).ToLowerInvariant()).ToArray(),
        "net10/views-dark" => DemoViewGoldenTests.DarkViews.Select(v => ((string)v[0]).ToLowerInvariant()).ToArray(),
        "net10/samples" => SampleWindowGoldenTests.BaselineNames,
        "net10/template" => TemplateViewGoldenTests.Baselines,
        "net10/views-narrow" => new[] { "input-narrow" },
        "net10/chrome" => CrystalWindowChromeGoldenTests.CaseNames,
        _ => throw new ArgumentOutOfRangeException(nameof(folder), folder, "Unknown golden folder."),
    };

    // The theory passes only the folder key (round-12 F12-QA-01): passing the whole expected
    // array as an argument made xUnit truncate the display name, so changes beyond the cut
    // stayed invisible to the pinned test-name gate. The key is short and stable.
    public static IEnumerable<object[]> FolderKeys => new[]
    {
        "", "views", "views-dark", "samples", "template", "net10",
        "views-narrow", "chrome",
        "net10/views", "net10/views-dark", "net10/samples", "net10/template", "net10/views-narrow", "net10/chrome"
    }.Select(f => new object[] { f });

    // Independent size pins (round-15 F15-QA-09): expected names are derived from the case
    // lists, so deleting a case together with its PNG kept this inventory green. The counts
    // are pinned here separately; growing a folder is a deliberate edit to this table.
    private static readonly Dictionary<string, int> PinnedCounts = new(StringComparer.Ordinal)
    {
        [""] = 21, ["views"] = 30, ["views-dark"] = 30, ["samples"] = 4, ["template"] = 2, ["net10"] = 21,
        ["views-narrow"] = 1, ["chrome"] = 3,
        ["net10/views"] = 30, ["net10/views-dark"] = 30, ["net10/samples"] = 4, ["net10/template"] = 2,
        ["net10/views-narrow"] = 1, ["net10/chrome"] = 3,
    };

    [Fact]
    public void No_golden_folder_is_left_out()
    {
        // The empty name is the VisualBaselines folder itself — it holds the scene goldens, not a sub-folder.
        var known = FolderKeys
            .Select(f => (string)f[0])
            .Where(n => n.Length > 0)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        var onDisk = Directory.EnumerateDirectories(BaselinesDir, "*", SearchOption.AllDirectories)
            .Select(d => Path.GetRelativePath(BaselinesDir, d).Replace('\\', '/'))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(known, onDisk);

        // A committed *.actual.png is a failed golden somebody forgot to delete. Safe to assert
        // now: golden tests write actuals under TestResults/actual-goldens, not beside baselines
        // (round-8 F8-QA-05).
        var actuals = Directory.EnumerateFiles(BaselinesDir, "*.actual.png", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(BaselinesDir, f).Replace('\\', '/'))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        Assert.True(actuals.Length == 0,
            "Committed golden failure artifacts must not be in the repository: " + string.Join(", ", actuals));

        // Same for snapshot actuals (round-15 F15-ARCH-08): PublicApiSnapshotTests writes
        // PublicApi.snapshot.actual.txt under the root TestResults area, never beside the baseline.
        var testsDir = Directory.GetParent(BaselinesDir)!.FullName;
        var textActuals = Directory.EnumerateFiles(testsDir, "*.actual.txt", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Select(f => Path.GetRelativePath(testsDir, f).Replace('\\', '/'))
            .ToArray();
        Assert.True(textActuals.Length == 0,
            "Committed snapshot failure artifacts must not be in the repository: " + string.Join(", ", textActuals));
    }

    [Theory]
    [MemberData(nameof(FolderKeys))]
    public void Golden_folder_holds_exactly_the_baselines_of_the_test_cases(string folder)
    {
        var expected = ExpectedFor(folder);
        Assert.Equal(PinnedCounts[folder], expected.Length);
        var directory = folder.Length == 0 ? BaselinesDir : Path.Combine(BaselinesDir, folder);
        Assert.True(Directory.Exists(directory), $"Missing golden folder: {directory}");

        // Sub-folders recurse (a nested stray golden is stale); the root folder and its net10
        // twin hold the scene baselines plus the sub-folders themselves, so both stay top-level
        // (round-7 F7-QA-09; the net10 twin joined in round-20 F20-QA-03).
        var files = folder.Length == 0 || folder == "net10"
            ? Directory.GetFiles(directory, "*.png")
            : Directory.EnumerateFiles(directory, "*.png", SearchOption.AllDirectories);
        var onDisk = files
            .Select(f => Path.GetRelativePath(directory, f).Replace('\\', '/'))
            .Select(n => n.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? n[..^4] : n)
            .Where(n => !n.EndsWith(".actual", StringComparison.Ordinal))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        var wanted = expected.OrderBy(n => n, StringComparer.Ordinal).ToArray();

        var stale = onDisk.Except(wanted).ToArray();
        var missing = wanted.Except(onDisk).ToArray();
        Assert.True(
            stale.Length == 0 && missing.Length == 0,
            $"Golden folder '{folder}': stale [{string.Join(", ", stale)}], missing [{string.Join(", ", missing)}]");
    }
}
#endif
