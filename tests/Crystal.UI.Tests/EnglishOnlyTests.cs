using System.Text;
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
    /// <summary>Binary extensions never scanned as text; files with an unknown extension are
    /// additionally content-sniffed (a NUL byte marks them binary), so extensionless and
    /// new-shape text files are scanned by default (round-17 F17-QA-01).</summary>
    private static readonly HashSet<string> _binaryExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".gif", ".ico", ".bmp", ".webp", ".tiff",
        ".ttf", ".otf", ".woff", ".woff2", ".eot",
        ".dll", ".exe", ".pdb", ".snk", ".pfx", ".cer", ".crt", ".key",
        ".zip", ".gz", ".tgz", ".7z", ".rar", ".nupkg", ".snupkg",
        ".pdf", ".mp3", ".mp4", ".wav", ".ogg",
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

            var extension = Path.GetExtension(relative);
            if (_binaryExtensions.Contains(extension))
                continue;

            if (_allowed.Contains(relative))
                continue;

            var bytes = File.ReadAllBytes(file);
            if (bytes.Contains((byte)0))
                continue;

            var text = Encoding.UTF8.GetString(bytes);
            if (_cyrillic.IsMatch(text))
                offenders.Add(relative);
        }

        Assert.True(offenders.Count == 0,
            "Cyrillic text found outside localization files:\n" + string.Join("\n", offenders));
    }
}
