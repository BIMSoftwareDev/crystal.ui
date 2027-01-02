using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Light and Dark tokens must match in their set of keys: otherwise switching the theme
/// would leave some controls without a brush.
/// </summary>
public class ThemeTokenParityTests
{
    private static readonly Regex _keyRegex = new(@"x:Key=""([^""]+)""", RegexOptions.Compiled);
    private static readonly Regex _paletteRefRegex = new(@"\{(?:Static|Dynamic)Resource\s+(Crystal\.Palette\.[A-Za-z0-9_.]+)\s*\}", RegexOptions.Compiled);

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
        var text = StripXamlComments(File.ReadAllText(RepoPaths.ThemesFile(relativePath)));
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

    /// <summary>Round-18 F18-DSGN-05: per-class const counts of CrystalThemeKeys pinned
    /// to the classification table in its XML documentation, so the table cannot drift.</summary>
    [Fact]
    public void CrystalThemeKeys_per_class_const_counts_match_the_classification_table()
    {
        var expected = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["Brushes"] = 212,
            ["PaletteBrushes"] = 101,
            ["Palette"] = 2,
            ["Radius"] = 39,
            ["Fonts"] = 22,
            ["Spacing"] = 6,
            ["Margins"] = 6,
            ["Left"] = 8,
            ["Top"] = 7,
            ["Right"] = 7,
            ["Bottom"] = 7,
            ["Paddings"] = 21,
            ["Sizes"] = 15,
            ["Windows"] = 3,
            ["Strokes"] = 10,
            ["FocusVisual"] = 2,
            ["Opacity"] = 1,
            ["Shadows"] = 5,
            ["Motion"] = 6,
            ["Easings"] = 5,
            ["ToolTipTimings"] = 3,
        };
        var actual = new Dictionary<string, int>(StringComparer.Ordinal);

        void Collect(Type type)
        {
            var count = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Count(f => f.IsLiteral && f.FieldType == typeof(string));
            if (type != typeof(CrystalThemeKeys))
            {
                actual[type.Name] = count;
            }

            foreach (var nested in type.GetNestedTypes(BindingFlags.Public))
            {
                Collect(nested);
            }
        }

        Collect(typeof(CrystalThemeKeys));
        Assert.Equal(expected, actual);
        Assert.Equal(488, actual.Values.Sum());
    }

    /// <summary>Round-18 F18-DSGN-07: the two font-size naming generations alias each
    /// other in fixed groups (semantic Body = component Button/Button.Sm, Caption =
    /// Button.Xs, scale Xs = Kbd/Badge); a rebalance must move a group together.</summary>
    [Fact]
    public void Font_size_alias_groups_keep_equal_values()
    {
        var text = File.ReadAllText(RepoPaths.ThemesFile("Tokens/Metrics.xaml"));
        var regex = new Regex(@"x:Key=""Crystal\.FontSize\.([A-Za-z0-9.]+)"">([\d.]+)<", RegexOptions.Compiled);
        var sizes = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (Match match in regex.Matches(text))
        {
            Assert.True(
                double.TryParse(match.Groups[2].Value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var value),
                match.Groups[1].Value);
            sizes[match.Groups[1].Value] = value;
        }

        Assert.Equal(sizes["Body"], sizes["Button"]);
        Assert.Equal(sizes["Body"], sizes["Button.Sm"]);
        Assert.Equal(sizes["Caption"], sizes["Button.Xs"]);
        Assert.Equal(sizes["Xs"], sizes["Kbd"]);
        Assert.Equal(sizes["Xs"], sizes["Badge"]);
    }

    [Fact]
    public void High_contrast_scheme_has_the_same_keys_as_light()
    {
        // Full Crystal.Brush.* + Crystal.Shadow.* parity including the palette keys
        // (round-18 F18-DSGN-05 tail): the filter that used to exempt
        // Crystal.Brush.Palette.* is gone - HC defines the same 11 palette keys (mapped
        // to SystemColors), so the whole brush/shadow set must match Light exactly.
        // Crystal.Shadow.* joined in round-15 F15-DSGN-08 so HC cannot silently drop
        // a shadow effect or its tint.
        var light = Keys("Schemes/Light.xaml").Where(k => k.StartsWith("Crystal.Brush.", StringComparison.Ordinal) || k.StartsWith("Crystal.Shadow.", StringComparison.Ordinal));
        var highContrast = Keys("Schemes/HighContrast.xaml").Where(k => k.StartsWith("Crystal.Brush.", StringComparison.Ordinal) || k.StartsWith("Crystal.Shadow.", StringComparison.Ordinal));

        Assert.NotEmpty(highContrast);
        Assert.Equal(light.OrderBy(x => x), highContrast.OrderBy(x => x));
    }

    [Fact]
    public void High_contrast_scheme_uses_only_system_colors()
    {
        // XML-parsed key->color map (round-16 F16-QA-06): attribute order and comments can
        // no longer couple or hide a foreign color; the literal-black exemption stays key-scoped.
        var colorMap = Colors("Schemes/HighContrast.xaml");
        var colors = colorMap.Values.Distinct().ToList();

        // Literal black is exempt only for the two keys that legitimately carry it
        // (round-15 F15-DSGN-08): any other brush silently turning literal black fails here.
        var literalBlackKeys = new HashSet<string>(StringComparer.Ordinal) { "Crystal.Brush.Overlay", "Crystal.Shadow.Color" };
        var foreign = colorMap
            .Where(kv => !(kv.Value.StartsWith("{x:Static SystemColors.", StringComparison.Ordinal)
                          || (kv.Value == "#000000" && literalBlackKeys.Contains(kv.Key))))
            .Select(kv => kv.Key + " = " + kv.Value)
            .Distinct()
            .ToList();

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

    /// <summary>Round-20 F20-DSGN-02: key-level Light/Dark parity is pinned by
    /// Scheme_keys_are_identical_in_light_and_dark; this pins the resolved-value level.
    /// The set of solid brushes whose resolved color (through the palettes, including
    /// opacity) is identical in Light and Dark must be exactly the pinned allowlist:
    /// 15 white text-on-fill foregrounds, the transparent ScrollBar.Track, and
    /// Brush.Palette.Neutral.8 + ScrollBar.Thumb, which resolve through Neutral.8, the
    /// sole palette-identical value (#656C76). A copy-paste Dark-equals-Light accident
    /// on any other brush fails here even when no audited contrast pair covers it.</summary>
    [Fact]
    public void Resolved_solid_brushes_identical_between_light_and_dark_are_exactly_the_pinned_set()
    {
        var light = ResolvedSolidBrushes("Palette/Palette.Light.xaml", "Schemes/Light.xaml");
        var dark = ResolvedSolidBrushes("Palette/Palette.Dark.xaml", "Schemes/Dark.xaml");
        var identical = light.Keys.Intersect(dark.Keys)
            .Where(k => light[k] == dark[k])
            .OrderBy(k => k, StringComparer.Ordinal)
            .ToArray();
        var expected = new[]
        {
            "Crystal.Brush.Banner.Done.Filled.Foreground",
            "Crystal.Brush.Banner.Error.Filled.Foreground",
            "Crystal.Brush.Banner.Info.Filled.Foreground",
            "Crystal.Brush.Banner.Success.Filled.Foreground",
            "Crystal.Brush.Destructive.Foreground",
            "Crystal.Brush.Palette.Neutral.8",
            "Crystal.Brush.Primary.Foreground",
            "Crystal.Brush.ScrollBar.Thumb",
            "Crystal.Brush.ScrollBar.Track",
            "Crystal.Brush.Sidebar.Primary.Foreground",
            "Crystal.Brush.Tag.Coral.Filled.Foreground",
            "Crystal.Brush.Tag.Destructive.Filled.Foreground",
            "Crystal.Brush.Tag.Done.Filled.Foreground",
            "Crystal.Brush.Tag.Orange.Filled.Foreground",
            "Crystal.Brush.Tag.Pink.Filled.Foreground",
            "Crystal.Brush.Tag.Primary.Filled.Foreground",
            "Crystal.Brush.Tag.Success.Filled.Foreground",
            "Crystal.Brush.Tag.Warning.Filled.Foreground",
        };
        Assert.Equal(expected, identical);
    }

    private static Dictionary<string, string> ResolvedSolidBrushes(string paletteRelativePath, string schemeRelativePath)
    {
        // Palette entries carry hex as element text (PaletteColors); scheme Color
        // resources (e.g. Crystal.Shadow.Color) use the same text form, while scheme
        // brushes carry a Color attribute that is a literal or a resource reference
        // into either map. Resolve references recursively with a depth bound.
        var colors = PaletteColors(paletteRelativePath);
        foreach (var pair in PaletteColors(schemeRelativePath))
        {
            colors[pair.Key] = pair.Value;
        }

        string Resolve(string spec, int depth)
        {
            Assert.True(depth < 8, $"resource reference chain too deep at '{spec}'");
            spec = spec.Trim();
            if (spec.StartsWith("{", StringComparison.Ordinal))
            {
                var match = Regex.Match(spec, @"\{(?:Static|Dynamic)Resource\s+([^\s}]+)\s*\}");
                Assert.True(match.Success, $"unparseable resource reference '{spec}'");
                return Resolve(colors[match.Groups[1].Value], depth + 1);
            }

            return spec == "Transparent" ? "#00000000" : spec;
        }

        var document = XDocument.Load(RepoPaths.ThemesFile(schemeRelativePath));
        var xamlNamespace = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml");
        var resolved = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var element in document.Descendants().Where(e => e.Name.LocalName == "SolidColorBrush"))
        {
            var key = element.Attribute(xamlNamespace + "Key")?.Value;
            var color = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Color")?.Value;
            Assert.True(key is not null && color is not null, $"{schemeRelativePath}: SolidColorBrush without key/Color");
            var opacity = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Opacity")?.Value;
            var opacityText = opacity is null ? "1" : double.Parse(opacity, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture);
            resolved[key!] = NormalizeHex(Resolve(color!, 0)) + "@" + opacityText;
        }

        return resolved;
    }

    private static string NormalizeHex(string hex)
    {
        var digits = hex.TrimStart('#').ToUpperInvariant();
        return digits.Length == 6 ? "FF" + digits : digits;
    }

    [Fact]
    public void Light_palette_families_decrease_in_luminance_by_step()
    {
        // Direction rule documented in Palette.Light.xaml (round-16 F16-DSGN-04):
        // inside every Light family, relative luminance strictly decreases 0..n.
        AssertPaletteMonotonic("Palette/Palette.Light.xaml", static family => false);
    }

    [Fact]
    public void Dark_palette_families_follow_the_documented_direction()
    {
        // Direction rule documented in Palette.Dark.xaml (round-16 F16-DSGN-04):
        // Neutral and every Display.* family strictly increase by step on the dark
        // scale; the base chromatic families strictly decrease, like every Light family.
        AssertPaletteMonotonic(
            "Palette/Palette.Dark.xaml",
            static family => family == "Neutral" || family.StartsWith("Display.", StringComparison.Ordinal));
    }

    private static Dictionary<string, string> PaletteColors(string relativePath)
    {
        // Palette entries carry the hex as element text, not a Color attribute (the
        // scheme dictionaries Colors() reads use attributes): parse the text form.
        var doc = XDocument.Load(RepoPaths.ThemesFile(relativePath));
        var elements = doc.Descendants().Where(e => e.Name.LocalName == "Color").ToArray();
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var element in elements)
        {
            var key = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Key")?.Value;
            if (key is not null)
            {
                map[key] = element.Value.Trim();
            }
        }

        Assert.True(map.Count == elements.Length, $"{relativePath} declares duplicate palette keys");
        return map;
    }


    private static void AssertPaletteMonotonic(string relativePath, Func<string, bool> shouldIncrease)
    {
        var families = new Dictionary<string, SortedDictionary<int, double>>(StringComparer.Ordinal);
        foreach (var pair in PaletteColors(relativePath))
        {
            var segments = pair.Key.Substring("Crystal.Palette.".Length).Split('.');
            if (!int.TryParse(segments[segments.Length - 1], out var step))
            {
                continue;
            }

            var family = string.Join(".", segments.Take(segments.Length - 1));
            if (!families.TryGetValue(family, out var steps))
            {
                steps = new SortedDictionary<int, double>();
                families[family] = steps;
            }

            steps[step] = RelativeLuminance(pair.Value);
        }

        Assert.True(families.Count == 28, $"{relativePath}: expected 28 palette families, got {families.Count}");

        foreach (var pair in families)
        {
            var steps = pair.Value;
            Assert.Equal(Enumerable.Range(0, steps.Count).ToArray(), steps.Keys.ToArray());
            var values = steps.Values.ToArray();
            for (var i = 1; i < values.Length; i++)
            {
                if (shouldIncrease(pair.Key))
                {
                    Assert.True(values[i] > values[i - 1], $"{relativePath} {pair.Key}: luminance must strictly increase at step {i}");
                }
                else
                {
                    Assert.True(values[i] < values[i - 1], $"{relativePath} {pair.Key}: luminance must strictly decrease at step {i}");
                }
            }
        }
    }

    private static double RelativeLuminance(string hex)
    {
        var digits = hex.TrimStart('#');
        if (digits.Length == 8)
        {
            digits = digits.Substring(2);
        }

        double Channel(int offset)
        {
            var srgb = Convert.ToInt32(digits.Substring(offset, 2), 16) / 255.0;
            return srgb <= 0.04045 ? srgb / 12.92 : Math.Pow((srgb + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Channel(0) + 0.7152 * Channel(2) + 0.0722 * Channel(4);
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

    private static readonly Regex _brushRefRegex = new(@"Crystal\.Brush\.[A-Za-z0-9_.]+", RegexOptions.Compiled);

    private static Dictionary<string, string> Colors(string relativePath)
    {
        // Attribute-order agnostic (round-16 F16-QA-06): the regex form silently dropped any
        // entry written Color-before-x:Key; parse the tree and duplicate-check the keys.
        var document = XDocument.Load(RepoPaths.ThemesFile(relativePath));
        var xamlNamespace = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml");
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var element in document.Descendants())
        {
            var color = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Color");
            var key = element.Attribute(xamlNamespace + "Key");
            if (color is null || key is null)
            {
                continue;
            }

            Assert.False(map.ContainsKey(key.Value), $"Duplicate color key {key.Value} in {relativePath}");
            map[key.Value] = color.Value;
        }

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
    public void Shadow_entries_match_the_pinned_per_scheme_table()
    {
        // Round-21 F21-DSGN-04: the five scheme-local shadow entries are pinned
        // exactly per scheme (colour, blur, direction, opacity, depth). Light and
        // Dark share the BlurRadius/ShadowDepth ladder and differ in colour and
        // opacity; HighContrast keeps the ladder with every opacity at zero.
        // Round-29 F29-DSGN-05: RenderingBias and Freeze join the pinned string
        // (and ShadowTable asserts the StaticResource colour wiring), so the
        // pinned form covers every attribute of the four effects.
        Assert.Equal(
            "#000000|Sm:4,270,0.05,1,Performance,True|Md:10,270,0.07,3,Performance,True|Lg:20,270,0.09,6,Performance,True|Xl:32,270,0.14,10,Performance,True",
            ShadowTable("Schemes/Light.xaml"));
        Assert.Equal(
            "#FFFFFF|Sm:4,270,0.10,1,Performance,True|Md:10,270,0.14,3,Performance,True|Lg:20,270,0.20,6,Performance,True|Xl:32,270,0.26,10,Performance,True",
            ShadowTable("Schemes/Dark.xaml"));
        Assert.Equal(
            "#000000|Sm:4,270,0,1,Performance,True|Md:10,270,0,3,Performance,True|Lg:20,270,0,6,Performance,True|Xl:32,270,0,10,Performance,True",
            ShadowTable("Schemes/HighContrast.xaml"));
    }

    private static string ShadowTable(string schemeRelativePath)
    {
        var document = XDocument.Load(RepoPaths.ThemesFile(schemeRelativePath));
        var xamlNamespace = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml");
        var parts = new List<string> { PaletteColors(schemeRelativePath)["Crystal.Shadow.Color"] };
        foreach (var name in new[] { "Sm", "Md", "Lg", "Xl" })
        {
            var element = document.Descendants()
                .Single(e => e.Name.LocalName == "DropShadowEffect"
                    && e.Attribute(xamlNamespace + "Key")?.Value == "Crystal.Shadow." + name);
            string Attr(string localName) => element.Attributes().Single(a => a.Name.LocalName == localName).Value;
            // Round-29 F29-DSGN-05: the colour wiring stays the shared-resource
            // reference (never an inlined palette value), pinned per effect.
            Assert.Equal("{StaticResource Crystal.Shadow.Color}", Attr("Color"));
            parts.Add(name + ":" + Attr("BlurRadius") + "," + Attr("Direction") + "," + Attr("Opacity") + "," + Attr("ShadowDepth") + "," + Attr("RenderingBias") + "," + Attr("Freeze"));
        }

        return string.Join("|", parts);
    }

    [Fact]
    public void High_contrast_hot_track_gray_text_window_frame_and_control_groups_match_the_documented_table()
    {
        // Round-21 F21-DSGN-05: the remaining rows of the HighContrast mapping table
        // in docs/A11Y-FOCUS.md pinned by exact key group, mirroring the HighlightText
        // assertion above. A remap in HighContrast.xaml now fails here instead of
        // silently falsifying the documented row.
        var highContrast = Colors("Schemes/HighContrast.xaml");

        string[] Group(string systemColor) => highContrast
            .Where(pair => pair.Value == "{x:Static SystemColors." + systemColor + "Color}")
            .Select(pair => pair.Key)
            .OrderBy(k => k, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new[]
        {
            "Crystal.Brush.Actionbar.Destructive.Foreground",
            "Crystal.Brush.Chart.2",
            "Crystal.Brush.Destructive.Text",
            "Crystal.Brush.Link",
        }, Group("HotTrack"));

        Assert.Equal(new[]
        {
            "Crystal.Brush.Actionbar.MutedForeground",
            "Crystal.Brush.Banner.Description",
            "Crystal.Brush.Border.Muted",
            "Crystal.Brush.Chart.4",
            "Crystal.Brush.Muted.Foreground",
            "Crystal.Brush.Pale.Foreground",
            "Crystal.Brush.Palette.Neutral.4",
            "Crystal.Brush.Palette.Neutral.5",
            "Crystal.Brush.ScrollBar.Separator",
            "Crystal.Brush.ScrollBar.Thumb",
            "Crystal.Brush.ToolTip.MutedForeground",
        }, Group("GrayText"));

        Assert.Equal(new[]
        {
            "Crystal.Brush.Accent.Border",
            "Crystal.Brush.Actionbar.Border",
            "Crystal.Brush.Banner.Border",
            "Crystal.Brush.Banner.Done.Filled.Border",
            "Crystal.Brush.Banner.Done.Subtle.Border",
            "Crystal.Brush.Banner.Error.Filled.Border",
            "Crystal.Brush.Banner.Error.Subtle.Border",
            "Crystal.Brush.Banner.Filled.Border",
            "Crystal.Brush.Banner.Info.Filled.Border",
            "Crystal.Brush.Banner.Info.Subtle.Border",
            "Crystal.Brush.Banner.Success.Filled.Border",
            "Crystal.Brush.Banner.Success.Subtle.Border",
            "Crystal.Brush.Banner.Warning.Filled.Border",
            "Crystal.Brush.Banner.Warning.Subtle.Border",
            "Crystal.Brush.Border",
            "Crystal.Brush.Border.Control",
            "Crystal.Brush.Border.Primary",
            "Crystal.Brush.Chart.5",
            "Crystal.Brush.Input",
            "Crystal.Brush.Sidebar.Border",
            "Crystal.Brush.Success.Emphasis.Border",
            "Crystal.Brush.Tag.Coral.Filled.Border",
            "Crystal.Brush.Tag.Coral.Subtle.Border",
            "Crystal.Brush.Tag.Destructive.Filled.Border",
            "Crystal.Brush.Tag.Destructive.Subtle.Border",
            "Crystal.Brush.Tag.Done.Filled.Border",
            "Crystal.Brush.Tag.Done.Subtle.Border",
            "Crystal.Brush.Tag.Filled.Border",
            "Crystal.Brush.Tag.Orange.Filled.Border",
            "Crystal.Brush.Tag.Orange.Subtle.Border",
            "Crystal.Brush.Tag.Outline.Border",
            "Crystal.Brush.Tag.Pink.Filled.Border",
            "Crystal.Brush.Tag.Pink.Subtle.Border",
            "Crystal.Brush.Tag.Primary.Filled.Border",
            "Crystal.Brush.Tag.Primary.Subtle.Border",
            "Crystal.Brush.Tag.Subtle.Border",
            "Crystal.Brush.Tag.Success.Filled.Border",
            "Crystal.Brush.Tag.Success.Subtle.Border",
            "Crystal.Brush.Tag.Warning.Filled.Border",
            "Crystal.Brush.Tag.Warning.Subtle.Border",
            "Crystal.Brush.ToolTip.Border",
            "Crystal.Brush.ToolTip.Kbd.Border",
        }, Group("WindowFrame"));

        Assert.Equal(new[]
        {
            "Crystal.Brush.Skeleton",
        }, Group("Control"));
    }

    [Fact]
    public void High_contrast_window_and_window_text_groups_match_the_documented_table()
    {
        // Round-22 F22-DSGN-03: the two largest rows of the HighContrast mapping table
        // in docs/A11Y-FOCUS.md (Window surfaces, WindowText text) pinned by exact key
        // group, mirroring the HotTrack/GrayText/WindowFrame/Control assertion above.
        // A remap between WindowColor and WindowTextColor in HighContrast.xaml now
        // fails here instead of silently falsifying the documented rows.
        var highContrast = Colors("Schemes/HighContrast.xaml");

        string[] Group(string systemColor) => highContrast
            .Where(pair => pair.Value == "{x:Static SystemColors." + systemColor + "Color}")
            .Select(pair => pair.Key)
            .OrderBy(k => k, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new[]
        {
            "Crystal.Brush.Actionbar",
            "Crystal.Brush.Background",
            "Crystal.Brush.Background.Inset",
            "Crystal.Brush.Banner",
            "Crystal.Brush.Banner.Done.Subtle",
            "Crystal.Brush.Banner.Error.Subtle",
            "Crystal.Brush.Banner.Info.Subtle",
            "Crystal.Brush.Banner.Outline",
            "Crystal.Brush.Banner.Success.Subtle",
            "Crystal.Brush.Banner.Warning.Subtle",
            "Crystal.Brush.Card",
            "Crystal.Brush.Destructive.Subtle",
            "Crystal.Brush.Done.Subtle",
            "Crystal.Brush.Header",
            "Crystal.Brush.Muted",
            "Crystal.Brush.Popover",
            "Crystal.Brush.ScrollBar.Track",
            "Crystal.Brush.Secondary",
            "Crystal.Brush.Sidebar",
            "Crystal.Brush.Success.Subtle",
            "Crystal.Brush.Tag.Coral.Subtle",
            "Crystal.Brush.Tag.Destructive.Subtle",
            "Crystal.Brush.Tag.Done.Subtle",
            "Crystal.Brush.Tag.Orange.Subtle",
            "Crystal.Brush.Tag.Outline",
            "Crystal.Brush.Tag.Pink.Subtle",
            "Crystal.Brush.Tag.Primary.Subtle",
            "Crystal.Brush.Tag.Subtle",
            "Crystal.Brush.Tag.Success.Subtle",
            "Crystal.Brush.Tag.Warning.Subtle",
            "Crystal.Brush.ToolTip",
            "Crystal.Brush.ToolTip.Kbd",
            "Crystal.Brush.Warning.Subtle",
        }, Group("Window"));

        Assert.Equal(new[]
        {
            "Crystal.Brush.Actionbar.Foreground",
            "Crystal.Brush.Banner.Done.Inverted.Icon",
            "Crystal.Brush.Banner.Error.Inverted.Icon",
            "Crystal.Brush.Banner.Foreground",
            "Crystal.Brush.Banner.Info.Inverted.Icon",
            "Crystal.Brush.Banner.Inverted.Icon",
            "Crystal.Brush.Banner.Success.Inverted.Icon",
            "Crystal.Brush.Banner.Warning.Inverted.Icon",
            "Crystal.Brush.Card.Foreground",
            "Crystal.Brush.Chart.3",
            "Crystal.Brush.Foreground",
            "Crystal.Brush.Palette.Neutral.10",
            "Crystal.Brush.Palette.Neutral.11",
            "Crystal.Brush.Palette.Neutral.6",
            "Crystal.Brush.Palette.Neutral.8",
            "Crystal.Brush.Popover.Foreground",
            "Crystal.Brush.Secondary.Foreground",
            "Crystal.Brush.Sidebar.Foreground",
            "Crystal.Brush.Tag.Coral.Foreground",
            "Crystal.Brush.Tag.Destructive.Foreground",
            "Crystal.Brush.Tag.Done.Foreground",
            "Crystal.Brush.Tag.Orange.Foreground",
            "Crystal.Brush.Tag.Outline.Foreground",
            "Crystal.Brush.Tag.Pink.Foreground",
            "Crystal.Brush.Tag.Primary.Foreground",
            "Crystal.Brush.Tag.Subtle.Foreground",
            "Crystal.Brush.Tag.Success.Foreground",
            "Crystal.Brush.Tag.Warning.Foreground",
            "Crystal.Brush.ToolTip.Foreground",
            "Crystal.Brush.ToolTip.Kbd.Foreground",
        }, Group("WindowText"));

        // Round-23 F23-DSGN-01: the Highlight (fills/states/icons/dots/focus rings) and
        // HighlightText (text on a fill) rows of the HighContrast mapping table in
        // docs/A11Y-FOCUS.md pinned by exact key group, completing the eight-row table
        // (101 keys, the largest share of any rows). A remap of a headline fill such
        // as Crystal.Brush.Primary away from HighlightColor now fails here instead of
        // silently falsifying the documented rows.
        Assert.Equal(new[]
        {
            "Crystal.Brush.Accent",
            "Crystal.Brush.Actionbar.Destructive.Hover",
            "Crystal.Brush.Actionbar.Destructive.Pressed",
            "Crystal.Brush.Actionbar.Hover",
            "Crystal.Brush.Actionbar.Pressed",
            "Crystal.Brush.Banner.Close.Filled.Hover",
            "Crystal.Brush.Banner.Close.Filled.Pressed",
            "Crystal.Brush.Banner.Close.Hover",
            "Crystal.Brush.Banner.Close.Pressed",
            "Crystal.Brush.Banner.Done.Filled",
            "Crystal.Brush.Banner.Done.Icon",
            "Crystal.Brush.Banner.Error.Filled",
            "Crystal.Brush.Banner.Error.Icon",
            "Crystal.Brush.Banner.Filled",
            "Crystal.Brush.Banner.Icon",
            "Crystal.Brush.Banner.Info.Filled",
            "Crystal.Brush.Banner.Info.Icon",
            "Crystal.Brush.Banner.Success.Filled",
            "Crystal.Brush.Banner.Success.Icon",
            "Crystal.Brush.Banner.Warning.Filled",
            "Crystal.Brush.Banner.Warning.Icon",
            "Crystal.Brush.Chart.1",
            "Crystal.Brush.Destructive",
            "Crystal.Brush.Destructive.Hover",
            "Crystal.Brush.Destructive.Pressed",
            "Crystal.Brush.Done",
            "Crystal.Brush.Done.Emphasis",
            "Crystal.Brush.FocusRing",
            "Crystal.Brush.FocusRing.Destructive",
            "Crystal.Brush.FocusRing.Success",
            "Crystal.Brush.FocusRing.Warning",
            "Crystal.Brush.Hover",
            "Crystal.Brush.Palette.Display.Blue.2",
            "Crystal.Brush.Palette.Display.Blue.3",
            "Crystal.Brush.Palette.Display.Blue.4",
            "Crystal.Brush.Palette.Display.Blue.5",
            "Crystal.Brush.Palette.Display.Blue.6",
            "Crystal.Brush.Primary",
            "Crystal.Brush.Primary.Hover",
            "Crystal.Brush.Primary.Pressed",
            "Crystal.Brush.Ring",
            "Crystal.Brush.Secondary.Hover",
            "Crystal.Brush.Secondary.Pressed",
            "Crystal.Brush.Secondary.Selected",
            "Crystal.Brush.Selected",
            "Crystal.Brush.Sidebar.Accent",
            "Crystal.Brush.Sidebar.Primary",
            "Crystal.Brush.Sidebar.Ring",
            "Crystal.Brush.Success",
            "Crystal.Brush.Success.Emphasis",
            "Crystal.Brush.Success.Hover",
            "Crystal.Brush.Success.Pressed",
            "Crystal.Brush.Tab.Indicator",
            "Crystal.Brush.Tag.Coral.Dot",
            "Crystal.Brush.Tag.Coral.Filled",
            "Crystal.Brush.Tag.Destructive.Dot",
            "Crystal.Brush.Tag.Destructive.Filled",
            "Crystal.Brush.Tag.Done.Dot",
            "Crystal.Brush.Tag.Done.Filled",
            "Crystal.Brush.Tag.Dot",
            "Crystal.Brush.Tag.Filled",
            "Crystal.Brush.Tag.Filled.Hover",
            "Crystal.Brush.Tag.Filled.Pressed",
            "Crystal.Brush.Tag.Hover",
            "Crystal.Brush.Tag.Orange.Dot",
            "Crystal.Brush.Tag.Orange.Filled",
            "Crystal.Brush.Tag.Pink.Dot",
            "Crystal.Brush.Tag.Pink.Filled",
            "Crystal.Brush.Tag.Pressed",
            "Crystal.Brush.Tag.Primary.Dot",
            "Crystal.Brush.Tag.Primary.Filled",
            "Crystal.Brush.Tag.Success.Dot",
            "Crystal.Brush.Tag.Success.Filled",
            "Crystal.Brush.Tag.Warning.Dot",
            "Crystal.Brush.Tag.Warning.Filled",
            "Crystal.Brush.Warning",
            "Crystal.Brush.Warning.Emphasis",
        }, Group("Highlight"));

        Assert.Equal(new[]
        {
            "Crystal.Brush.Accent.Foreground",
            "Crystal.Brush.Banner.Done.Filled.Foreground",
            "Crystal.Brush.Banner.Error.Filled.Foreground",
            "Crystal.Brush.Banner.Filled.Foreground",
            "Crystal.Brush.Banner.Info.Filled.Foreground",
            "Crystal.Brush.Banner.Success.Filled.Foreground",
            "Crystal.Brush.Banner.Warning.Filled.Foreground",
            "Crystal.Brush.Destructive.Foreground",
            "Crystal.Brush.Done.Foreground",
            "Crystal.Brush.Primary.Foreground",
            "Crystal.Brush.Sidebar.Accent.Foreground",
            "Crystal.Brush.Sidebar.Primary.Foreground",
            "Crystal.Brush.State.Foreground",
            "Crystal.Brush.Success.Foreground",
            "Crystal.Brush.Tag.Coral.Filled.Foreground",
            "Crystal.Brush.Tag.Destructive.Filled.Foreground",
            "Crystal.Brush.Tag.Done.Filled.Foreground",
            "Crystal.Brush.Tag.Filled.Foreground",
            "Crystal.Brush.Tag.Orange.Filled.Foreground",
            "Crystal.Brush.Tag.Pink.Filled.Foreground",
            "Crystal.Brush.Tag.Primary.Filled.Foreground",
            "Crystal.Brush.Tag.Success.Filled.Foreground",
            "Crystal.Brush.Tag.Warning.Filled.Foreground",
            "Crystal.Brush.Warning.Foreground",
        }, Group("HighlightText"));
    }

    [Fact]
    public void Resolved_brushes_across_all_theme_files_keep_the_light_dark_identical_set_and_high_contrast_diverges()
    {
        // Round-21 F21-QA-11: the resolved-parity pin widened from the two scheme
        // files to every SolidColorBrush definition under Themes. Today every brush
        // key still lives in the scheme files (asserted below), so the identical set
        // is the scheme pin's 18; a brush defined outside the schemes enters this
        // fact instead of escaping it. Code-created brushes are censused separately.
        var light = ResolvedSolidBrushesEverywhere("Palette/Palette.Light.xaml", "Schemes/Light.xaml");
        var dark = ResolvedSolidBrushesEverywhere("Palette/Palette.Dark.xaml", "Schemes/Dark.xaml");
        Assert.Equal(
            light.Keys.OrderBy(k => k, StringComparer.Ordinal),
            dark.Keys.OrderBy(k => k, StringComparer.Ordinal));
        var identical = light.Keys.Where(k => light[k] == dark[k]).OrderBy(k => k, StringComparer.Ordinal).ToArray();
        Assert.Equal(new[]
        {
            "Crystal.Brush.Banner.Done.Filled.Foreground",
            "Crystal.Brush.Banner.Error.Filled.Foreground",
            "Crystal.Brush.Banner.Info.Filled.Foreground",
            "Crystal.Brush.Banner.Success.Filled.Foreground",
            "Crystal.Brush.Destructive.Foreground",
            "Crystal.Brush.Palette.Neutral.8",
            "Crystal.Brush.Primary.Foreground",
            "Crystal.Brush.ScrollBar.Thumb",
            "Crystal.Brush.ScrollBar.Track",
            "Crystal.Brush.Sidebar.Primary.Foreground",
            "Crystal.Brush.Tag.Coral.Filled.Foreground",
            "Crystal.Brush.Tag.Destructive.Filled.Foreground",
            "Crystal.Brush.Tag.Done.Filled.Foreground",
            "Crystal.Brush.Tag.Orange.Filled.Foreground",
            "Crystal.Brush.Tag.Pink.Filled.Foreground",
            "Crystal.Brush.Tag.Primary.Filled.Foreground",
            "Crystal.Brush.Tag.Success.Filled.Foreground",
            "Crystal.Brush.Tag.Warning.Filled.Foreground",
        }, identical);

        // The non-scheme brush population is currently empty by design.
        Assert.Equal(0, NonSchemeBrushKeys().Length);

        // HighContrast must diverge from Light on exactly the keys Light and Dark
        // share: every HC value there is a SystemColors reference, never the
        // resolved Light hex, so a Light-valued HC brush fails here.
        var highContrast = Colors("Schemes/HighContrast.xaml");
        foreach (var key in identical)
        {
            Assert.True(highContrast.TryGetValue(key, out var hcValue), key + " missing from the HighContrast scheme");
            Assert.NotEqual(light[key], hcValue);
        }
    }

    private static Dictionary<string, string> ResolvedSolidBrushesEverywhere(string paletteRelativePath, string schemeRelativePath)
    {
        var colors = PaletteColors(paletteRelativePath);
        foreach (var pair in PaletteColors(schemeRelativePath))
        {
            colors[pair.Key] = pair.Value;
        }

        var themesRoot = Path.GetDirectoryName(Path.GetDirectoryName(RepoPaths.ThemesFile(schemeRelativePath)));
        Assert.NotNull(themesRoot);
        var schemeFullPath = Path.GetFullPath(RepoPaths.ThemesFile(schemeRelativePath));
        var xamlNamespace = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml");
        var brushes = new Dictionary<string, (XElement Element, string File)>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(themesRoot!, "*.xaml", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
        {
            var document = XDocument.Load(file);
            var isScheme = string.Equals(Path.GetFullPath(file), schemeFullPath, StringComparison.OrdinalIgnoreCase);
            foreach (var element in document.Descendants().Where(e => e.Name.LocalName == "SolidColorBrush"))
            {
                var key = element.Attribute(xamlNamespace + "Key")?.Value;
                if (key is null)
                {
                    continue;
                }

                if (isScheme || !brushes.ContainsKey(key))
                {
                    brushes[key] = (element, file);
                }
            }
        }

        string Resolve(string spec, int depth)
        {
            Assert.True(depth < 8, $"resource reference chain too deep at '{spec}'");
            spec = spec.Trim();
            if (spec.StartsWith("{", StringComparison.Ordinal))
            {
                var match = Regex.Match(spec, @"\{(?:Static|Dynamic)Resource\s+([^\s}]+)\s*\}");
                Assert.True(match.Success, $"unparseable resource reference '{spec}'");
                var referenced = match.Groups[1].Value;
                if (colors.TryGetValue(referenced, out var colorSpec))
                {
                    return Resolve(colorSpec, depth + 1);
                }

                Assert.True(brushes.TryGetValue(referenced, out var referencedBrush), $"unresolvable brush reference '{referenced}'");
                var referencedColor = referencedBrush.Element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Color")?.Value;
                Assert.True(referencedColor is not null, $"brush '{referenced}' has no Color");
                return Resolve(referencedColor!, depth + 1);
            }

            return spec == "Transparent" ? "#00000000" : spec;
        }

        var resolved = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in brushes)
        {
            var element = pair.Value.Element;
            var color = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Color")?.Value;
            Assert.True(color is not null, $"{pair.Value.File}: SolidColorBrush '{pair.Key}' without Color");
            var opacity = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Opacity")?.Value;
            var opacityText = opacity is null ? "1" : double.Parse(opacity, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture);
            resolved[pair.Key] = NormalizeHex(Resolve(color!, 0)) + "@" + opacityText;
        }

        return resolved;
    }

    private static string[] NonSchemeBrushKeys()
    {
        var themesRoot = Path.GetDirectoryName(Path.GetDirectoryName(RepoPaths.ThemesFile("Schemes/Light.xaml")));
        Assert.NotNull(themesRoot);
        var schemesDir = Path.GetFullPath(Path.Combine(themesRoot!, "Schemes"));
        var paletteDir = Path.GetFullPath(Path.Combine(themesRoot!, "Palette"));
        var xamlNamespace = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml");
        var keys = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(themesRoot!, "*.xaml", SearchOption.AllDirectories))
        {
            var full = Path.GetFullPath(file);
            if (full.StartsWith(schemesDir, StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(paletteDir, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var document = XDocument.Load(file);
            foreach (var element in document.Descendants().Where(e => e.Name.LocalName == "SolidColorBrush"))
            {
                var key = element.Attribute(xamlNamespace + "Key")?.Value;
                if (key is not null)
                {
                    keys.Add(key);
                }
            }
        }

        return keys.ToArray();
    }

    [Fact]
    public void Code_created_solid_color_brush_sites_match_the_pinned_census()
    {
        // Round-21 F21-QA-11: brushes created in code never enter the resolved
        // maps above. The four sites are pinned by file: the runtime PackIcon tint,
        // the opacity converter clone and the two CrystalTheme palette synthesis
        // loops. A new code-created brush fails here until it is classified.
        var dir = new DirectoryInfo(Path.GetDirectoryName(RepoPaths.ThemesFile("Schemes/Light.xaml")));
        string? root = null;
        for (var i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
            {
                root = dir.FullName;
                break;
            }
        }

        Assert.NotNull(root);
        var srcDir = Path.Combine(root!, "src", "Crystal.UI");
        var found = new List<string>();
        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            var normalized = file.Replace('\\', '/');
            if (normalized.Contains("/obj/") || normalized.Contains("/bin/"))
            {
                continue;
            }

            var text = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(text, "new SolidColorBrush\\("))
            {
                found.Add(Path.GetFileName(file));
            }
        }

        found.Sort(StringComparer.Ordinal);
        Assert.Equal(new[]
        {
            "CrystalTheme.cs",
            "CrystalTheme.cs",
            "PackIconContainerSurface.cs",
        }, found);
    }

    [Fact]
    public void High_contrast_theme_instantiates_and_resolves_system_colors()
    {
        var expected = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in Colors("Schemes/HighContrast.xaml"))
        {
            if (pair.Value.StartsWith("{x:Static SystemColors.", StringComparison.Ordinal))
                expected[pair.Key] = pair.Value.Substring("{x:Static SystemColors.".Length).TrimEnd('}');
        }

        Assert.NotEmpty(expected);

        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.HighContrast, includeControls: false);
            foreach (var pair in expected)
            {
                var key = pair.Key;
                var colorName = pair.Value;
                var resource = theme[key];
                var expectedColor = (Color)typeof(SystemColors).GetProperty(colorName)!.GetValue(null)!;
                if (resource is SolidColorBrush brush)
                {
                    Assert.True(expectedColor == brush.Color,
                        $"{key}: expected SystemColors.{colorName} ({expectedColor}), got {brush.Color}");
                }
                else if (resource is DropShadowEffect effect)
                {
                    Assert.True(expectedColor == effect.Color,
                        $"{key}: expected SystemColors.{colorName} ({expectedColor}), got shadow {effect.Color}");
                }
                else
                {
                    Assert.Fail($"{key}: unexpected resource type {resource?.GetType().FullName ?? "null"}");
                }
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
            foreach (Match m in _brushRefRegex.Matches(StripXamlComments(File.ReadAllText(file))))
            {
                var key = m.Value.TrimEnd('.');
                if (!highContrast.Contains(key))
                    missing.Add(key + " (" + Path.GetFileName(file) + ")");
            }
        }

        Assert.True(missing.Count == 0, "Brushes the themes reference but High Contrast does not define: " + string.Join(", ", missing));
    }
}
