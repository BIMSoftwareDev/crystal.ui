using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Directional margin matrix completeness (round-14 F14-ARCH-12): every side
/// (Left/Top/Right/Bottom) x step (Dp2/Dp6/Xs/Sm/Md/Lg/Xl) exists both as a Metrics.xaml
/// key and as a <see cref="CrystalThemeKeys.Margins"/> constant with the exact key
/// value, so the token surface and the constants cannot drift apart.
/// </summary>
public class DirectionalMarginTokenCompletenessTests
{
    private static readonly string[] Sides = ["Left", "Top", "Right", "Bottom"];
    private static readonly string[] Steps = ["Dp2", "Dp6", "Xs", "Sm", "Md", "Lg", "Xl"];

    private static string RepoRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            for (var i = 0; i < 12 && dir is not null; i++, dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")) &&
                    Directory.Exists(Path.Combine(dir.FullName, "tests")))
                {
                    return dir.FullName;
                }
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory} or {Directory.GetCurrentDirectory()}");
    }

    [Fact]
    public void Directional_margin_matrix_is_complete_in_metrics_and_theme_keys()
    {
        var metrics = File.ReadAllText(Path.Combine(
            RepoRoot(), "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml"));

        foreach (var side in Sides)
        {
            var nested = typeof(CrystalThemeKeys.Margins).GetNestedType(side, System.Reflection.BindingFlags.Public);
            Assert.NotNull(nested);
            foreach (var step in Steps)
            {
                var key = $"Crystal.Margin.{side}.{step}";
                Assert.Contains($"x:Key=\"{key}\"", metrics);
                var field = nested!.GetField(step, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                Assert.NotNull(field);
                Assert.Equal(key, field!.GetRawConstantValue());
            }
        }

        // Value pinning (round-15 F15-DSGN-03): presence alone let a transposed side or a
        // typoed step pass. Parse the Thickness values and assert the full side x step matrix,
        // the two non-matrix tokens, and the total Crystal.Margin.* key count.
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match match in Regex.Matches(metrics, "<Thickness\\s+x:Key=\"(Crystal\\.Margin\\.[^\"]+)\">\\s*([^<]+?)\\s*</Thickness>"))
            values[match.Groups[1].Value] = match.Groups[2].Value.Trim();
        Assert.Equal(36, values.Count);
        var stepValues = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["Dp2"] = 2, ["Dp6"] = 6, ["Xs"] = 4, ["Sm"] = 8, ["Md"] = 12, ["Lg"] = 16, ["Xl"] = 24,
        };
        foreach (var side in Sides)
        {
            foreach (var step in Steps)
            {
                var v = stepValues[step];
                var expected = side switch
                {
                    "Left" => $"{v},0,0,0",
                    "Top" => $"0,{v},0,0",
                    "Right" => $"0,0,{v},0",
                    _ => $"0,0,0,{v}",
                };
                Assert.Equal(expected, values[$"Crystal.Margin.{side}.{step}"]);
            }
        }

        Assert.Equal("10,0,0,0", values["Crystal.Margin.Left.Dp10"]);
        Assert.Equal("2,0,2,0", values["Crystal.Margin.Horizontal.Dp2"]);
    }

    private static IEnumerable<string> ThemeFilesExceptSchemes(string root)
    {
        var themes = Path.Combine(root, "src", "Crystal.UI", "Themes");
        foreach (var file in Directory.EnumerateFiles(themes, "*.xaml", SearchOption.AllDirectories))
        {
            var normalized = file.Replace('\\', '/');
            if (normalized.Contains("/Schemes/") || normalized.Contains("/Palette/") || normalized.Contains("/Tokens/"))
            {
                continue;
            }

            yield return file;
        }
    }

    [Fact]
    public void Margin_tokens_have_a_consumer_or_are_documented_scale_steps()
    {
        // Liveness guard (round-14 F14-DSGN-04): every Crystal.Margin.* key has a consumer in
        // src XAML/CS, or is a documented public scale step: Margin.Lg / Margin.Right.Lg (no
        // template consumes them; kept for consumers) and the matrix-completion steps added in
        // round 14 (Top.Xl, Right.Xl, Bottom.Dp6/Md/Xl) kept for parity.
        var root = RepoRoot();
        var metrics = File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml"));
        // Real references only (round-15 F15-QA-07 + F15-DSGN-03): comments are stripped from
        // both corpora, XAML consumption must be an actual {Dynamic|Static}Resource reference,
        // and CS consumption a string literal or CrystalThemeKeys reference to the key. A key
        // named only in a comment no longer counts as consumed; an allowlisted key that gained
        // a consumer is flagged stale instead of silently staying pinned.
        var xamlCorpus = new StringBuilder();
        var csCorpus = new StringBuilder();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(root, "src"), "*.xaml", SearchOption.AllDirectories)
                     .Concat(Directory.EnumerateFiles(Path.Combine(root, "src"), "*.cs", SearchOption.AllDirectories)))
        {
            var name = Path.GetFileName(file);
            if (name is "Metrics.xaml" or "CrystalThemeKeys.cs")
            {
                continue;
            }

            if (file.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase))
            {
                xamlCorpus.Append(StripXamlComments(File.ReadAllText(file)));
                xamlCorpus.Append('\n');
            }
            else
            {
                csCorpus.Append(StripCsLineAndBlockComments(File.ReadAllText(file)));
                csCorpus.Append('\n');
            }
        }

        var allowList = new HashSet<string>(StringComparer.Ordinal)
        {
            "Crystal.Margin.Lg",
            "Crystal.Margin.Top.Xl",
            "Crystal.Margin.Right.Xl",
            "Crystal.Margin.Bottom.Dp6",
            "Crystal.Margin.Bottom.Md",
            "Crystal.Margin.Bottom.Xl",
        };
        var xamlText = xamlCorpus.ToString();
        var csText = csCorpus.ToString();
        bool Consumed(string key) =>
            xamlText.IndexOf("{DynamicResource " + key + "}", StringComparison.Ordinal) >= 0
            || xamlText.IndexOf("{StaticResource " + key + "}", StringComparison.Ordinal) >= 0
            || csText.IndexOf("\"" + key + "\"", StringComparison.Ordinal) >= 0
            || csText.IndexOf(key.Replace("Crystal.Margin.", "Margins."), StringComparison.Ordinal) >= 0;
        foreach (Match match in Regex.Matches(metrics, "x:Key=\"(Crystal\\.Margin\\.[^\"]+)\""))
        {
            var key = match.Groups[1].Value;
            if (allowList.Contains(key))
            {
                Assert.False(Consumed(key), $"Allowlisted margin token {key} now has a consumer; remove it from the allowlist (stale pin)");
            }
            else
            {
                Assert.True(Consumed(key), $"Margin token {key} has no consumer outside comments and is not on the documented allowlist");
            }
        }

        // Crystal.Shadow.Color must precede the HighContrast shadow effects: the Light/Dark
        // effects reference it by same-dictionary StaticResource, which cannot forward-reference.
        var highContrast = File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Schemes", "HighContrast.xaml"));
        var colorIndex = highContrast.IndexOf("x:Key=\"Crystal.Shadow.Color\"", StringComparison.Ordinal);
        var effectIndex = highContrast.IndexOf("<DropShadowEffect", StringComparison.Ordinal);
        Assert.True(colorIndex >= 0 && effectIndex >= 0 && colorIndex < effectIndex,
            "Crystal.Shadow.Color must be defined before the HighContrast shadow effects (same-dictionary StaticResource order)");
    }

    [Fact]
    public void Template_spacing_literals_do_not_equal_margin_or_padding_token_values()
    {
        // Literal guard (round-14 F14-DSGN-02): a template Margin/Padding literal whose value
        // exactly equals a Crystal.Margin.*/Crystal.Padding.* token value must use the token, so
        // a spacing change reaches it. One-off alignment nudges (1, -1, 0) equal no such token
        // and stay literal by the Metrics policy.
        var root = RepoRoot();
        var metrics = File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml"));
        var tokenValues = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in Regex.Matches(metrics, "<Thickness\\s+x:Key=\"(Crystal\\.(?:Margin|Padding)\\.[^\"]+)\">\\s*([^<]+?)\\s*</Thickness>"))
        {
            tokenValues.Add(match.Groups[2].Value.Trim());
        }

        // Thickness-normalized comparison (round-15 F15-DSGN-01): 1/2/4-component
        // values expand to the same four sides, so "6,0" and "6,0,6,0" are one value.
        static string? NormalizeThickness(string value)
        {
            var parts = value.Split(',').Select(part => part.Trim()).ToArray();
            return parts.Length switch
            {
                1 => string.Join(",", parts[0], parts[0], parts[0], parts[0]),
                2 => string.Join(",", parts[0], parts[1], parts[0], parts[1]),
                4 => string.Join(",", parts),
                _ => null,
            };
        }

        var normalizedTokenValues = new HashSet<string>(StringComparer.Ordinal);
        foreach (var tokenValue in tokenValues)
        {
            var normalized = NormalizeThickness(tokenValue);
            if (normalized is not null)
            {
                normalizedTokenValues.Add(normalized);
            }
        }

        var offenders = new List<string>();
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var text = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(text, "\\b(?:Margin|Padding)=\"([^\"]+)\""))
            {
                var value = match.Groups[1].Value;
                var normalizedValue = NormalizeThickness(value);
                if (value.Contains('{') || normalizedValue is null || !normalizedTokenValues.Contains(normalizedValue))
                {
                    continue;
                }

                var line = text.Substring(0, match.Index).Count(c => c == '\n') + 1;
                var relative = file.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1);
                offenders.Add($"{relative}:{line} literal \"{value}\" equals a margin/padding token value - use the token");
            }
        }

        // Setter form (round-15 F15-DSGN-01): Property="Margin|Padding" Value="..."
        // (including TargetName setters) bypassed the attribute-form guard above; the
        // same token-equal rule now covers both spellings, on comment-stripped text.
        var setterPattern = new Regex("<Setter\\b[^>]*Property=\"(Margin|Padding)\"[^>]*Value=\"([^\"]+)\"");
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var text = StripXamlComments(File.ReadAllText(file));
            foreach (Match match in setterPattern.Matches(text))
            {
                var value = match.Groups[2].Value.Trim();
                var normalized = NormalizeThickness(value);
                if (value.Contains('{') || normalized is null || !normalizedTokenValues.Contains(normalized))
                {
                    continue;
                }

                var relative = file.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1);
                offenders.Add($"{relative} setter {match.Groups[1].Value}=\"{value}\" equals a margin/padding token value - use the token");
            }
        }

        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }

    [Fact]
    public void Focus_visual_and_border_thickness_literals_are_tokenized()
    {
        // Focus-frame literals (round-14 F14-DSGN-05): the seven verbatim
        // Margin="-3" BorderThickness="3" focus frames and the BorderThickness="1" literals
        // are tokens now (Crystal.FocusVisual.*, Crystal.BorderThickness); a literal frame
        // would silently desync from the shared definition. Margin="-3" alone (switch/tag
        // overlap nudges) stays allowed.
        var root = RepoRoot();
        var metrics = File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml"));
        Assert.Contains("x:Key=\"Crystal.FocusVisual.FrameThickness\">3<", metrics);
        Assert.Contains("x:Key=\"Crystal.FocusVisual.Offset\">-3<", metrics);

        var offenders = new List<string>();
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var text = File.ReadAllText(file);
            var relative = file.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1);
            if (text.Contains("Margin=\"-3\" BorderThickness=\"3\""))
            {
                offenders.Add(relative + ": literal focus frame Margin=\"-3\" BorderThickness=\"3\" - use the Crystal.FocusVisual tokens");
            }

            if (text.Contains("BorderThickness=\"1\"") || text.Contains("BorderThickness=\"3\""))
            {
                offenders.Add(relative + ": literal BorderThickness - use Crystal.BorderThickness / Crystal.FocusVisual.FrameThickness");
            }

            // Setter form (round-15 F15-DSGN-02): Property="BorderThickness" Value="1"
            // bypassed the attribute-form check above; both spellings are token-only now
            // (uniform-1 variants included), on comment-stripped text.
            var setterText = StripXamlComments(text);
            foreach (Match match in Regex.Matches(setterText, "<Setter\\b[^>]*Property=\"BorderThickness\"[^>]*Value=\"(1|3|1\\.0|1,1,1,1)\""))
            {
                offenders.Add(relative + ": setter BorderThickness=\"" + match.Groups[1].Value + "\" - use Crystal.BorderThickness / Crystal.FocusVisual.FrameThickness");
            }
        }

        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }



    [Fact]
    public void CornerRadius_literals_match_the_pinned_optical_exemption_inventory()
    {
        // Exemption inventory (round-15 F15-DSGN-04): every literal CornerRadius is a
        // pinned optical/size-variant site — micro-optical radii (switch thumb 0.75,
        // cell 1.5), size-variant scales (GridSplitter, tab, TreeView item), pill/badge
        // optics (DialogHost/Tag/Window badges) and PackIcon clipping radii. There is no
        // Crystal.CornerRadius token scale to migrate to, so the inventory is the guard:
        // any new literal (or a changed count) fails here until it is tokenized or
        // consciously pinned with a reason.
        var expected = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["Banner.xaml|0"] = 1,
            ["CheckBox.SwitchGH.xaml|0.75"] = 1,
            ["DataGrid.Cells.xaml|1.5"] = 1,
            ["DialogHost.Control.xaml|8"] = 1,
            ["GridSplitter.xaml|2"] = 2,
            ["GridSplitter.xaml|4"] = 1,
            ["PackIcon.xaml|0"] = 1,
            ["PackIcon.xaml|10"] = 1,
            ["PackIcon.xaml|4"] = 1,
            ["PackIcon.xaml|6"] = 3,
            ["PackIcon.xaml|8"] = 1,
            ["PackIcon.xaml|999"] = 1,
            ["Tab.Item.Template.xaml|1"] = 1,
            ["Tab.Item.Template.xaml|10"] = 1,
            ["Tab.Item.Template.xaml|9"] = 1,
            ["Tag.Parts.xaml|7"] = 2,
            ["Tag.Parts.xaml|8"] = 2,
            ["Tag.Parts.xaml|9"] = 2,
            ["TreeView.Item.xaml|10"] = 1,
            ["TreeView.Item.xaml|2"] = 1,
            ["TreeView.Item.xaml|9"] = 1,
            ["Window.xaml|4"] = 1,
        };
        Assert.Equal(expected, LiteralInventory("CornerRadius"));
    }

    [Fact]
    public void KeyTime_literals_match_the_pinned_inventory()
    {
        // KeyTime inventory (round-15 F15-DSGN-06): these literals are loop-phase
        // proportions (ProgressBar indeterminate cycles, identically phased) and short
        // transition keyframes (Badge/DialogHost/Expander), not values on the Motion
        // duration scale — pinning them keeps the distinction explicit instead of
        // letting new off-scale literals appear undocumented.
        var expected = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["Badge.xaml|0:0:0"] = 2,
            ["Badge.xaml|0:0:0.2"] = 2,
            ["DialogHost.xaml|0"] = 2,
            ["DialogHost.xaml|0:0:0"] = 1,
            ["DialogHost.xaml|0:0:0.12"] = 1,
            ["Expander.xaml|0"] = 5,
            ["Expander.xaml|0:0:0.15"] = 1,
            ["Expander.xaml|0:0:0.3"] = 2,
            ["ProgressBar.Circular.xaml|0:0:0"] = 2,
            ["ProgressBar.Circular.xaml|0:0:0.7"] = 2,
            ["ProgressBar.Circular.xaml|0:0:1.4"] = 2,
            ["ProgressBar.Linear.xaml|0:0:0"] = 4,
            ["ProgressBar.Linear.xaml|0:0:0.6"] = 2,
            ["ProgressBar.Linear.xaml|0:0:0.75"] = 2,
            ["ProgressBar.Linear.xaml|0:0:1.25"] = 2,
            ["ProgressBar.Linear.xaml|0:0:1.35"] = 2,
            ["ProgressBar.Linear.xaml|0:0:1.95"] = 2,
            ["ProgressBar.Linear.xaml|0:0:2"] = 2,
        };
        Assert.Equal(expected, LiteralInventory("KeyTime"));
    }

    private Dictionary<string, int> LiteralInventory(string attributeName)
    {
        var root = RepoRoot();
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var text = StripXamlComments(File.ReadAllText(file));
            var themesRoot = Path.Combine(root, "src", "Crystal.UI", "Themes");
            var relative = (file.StartsWith(themesRoot, StringComparison.OrdinalIgnoreCase)
                ? file.Substring(themesRoot.Length + 1)
                : file).Replace('\\', '/');
            void Count(string value)
            {
                var key = relative + "|" + value.Trim();
                counts[key] = counts.TryGetValue(key, out var count) ? count + 1 : 1;
            }

            foreach (Match match in Regex.Matches(text, "\\b" + attributeName + "=\"([^\"]+)\""))
            {
                if (!match.Groups[1].Value.Contains('{'))
                {
                    Count(match.Groups[1].Value);
                }
            }

            foreach (Match match in Regex.Matches(text, "<Setter\\b[^>]*Property=\"" + attributeName + "\"[^>]*Value=\"([^\"]+)\""))
            {
                if (!match.Groups[1].Value.Contains('{'))
                {
                    Count(match.Groups[1].Value);
                }
            }
        }

        return counts;
    }


    [Fact]
    public void PackIcon_icon_size_setters_use_icon_size_tokens_when_a_token_exists()
    {
        // Narrow size-token guard (round-15 F15-DSGN-09 remainder): only the PackIcon
        // IconSize setters have unambiguous token meaning. Values with a
        // Crystal.Icon.Size.* token must use it; 20/24 stay literal because no token
        // exists for them. The Width/Height ladder beside them is the container scale
        // definition (comment in PackIcon.xaml), not a token candidate.
        var root = RepoRoot();
        var metrics = File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml"));
        var tokenValues = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in Regex.Matches(metrics, "x:Key=\"Crystal\\.Icon\\.Size[^\"]*\"[^>]*>\\s*([^<]+?)\\s*<"))
        {
            tokenValues.Add(match.Groups[1].Value.Trim());
        }

        Assert.True(tokenValues.Count >= 3, "Crystal.Icon.Size tokens must exist in Metrics.xaml");

        var packIcon = StripXamlComments(File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "PackIcon.xaml")));
        var offenders = new List<string>();
        foreach (Match match in Regex.Matches(packIcon, "<Setter\\b[^>]*Property=\"IconSize\"[^>]*Value=\"([^\"]+)\""))
        {
            var value = match.Groups[1].Value.Trim();
            if (!value.Contains('{') && tokenValues.Contains(value))
            {
                offenders.Add($"PackIcon.xaml setter IconSize=\"{value}\" equals a Crystal.Icon.Size token value - use the token");
            }
        }

        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }


    [Fact]
    public void DynamicResource_motion_durations_are_confined_to_dialog_and_drawer_hosts()
    {
        // Motion discipline (round-15 F15-DSGN-05): Crystal.Motion.* is StaticResource
        // everywhere except DialogHost.xaml/DrawerHost.xaml, whose DynamicResource
        // references let the reduced-motion runtime switch reach live storyboards.
        var root = RepoRoot();
        var offenders = new List<string>();
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var name = Path.GetFileName(file);
            if (name is "DialogHost.xaml" or "DrawerHost.xaml")
            {
                continue;
            }

            var text = StripXamlComments(File.ReadAllText(file));
            if (text.Contains("{DynamicResource Crystal.Motion."))
            {
                offenders.Add(name + " uses {DynamicResource Crystal.Motion.*} outside DialogHost/DrawerHost");
            }
        }

        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }

    private static string StripXamlComments(string text)
        => Regex.Replace(text, "<!--[\\s\\S]*?-->", m => new string('\n', m.Value.Count(c => c == '\n')));

    private static string StripCsLineAndBlockComments(string text)
    {
        var result = new StringBuilder(text.Length);
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == '/' && i + 1 < text.Length && (text[i + 1] == '/' || text[i + 1] == '*'))
            {
                if (text[i + 1] == '/')
                {
                    while (i < text.Length && text[i] != '\n')
                        i++;
                }
                else
                {
                    i += 2;
                    while (i + 1 < text.Length && !(text[i] == '*' && text[i + 1] == '/'))
                    {
                        if (text[i] == '\n')
                            result.Append('\n');
                        i++;
                    }

                    i = Math.Min(i + 2, text.Length);
                }

                result.Append(' ');
                continue;
            }

            result.Append(text[i]);
            i++;
        }

        return result.ToString();
    }
}
