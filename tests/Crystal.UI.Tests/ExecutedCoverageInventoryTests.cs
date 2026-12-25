using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Executed-coverage inventory guard (round-14 F14-QA-03): recomputes the name-reference
/// scan behind docs/EXECUTED-COVERAGE.md from the built assembly and fails when the
/// snapshot-only set drifts from the pinned list, so a new public type cannot silently
/// join the snapshot-only tail. The snapshot generator and this file are excluded from
/// the scan text, mirroring the inventory doc.
/// </summary>
public class ExecutedCoverageInventoryTests
{
    private static string RepoRoot()
    {
        // The net48 test host runs from the SDK folder, so walking up from the base
        // directory never reaches the checkout there; the working directory does.
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            for (var i = 0; i < 12 && dir is not null; i++, dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")) &&
                    Directory.Exists(Path.Combine(dir.FullName, "tests")))
                {
                    return dir.FullName;
                }
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory} or {Directory.GetCurrentDirectory()}");
    }

    [Fact]
    public void Snapshot_only_public_types_match_the_checked_in_inventory()
    {
        var root = RepoRoot();

        var typeNames = typeof(CrystalTheme).Assembly.GetExportedTypes()
            .Where(type => !type.IsNested)
            .Select(type => type.Name)
            .Select(name => name.Split('`')[0])
            .ToHashSet(StringComparer.Ordinal);

        var texts = Directory.EnumerateFiles(Path.Combine(root, "tests"), "*.cs", SearchOption.AllDirectories)
            .Where(file => Path.GetFileName(file) != "PublicApiSnapshotTests.cs" &&
                           Path.GetFileName(file) != "ExecutedCoverageInventoryTests.cs" &&
                           !file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                               .Any(segment => segment is "bin" or "obj"))
            .Select(File.ReadAllText);
        var blob = string.Join("\n", texts);

        var computed = typeNames
            .Where(name => !Regex.IsMatch(blob, @"\b" + Regex.Escape(name) + @"\b"))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        var docLines = File.ReadAllLines(Path.Combine(root, "docs", "EXECUTED-COVERAGE.md"));
        var start = Array.IndexOf(docLines, "## Snapshot-only types (pinned by ExecutedCoverageInventoryTests)");
        Assert.True(start >= 0, "docs/EXECUTED-COVERAGE.md lacks the pinned snapshot-only section");
        var pinned = new List<string>();
        for (var i = start + 1; i < docLines.Length && !docLines[i].StartsWith("## ", StringComparison.Ordinal); i++)
        {
            var line = docLines[i].Trim();
            if (line.Length > 0)
            {
                pinned.Add(line);
            }
        }

        Assert.True(pinned.SequenceEqual(computed, StringComparer.Ordinal),
            $"Snapshot-only inventory drift (docs/EXECUTED-COVERAGE.md). Only in doc: [{string.Join(", ", pinned.Except(computed).Take(20))}]. Only computed: [{string.Join(", ", computed.Except(pinned).Take(20))}]. Counts: doc={pinned.Count}, computed={computed.Length}. Execute the type in a test or update the inventory deliberately.");
        Assert.NotEmpty(computed);
    }
}
