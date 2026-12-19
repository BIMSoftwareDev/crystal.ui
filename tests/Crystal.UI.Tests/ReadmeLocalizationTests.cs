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
}
