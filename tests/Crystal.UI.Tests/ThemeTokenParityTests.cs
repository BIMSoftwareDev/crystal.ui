using System.IO;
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
        var text = File.ReadAllText(RepoPaths.ThemesFile(relativePath));
        return _keyRegex.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
    }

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
        var light = Keys("Schemes/Light.xaml");
        var highContrast = Keys("Schemes/HighContrast.xaml");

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

        var foreign = colors
            .Where(c => !c.StartsWith("{x:Static SystemColors.", StringComparison.Ordinal) && c != "#000000")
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
}
