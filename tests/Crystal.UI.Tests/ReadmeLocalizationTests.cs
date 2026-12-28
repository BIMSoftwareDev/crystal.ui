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
