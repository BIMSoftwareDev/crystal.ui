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

    /// <summary>The golden folders with the baseline names they are expected to hold (without the extension).</summary>
    public static IEnumerable<object[]> Folders => new[]
    {
        new object[]
        {
            string.Empty,
            VisualRegressionTests.Scenes
                .Select(c => VisualRegressionTests.CaseName((string)c[0], (CrystalThemeVariant)c[1], (int)c[2]))
                .ToArray()
        },
        new object[]
        {
            "views",
            DemoViewGoldenTests.Views.Select(v => ((string)v[0]).ToLowerInvariant()).ToArray()
        },
        new object[]
        {
            "views-dark",
            DemoViewGoldenTests.DarkViews.Select(v => ((string)v[0]).ToLowerInvariant()).ToArray()
        },
        new object[] { "samples", SampleWindowGoldenTests.BaselineNames },
        new object[] { "template", TemplateViewGoldenTests.Baselines },
    };

    [Fact]
    public void No_golden_folder_is_left_out()
    {
        // The empty name is the VisualBaselines folder itself — it holds the scene goldens, not a sub-folder.
        var known = Folders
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
    }

    [Theory]
    [MemberData(nameof(Folders))]
    public void Golden_folder_holds_exactly_the_baselines_of_the_test_cases(string folder, string[] expected)
    {
        var directory = folder.Length == 0 ? BaselinesDir : Path.Combine(BaselinesDir, folder);
        Assert.True(Directory.Exists(directory), $"Missing golden folder: {directory}");

        // Sub-folders recurse (a nested stray golden is stale); the root folder holds the scene
        // baselines plus the sub-folders themselves, so it stays top-level (round-7 F7-QA-09).
        var files = folder.Length == 0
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
