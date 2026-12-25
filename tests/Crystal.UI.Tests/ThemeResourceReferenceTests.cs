using System.IO;
using System.Windows;
using Crystal.UI.Tests.Visual;
using Crystal.UI.Theming;
using System.Collections.Generic;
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
            foreach (Match m in _keyRegex.Matches(StripXamlComments(File.ReadAllText(file))))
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
            foreach (Match m in _refRegex.Matches(StripXamlComments(File.ReadAllText(file))))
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

            var lines = StripXamlComments(File.ReadAllText(file)).Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                if (_hexRegex.IsMatch(lines[i]))
                    offenders.Add($"{rel}:{i + 1}: {lines[i].Trim()}");
            }
        }

        Assert.True(offenders.Count == 0,
            "Hardcoded colors found (use a Crystal.* token instead):" + Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }
    /// <summary>
    /// Type guard (round-8 F8-DSGN-01): UniformCornerRadius is a double DP, so every
    /// UniformCornerRadius DynamicResource must resolve to a double token — a CornerRadius
    /// token silently fails to convert and the corner falls back to the DP default.
    /// </summary>
    [Fact]
    public void UniformCornerRadius_bindings_resolve_to_double_tokens()
    {
        AssertBindingsResolveToDouble("UniformCornerRadius");
    }

    /// <summary>
    /// FontSize bindings must likewise resolve to double tokens.
    /// </summary>
    [Fact]
    public void FontSize_bindings_resolve_to_double_tokens()
    {
        AssertBindingsResolveToDouble("FontSize");
    }

    private static void AssertBindingsResolveToDouble(string attribute)
    {
        var failures = new List<string>();
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);
                VisualTestHost.UseTheme(theme);
                var rx = new Regex(attribute + "=\"\\{DynamicResource ([A-Za-z0-9_.]+)\\}\"");
                foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
                {
                    foreach (Match match in rx.Matches(StripXamlComments(File.ReadAllText(file))))
                    {
                        var key = match.Groups[1].Value;
                        var value = Application.Current.TryFindResource(key);
                        if (value is not double)
                        {
                            failures.Add($"{Path.GetFileName(file)}: {attribute} -> {key} resolves to {value?.GetType().Name ?? "nothing"}");
                        }
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0, "Non-double tokens bound to " + attribute + ":\n" + string.Join("\n", failures));
    }

    /// <summary>
    /// Banner metric tokens must resolve dynamically (round-12 F12-DSGN-03): a custom Metrics
    /// dictionary overrides sizes/fonts/opacities for every control, Banner included. Style
    /// BasedOn references stay StaticResource (WPF requires it there).
    /// </summary>
    [Fact]
    public void Banner_metric_tokens_use_dynamic_resource()
    {
        var xaml = StripXamlComments(File.ReadAllText(Path.Combine(RepoPaths.ThemesDir, "Banner.xaml")));
        var rx = new Regex(@"{StaticResource\s+Crystal\.(ControlHeight|FontFamily|FontSize|FontWeight|Icon\.|Opacity\.|BorderThickness|Margin\.|Padding\.|Spacing\.)");
        Assert.DoesNotMatch(rx, xaml);
    }


    // XAML comments are not definitions or references (round-15 F15-QA-07): strip them
    // (preserving newlines for line numbers) before every regex scan in this file.
    private static string StripXamlComments(string text)
        => Regex.Replace(text, "<!--[\\s\\S]*?-->", m => new string('\n', m.Value.Count(c => c == '\n')));
}
