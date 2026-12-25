using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// The repository is English-only: Russian text lives in the localization files alone.
/// This guard scans every text file for Cyrillic characters and reports offenders.
/// </summary>
public class EnglishOnlyTests
{
    private static readonly Regex _cyrillic = new(@"[\u0400-\u04FF]", RegexOptions.Compiled);

    /// <summary>Text files scanned by the guard (binaries and build output are skipped).</summary>
    private static readonly HashSet<string> _textExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".cs", ".xaml", ".md", ".py", ".json", ".csproj", ".props", ".targets",
        ".yml", ".yaml", ".html", ".css", ".svg", ".txt", ".addin", ".slnx", ".resx",
        ".config", ".editorconfig", ".gitignore", ".gitattributes",
        ".xml", ".ps1", ".sh", ".bat", ".cmd",
    };

    /// <summary>The only files that may carry Russian text: the localization resources.</summary>
    private static readonly HashSet<string> _allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        "src/Crystal.UI/Resources/Strings.ru.resx",
        "README.ru.md",
    };

    private static readonly string[] _skippedDirectories =
    {
        ".git", "bin", "obj", "node_modules", ".vs", ".idea",
    };

    [Fact]
    public void No_cyrillic_text_outside_the_localization_files()
    {
        var offenders = new List<string>();

        foreach (var file in Directory.EnumerateFiles(RepoPaths.Root, "*", SearchOption.AllDirectories))
        {
            var relative = RepoPaths.RelativeTo(RepoPaths.Root, file).Replace('\\', '/');
            var segments = relative.Split('/');
            if (segments.Any(s => _skippedDirectories.Contains(s, StringComparer.OrdinalIgnoreCase)))
                continue;

            var name = Path.GetFileName(relative);
            var extension = Path.GetExtension(relative);
            if (!_textExtensions.Contains(extension) && !_textExtensions.Contains(name))
                continue;

            if (_allowed.Contains(relative))
                continue;

            var text = File.ReadAllText(file);
            if (_cyrillic.IsMatch(text))
                offenders.Add(relative);
        }

        Assert.True(offenders.Count == 0,
            "Cyrillic text found outside localization files:\n" + string.Join("\n", offenders));
    }
}
