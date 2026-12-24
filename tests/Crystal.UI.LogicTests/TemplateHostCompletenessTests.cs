using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Completeness guard for the TemplateHost compile graph (round-12 F12-ARCH-04): every
/// template source file is either linked into tests/Crystal.UI.TemplateHost or named in
/// the explicit Revit-only exclusion list below - a new template file silently missing
/// from the host (and therefore from every golden/ViewModel guard) fails here instead.
/// Pure filesystem/string checks, so the guard runs on any OS.
/// </summary>
public sealed class TemplateHostCompletenessTests
{
    // Template files deliberately NOT compiled by TemplateHost: Revit-API-bound sources
    // (the host references no Autodesk.Revit.* assembly) plus the net48-only shims.
    private static readonly string[] RevitOnlyFiles =
    [
        "ClashPaneProvider.cs",
        "ClashSearchHandler.cs",
        "NetFrameworkShims.cs",
        "PaneIds.cs",
        "PluginApplication.cs",
        "RevitThemeSync.cs",
        "ShowClashPaneCommand.cs",
    ];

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

    [Fact]
    public void Every_template_source_is_linked_into_TemplateHost_or_explicitly_excluded()
    {
        var root = RepoRoot();
        var templateDir = Path.Combine(root, "templates", "crystal-revit-plugin");
        var hostProject = Path.Combine(root, "tests", "Crystal.UI.TemplateHost", "Crystal.UI.TemplateHost.csproj");
        var project = File.ReadAllText(hostProject);

        var linked = Regex.Matches(project, "<Compile Include=\"([^\"]+)\"")
            .Select(m => Path.GetFileName(m.Groups[1].Value.Replace('\\', '/')))
            .ToHashSet(StringComparer.Ordinal);

        var onDisk = Directory.EnumerateFiles(templateDir, "*.cs")
            .Select(Path.GetFileName)
            .ToHashSet(StringComparer.Ordinal)!;

        var unaccounted = onDisk.Except(linked).Except(RevitOnlyFiles).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(unaccounted.Length == 0, $"Template files neither linked into TemplateHost nor excluded: {string.Join(", ", unaccounted)}");

        var staleExclusions = RevitOnlyFiles.Where(n => !onDisk.Contains(n)).ToArray();
        Assert.True(staleExclusions.Length == 0, $"Exclusions no longer on disk: {string.Join(", ", staleExclusions)}");

        var missingLinks = linked.Where(n => !onDisk.Contains(n)).ToArray();
        Assert.True(missingLinks.Length == 0, $"TemplateHost links missing template files: {string.Join(", ", missingLinks)}");
    }
}
