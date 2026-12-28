using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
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

    private static readonly string[] ExpectedMarginPaddingLiterals =
    [
        "Actionbar.xaml|Margin|8,0,6,0",
        "Actionbar.xaml|Margin|8,0,6,0",
        "Card.xaml|Margin|1",
        "CheckBox.Primitives.xaml|Margin|-2.5",
        "CheckBox.Switch.xaml|Margin|-3",
        "CheckBox.Switch.xaml|Margin|2",
        "CheckBox.SwitchGH.xaml|Margin|-3",
        "CheckBox.SwitchGH.xaml|Margin|2",
        "ComboBox.Template.xaml|Margin|-1",
        "ComboBox.Template.xaml|Margin|16,20",
        "ComboBox.Template.xaml|Margin|16,20",
        "ComboBox.Template.xaml|Margin|4,0,8,0",
        "ComboBox.Template.xaml|Padding|10,7",
        "DataGrid.Cells.xaml|Margin|0,3",
        "DataGrid.Cells.xaml|Margin|4,0,8,0",
        "DataGrid.Headers.xaml|Margin|-4,0,0,0",
        "DataGrid.Headers.xaml|Margin|0,0,-4,0",
        "DataGrid.Headers.xaml|Margin|0,0,3,3",
        "DataGrid.Headers.xaml|Padding|3,7,4,7",
        "DataGrid.ScrollViewer.xaml|Padding|24,32",
        "DataGrid.xaml|Margin|0,3,0,0",
        "DialogHost.Control.xaml|Margin|0,14,0,0",
        "DialogHost.Control.xaml|Margin|0,20,0,0",
        "DialogHost.Control.xaml|Margin|8,-6,-6,0",
        "Expander.Header.xaml|Margin|1",
        "Expander.xaml|Margin|1",
        "GroupBox.xaml|Margin|1",
        "ListView.Columns.xaml|Padding|3,6,4,6",
        "ListView.Item.xaml|Margin|-1",
        "ListView.Item.xaml|Margin|0,6,0,6",
        "Navigation.xaml|Margin|12,0,12,12",
        "PasswordBox.Template.xaml|Margin|-1",
        "RadioButton.Card.xaml|Margin|-2.5",
        "RadioButton.xaml|Margin|-2.5",
        "Snackbar.Message.xaml|Margin|0,1,10,0",
        "Snackbar.Message.xaml|Margin|8,-2,-4,-2",
        "Snackbar.Parts.xaml|Margin|-2",
        "Snackbar.xaml|Margin|1",
        "Snackbar.xaml|Padding|14,10",
        "Tab.Item.Template.xaml|Margin|0,2,0,6",
        "Tab.Item.Template.xaml|Margin|6,0,-4,0",
        "Tab.Parts.xaml|Margin|-1",
        "Tab.xaml|Margin|0,0,2,4",
        "Tab.xaml|Margin|0,0,8,4",
        "Tab.xaml|Margin|2,0,0,4",
        "Tab.xaml|Margin|4,0,0,4",
        "Tab.xaml|Margin|8,0,0,4",
        "Tag.Parts.xaml|Margin|-3",
        "Tag.Template.xaml|Margin|0,0,5,0",
        "Tag.Template.xaml|Margin|4,0,-2,0",
        "Tag.Template.xaml|Margin|5,0,0,0",
        "TextBox.Template.xaml|Margin|-1",
        "TextBox.Template.xaml|Margin|1",
        "ToolTip.xaml|Margin|0,0,8,4",
        "ToolTip.xaml|Margin|0.5",
        "ToolTip.xaml|Margin|8,0,0,4",
        "TreeView.Item.xaml|Margin|0,5,4,5",
        "Window.Dialog.xaml|Margin|0,0,4,4",
        "Window.Dialog.xaml|Margin|0,1,8,0",
        "Window.Dialog.xaml|Margin|0,2,12,0",
        "Window.Dialog.xaml|Margin|0,20,0,0",
        "Window.Dialog.xaml|Padding|8 10",
        "Window.xaml|Margin|0,0,4,4",
        "Window.xaml|Margin|0,1,0,0",
        "Window.xaml|Margin|16,0,12,0",
    ];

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
        var metrics = StripXamlComments(File.ReadAllText(Path.Combine(
            RepoRoot(), "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml")));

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
        {
            var key = match.Groups[1].Value;
            Assert.False(values.ContainsKey(key), $"Duplicate Crystal.Margin.* key {key} in Metrics.xaml (comment-stripped) - a duplicated x:Key breaks dictionary load");
            values[key] = match.Groups[2].Value.Trim();
        }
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
        Assert.Equal("4", values["Crystal.Margin.Xs"]);
        Assert.Equal("8", values["Crystal.Margin.Sm"]);
        Assert.Equal("12", values["Crystal.Margin.Md"]);
        Assert.Equal("16", values["Crystal.Margin.Lg"]);
        Assert.Equal("24", values["Crystal.Margin.Xl"]);
        Assert.Equal("-4,4,-4,4", values["Crystal.Margin.Menu.Separator"]);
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
    public void Metrics_tokens_have_a_consumer_or_are_documented_scale_steps()
    {
        // Liveness guard (round-14 F14-DSGN-04, generalized round-18 F18-DSGN-02): every
        // Metrics.xaml key has a library consumer, is a documented demo-showcase scale step
        // (the demo-only list below, classified in the Metrics comment), or is one of the six
        // documented dead margin steps. Both pins are stale-checked in both directions: an
        // allowlisted key that gains a consumer, a demo-only key that loses its last demo use,
        // and a demo-only key that gains a library consumer each fail here until the key is
        // reclassified deliberately. Comments are stripped from both corpora, XAML consumption
        // must be an actual {Dynamic|Static}Resource reference, and CS consumption a string
        // literal or CrystalThemeKeys.Margins reference (round-15 F15-QA-07 + F15-DSGN-03
        // definitions, unchanged).
        var root = RepoRoot();
        var metrics = StripXamlComments(File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml")));
        (string Xaml, string Cs) Corpus(string dir)
        {
            var xamlCorpus = new StringBuilder();
            var csCorpus = new StringBuilder();
            foreach (var file in Directory.EnumerateFiles(Path.Combine(root, dir), "*.xaml", SearchOption.AllDirectories)
                         .Concat(Directory.EnumerateFiles(Path.Combine(root, dir), "*.cs", SearchOption.AllDirectories)))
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

            return (xamlCorpus.ToString(), csCorpus.ToString());
        }

        var (libXaml, libCs) = Corpus(Path.Combine("src", "Crystal.UI"));
        var (demoXaml, demoCs) = Corpus(Path.Combine("src", "Crystal.UI.Demo"));
        bool Consumed(string key, string xamlText, string csText) =>
            xamlText.IndexOf("{DynamicResource " + key + "}", StringComparison.Ordinal) >= 0
            || xamlText.IndexOf("{StaticResource " + key + "}", StringComparison.Ordinal) >= 0
            || csText.IndexOf("\"" + key + "\"", StringComparison.Ordinal) >= 0
            || csText.IndexOf(key.Replace("Crystal.Margin.", "Margins."), StringComparison.Ordinal) >= 0;

        var deadAllowList = new HashSet<string>(StringComparer.Ordinal)
        {
            "Crystal.Margin.Lg",
            "Crystal.Margin.Top.Xl",
            "Crystal.Margin.Right.Xl",
            "Crystal.Margin.Bottom.Dp6",
            "Crystal.Margin.Bottom.Md",
            "Crystal.Margin.Bottom.Xl",
        };
        // Demo-showcase scale steps (round-18 F18-DSGN-02): public keys whose only consumers
        // today are the demo token browser / demo pages (classified in the Metrics comment).
        // The six Crystal.Spacing.* keys ride this list too (round-17 F17-DSGN-03 coverage).
        var demoOnly = new HashSet<string>(StringComparer.Ordinal)
        {
            "Crystal.FontWeight.Bold",
            "Crystal.Spacing.Xs",
            "Crystal.Spacing.Sm",
            "Crystal.Spacing.Md",
            "Crystal.Spacing.Lg",
            "Crystal.Spacing.Xl",
            "Crystal.Spacing.Xxl",
            "Crystal.Margin.Sm",
            "Crystal.FontSize.Micro",
            "Crystal.FontSize.Xs",
            "Crystal.FontSize.Small",
            "Crystal.FontSize.Large",
            "Crystal.FontSize.Display",
        };
        foreach (Match match in Regex.Matches(metrics, "x:Key=\"[^\"]+\""))
        {
            var key = match.Groups[1].Value;
            var inLibrary = Consumed(key, libXaml, libCs);
            var inDemo = Consumed(key, demoXaml, demoCs);
            if (deadAllowList.Contains(key))
            {
                Assert.False(inLibrary || inDemo, $"Allowlisted token {key} now has a consumer; remove it from the allowlist (stale pin)");
            }
            else if (demoOnly.Contains(key))
            {
                Assert.False(inLibrary, $"Demo-only token {key} gained a library consumer; move it off the demo-only list (stale pin)");
                Assert.True(inDemo, $"Demo-only token {key} lost its last demo consumer and is now dead; consume it or reclassify it deliberately");
            }
            else
            {
                Assert.True(inLibrary, $"Metrics token {key} has no library consumer outside comments; consume it, or classify it as a demo-showcase/dead scale step with a reason");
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
        var metrics = StripXamlComments(File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml")));
        var tokenValues = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in Regex.Matches(metrics, "<Thickness\\s+x:Key=\"(Crystal\\.(?:Margin|Padding)\\.[^\"]+)\">\\s*([^<]+?)\\s*</Thickness>"))
        {
            tokenValues.Add(match.Groups[2].Value.Trim());
        }

        // Thickness-normalized comparison (round-15 F15-DSGN-01, spelling-insensitive since
        // round-16 F16-DSGN-01/02): the class-level NormalizeThickness helper expands
        // 1/2/4-component values to the same four sides, so "6,0", "6 0" and "6,0,6,0" are
        // one value, and "6.0" canonicalizes to "6".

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
            // Comment-stripped (round-16 F16-DSGN-02): a commented-out literal must not fire.
            var text = StripXamlComments(File.ReadAllText(file));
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

        // Setter form (round-15 F15-DSGN-01, XML-parsed since round-16 F16-DSGN-02): the
        // regex form only saw Property-before-Value attribute order on one line; walking
        // the parsed tree covers every attribute order and the <Setter.Value> element
        // form, and comments are not elements so commented-out setters cannot fire either.
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var document = XDocument.Load(file);
            var relative = file.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1);
            foreach (var setter in document.Descendants().Where(e => e.Name.LocalName == "Setter"))
            {
                var property = setter.Attribute("Property")?.Value;
                if (property is not ("Margin" or "Padding"))
                {
                    continue;
                }

                var value = setter.Attribute("Value")?.Value
                            ?? setter.Elements().FirstOrDefault(e => e.Name.LocalName == "Setter.Value")?.Value;
                if (value is null)
                {
                    continue;
                }

                value = value.Trim();
                var normalized = NormalizeThickness(value);
                if (value.Contains('{') || normalized is null || !normalizedTokenValues.Contains(normalized))
                {
                    continue;
                }

                offenders.Add($"{relative} setter {property}=\"{value}\" equals a margin/padding token value - use the token");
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
        var metrics = StripXamlComments(File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml")));
        Assert.Contains("x:Key=\"Crystal.FocusVisual.FrameThickness\">3<", metrics);
        Assert.Contains("x:Key=\"Crystal.FocusVisual.Offset\">-3<", metrics);

        // XML walk (round-16 F16-DSGN-02): the old text/regex form missed spellings like
        // BorderThickness="1,1", " 1" or "1.0" and the Setter.Value element form; parsed
        // attributes plus numeric normalization cover every spelling, and commented-out
        // markup is not an element so it cannot fire the guard either.
        var offenders = new List<string>();
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var relative = file.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length + 1);
            var document = XDocument.Load(file);
            foreach (var element in document.Descendants())
            {
                var borderValue = element.Attribute("BorderThickness")?.Value;
                var borderNormalized = borderValue is not null && !borderValue.Contains('{')
                    ? NormalizeThickness(borderValue.Trim())
                    : null;
                if (borderNormalized is "1,1,1,1" or "3,3,3,3")
                {
                    offenders.Add(relative + ": literal BorderThickness=\"" + borderValue + "\" - use Crystal.BorderThickness / Crystal.FocusVisual.FrameThickness");
                }

                var marginValue = element.Attribute("Margin")?.Value;
                if (borderNormalized == "3,3,3,3" && marginValue is not null && !marginValue.Contains('{')
                    && NormalizeThickness(marginValue.Trim()) == "-3,-3,-3,-3")
                {
                    offenders.Add(relative + ": literal focus frame Margin=\"" + marginValue + "\" BorderThickness=\"" + borderValue + "\" - use the Crystal.FocusVisual tokens");
                }

                if (element.Name.LocalName == "Setter" && element.Attribute("Property")?.Value == "BorderThickness")
                {
                    var setterValue = element.Attribute("Value")?.Value
                                      ?? element.Elements().FirstOrDefault(e => e.Name.LocalName == "Setter.Value")?.Value;
                    if (setterValue is not null && !setterValue.Contains('{')
                        && NormalizeThickness(setterValue.Trim()) is "1,1,1,1" or "3,3,3,3")
                    {
                        offenders.Add(relative + ": setter BorderThickness=\"" + setterValue.Trim() + "\" - use Crystal.BorderThickness / Crystal.FocusVisual.FrameThickness");
                    }
                }
            }
        }


        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }



    [Fact]
    public void Margin_padding_literals_match_the_pinned_optical_nudge_inventory()
    {
        // Round-21 F21-DSGN-06: novel-value Margin/Padding literals are a deliberate
        // optical-nudge class (the token-equal guard above still forces token use
        // when a literal equals a token value). The nudges themselves are now
        // pinned exactly: any new or re-valued literal fails here until it is
        // tokenized or consciously added with a reason.
        var root = RepoRoot();
        var found = new List<string>();
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var text = StripXamlComments(File.ReadAllText(file));
            foreach (Match match in Regex.Matches(text, "\\b(Margin|Padding)=\"([^\"]+)\""))
            {
                var value = match.Groups[2].Value;
                var normalized = NormalizeThickness(value);
                if (value.Contains('{') || normalized is null || normalized == "0,0,0,0")
                {
                    continue;
                }

                found.Add(Path.GetFileName(file) + "|" + match.Groups[1].Value + "|" + value);
            }
        }

        found.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedMarginPaddingLiterals, found);
    }

    [Fact]
    public void CornerRadius_literals_match_the_pinned_optical_exemption_inventory()
    {
        // Exemption inventory (round-15 F15-DSGN-04): every literal CornerRadius is a
        // pinned optical/size-variant site — micro-optical radii (switch thumb 0.75,
        // cell 1.5), size-variant scales (GridSplitter, tab, TreeView item), pill/badge
        // optics (DialogHost/Tag/Window badges) and PackIcon clipping radii. There is no
        // Crystal.CornerRadius token scale to migrate to, so the inventory is the guard:
        // any new literal (or a moved/re-valued literal) fails here until it is tokenized or
        // consciously pinned with a reason.
        // Site pin (round-18 F18-DSGN-04): file|line|value sites, not per-file counts.
        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            "Banner.xaml|25|0",
            "CheckBox.SwitchGH.xaml|203|0.75",
            "DataGrid.Cells.xaml|253|1.5",
            "DialogHost.Control.xaml|53|8",
            "GridSplitter.xaml|154|4",
            "GridSplitter.xaml|15|2",
            "GridSplitter.xaml|36|2",
            "PackIcon.xaml|121|6",
            "PackIcon.xaml|140|4",
            "PackIcon.xaml|147|6",
            "PackIcon.xaml|154|6",
            "PackIcon.xaml|161|8",
            "PackIcon.xaml|168|10",
            "PackIcon.xaml|172|999",
            "PackIcon.xaml|176|0",
            "Tab.Item.Template.xaml|116|10",
            "Tab.Item.Template.xaml|164|1",
            "Tab.Item.Template.xaml|202|9",
            "Tag.Parts.xaml|101|9",
            "Tag.Parts.xaml|40|8",
            "Tag.Parts.xaml|52|7",
            "Tag.Parts.xaml|57|9",
            "Tag.Parts.xaml|84|8",
            "Tag.Parts.xaml|96|7",
            "TreeView.Item.xaml|148|10",
            "TreeView.Item.xaml|256|9",
            "TreeView.Item.xaml|38|2",
            "Window.xaml|218|4",
        };
        Assert.Equal(expected, LiteralSites("CornerRadius"));
    }

    [Fact]
    public void KeyTime_literals_match_the_pinned_inventory()
    {
        // KeyTime inventory (round-15 F15-DSGN-06): these literals are loop-phase
        // proportions (ProgressBar indeterminate cycles, identically phased) and short
        // transition keyframes (Badge/DialogHost/Expander), not values on the Motion
        // duration scale — pinning them keeps the distinction explicit instead of
        // letting new off-scale literals appear undocumented.
        // Site pin (round-18 F18-DSGN-04): file|line|value sites, not per-file counts.
        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            "Badge.xaml|15|0:0:0",
            "Badge.xaml|17|0:0:0.2",
            "Badge.xaml|21|0:0:0",
            "Badge.xaml|23|0:0:0.2",
            "DialogHost.xaml|134|0",
            "DialogHost.xaml|164|0",
            "DialogHost.xaml|45|0:0:0",
            "DialogHost.xaml|94|0:0:0.12",
            "Expander.xaml|101|0",
            "Expander.xaml|23|0",
            "Expander.xaml|35|0",
            "Expander.xaml|36|0:0:0.15",
            "Expander.xaml|37|0:0:0.3",
            "Expander.xaml|63|0",
            "Expander.xaml|64|0:0:0.3",
            "Expander.xaml|83|0",
            "ProgressBar.Circular.xaml|53|0:0:0",
            "ProgressBar.Circular.xaml|54|0:0:0.7",
            "ProgressBar.Circular.xaml|55|0:0:1.4",
            "ProgressBar.Circular.xaml|61|0:0:0",
            "ProgressBar.Circular.xaml|62|0:0:0.7",
            "ProgressBar.Circular.xaml|63|0:0:1.4",
            "ProgressBar.Linear.xaml|102|0:0:0",
            "ProgressBar.Linear.xaml|103|0:0:0.75",
            "ProgressBar.Linear.xaml|104|0:0:1.35",
            "ProgressBar.Linear.xaml|105|0:0:1.95",
            "ProgressBar.Linear.xaml|110|0:0:0",
            "ProgressBar.Linear.xaml|111|0:0:0.75",
            "ProgressBar.Linear.xaml|112|0:0:1.35",
            "ProgressBar.Linear.xaml|113|0:0:1.95",
            "ProgressBar.Linear.xaml|86|0:0:0",
            "ProgressBar.Linear.xaml|87|0:0:0.6",
            "ProgressBar.Linear.xaml|88|0:0:1.25",
            "ProgressBar.Linear.xaml|89|0:0:2",
            "ProgressBar.Linear.xaml|94|0:0:0",
            "ProgressBar.Linear.xaml|95|0:0:0.6",
            "ProgressBar.Linear.xaml|96|0:0:1.25",
            "ProgressBar.Linear.xaml|97|0:0:2",
        };
        Assert.Equal(expected, LiteralSites("KeyTime"));
    }

    [Fact]
    public void BeginTime_literals_match_the_pinned_inventory()
    {
        // Round-20 F20-DSGN-01: keyframe timelines are exempt from the Motion duration
        // tokens and from reduced-motion rewriting (RefreshMotionDurations rewrites the
        // Crystal.Motion.* dictionary values, which Duration= animations resolve;
        // KeyTime/BeginTime timelines do not); the exemption is documented in
        // docs/A11Y-FOCUS.md. The sole BeginTime literal is the Expander collapse
        // delay, pinned here so a new timeline delay cannot appear undocumented.
        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            "Expander.xaml|54|0:0:0.15",
        };
        Assert.Equal(expected, LiteralSites("BeginTime"));
    }

    [Fact]
    public void Duration_zero_sites_match_the_pinned_inventory()
    {
        // Duration inventory (round-18 F18-DSGN-04): every literal Duration in the themes
        // is pinned site-by-site (file|line|value); at HEAD all sixty are "0" (instant
        // states, not motion - ThemeDictionaryStructureTests already forbids non-zero raw
        // durations outright). A new instant animation or a "0" creeping onto a timed
        // element fails here until it is pinned deliberately.
        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            "Button.xaml|84|0",
            "Button.xaml|92|0",
            "CheckBox.Primitives.xaml|67|0",
            "CheckBox.Primitives.xaml|76|0",
            "CheckBox.Switch.xaml|41|0",
            "CheckBox.Switch.xaml|45|0",
            "CheckBox.Switch.xaml|54|0",
            "CheckBox.Switch.xaml|58|0",
            "CheckBox.Switch.xaml|62|0",
            "CheckBox.SwitchGH.xaml|40|0",
            "CheckBox.SwitchGH.xaml|44|0",
            "CheckBox.SwitchGH.xaml|48|0",
            "CheckBox.SwitchGH.xaml|52|0",
            "CheckBox.SwitchGH.xaml|56|0",
            "CheckBox.SwitchGH.xaml|60|0",
            "CheckBox.SwitchGH.xaml|69|0",
            "CheckBox.SwitchGH.xaml|73|0",
            "CheckBox.SwitchGH.xaml|77|0",
            "CheckBox.SwitchGH.xaml|81|0",
            "CheckBox.SwitchGH.xaml|85|0",
            "DialogHost.xaml|133|0",
            "DialogHost.xaml|139|0",
            "DialogHost.xaml|143|0",
            "DialogHost.xaml|147|0",
            "DialogHost.xaml|151|0",
            "DialogHost.xaml|155|0",
            "DialogHost.xaml|163|0",
            "DialogHost.xaml|169|0",
            "DialogHost.xaml|173|0",
            "DialogHost.xaml|177|0",
            "DialogHost.xaml|181|0",
            "DialogHost.xaml|185|0",
            "Expander.Header.Vertical.xaml|53|0",
            "Expander.Header.Vertical.xaml|62|0",
            "Expander.Header.xaml|101|0",
            "Expander.Header.xaml|105|0",
            "Expander.Header.xaml|114|0",
            "Expander.Header.xaml|118|0",
            "Expander.Header.xaml|122|0",
            "Expander.Header.xaml|97|0",
            "Expander.ToggleButton.xaml|137|0",
            "Expander.ToggleButton.xaml|141|0",
            "Expander.ToggleButton.xaml|150|0",
            "Expander.ToggleButton.xaml|154|0",
            "Expander.ToggleButton.xaml|54|0",
            "Expander.ToggleButton.xaml|63|0",
            "Expander.xaml|100|0",
            "Expander.xaml|22|0",
            "Expander.xaml|75|0",
            "Expander.xaml|79|0",
            "Expander.xaml|82|0",
            "Expander.xaml|93|0",
            "Expander.xaml|97|0",
            "PopupBox.xaml|258|0",
            "PopupBox.xaml|266|0",
            "PopupBox.xaml|283|0",
            "RadioButton.Card.xaml|59|0",
            "RadioButton.xaml|61|0",
            "SmartHint.xaml|48|0",
            "SmartHint.xaml|57|0",
        };
        Assert.Equal(expected, LiteralSites("Duration", "0"));
    }

    // Site inventory (round-18 F18-DSGN-04): every literal attribute/Setter value of the
    // named property in the theme files, as file|line|value. StripXamlComments preserves
    // line breaks, so line numbers are the source lines; moving a literal to another
    // element or line changes its site key and fails the pinning fact until it is
    // consciously re-pinned (the round-15 per-file counts could not see the move).
    private HashSet<string> LiteralSites(string attributeName, string? onlyValue = null)
    {
        var root = RepoRoot();
        var sites = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var text = StripXamlComments(File.ReadAllText(file));
            var themesRoot = Path.Combine(root, "src", "Crystal.UI", "Themes");
            var relative = (file.StartsWith(themesRoot, StringComparison.OrdinalIgnoreCase)
                ? file.Substring(themesRoot.Length + 1)
                : file).Replace('\\', '/');
            void Add(Match match)
            {
                var value = match.Groups[1].Value.Trim();
                if (onlyValue is not null && value != onlyValue)
                {
                    return;
                }

                var line = 1 + text.Substring(0, match.Index).Count(c => c == '\n');
                sites.Add(relative + "|" + line + "|" + value);
            }

            foreach (Match match in Regex.Matches(text, "\\b" + attributeName + "=\"([^\"]+)\""))
            {
                if (!match.Groups[1].Value.Contains('{'))
                {
                    Add(match);
                }
            }

            foreach (Match match in Regex.Matches(text, "<Setter\\b[^>]*Property=\"" + attributeName + "\"[^>]*Value=\"([^\"]+)\""))
            {
                if (!match.Groups[1].Value.Contains('{'))
                {
                    Add(match);
                }
            }
        }

        return sites;
    }


    [Fact]
    public void Icon_size_literals_use_icon_size_tokens_when_a_token_exists()
    {
        // XML-walked icon-size guard (round-17 F17-DSGN-02 + F17-DSGN-01, widened round-18
        // F18-DSGN-01): every Setter whose Property ends in IconSize or is Size, and every
        // Size/IconSize attribute on any element (Size on PackIcon elements), in the theme
        // XAML is read from the parsed document (any attribute order, Setter.Value element
        // form included) and compared numerically against the Crystal.Icon.Size.* token
        // values, so a size-scale change propagates to every site and a re-spelled literal
        // (16.0) cannot slip past. The round-17 form scoped the Size check to PackIcon.xaml
        // and missed the menu chevron in Menu.Submenu.xaml (tokenized in round-18). The
        // Width/Height ladder beside them is the container scale definition (comment in
        // PackIcon.xaml), not a token candidate; fixed PackIcon Width/Height boxes are
        // pinned separately by file|line|value.
        var root = RepoRoot();
        var metricsPath = Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml");
        var tokenValues = new HashSet<double>();
        foreach (var element in XDocument.Load(metricsPath).Descendants())
        {
            var key = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Key")?.Value;
            if (key is not null && key.StartsWith("Crystal.Icon.Size", StringComparison.Ordinal))
            {
                Assert.True(double.TryParse(element.Value.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var tokenValue), $"Icon-size token {key} must parse as a number");
                tokenValues.Add(tokenValue);
            }
        }

        Assert.Equal(6, tokenValues.Count);

        var offenders = new List<string>();
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            offenders.AddRange(CollectIconSizeOffenders(XDocument.Load(file), Path.GetFileName(file), tokenValues));
        }

        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }

    private static List<string> CollectIconSizeOffenders(XDocument document, string fileName, HashSet<double> tokenValues)
    {
        var offenders = new List<string>();
        void Check(string propertyName, string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Contains('{'))
                return;

            if (double.TryParse(value.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var numeric) && tokenValues.Contains(numeric))
            {
                offenders.Add($"{fileName} {propertyName}=\"{value.Trim()}\" equals a Crystal.Icon.Size token value - use the token");
            }
        }

        foreach (var element in document.Descendants())
        {
            if (element.Name.LocalName == "Setter")
            {
                var property = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Property")?.Value;
                if (property is not null && (property.EndsWith("IconSize", StringComparison.Ordinal) || property == "Size"))
                {
                    var value = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Value")?.Value
                        ?? element.Elements().FirstOrDefault(e => e.Name.LocalName == "Value")?.Value;
                    Check($"Setter {property}", value);
                }
            }

            foreach (var attribute in element.Attributes())
            {
                if (attribute.Name.LocalName.EndsWith("IconSize", StringComparison.Ordinal)
                    || (element.Name.LocalName == "PackIcon" && attribute.Name.LocalName == "Size"))
                {
                    Check($"attribute {attribute.Name.LocalName}", attribute.Value);
                }
            }
        }

        return offenders;
    }

    [Fact]
    public void Icon_size_guard_catches_a_literal_Size_outside_PackIcon_xaml()
    {
        // Self-test (round-18 F18-DSGN-01): the widened guard must flag a token-equal literal
        // Size on a PackIcon element in any theme file (the round-17 form was scoped to
        // PackIcon.xaml and missed Menu.Submenu.xaml's chevron), and must stay silent for the
        // tokenized DynamicResource form. A literal Size Setter flags in any file too.
        var tokenValues = new HashSet<double> { 11, 12, 14, 16, 20, 24 };
        var literal = CollectIconSizeOffenders(
            XDocument.Parse("<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:controls=\"urn:crystal\"><controls:PackIcon Size=\"12.0\" /></ResourceDictionary>"),
            "Menu.Submenu.xaml", tokenValues);
        Assert.Single(literal);

        var tokenized = CollectIconSizeOffenders(
            XDocument.Parse("<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:controls=\"urn:crystal\"><controls:PackIcon Size=\"{DynamicResource Crystal.Icon.Size.Xs}\" /></ResourceDictionary>"),
            "Menu.Submenu.xaml", tokenValues);
        Assert.Empty(tokenized);

        var setter = CollectIconSizeOffenders(
            XDocument.Parse("<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Setter Property=\"Size\" Value=\"16\" /></ResourceDictionary>"),
            "Any.xaml", tokenValues);
        Assert.Single(setter);
    }

    [Fact]
    public void PackIcon_width_height_literals_match_the_pinned_fixed_box_inventory()
    {
        // Fixed glyph-box inventory (round-18 F18-DSGN-01): Width/Height literals on PackIcon
        // elements in templates are fixed layout boxes (dropdown glyphs, splitter grips,
        // password eye, tag close, popup chevron, snackbar status icon), NOT icon-size
        // scale steps - tokenizing them would make template chrome rescale with a
        // consumer's Crystal.Icon.Size override and shift layout teeth. The pin is per
        // site (file|line|attribute=value) via XML line info, so a new literal, a moved
        // literal or a re-valued one fails until it is tokenized or consciously re-pinned
        // here. The PackIconContainer Width/Height ladder in PackIcon.xaml is the scale
        // definition itself and is not part of this inventory.
        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            "ComboBox.Parts.xaml|31|Height=10",
            "ComboBox.Parts.xaml|31|Width=10",
            "GridSplitter.xaml|156|Height=10",
            "GridSplitter.xaml|156|Width=10",
            "GridSplitter.xaml|44|Height=16",
            "GridSplitter.xaml|44|Width=16",
            "PasswordBox.Parts.xaml|27|Height=10",
            "PasswordBox.Parts.xaml|27|Width=10",
            "PopupBox.xaml|303|Height=22",
            "PopupBox.xaml|303|Width=22",
            "Snackbar.Message.xaml|79|Height=16",
            "Snackbar.Message.xaml|79|Width=16",
            "Tag.Parts.xaml|41|Height=9",
            "Tag.Parts.xaml|41|Width=9",
            "Tag.Parts.xaml|85|Height=9",
            "Tag.Parts.xaml|85|Width=9",
            "TextBox.Parts.xaml|31|Height=10",
            "TextBox.Parts.xaml|31|Width=10",
            "Window.Dialog.xaml|75|Height=18",
            "Window.Dialog.xaml|75|Width=18",
        };
        var root = RepoRoot();
        var themesRoot = Path.Combine(root, "src", "Crystal.UI", "Themes");
        var actual = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var relative = file.Substring(themesRoot.Length + 1).Replace('\\', '/');
            foreach (var element in XDocument.Load(file, LoadOptions.SetLineInfo).Descendants())
            {
                if (element.Name.LocalName != "PackIcon")
                {
                    continue;
                }

                foreach (var attribute in element.Attributes())
                {
                    if ((attribute.Name.LocalName is "Width" or "Height") && !attribute.Value.Contains('{'))
                    {
                        var line = ((System.Xml.IXmlLineInfo)element).LineNumber;
                        actual.Add(relative + "|" + line + "|" + attribute.Name.LocalName + "=" + attribute.Value.Trim());
                    }
                }
            }
        }

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Radius_tokens_are_never_referenced_with_StaticResource()
    {
        // Radius freeze guard (round-18 F18-DSGN-03): CrystalTheme scales Crystal.Radius.*
        // values at runtime (BaseRadius changes rewrite them in the theme dictionary), so a
        // {StaticResource Crystal.Radius.*} template reference would capture the load-time
        // value and ignore later changes - every radius reference stays {DynamicResource
        // ...}, like the motion tokens confined by the fact below. The DynamicResource
        // count assert keeps the guard from going vacuous if the references ever vanish.
        var root = RepoRoot();
        var offenders = new List<string>();
        var dynamicRefs = 0;
        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var text = StripXamlComments(File.ReadAllText(file));
            if (Regex.IsMatch(text, "\\{\\s*StaticResource\\s+Crystal\\.Radius\\."))
            {
                offenders.Add(Path.GetFileName(file) + " uses {StaticResource Crystal.Radius.*}");
            }

            dynamicRefs += Regex.Matches(text, "\\{\\s*DynamicResource\\s+Crystal\\.Radius\\.").Count;
        }

        Assert.True(dynamicRefs > 0, "no {DynamicResource Crystal.Radius.*} references found - the radius tokens lost their consumers or this guard stopped scanning");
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
            if (Regex.IsMatch(text, "\\{\\s*DynamicResource\\s+Crystal\\.Motion\\."))
            {
                offenders.Add(name + " uses {DynamicResource Crystal.Motion.*} outside DialogHost/DrawerHost");
            }
        }

        Assert.True(offenders.Count == 0, string.Join(Environment.NewLine, offenders));
    }

    // Thickness normalization shared by the spacing-literal and BorderThickness guards:
    // split on commas AND whitespace ("6 0" is the same thickness as "6,0"), canonicalize
    // each component as an invariant number ("6.0" == "6"), expand 1/2/4 components to
    // four sides; anything else (markup extensions, non-numbers) returns null.
    private static string? NormalizeThickness(string value)
    {
        var parts = Regex.Split(value.Trim(), "[,\\s]+").Where(part => part.Length > 0).ToArray();
        var numbers = new string[parts.Length];
        for (var i = 0; i < parts.Length; i++)
        {
            if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
                return null;
            numbers[i] = number.ToString("0.###", CultureInfo.InvariantCulture);
        }

        return numbers.Length switch
        {
            1 => string.Join(",", numbers[0], numbers[0], numbers[0], numbers[0]),
            2 => string.Join(",", numbers[0], numbers[1], numbers[0], numbers[1]),
            4 => string.Join(",", numbers),
            _ => null,
        };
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
