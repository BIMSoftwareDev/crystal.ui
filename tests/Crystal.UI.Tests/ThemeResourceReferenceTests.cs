using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Every {DynamicResource/StaticResource ...} reference in XAML must resolve
/// to a key declared either in the theme XAML or in Theming/*.cs (round-7 F7-QA-08: the guard
/// is no longer Crystal.*-only, and a doc-comment mention is not a definition).
/// </summary>
public class ThemeResourceReferenceTests
{
    private static readonly Regex _keyRegex = new(@"x:Key=""([^""]+)""", RegexOptions.Compiled);
    private static readonly Regex _refRegex = new(@"\{(?:Dynamic|Static)Resource\s+([A-Za-z0-9_.]+)", RegexOptions.Compiled);
    private static readonly Regex _codeKeyRegex = new(@"""(Crystal\.[A-Za-z0-9_.]+)""", RegexOptions.Compiled);
    private static readonly Regex _hexRegex = new(@"#[0-9A-Fa-f]{3,8}\b", RegexOptions.Compiled);

    private static IEnumerable<string> XamlFiles() =>
        Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories);

    private static HashSet<string> DefinedKeys()
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);

        foreach (var file in XamlFiles())
            foreach (Match m in _keyRegex.Matches(File.ReadAllText(file)))
                keys.Add(m.Groups[1].Value);

        var themingDir = Path.Combine(RepoPaths.Root, "src", "Crystal.UI", "Theming");
        foreach (var file in Directory.EnumerateFiles(themingDir, "*.cs"))
        {
            foreach (var line in File.ReadLines(file))
            {
                if (line.TrimStart().StartsWith("//", StringComparison.Ordinal))
                    continue;

                foreach (Match m in _codeKeyRegex.Matches(line))
                    keys.Add(m.Groups[1].Value);
            }
        }

        return keys;
    }

    [Fact]
    public void Every_resource_reference_resolves()
    {
        var defined = DefinedKeys();
        var missing = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var file in XamlFiles())
        {
            foreach (Match m in _refRegex.Matches(File.ReadAllText(file)))
            {
                var key = m.Groups[1].Value;

                if (!defined.Contains(key) && !missing.ContainsKey(key))
                    missing[key] = RepoPaths.RelativeTo(RepoPaths.Root, file);
            }
        }

        var report = string.Join(Environment.NewLine, missing.OrderBy(kv => kv.Key).Select(kv => $"{kv.Key} (first seen in {kv.Value})"));
        Assert.True(missing.Count == 0, "Unresolved resource references:" + Environment.NewLine + report);
    }

    [Fact]
    public void Themes_do_not_contain_hardcoded_hex_colors_outside_palette_schemes_and_tokens()
    {
        var offenders = new List<string>();

        foreach (var file in XamlFiles())
        {
            var rel = RepoPaths.RelativeTo(RepoPaths.ThemesDir, file).Replace('\\', '/');
            if (rel.StartsWith("Palette/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith("Schemes/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith("Tokens/", StringComparison.OrdinalIgnoreCase))
                continue;

            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                if (_hexRegex.IsMatch(lines[i]))
                    offenders.Add($"{rel}:{i + 1}: {lines[i].Trim()}");
            }
        }

        Assert.True(offenders.Count == 0,
            "Hardcoded colors found (use a Crystal.* token instead):" + Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }
}
