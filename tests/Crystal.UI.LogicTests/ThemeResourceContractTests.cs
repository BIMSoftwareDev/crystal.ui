using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>Round-22 contract pins (F22-CMP-01/02, F22-DSGN-02): declared
/// template visual states exist in the shipped themes, demo/sample/template
/// Crystal.* resource references resolve, and converter types the 2.0.0
/// changelog lists as removed stay absent from the public snapshot.</summary>
public class ThemeResourceContractTests
{
    [Fact]
    public void TemplateVisualState_contract_every_declared_state_exists_in_theme_xaml()
    {
        var root = Path.Combine(RepoRoot(), "src", "Crystal.UI");
        var declared = new List<string>();
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            if (IsBuildOutput(file))
            {
                continue;
            }

            var text = Read(file);
            var consts = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (Match m in Regex.Matches(text, @"const\s+string\s+(\w+)\s*=\s*""([^""]+)"""))
            {
                consts[m.Groups[1].Value] = m.Groups[2].Value;
            }

            foreach (Match m in Regex.Matches(text, @"TemplateVisualState\([^)]*?Name\s*=\s*(?:""([^""]+)""|(\w+))"))
            {
                if (m.Groups[1].Success)
                {
                    declared.Add(m.Groups[1].Value);
                }
                else
                {
                    Assert.True(
                        consts.TryGetValue(m.Groups[2].Value, out var value),
                        "unresolved TemplateVisualState name const " + m.Groups[2].Value + " in " + Path.GetFileName(file));
                    declared.Add(value!);
                }
            }
        }

        Assert.True(declared.Count >= 18, "expected the declared-state corpus, found " + declared.Count);

        var xamlNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(root, "*.xaml", SearchOption.AllDirectories))
        {
            if (IsBuildOutput(file))
            {
                continue;
            }

            foreach (Match m in Regex.Matches(Read(file), @"x:Name=""([^""]+)"""))
            {
                xamlNames.Add(m.Groups[1].Value);
            }
        }

        var missing = declared.FindAll(state => !xamlNames.Contains(state));
        Assert.True(missing.Count == 0, "declared TemplateVisualState names missing from shipped Themes XAML: " + string.Join(", ", missing));
    }

    [Fact]
    public void Demo_sample_and_template_crystal_resource_references_resolve()
    {
        var repo = RepoRoot();
        var resolvable = new HashSet<string>(StringComparer.Ordinal);
        var themeKeys = Read(Path.Combine(repo, "src", "Crystal.UI", "Theming", "CrystalThemeKeys.cs"));
        foreach (Match m in Regex.Matches(themeKeys, @"=\s*""(Crystal\.[^""]+)"""))
        {
            resolvable.Add(m.Groups[1].Value);
        }

        var keyDirs = new[]
        {
            Path.Combine(repo, "src", "Crystal.UI", "Themes"),
            Path.Combine(repo, "src", "Crystal.UI.Demo"),
            Path.Combine(repo, "samples"),
            Path.Combine(repo, "templates"),
        };
        foreach (var dir in keyDirs)
        {
            foreach (var file in Directory.EnumerateFiles(dir, "*.xaml", SearchOption.AllDirectories))
            {
                if (IsBuildOutput(file))
                {
                    continue;
                }

                foreach (Match m in Regex.Matches(Read(file), @"x:Key=""([^""]+)"""))
                {
                    resolvable.Add(m.Groups[1].Value);
                }
            }
        }

        var refs = new List<string>();
        foreach (var dir in keyDirs.Skip(1))
        {
            foreach (var file in Directory.EnumerateFiles(dir, "*.xaml", SearchOption.AllDirectories))
            {
                if (IsBuildOutput(file))
                {
                    continue;
                }

                foreach (Match m in Regex.Matches(Read(file), @"\{(?:DynamicResource|StaticResource)\s+(Crystal\.[\w.]+)"))
                {
                    refs.Add(m.Groups[1].Value);
                }
            }
        }

        Assert.True(refs.Count >= 100, "expected the Crystal.* reference corpus, found " + refs.Count);
        var missing = refs.FindAll(r => !resolvable.Contains(r));
        Assert.True(
            missing.Count == 0,
            "unresolved Crystal.* resource references: " + string.Join(", ", missing.GetRange(0, Math.Min(20, missing.Count))));
    }

    [Fact]
    public void Removed_converter_types_stay_absent_from_the_snapshot_except_errata_math_operation()
    {
        // Deleted by the 2.0.0 removal train (commit 2ac7c36) and listed as
        // removed in the 2.0.0 changelog; the snapshot-absence guard keeps a
        // listed removal from silently retaining its type again.
        string[] removed =
        {
            "BooleanAndConverter",
            "BooleanAndToVisibilityConverter",
            "BooleanOrConverter",
            "BooleanOrToVisibilityConverter",
            "BrushOpacityConverter",
            "BrushRoundConverter",
            "CountToVisibilityConverter",
            "CursorConverter",
            "DrawerOffsetConverter",
            "EmptyEnumerableToBoolConverter",
            "EqualityToVisibilityConverter",
            "HintProxyFabricConverter",
            "HorizontalThicknessConverter",
            "IsNotNullConverter",
            "IsTransparentBrushConverter",
            "MathConverter",
            "MathMultipleConverter",
            "NotConverter",
            "NotNullBooleanConverter",
            "NotNullToVisibilityConverter",
            "NotZeroConverter",
            "NotZeroToVisibilityConverter",
            "NullableToVisibilityConverter",
            "PointValueConverter",
            "RangeLengthConverter",
            "TextFieldHintVisibilityConverter",
            "ThicknessCloneConverter",
        };
        Assert.True(removed.Length >= 27, "expected the removed-converter corpus, found " + removed.Length);

        var snapshot = Read(Path.Combine(RepoRoot(), "tests", "Crystal.UI.Tests", "PublicApi.snapshot.txt"));
        foreach (var name in removed)
        {
            Assert.DoesNotContain("type Crystal.UI.Converters." + name + " ::", snapshot);
        }

        // Round-22 F22-CMP-01 errata: MathOperation was listed among the removed
        // converter types in the 2.0.0 changelog but the enum itself was retained
        // and remains shipped; its removal is deferred to the next MAJOR train.
        Assert.Contains("type Crystal.UI.Converters.MathOperation ::", snapshot);
        Assert.True(File.Exists(Path.Combine(RepoRoot(), "src", "Crystal.UI", "Converters", "MathOperation.cs")));
    }

    private static string Read(string path) => File.ReadAllText(path).Replace("\r\n", "\n");

    private static bool IsBuildOutput(string file)
    {
        var normalized = file.Replace('\\', '/');
        return normalized.Contains("/obj/") || normalized.Contains("/bin/");
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "templates", "crystal-revit-plugin"))
                && File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory}");
    }
}
