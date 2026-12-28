using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Theme dictionary structure after decomposition: the large Theme files are split into parts,
/// each part is connected to its parent through MergedDictionaries.
/// </summary>
public class ThemeDictionaryStructureTests
{
    /// <summary>Size threshold of a single theme dictionary (lines). The largest dictionary is ComboBox.Template.xaml (631).</summary>
    private const int MaxLines = 650;

    private static readonly Regex _sourceRegex =
        new(@"ResourceDictionary\s+Source=""(?:pack://application:,,,/Crystal\.UI;component/Themes/)?([^""]+\.xaml)""",
            RegexOptions.Compiled);

    private static readonly Regex _keyRegex = new(@"x:Key=""([^""]+)""", RegexOptions.Compiled);

    private static readonly Regex _staticRefRegex =
        new(@"\{StaticResource\s+([A-Za-z0-9_.]+)", RegexOptions.Compiled);

    /// <summary>A non-zero duration written as a time span literal, e.g. Duration="0:0:0.2" or GeneratedDuration="0:0:0.15".</summary>
    private static readonly Regex _durationLiteralRegex =
        new(@"Duration=""[0-9][0-9:.]*""", RegexOptions.Compiled);

    private static string[] RootThemeFiles()
    {
        var files = Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.TopDirectoryOnly).ToArray();
        Assert.True(files.Length == 77, $"Theme dictionary enumeration drift: {files.Length} top-level theme files, pinned 77 - update the pin deliberately (round-21 F21-QA-08)");
        return files;
    }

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
            var rel = RepoPaths.RelativeTo(RepoPaths.ThemesDir, file).Replace('\\', '/');
            var dir = rel.Contains('/') ? rel.Substring(0, rel.LastIndexOf('/')) : "";
            foreach (Match m in _sourceRegex.Matches(text))
            {
                var target = RepoPaths.ThemesFile(NormalizeMerge(dir, m.Groups[1].Value).Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(target))
                    missing.Add($"{RepoPaths.RelativeTo(RepoPaths.ThemesDir, file)} -> {m.Groups[1].Value}");
            }
        }

        Assert.True(missing.Count == 0,
            "Merged dictionary Source does not exist on disk:" + Environment.NewLine + string.Join(Environment.NewLine, missing));
    }

    [Fact]
    public void Every_theme_dictionary_part_is_merged_somewhere()
    {
        var merged = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var rel = RepoPaths.RelativeTo(RepoPaths.ThemesDir, file).Replace('\\', '/');
            var dir = rel.Contains('/') ? rel.Substring(0, rel.LastIndexOf('/')) : "";
            foreach (Match m in _sourceRegex.Matches(File.ReadAllText(file)))
                merged.Add(NormalizeMerge(dir, m.Groups[1].Value)
                    .Replace('/', Path.DirectorySeparatorChar));
        }

        var entryPoints = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Crystal.Defaults.xaml",
            "Generic.xaml",
        };

        var orphans = new List<string>();
        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.TopDirectoryOnly))
        {
            var name = Path.GetFileName(file);
            if (entryPoints.Contains(name))
                continue;
            if (!merged.Contains(name))
                orphans.Add(name);
        }

        Assert.True(orphans.Count == 0,
            "Theme dictionary files not merged anywhere:" + Environment.NewLine + string.Join(Environment.NewLine, orphans));
    }

    /// <summary>A relative merge source resolves against the folder of the dictionary that declares it;
    /// a pack-URI source (or a source in a root dictionary) is already relative to the Themes folder.</summary>
    private static string NormalizeMerge(string dir, string captured)
        => captured.Contains('/') || dir.Length == 0 ? captured : dir + "/" + captured;

    [Fact]
    public void Every_static_resource_in_a_theme_dictionary_is_reachable_from_that_dictionary()
    {
        // In WPF a {StaticResource} inside a dictionary resolves only within that dictionary and its
        // MergedDictionaries (the parent is not visible) — so a part of a dictionary merges its own dependencies.
        var files = Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories).ToList();
        var keys = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        var merges = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        var texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in files)
        {
            var rel = RepoPaths.RelativeTo(RepoPaths.ThemesDir, file).Replace('\\', '/');
            var text = File.ReadAllText(file);
            texts[rel] = text;
            keys[rel] = _keyRegex.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
            var dir = rel.Contains('/') ? rel.Substring(0, rel.LastIndexOf('/')) : "";
            merges[rel] = _sourceRegex.Matches(text).Cast<Match>()
                .Select(m => NormalizeMerge(dir, m.Groups[1].Value.Replace('\\', '/')))
                .ToList();
        }

        var keysByRel = keys.ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase);
        var mergesByRel = merges.ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase);

        HashSet<string> Reach(string root)
        {
            var result = new HashSet<string>(StringComparer.Ordinal);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var stack = new Stack<string>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!seen.Add(current))
                    continue;
                if (keysByRel.TryGetValue(current, out var own))
                    result.UnionWith(own);
                if (mergesByRel.TryGetValue(current, out var next))
                    foreach (var n in next)
                        stack.Push(n);
            }
            return result;
        }

        var unreachable = new List<string>();
        foreach (var rel in texts.Keys)
        {
            var reachable = Reach(rel);
            foreach (Match m in _staticRefRegex.Matches(texts[rel]))
            {
                var key = m.Groups[1].Value;
                if (!reachable.Contains(key))
                    unreachable.Add($"{rel}: {key}");
            }
        }

        Assert.True(unreachable.Count == 0,
            "StaticResource resolve outside the dictionary's own merged scope:" +
            Environment.NewLine + string.Join(Environment.NewLine, unreachable));
    }

    [Fact]
    public void Motion_durations_come_from_Crystal_Motion_tokens()
    {
        // Every non-zero animation duration in the theme is a Crystal.Motion.* token (Instant, Fast, Normal,
        // Slow, Long, ProgressIndeterminate); a Duration="0" stays a literal: it is an instant state, not motion.
        var offenders = new List<string>();
        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var rel = RepoPaths.RelativeTo(RepoPaths.ThemesDir, file).Replace('\\', '/');
            if (rel.StartsWith("Tokens/", StringComparison.Ordinal))
                continue;

            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                foreach (Match match in _durationLiteralRegex.Matches(lines[i]))
                {
                    if (match.Value != "Duration=\"0\"")
                        offenders.Add($"{rel}:{i + 1}: {match.Value}");
                }
            }
        }

        Assert.True(offenders.Count == 0,
            "Raw animation durations outside Tokens/Metrics.xaml:" + Environment.NewLine +
            string.Join(Environment.NewLine, offenders));
    }
}
