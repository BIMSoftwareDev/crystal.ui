using System.IO;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// The README is translated (README.ru.md, README.zh-Hans.md, ...). A translation follows the sections of
/// README.md — the same sequence of ## and ### headings — and every README links to every other one.
/// A section added to README.md without the translations fails here.
/// </summary>
public class ReadmeLocalizationTests
{
    private static List<string> Headings(string path)
    {
        var headings = new List<string>();
        var inFence = false;

        foreach (var line in File.ReadAllLines(path))
        {
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                inFence = !inFence;
                continue;
            }

            if (inFence)
                continue;

            if (line.StartsWith("### ", StringComparison.Ordinal))
                headings.Add("###");
            else if (line.StartsWith("## ", StringComparison.Ordinal))
                headings.Add("##");
        }

        return headings;
    }

    private static List<string> FencedBlocks(string path)
    {
        var blocks = new List<string>();
        var current = new System.Text.StringBuilder();
        var inFence = false;

        foreach (var line in File.ReadAllLines(path))
        {
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                if (inFence)
                {
                    blocks.Add(current.ToString());
                    current.Clear();
                }

                inFence = !inFence;
                continue;
            }

            if (inFence)
                current.AppendLine(line);
        }

        return blocks;
    }

    private static List<string> LinkTargets(string path)
    {
        var text = File.ReadAllText(path);
        var targets = new List<string>();

        foreach (System.Text.RegularExpressions.Match match in _linkRegex.Matches(text))
        {
            var target = match.Groups[1].Value;

            // In-page anchors follow the translated headings; the links between the READMEs themselves
            // are checked by Every_readme_links_to_every_other_readme.
            if (target.StartsWith("#", StringComparison.Ordinal) || _readmeLinkRegex.IsMatch(target))
                continue;

            targets.Add(target);
        }

        targets.Sort(StringComparer.Ordinal);
        return targets;
    }

    private static readonly System.Text.RegularExpressions.Regex _linkRegex =
        new(@"\]\(([^)\s]+)\)", System.Text.RegularExpressions.RegexOptions.Compiled);

    private static readonly System.Text.RegularExpressions.Regex _readmeLinkRegex =
        new(@"^README(\.[A-Za-z-]+)?\.md$", System.Text.RegularExpressions.RegexOptions.Compiled);

    private static List<string> Translations()
    {
        return Directory
            .EnumerateFiles(RepoPaths.Root, "README.*.md")
            .Select(f => Path.GetFileName(f)!)
            .OrderBy(f => f, StringComparer.Ordinal)
            .ToList();
    }

    [Fact]
    public void Translations_exist()
    {
        Assert.Equal(
            new[]
            {
                "README.de.md", "README.es.md", "README.fr.md", "README.it.md", "README.ja.md", "README.ko.md",
                "README.pl.md", "README.pt-BR.md", "README.ru.md", "README.zh-Hans.md", "README.zh-Hant.md",
            },
            Translations());
    }

    [Fact]
    public void Every_translation_has_the_sections_of_the_english_readme()
    {
        var english = Headings(Path.Combine(RepoPaths.Root, "README.md"));
        Assert.NotEmpty(english);

        foreach (var translation in Translations())
        {
            var headings = Headings(Path.Combine(RepoPaths.Root, translation));
            Assert.Equal(english, headings);
        }
    }

    [Fact]
    public void Every_translation_has_the_code_blocks_of_the_english_readme()
    {
        var english = FencedBlocks(Path.Combine(RepoPaths.Root, "README.md"));
        Assert.NotEmpty(english);

        foreach (var translation in Translations())
        {
            var blocks = FencedBlocks(Path.Combine(RepoPaths.Root, translation));
            Assert.Equal(english, blocks);
        }
    }

    [Fact]
    public void Every_translation_has_the_link_targets_of_the_english_readme()
    {
        var english = LinkTargets(Path.Combine(RepoPaths.Root, "README.md"));
        Assert.NotEmpty(english);

        foreach (var translation in Translations())
        {
            var targets = LinkTargets(Path.Combine(RepoPaths.Root, translation));
            Assert.Equal(english, targets);
        }
    }

    [Fact]
    public void Every_readme_links_to_every_other_readme()
    {
        var root = RepoPaths.Root;
        var files = new[] { "README.md" }.Concat(Translations()).ToList();

        foreach (var file in files)
        {
            var text = File.ReadAllText(Path.Combine(root, file));

            foreach (var other in files)
            {
                if (other == file)
                    continue;

                Assert.Contains("(" + other + ")", text);
            }
        }
    }
    // Round-18 F18-I18N-03: prose drift the heading/fence/link pins cannot see -
    // every README carries the same number of package-name mentions as the English
    // original and the 1.1.0 migration-notes token.
    [Fact]
    public void Every_translation_carries_the_install_instruction_and_the_1_1_0_mention()
    {
        var english = File.ReadAllText(Path.Combine(RepoPaths.Root, "README.md"));
        var expected = CountOccurrences(english, "BIMSoftwareDev.Crystal.UI");
        Assert.Contains("1.1.0", english);

        foreach (var translation in Translations())
        {
            var text = File.ReadAllText(Path.Combine(RepoPaths.Root, translation));
            Assert.Equal(expected, CountOccurrences(text, "BIMSoftwareDev.Crystal.UI"));
            Assert.Contains("1.1.0", text);
        }
    }

    [Fact]
    public void Every_readme_names_only_the_fork_package_in_the_install_instruction()
    {
        // Round-19 F19-DOCS-01/F19-I18N-01: the translated quick-starts carried a stale
        // sentence installing the upstream `Crystal.UI` package next to the correct
        // BIMSoftwareDev.Crystal.UI one. The backticked `Crystal.UI` mentions are pinned
        // to the English count (the migration line and the project list) in every README.
        var english = File.ReadAllText(Path.Combine(RepoPaths.Root, "README.md"));
        var expected = CountOccurrences(english, "`Crystal.UI`");
        Assert.NotEqual(0, expected);

        foreach (var translation in Translations())
        {
            var text = File.ReadAllText(Path.Combine(RepoPaths.Root, translation));
            Assert.Equal(expected, CountOccurrences(text, "`Crystal.UI`"));
        }
    }

    [Fact]
    public void Every_translation_has_the_key_features_tail_and_the_comparison_table()
    {
        // Round-19 F19-DOCS-02/F19-I18N-01: the last two Key-features bullets, the
        // "Why a fork?" paragraph and the comparison table were missing from every
        // translation. The bullet count in the Key-features section and the table
        // separator are structural (language-independent) pins.
        var english = Path.Combine(RepoPaths.Root, "README.md");
        var expected = KeyFeaturesBulletCount(english);
        Assert.NotEqual(0, expected);
        Assert.Contains("| --- | --- | --- | --- | --- | --- |", File.ReadAllText(english));

        foreach (var translation in Translations())
        {
            var path = Path.Combine(RepoPaths.Root, translation);
            Assert.Equal(expected, KeyFeaturesBulletCount(path));
            Assert.Contains("| --- | --- | --- | --- | --- | --- |", File.ReadAllText(path));
        }
    }

    [Fact]
    public void Every_translation_carries_the_english_net48_and_revit2024_counts()
    {
        // Round-22 F22-I18N-01: net48 / Revit 2024 may appear only in the 2.0.0 removal
        // sentence; a translation still selling the 1.x matrix drifts from the English counts.
        var english = File.ReadAllText(Path.Combine(RepoPaths.Root, "README.md"));
        var net48 = CountOccurrences(english, "net48");
        var revit2024 = CountOccurrences(english, "Revit 2024");
        Assert.NotEqual(0, net48);
        // Round-24 F24-I18N-01: the headline target tokens ride the same equality pin.
        var net10 = CountOccurrences(english, "net10.0-windows");
        var revit2025_5 = CountOccurrences(english, "2025.5");
        Assert.NotEqual(0, net10);
        Assert.NotEqual(0, revit2025_5);
        // Round-26 F26-I18N-01: headline-segment counts (before the CI badge) are pinned
        // too, for every translation and for the generated nuget README.
        var englishHeadline = english.Split(new[] { "[![CI]" }, StringSplitOptions.None)[0];
        var headlineNet10 = CountOccurrences(englishHeadline, "net10.0-windows");
        var headline2025_5 = CountOccurrences(englishHeadline, "2025.5");
        // Round-28 F28-QA-05: the English headline counts are pinned as literals
        // (1/1) and the CI badge occurs exactly once per README before it bounds
        // the segment - anchored here and in the bump gate alike, so a coordinated
        // EN + satellite removal cannot move every reference together.
        Assert.Equal(1, headlineNet10);
        Assert.Equal(1, headline2025_5);
        Assert.Equal(1, CountOccurrences(english, "[![CI]"));

        foreach (var translation in Translations())
        {
            var text = File.ReadAllText(Path.Combine(RepoPaths.Root, translation));
            Assert.Equal(net48, CountOccurrences(text, "net48"));
            Assert.Equal(revit2024, CountOccurrences(text, "Revit 2024"));
            Assert.Equal(net10, CountOccurrences(text, "net10.0-windows"));
            Assert.Equal(revit2025_5, CountOccurrences(text, "2025.5"));
            Assert.Equal(1, CountOccurrences(text, "[![CI]"));
            var headline = text.Split(new[] { "[![CI]" }, StringSplitOptions.None)[0];
            Assert.Equal(headlineNet10, CountOccurrences(headline, "net10.0-windows"));
            Assert.Equal(headline2025_5, CountOccurrences(headline, "2025.5"));
        }

        var nugetEnglish = File.ReadAllText(Path.Combine(RepoPaths.Root, "README-nuget-eng.md"));
        Assert.Equal(1, CountOccurrences(nugetEnglish, "[![CI]"));
        var nugetHeadline = nugetEnglish.Split(new[] { "[![CI]" }, StringSplitOptions.None)[0];
        Assert.Equal(headlineNet10, CountOccurrences(nugetHeadline, "net10.0-windows"));
        Assert.Equal(headline2025_5, CountOccurrences(nugetHeadline, "2025.5"));
    }

    private static int KeyFeaturesBulletCount(string path)
    {
        // The Key-features section is the third ## heading in every README (the heading
        // sequence itself is pinned by the sections fact above).
        var lines = File.ReadAllLines(path);
        var headings = new List<int>();
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("## ", StringComparison.Ordinal))
                headings.Add(i);
        }

        Assert.True(headings.Count >= 3);
        var start = headings[2];
        var end = headings.Count > 3 ? headings[3] : lines.Length;
        var count = 0;
        for (var i = start; i < end; i++)
        {
            if (lines[i].StartsWith("- **", StringComparison.Ordinal))
                count++;
        }

        return count;
    }

    [Fact]
    public void Every_readme_indexes_the_same_audit_rounds()
    {
        // Round-19 F19-DOCS-03: the Documentation audit-round index froze at round 13 in
        // all READMEs. Every README carries the same number of audit-round links as the
        // English one, so a future round added to English alone fails here.
        var english = File.ReadAllText(Path.Combine(RepoPaths.Root, "README.md"));
        var expected = CountOccurrences(english, "AUDIT-2026-12-round");
        Assert.NotEqual(0, expected);

        foreach (var translation in Translations())
        {
            var text = File.ReadAllText(Path.Combine(RepoPaths.Root, translation));
            Assert.Equal(expected, CountOccurrences(text, "AUDIT-2026-12-round"));
        }
    }

    private static int CountOccurrences(string text, string token)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(token, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += token.Length;
        }

        return count;
    }

}
