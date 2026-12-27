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
    public void Margin_tokens_have_a_consumer_or_are_documented_scale_steps()
    {
        // Liveness guard (round-14 F14-DSGN-04): every Crystal.Margin.* key has a consumer in
        // src XAML/CS, or is a documented public scale step: Margin.Lg / Margin.Right.Lg (no
        // template consumes them; kept for consumers) and the matrix-completion steps added in
        // round 14 (Top.Xl, Right.Xl, Bottom.Dp6/Md/Xl) kept for parity.
        var root = RepoRoot();
        var metrics = StripXamlComments(File.ReadAllText(Path.Combine(root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml")));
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

        // Spacing liveness (round-17 F17-DSGN-03): the same guard now covers the
        // Crystal.Spacing.* family. All six keys are consumed by the demo token browser
        // (inside the src corpus above), so the allowlist stays empty and a key that loses
        // its last consumer fails here until it is allowlisted as a documented scale step.
        foreach (Match match in Regex.Matches(metrics, "x:Key=\"Crystal\\.Spacing\\.[^\"]+\""))
        {
            var spacingKey = match.Groups[1].Value;
            Assert.True(Consumed(spacingKey), $"Spacing token {spacingKey} has no consumer outside comments; consume it or allowlist it as a documented scale step");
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
    public void Icon_size_literals_use_icon_size_tokens_when_a_token_exists()
    {
        // XML-walked icon-size guard (round-17 F17-DSGN-02, widened by F17-DSGN-01): every
        // Setter whose Property ends in IconSize, and every PackIcon Size setter, in the
        // theme XAML is read from the parsed document (any attribute order, Setter.Value
        // element form included) and compared numerically against the Crystal.Icon.Size.*
        // token values, so a size-scale change propagates to every site and a re-spelled
        // literal (16.0) cannot slip past. The Width/Height ladder beside them is the
        // container scale definition (comment in PackIcon.xaml), not a token candidate.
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
        void Check(string fileName, string propertyName, string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Contains('{'))
                return;

            if (double.TryParse(value.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var numeric) && tokenValues.Contains(numeric))
            {
                offenders.Add($"{fileName} {propertyName}=\"{value.Trim()}\" equals a Crystal.Icon.Size token value - use the token");
            }
        }

        foreach (var file in ThemeFilesExceptSchemes(root))
        {
            var fileName = Path.GetFileName(file);
            var isPackIcon = string.Equals(fileName, "PackIcon.xaml", StringComparison.Ordinal);
            foreach (var element in XDocument.Load(file).Descendants())
            {
                if (element.Name.LocalName == "Setter")
                {
                    var property = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Property")?.Value;
                    if (property is not null && (property.EndsWith("IconSize", StringComparison.Ordinal) || (isPackIcon && property == "Size")))
                    {
                        var value = element.Attributes().FirstOrDefault(a => a.Name.LocalName == "Value")?.Value
                            ?? element.Elements().FirstOrDefault(e => e.Name.LocalName == "Value")?.Value;
                        Check(fileName, $"Setter {property}", value);
                    }
                }

                foreach (var attribute in element.Attributes())
                {
                    if (attribute.Name.LocalName.EndsWith("IconSize", StringComparison.Ordinal) || (isPackIcon && attribute.Name.LocalName == "Size"))
                    {
                        Check(fileName, $"attribute {attribute.Name.LocalName}", attribute.Value);
                    }
                }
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
