using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Name-referenced coverage inventory guard (round-14 F14-QA-03, honestly relabelled
/// round-15 F15-QA-02): recomputes the name-reference scan behind
/// docs/EXECUTED-COVERAGE.md from the built assembly and fails when the snapshot-only
/// set drifts from the pinned list, so a new public type cannot silently join the
/// snapshot-only tail. The corpus is comment/string-stripped test source: a type named
/// only in a comment or a string literal no longer counts as referenced. This measures
/// name references, not execution (simple names collapse across namespaces/arity and
/// nested types are outside the universe). The snapshot generator and this file are
/// excluded from the scan text, mirroring the inventory doc.
/// </summary>
public class NameReferencedCoverageInventoryTests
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
                           Path.GetFileName(file) != "NameReferencedCoverageInventoryTests.cs" &&
                           !file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                               .Any(segment => segment is "bin" or "obj"))
            .Select(file => StripCommentsAndStrings(File.ReadAllText(file)));
        var blob = string.Join("\n", texts);

        var computed = typeNames
            .Where(name => !Regex.IsMatch(blob, @"\b" + Regex.Escape(name) + @"\b"))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        var docLines = File.ReadAllLines(Path.Combine(root, "docs", "EXECUTED-COVERAGE.md"));
        var start = Array.IndexOf(docLines, "## Snapshot-only types (pinned by NameReferencedCoverageInventoryTests)");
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

    // Removes C# comments and string/char literals (replaced by a space, newlines inside
    // block comments preserved) so a type name mentioned only in prose or a literal does
    // not count as referenced (round-15 F15-QA-02). Handles interpolated/verbatim/raw
    // string prefixes; names inside interpolation holes are dropped with the literal.
    private static string StripCommentsAndStrings(string text)
    {
        var result = new StringBuilder(text.Length);
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == '/' && i + 1 < text.Length && (text[i + 1] == '/' || text[i + 1] == '*'))
            {
                if (text[i + 1] == '/')
                {
                    while (i < text.Length && text[i] != '\n')
                        i++;
                }
                else
                {
                    i += 2;
                    while (i + 1 < text.Length && !(text[i] == '*' && text[i + 1] == '/'))
                    {
                        if (text[i] == '\n')
                            result.Append('\n');
                        i++;
                    }

                    i = Math.Min(i + 2, text.Length);
                }

                result.Append(' ');
                continue;
            }

            var stringStart = StringStart(text, i, out var verbatim, out var rawQuotes);
            if (stringStart >= 0)
            {
                i = SkipString(text, stringStart, verbatim, rawQuotes);
                result.Append(' ');
                continue;
            }

            if (text[i] == '\'')
            {
                var end = SkipCharLiteral(text, i);
                if (end > i)
                {
                    i = end;
                    result.Append(' ');
                    continue;
                }
            }

            result.Append(text[i]);
            i++;
        }

        return result.ToString();
    }

    private static int StringStart(string text, int i, out bool verbatim, out int rawQuotes)
    {
        verbatim = false;
        rawQuotes = 0;
        var j = i;
        while (j < text.Length && j - i < 3 && (text[j] == '$' || text[j] == '@'))
        {
            if (text[j] == '@')
                verbatim = true;
            j++;
        }

        if (j >= text.Length || text[j] != '"')
            return -1;

        var quotes = 0;
        while (j + quotes < text.Length && text[j + quotes] == '"')
            quotes++;
        if (quotes >= 3)
            rawQuotes = quotes;
        return j;
    }

    private static int SkipString(string text, int quote, bool verbatim, int rawQuotes)
    {
        var i = quote;
        if (rawQuotes > 0)
        {
            i += rawQuotes;
            while (i < text.Length)
            {
                if (text[i] == '"')
                {
                    var run = 0;
                    while (i + run < text.Length && text[i + run] == '"')
                        run++;
                    if (run >= rawQuotes)
                        return i + run;
                    i += run;
                }
                else
                {
                    i++;
                }
            }

            return text.Length;
        }

        i++;
        if (verbatim)
        {
            while (i < text.Length)
            {
                if (text[i] == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        i += 2;
                        continue;
                    }

                    return i + 1;
                }

                i++;
            }

            return text.Length;
        }

        while (i < text.Length)
        {
            if (text[i] == '\\')
                i += 2;
            else if (text[i] == '"')
                return i + 1;
            else if (text[i] == '\n')
                return i;
            else
                i++;
        }

        return text.Length;
    }

    private static int SkipCharLiteral(string text, int start)
    {
        var j = start + 1;
        while (j < text.Length && j - start <= 4)
        {
            if (text[j] == '\\')
                j += 2;
            else if (text[j] == '\'')
                return j + 1;
            else if (text[j] == '\n')
                return -1;
            else
                j++;
        }

        return -1;
    }
}
