using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
    private static readonly (string Doc, string Golden)[] ScreenshotPairs =
    [
        ("docs/1.png", "tests/Crystal.UI.Tests/VisualBaselines/views/home.png"),
        ("docs/2.png", "tests/Crystal.UI.Tests/VisualBaselines/views/button.png"),
        ("docs/3.png", "tests/Crystal.UI.Tests/VisualBaselines/views/card.png"),
        ("docs/4.png", "tests/Crystal.UI.Tests/VisualBaselines/views/input.png"),
        ("docs/5.png", "tests/Crystal.UI.Tests/VisualBaselines/views/treeview.png"),
        ("docs/6.png", "tests/Crystal.UI.Tests/VisualBaselines/views/snackbar.png"),
    ];

    [Fact]
    public void Readme_demo_screenshots_match_the_visual_golden_baselines()
    {
        var root = RepoRoot();
        var pairs = ScreenshotPairs;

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

    // Round-23 F23-UXW-07: the enumeration guard behind the byte-identity check
    // above. A numeric docs/*.png that no pair pins, or a README image reference
    // that no pair covers, fails here instead of drifting silently.
    [Fact]
    public void Every_docs_png_is_pinned_and_referenced_by_the_readme()
    {
        var root = RepoRoot();
        var pinned = new HashSet<string>(ScreenshotPairs.Select(pair => Path.GetFileName(pair.Doc)!));
        var docsNames = new HashSet<string>(Directory.GetFiles(Path.Combine(root, "docs"), "*.png")
            .Select(Path.GetFileName)
            .Where(name => name is not null && Regex.IsMatch(name, @"^\d+\.png$"))
            .Select(name => name!));
        Assert.Equal(pinned, docsNames);

        var readme = File.ReadAllText(Path.Combine(root, "README.md"));
        var referenced = new HashSet<string>(Regex.Matches(readme, @"docs/(\d+\.png)")
            .Select(match => match.Groups[1].Value));
        Assert.Equal(pinned, referenced);
    }

    // Round-25 F25-UXW-04: Linux-leg twin of the DemoShellGoldenTests drawer pin (that
    // file only compiles under CRYSTAL_GOLDENS on the Windows leg): the production
    // MainWindow ListView tag binds SelectedItem over the filtered catalogue and must
    // never grow a SelectedIndex binding again (F23-UXW-02 regression shape).
    [Fact]
    public void MainWindow_drawer_ListView_binds_SelectedItem_not_SelectedIndex()
    {
        var root = RepoRoot();
        var mainWindowXaml = File.ReadAllText(Path.Combine(root, "src", "Crystal.UI.Demo", "MainWindow.xaml"));
        var listViewTag = mainWindowXaml.Split("<ListView").FirstOrDefault(segment => segment.Contains("FilteredDemoItems"))?.Split('>')[0] ?? "";
        Assert.Contains("ItemsSource=\"{Binding FilteredDemoItems}\"", listViewTag);
        Assert.Contains("SelectedItem=", listViewTag);
        Assert.DoesNotContain("SelectedIndex=", listViewTag);
    }
    // Round-26 F26-UXW-02: the demo-section bullet promises live Light/Dark switching
    // plus golden-rendered High Contrast in every README (root and localized); the
    // pre-25-C triple-theme instant-check claim must not strand in a translation.
    [Fact]
    public void Readme_demo_bullet_does_not_promise_a_high_contrast_switch()
    {
        var root = RepoRoot();
        foreach (var rel in new[]
        {
            "README.md", "README.de.md", "README.es.md", "README.fr.md", "README.it.md",
            "README.ja.md", "README.ko.md", "README.pl.md", "README.pt-BR.md", "README.ru.md",
            "README.zh-Hans.md", "README.zh-Hant.md",
        })
        {
            var text = File.ReadAllText(Path.Combine(root, rel));
            var bullet = text.Split('\n').FirstOrDefault(line => line.Contains("`0 Sharp`"));
            Assert.True(bullet is not null, $"{rel} carries no demo-section BaseRadius bullet");
            Assert.DoesNotContain("Light / Dark / High Contrast", bullet);
        }
    }

    // Round-27 F27-UXW-02: demo framework labels name the current target framework;
    // a stale ".NET 8" / net8.0 label must not strand in a rendered golden.
    [Fact]
    public void Demo_views_do_not_label_the_framework_as_net8()
    {
        var root = RepoRoot();
        var viewsDir = Path.Combine(root, "src", "Crystal.UI.Demo", "Views");
        var files = Directory.EnumerateFiles(viewsDir, "*.xaml", SearchOption.AllDirectories).ToArray();
        Assert.True(files.Length >= 10,
            $"Demo view scan enumerated only {files.Length} xaml files (round-27 F27-UXW-02)");
        foreach (var file in files)
        {
            var text = File.ReadAllText(file);
            Assert.DoesNotContain(".NET 8", text);
            Assert.DoesNotContain("net8.0", text);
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
