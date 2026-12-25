using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Light and Dark tokens must match in their set of keys: otherwise switching the theme
/// would leave some controls without a brush.
/// </summary>
public class ThemeTokenParityTests
{
    private static readonly Regex _keyRegex = new(@"x:Key=""([^""]+)""", RegexOptions.Compiled);
    private static readonly Regex _paletteRefRegex = new(@"\{StaticResource\s+(Crystal\.Palette\.[A-Za-z0-9_.]+)\}", RegexOptions.Compiled);

    private static HashSet<string> Keys(string relativePath)
    {
        // Comment-stripped and duplicate-checked (round-15 F15-DSGN-08): a duplicated x:Key
        // breaks dictionary load at runtime, so the raw occurrence count must equal the
        // distinct count instead of collapsing silently into the set.
        var text = StripXamlComments(File.ReadAllText(RepoPaths.ThemesFile(relativePath)));
        var all = _keyRegex.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value).ToList();
        var keys = all.ToHashSet(StringComparer.Ordinal);
        var duplicates = all.GroupBy(k => k, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        Assert.True(duplicates.Count == 0, $"{relativePath} declares duplicate x:Key entries: {string.Join(", ", duplicates)}");
        return keys;
    }

    private static string StripXamlComments(string text)
        => Regex.Replace(text, "<!--[\\s\\S]*?-->", m => new string('\n', m.Value.Count(c => c == '\n')));

    private static IEnumerable<string> Refs(string relativePath)
    {
        var text = File.ReadAllText(RepoPaths.ThemesFile(relativePath));
        return _paletteRefRegex.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value);
    }

    [Fact]
    public void Scheme_keys_are_identical_in_light_and_dark()
    {
        var light = Keys("Schemes/Light.xaml");
        var dark = Keys("Schemes/Dark.xaml");

        Assert.NotEmpty(light);
        Assert.Equal(light.OrderBy(x => x), dark.OrderBy(x => x));
    }

    [Fact]
    public void High_contrast_scheme_has_the_same_keys_as_light()
    {
        // The High Contrast scheme also carries the logo palette colours; the parity that matters is the
        // semantic brushes every theme must define. Crystal.Shadow.* is included since round-15
        // F15-DSGN-08 so HC cannot silently drop a shadow effect or its tint.
        var light = Keys("Schemes/Light.xaml").Where(k => (k.StartsWith("Crystal.Brush.", StringComparison.Ordinal) && !k.StartsWith("Crystal.Brush.Palette.", StringComparison.Ordinal)) || k.StartsWith("Crystal.Shadow.", StringComparison.Ordinal));
        var highContrast = Keys("Schemes/HighContrast.xaml").Where(k => (k.StartsWith("Crystal.Brush.", StringComparison.Ordinal) && !k.StartsWith("Crystal.Brush.Palette.", StringComparison.Ordinal)) || k.StartsWith("Crystal.Shadow.", StringComparison.Ordinal));

        Assert.NotEmpty(highContrast);
        Assert.Equal(light.OrderBy(x => x), highContrast.OrderBy(x => x));
    }

    [Fact]
    public void High_contrast_scheme_uses_only_system_colors()
    {
        var text = File.ReadAllText(RepoPaths.ThemesFile("Schemes/HighContrast.xaml"));
        var colors = Regex.Matches(text, "Color=\"([^\"]+)\"")
            .Cast<Match>()
            .Select(m => m.Groups[1].Value)
            .Distinct()
            .ToList();

        // Literal black is exempt only for the two keys that legitimately carry it
        // (round-15 F15-DSGN-08): any other brush silently turning literal black fails here.
        var literalBlackKeys = new HashSet<string>(StringComparer.Ordinal) { "Crystal.Brush.Overlay", "Crystal.Shadow.Color" };
        var foreign = _colorRegex.Matches(text).Cast<Match>()
            .Where(m => !(m.Groups[2].Value.StartsWith("{x:Static SystemColors.", StringComparison.Ordinal)
                          || (m.Groups[2].Value == "#000000" && literalBlackKeys.Contains(m.Groups[1].Value))))
            .Select(m => m.Groups[1].Value + " = " + m.Groups[2].Value)
            .Distinct()
            .ToList();
        Assert.True(foreign.Count == 0, "High Contrast scheme colors outside SystemColors: " + string.Join(", ", foreign));

        Assert.Contains("{x:Static SystemColors.WindowColor}", colors);
        Assert.Contains("{x:Static SystemColors.WindowTextColor}", colors);
        Assert.Contains("{x:Static SystemColors.HighlightColor}", colors);
        Assert.Contains("{x:Static SystemColors.HighlightTextColor}", colors);

        var paletteRefs = Refs("Schemes/HighContrast.xaml").ToList();
        Assert.True(paletteRefs.Count == 0, "High Contrast scheme references palette colors: " + string.Join(", ", paletteRefs));
    }

    [Fact]
    public void Palette_keys_are_identical_in_light_and_dark()
    {
        var light = Keys("Palette/Palette.Light.xaml");
        var dark = Keys("Palette/Palette.Dark.xaml");

        Assert.NotEmpty(light);
        Assert.Equal(light.OrderBy(x => x), dark.OrderBy(x => x));
    }

    [Fact]
    public void Light_scheme_only_references_light_palette_colors()
    {
        var palette = Keys("Palette/Palette.Light.xaml");
        var missing = Refs("Schemes/Light.xaml").Where(k => !palette.Contains(k)).Distinct().ToList();

        Assert.True(missing.Count == 0, "Light scheme references missing palette keys: " + string.Join(", ", missing));
    }

    [Fact]
    public void Dark_scheme_only_references_dark_palette_colors()
    {
        var palette = Keys("Palette/Palette.Dark.xaml");
        var missing = Refs("Schemes/Dark.xaml").Where(k => !palette.Contains(k)).Distinct().ToList();

        Assert.True(missing.Count == 0, "Dark scheme references missing palette keys: " + string.Join(", ", missing));
    }

    private static readonly Regex _colorRegex = new(@"x:Key=""([^""]+)""\s+Color=""([^""]+)""", RegexOptions.Compiled);
    private static readonly Regex _brushRefRegex = new(@"Crystal\.Brush\.[A-Za-z0-9_.]+", RegexOptions.Compiled);

    private static Dictionary<string, string> Colors(string relativePath)
    {
        var text = File.ReadAllText(RepoPaths.ThemesFile(relativePath));
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match m in _colorRegex.Matches(text))
            map[m.Groups[1].Value] = m.Groups[2].Value;
        return map;
    }

    [Fact]
    public void High_contrast_field_borders_stand_out_from_the_surface()
    {
        var highContrast = Colors("Schemes/HighContrast.xaml");

        Assert.NotEqual(highContrast["Crystal.Brush.Input"], highContrast["Crystal.Brush.Background"]);
        Assert.NotEqual(highContrast["Crystal.Brush.Border.Control"], highContrast["Crystal.Brush.Background"]);
        Assert.NotEqual(highContrast["Crystal.Brush.Border.Control"], highContrast["Crystal.Brush.Card"]);
    }

    [Fact]
    public void High_contrast_state_fills_pair_with_highlight_text()
    {
        var highContrast = Colors("Schemes/HighContrast.xaml");
        const string fill = "{x:Static SystemColors.HighlightColor}";
        const string text = "{x:Static SystemColors.HighlightTextColor}";

        foreach (var key in new[]
                 {
                     "Hover", "Selected", "Secondary.Hover", "Secondary.Pressed", "Secondary.Selected",
                     "Actionbar.Hover", "Actionbar.Pressed"
                 })
            Assert.Equal(fill, highContrast["Crystal.Brush." + key]);

        foreach (var key in new[] { "State.Foreground", "Primary.Foreground", "Destructive.Foreground", "Accent.Foreground" })
            Assert.Equal(text, highContrast["Crystal.Brush." + key]);
    }


    [Fact]
    public void High_contrast_theme_instantiates_and_resolves_system_colors()
    {
        var text = File.ReadAllText(RepoPaths.ThemesFile("Schemes/HighContrast.xaml"));
        var expected = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match m in Regex.Matches(text, @"x:Key=""([^""]+)""\s+Color=""\{x:Static SystemColors\.(\w+)\}"""))
            expected[m.Groups[1].Value] = m.Groups[2].Value;

        Assert.NotEmpty(expected);

        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.HighContrast, includeControls: false);
            foreach (var pair in expected)
            {
                var key = pair.Key;
                var colorName = pair.Value;
                var brush = Assert.IsType<SolidColorBrush>(theme[key]);
                var expectedColor = (Color)typeof(SystemColors).GetProperty(colorName)!.GetValue(null)!;
                Assert.True(expectedColor == brush.Color,
                    $"{key}: expected SystemColors.{colorName} ({expectedColor}), got {brush.Color}");
            }
        });
    }

    [Fact]
    public void GetSystemTheme_follows_the_windows_high_contrast_setting()
    {
        StaRunner.Run(() =>
        {
            var expected = SystemParameters.HighContrast
                ? CrystalThemeVariant.HighContrast
                : CrystalThemeVariant.Light;
            Assert.Equal(expected, ThemeManager.GetSystemTheme());
        });
    }



    [Fact]
    public void High_contrast_theme_generates_palette_brushes()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.HighContrast, includeControls: false);

            var green = Assert.IsType<SolidColorBrush>(theme["Crystal.Brush.Palette.Green.5"]);
            Assert.Equal(SystemColors.HighlightColor, green.Color);

            var neutral = Assert.IsType<SolidColorBrush>(theme["Crystal.Brush.Palette.Neutral.9"]);
            Assert.Equal(SystemColors.WindowTextColor, neutral.Color);

            // Every Light palette color must generate its HC palette brush (round-15
            // F15-DSGN-08): the generation loop keys off Crystal.Palette.* names, so check
            // the whole suffix set, not one representative key.
            var paletteKeys = Keys("Palette/Palette.Light.xaml");
            Assert.NotEmpty(paletteKeys);
            foreach (var paletteKey in paletteKeys)
            {
                var brushKey = "Crystal.Brush.Palette." + paletteKey.Substring("Crystal.Palette.".Length);
                Assert.IsType<SolidColorBrush>(theme[brushKey]);
            }
        });
    }

    [Fact]
    public void Every_crystal_theme_key_constant_resolves_in_the_light_theme()
    {
        var missing = new List<string>();

        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            foreach (var type in typeof(CrystalThemeKeys).GetNestedTypes(BindingFlags.Public))
            {
                foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                {
                    if (!field.IsLiteral || field.GetRawConstantValue() is not string key)
                        continue;

                    if (!theme.Contains(key))
                        missing.Add($"{type.Name}.{field.Name} = {key}");
                }
            }
        });

        Assert.True(missing.Count == 0,
            "CrystalThemeKeys constants that do not resolve in the Light theme:\n" + string.Join("\n", missing));
    }

    [Fact]
    public void Every_light_scheme_brush_key_has_a_theme_key_constant()
    {
        // Reverse direction of Every_crystal_theme_key_constant_resolves_in_the_light_theme
        // (F13-DSGN-01): a brush added to the schemes without a CrystalThemeKeys constant
        // passes every parity check while code consumers have no typed key to use.
        // Crystal.Brush.Palette.* is runtime-generated (CrystalTheme.EnsurePaletteBrushes),
        // not defined in scheme XAML, and stays exempt by prefix.
        var constants = new HashSet<string>(StringComparer.Ordinal);
        foreach (var type in new[] { typeof(CrystalThemeKeys) }.Concat(typeof(CrystalThemeKeys).GetNestedTypes(BindingFlags.Public)))
        {
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (field.IsLiteral && field.GetRawConstantValue() is string key)
                    constants.Add(key);
            }
        }

        var missing = Keys("Schemes/Light.xaml")
            .Where(k => k.StartsWith("Crystal.Brush.", StringComparison.Ordinal)
                        && !k.StartsWith("Crystal.Brush.Palette.", StringComparison.Ordinal)
                        && !constants.Contains(k))
            .OrderBy(k => k, StringComparer.Ordinal)
            .ToList();

        Assert.True(missing.Count == 0,
            "Light-scheme brush keys without a CrystalThemeKeys constant:\n" + string.Join("\n", missing));
    }

    [Fact]
    public void Every_brush_the_theme_xaml_references_is_defined_in_high_contrast()
    {
        var highContrast = Keys("Schemes/HighContrast.xaml");
        var missing = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            foreach (Match m in _brushRefRegex.Matches(File.ReadAllText(file)))
            {
                var key = m.Value.TrimEnd('.');
                if (!highContrast.Contains(key))
                    missing.Add(key + " (" + Path.GetFileName(file) + ")");
            }
        }

        Assert.True(missing.Count == 0, "Brushes the themes reference but High Contrast does not define: " + string.Join(", ", missing));
    }
}
