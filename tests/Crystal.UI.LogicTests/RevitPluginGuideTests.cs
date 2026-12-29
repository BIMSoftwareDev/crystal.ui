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

        // Round-14 DOCS-02/CON-01/CON-02 pins: the completion wording, the guarded raise
        // helper, the section-6 placement call, the Templates package README variant
        // truth and the upgrade procedure's effective-variant/file-list completeness.
        Assert.Contains("ToString(CultureInfo.CurrentCulture)", guide);
        Assert.Contains("(simulated results).", guide);
        Assert.DoesNotContain("internal bool TryRaiseFor(ClashPaneViewModel viewModel, ClashScanInput input) =>", guide);
        Assert.Contains("_pending.AddAndRaise(raise, () => Event.Raise() == ExternalEventRequest.Accepted)", guide);
        Assert.Contains("WindowPlacement.For(\"ClashResultsWindow\")", guide);
        Assert.Contains("ClashCsvExport.cs", guide);
        Assert.Contains("NetFrameworkShims.cs", guide);
        Assert.Contains("effective variant", guide);
        Assert.Contains("same `-n` project name", guide);

        // Round-16 DOCS/CON pins: the injected-construction chain, the disposed
        // double-check + DisposeEvent, the theme-sync idempotence guard, the
        // deleted SearchWiring type and the lock-file enabling step.
        Assert.Contains("(vm, input) => searchHandler.TryRaiseFor(vm, input)", guide);
        Assert.DoesNotContain("new ClashPaneProvider()", guide);
        Assert.DoesNotContain("new ClashPaneView()", guide);
        Assert.DoesNotContain("SearchWiring", guide);
        Assert.Contains("Volatile.Write(ref _disposed, true)", guide);
        Assert.Contains("void DisposeEvent()", guide);
        Assert.Contains("_attached", guide);
        Assert.Contains("DefaultOwnerHandle", guide);
        Assert.Contains("RestorePackagesWithLockFile", guide);

        // Round-18 F18-CON-01 pins: the default variant must not claim Revit 2027 support
        // (it compiles against the 2025.4.60 API; Revit 2027 uses --revit2027).
        Assert.Contains("does not claim it as the Revit 2027 build (round-18 F18-CON-01)", guide);
        Assert.DoesNotContain("so the default plugin binary\nloads there. `--revit2027` generates", guide);

        var pluginReadme = File.ReadAllText(Path.Combine(RepoRoot(), "templates", "crystal-revit-plugin", "README.md"));
        Assert.DoesNotContain("The default (.NET 10) build targets Revit 2027", pluginReadme);
        Assert.Contains("2025.4.60` API packages; Revit 2027 uses the `--revit2027` variant", pluginReadme);
        Assert.DoesNotContain("--net8", pluginReadme);
        Assert.DoesNotContain("--revit2024", pluginReadme);

        var templatesReadme = File.ReadAllText(Path.Combine(RepoRoot(), "templates", "README.md"));
        Assert.Contains("--revit2027` > default", templatesReadme);
        Assert.DoesNotContain("default Revit 2025/2026 (.NET 8)", templatesReadme);
        Assert.DoesNotContain("--net8", templatesReadme);
        Assert.DoesNotContain("--revit2024", templatesReadme);

        // Round-19 CON/UXW pins: the --revit2027 execution caveat (guide and generated
        // README), the per-variant LangVersion 12 for net8/net48 (guide + template csproj),
        // the templates README not-on-nuget.org lead, the .addin comment scope, the en-US
        // template validation copy and the sample severity naming.
        Assert.Contains("consumer's Revit 2027 smoke test", guide);
        Assert.Contains("`LangVersion` 13.0", guide);
        Assert.Contains("your Revit 2027 smoke test", pluginReadme);
        Assert.DoesNotContain("Revit 2027 and the 2025.5", templatesReadme);
        Assert.True(
            templatesReadme.IndexOf("Not on nuget.org yet", StringComparison.Ordinal) <
            templatesReadme.IndexOf("dotnet new install .\\templates\\crystal-revit-plugin", StringComparison.Ordinal));

        var templateCsproj = File.ReadAllText(Path.Combine(RepoRoot(), "templates", "crystal-revit-plugin", "CrystalRevitPlugin.csproj"));
        Assert.DoesNotContain("Revit 2027 and the 2025.5", templateCsproj);
        Assert.Contains("<LangVersion>13.0</LangVersion>", templateCsproj);

        var addin = File.ReadAllText(Path.Combine(RepoRoot(), "templates", "crystal-revit-plugin", "CrystalRevitPlugin.addin"));
        Assert.Contains("default .NET 10 build", addin);

        var paneViewModel = File.ReadAllText(Path.Combine(RepoRoot(), "templates", "crystal-revit-plugin", "ClashPaneViewModel.cs"));
        Assert.DoesNotContain("millimetres", paneViewModel);
        Assert.DoesNotContain("different  sets", paneViewModel);

        var sampleReadme = File.ReadAllText(Path.Combine(RepoRoot(), "samples", "CrystalClashRevitDemo", "README.md"));
        Assert.DoesNotContain("Needs review", sampleReadme);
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
