using System;
using System.IO;
using System.Linq;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Round-17 F17-UXW-01/F17-UXW-02 guard: the six README demo screenshots are byte-identical
/// copies of the current demo golden baselines, so a demo rename or copy change refreshes the
/// README images in the same commit instead of leaving the hero picture showing a stale
/// package id, URL or control set. Pure filesystem checks, so the pin runs on any OS.
/// </summary>
public sealed class ReadmeScreenshotParityTests
{
    [Fact]
    public void Readme_demo_screenshots_match_the_visual_golden_baselines()
    {
        var root = RepoRoot();
        (string Doc, string Golden)[] pairs =
        {
            ("docs/1.png", "tests/Crystal.UI.Tests/VisualBaselines/views/home.png"),
            ("docs/2.png", "tests/Crystal.UI.Tests/VisualBaselines/views/button.png"),
            ("docs/3.png", "tests/Crystal.UI.Tests/VisualBaselines/views/card.png"),
            ("docs/4.png", "tests/Crystal.UI.Tests/VisualBaselines/views/input.png"),
            ("docs/5.png", "tests/Crystal.UI.Tests/VisualBaselines/views/treeview.png"),
            ("docs/6.png", "tests/Crystal.UI.Tests/VisualBaselines/views/snackbar.png"),
        };

        foreach (var (doc, golden) in pairs)
        {
            var docPath = Path.Combine(root, doc);
            var goldenPath = Path.Combine(root, golden);
            Assert.True(File.Exists(docPath), $"Missing README screenshot {doc}");
            Assert.True(File.Exists(goldenPath), $"Missing golden baseline {golden}");
            Assert.True(
                File.ReadAllBytes(docPath).SequenceEqual(File.ReadAllBytes(goldenPath)),
                $"{doc} must be byte-identical to its golden baseline {golden} (F17-UXW-01)");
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
