using System;
using System.IO;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Guide snippet pins for docs/REVIT-PLUGIN.md (round-13 F13-CON-03/F13-DOCS-01): the section-5
/// handler and pane snippets must stay in sync with the shipped template \u2014 a misspelled input
/// type or the pre-12-A one-argument raiser call fails here instead of on a consumer's first
/// compile. Pure filesystem/string checks, so the pin runs on any OS.
/// </summary>
public sealed class RevitPluginGuideTests
{
    [Fact]
    public void Revit_plugin_guide_snippets_match_the_shipped_template_shape()
    {
        var guide = File.ReadAllText(Path.Combine(RepoRoot(), "docs", "REVIT-PLUGIN.md"));

        Assert.DoesNotContain("Claash", guide);
        Assert.DoesNotContain("raiser(this)", guide);
        Assert.Contains("raiser(this, input)", guide);
        Assert.Contains("CaptureInput()", guide);
        Assert.Contains("ClashScanInput", guide);
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "templates", "crystal-revit-plugin")) &&
                File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory}");
    }
}
