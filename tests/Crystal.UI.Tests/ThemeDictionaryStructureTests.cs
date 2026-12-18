using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Структура словарей темы после декомпозиции: крупные Theme-файлы разрезаны на части,
/// каждая часть подключена через MergedDictionaries к своему родителю.
/// </summary>
public class ThemeDictionaryStructureTests
{
    /// <summary>Порог размера одного словаря темы (строк). Исключение — сгенерированные токены.</summary>
    private const int MaxLines = 700;

    private static readonly Regex _sourceRegex =
        new(@"ResourceDictionary\s+Source=""pack://application:,,,/Crystal\.UI;component/Themes/([^""]+)""",
            RegexOptions.Compiled);

    private static IEnumerable<string> RootThemeFiles() =>
        Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.TopDirectoryOnly);

    [Fact]
    public void No_theme_dictionary_exceeds_line_budget()
    {
        var offenders = new List<string>();

        foreach (var file in RootThemeFiles())
        {
            var lines = File.ReadAllLines(file).Length;
            if (lines > MaxLines)
                offenders.Add($"{Path.GetFileName(file)}: {lines} lines (budget {MaxLines})");
        }

        Assert.True(offenders.Count == 0,
            "Theme dictionaries over the line budget (split into parts and merge them):" +
            Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    [Fact]
    public void Every_merged_dictionary_source_resolves_to_a_theme_file()
    {
        var missing = new List<string>();

        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            foreach (Match m in _sourceRegex.Matches(text))
            {
                var target = RepoPaths.ThemesFile(m.Groups[1].Value.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(target))
                    missing.Add($"{Path.GetRelativePath(RepoPaths.ThemesDir, file)} -> {m.Groups[1].Value}");
            }
        }

        Assert.True(missing.Count == 0,
            "Merged dictionary Source does not exist on disk:" + Environment.NewLine + string.Join(Environment.NewLine, missing));
    }

    [Fact]
    public void Every_theme_dictionary_part_is_merged_somewhere()
    {
        // Известный долг upstream: SmartHint.xaml не подключён ни в Crystal.Defaults, ни в Generic.
        var allowlist = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SmartHint.xaml" };

        var merged = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
            foreach (Match m in _sourceRegex.Matches(File.ReadAllText(file)))
                merged.Add(m.Groups[1].Value.Replace('/', Path.DirectorySeparatorChar));

        var entryPoints = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Crystal.Defaults.xaml",
            "Generic.xaml",
        };

        var orphans = new List<string>();
        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.TopDirectoryOnly))
        {
            var name = Path.GetFileName(file);
            if (entryPoints.Contains(name) || allowlist.Contains(name))
                continue;
            if (!merged.Contains(name))
                orphans.Add(name);
        }

        Assert.True(orphans.Count == 0,
            "Theme dictionary files not merged anywhere:" + Environment.NewLine + string.Join(Environment.NewLine, orphans));
    }
}
