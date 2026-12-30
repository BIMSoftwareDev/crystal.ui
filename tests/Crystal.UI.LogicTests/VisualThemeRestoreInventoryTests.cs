using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>Round-22 F22-QA-10: a visual golden file that applies a theme must restore
/// it in a finally block (SetTheme(initial)), so a forgotten restore cannot
/// misattribute later golden failures to the wrong theme. The definition site
/// (VisualTestHost.UseTheme) and the scene builder (DemoViewScene.Build, whose callers
/// restore) are the two pinned exclusions; they must stay present so a rename cannot
/// silently drop a file out of the inventory.</summary>
public sealed class VisualThemeRestoreInventoryTests
{
    private static readonly string[] ExcludedFiles = ["DemoViewScene.cs", "VisualTestHost.cs"];

    [Fact]
    public void Visual_files_that_apply_a_theme_restore_it_in_finally()
    {
        var root = RepoRoot();
        var files = Directory.EnumerateFiles(Path.Combine(root, "tests", "Crystal.UI.Tests", "Visual"), "*.cs")
            .Concat(new[] { Path.Combine(root, "tests", "Crystal.UI.Tests", "VisualRegressionTests.cs") })
            .Where(File.Exists)
            .ToArray();

        var offenders = new List<string>();
        var themed = 0;
        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            if (ExcludedFiles.Contains(name, StringComparer.Ordinal))
                continue;

            var text = File.ReadAllText(file);
            if (!text.Contains("UseTheme(") && !text.Contains("SetTheme("))
                continue;

            themed++;
            if (!text.Contains("finally") || !text.Contains("SetTheme(initial)"))
                offenders.Add(name);
        }

        Assert.True(themed >= 5,
            $"Theme-restore scan enumerated only {themed} themed visual files - an emptied or moved tree must fail loud, not pass vacuously (round-22 F22-QA-10)");
        Assert.True(offenders.Count == 0,
            "Visual files apply a theme without a finally SetTheme(initial) restore: " + string.Join(", ", offenders));
        foreach (var excluded in ExcludedFiles)
        {
            Assert.Contains(files, f => string.Equals(Path.GetFileName(f), excluded, StringComparison.Ordinal));
        }
    }

    private static string RepoRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir is not null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }
        }

        throw new DirectoryNotFoundException("Crystal.UI.slnx not found above the test host directory");
    }
}
