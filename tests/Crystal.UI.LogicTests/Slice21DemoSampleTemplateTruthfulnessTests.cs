using System;
using System.IO;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Round-21 F21-UXW-01..10 guards: demo/sample/template chrome must not promise
/// behaviour the code does not deliver (stale clash counts, results that clear on
/// cancel, dead search boxes, lying shortcuts, unguarded external actions).
/// Pure filesystem checks, so the pins run on any OS.
/// </summary>
public sealed class Slice21DemoSampleTemplateTruthfulnessTests
{
    // Normalise line endings: adjacency pins must survive a CRLF (Windows) checkout.
    private static string Read(string rel)
        => File.ReadAllText(Path.Combine(RepoRoot(), rel)).Replace("\r\n", "\n");

    [Fact]
    public void Sample_banner_and_readme_use_the_computed_universe()
    {
        var banner = Read("samples/CrystalClashRevitDemo/Windows/ClashSearchWindow.xaml");
        Assert.Contains("Found 7 clashes", banner);
        Assert.DoesNotContain("47 clashes", banner);

        var readme = Read("samples/CrystalClashRevitDemo/README.md");
        Assert.Contains("summary 7 / 3 Critical / 4 Minor / 1 Resolved", readme);
        Assert.DoesNotContain("47 / 12", readme);
    }

    [Fact]
    public void Results_chrome_follows_the_shown_rows_and_empty_filter_is_guarded()
    {
        var xaml = Read("samples/CrystalClashRevitDemo/Windows/ClashResultsWindow.xaml");
        Assert.DoesNotContain("1,842 pairs checked", xaml);
        Assert.DoesNotContain("saved into the model as annotations", xaml);

        var code = Read("samples/CrystalClashRevitDemo/Windows/ClashResultsWindow.xaml.cs");
        Assert.Contains("DeltaBorder.Visibility", code);
        Assert.Contains("if (row is null)", code);
        Assert.Contains("ShowSnackbar", code);
    }

    [Fact]
    public void Detail_status_tag_follows_the_combo_and_defaults_are_labelled()
    {
        var xaml = Read("samples/CrystalClashRevitDemo/Windows/ClashDetailWindow.xaml");
        Assert.Contains("SelectionChanged=\"OnStatusSelectionChanged\"", xaml);
        Assert.Contains("(demo history)", xaml);
        Assert.Contains("demo default", xaml);

        var code = Read("samples/CrystalClashRevitDemo/Windows/ClashDetailWindow.xaml.cs");
        Assert.Contains("StatusTag.Content = item.Content", code);
        Assert.Contains("generic illustrative schematic", code);
    }

    [Fact]
    public void Rules_demo_hint_precedes_the_tabs()
    {
        var xaml = Read("samples/CrystalClashRevitDemo/Windows/ClashRulesWindow.xaml");
        var hint = xaml.IndexOf("demo only: changes are not saved", StringComparison.Ordinal);
        var tabs = xaml.IndexOf("<TabControl", StringComparison.Ordinal);
        Assert.True(hint >= 0 && tabs > hint, "the demo-only hint must sit in the header, above the tabs");
    }

    [Fact]
    public void Template_results_swap_only_on_success()
    {
        var vm = Read("templates/crystal-revit-plugin/ClashPaneViewModel.cs");
        var failure = vm.IndexOf("if (failure is not null)", StringComparison.Ordinal);
        var clear = vm.IndexOf("Results.Clear();\n                foreach (var result in found!)", StringComparison.Ordinal);
        Assert.True(failure >= 0 && clear > failure, "Results.Clear must run only in the success branch");

        var pane = Read("templates/crystal-revit-plugin/ClashPaneView.xaml");
        Assert.Contains("Template stub", pane);

        var readme = Read("templates/crystal-revit-plugin/README.md");
        Assert.Contains("LangVersion` 13.0", readme);
    }

    [Fact]
    public void Demo_menu_binds_match_the_advertised_gestures()
    {
        var code = Read("src/Crystal.UI.Demo/Views/MenuView.xaml.cs");
        Assert.DoesNotContain("Bind(Key.X", code);
        Assert.DoesNotContain("Bind(Key.V", code);
        Assert.DoesNotContain("Bind(Key.Y", code);
        Assert.DoesNotContain("\"Bold\"", code);
        Assert.Contains("ToggleSidePanel", code);
        Assert.Contains("Keyboard.Modifiers == ModifierKeys.Shift", code);

        var xaml = Read("src/Crystal.UI.Demo/Views/MenuView.xaml");
        Assert.Contains("x:Name=\"SidePanelMenuItem\"", xaml);
    }

    [Fact]
    public void Model_browser_search_and_reset_are_honest()
    {
        var vm = Read("src/Crystal.UI.Demo/ViewModels/ModelBrowserViewModel.cs");
        Assert.Contains("ExpandToMatch(value)", vm);
        Assert.Contains("UncheckAll(Nodes)", vm);
    }

    [Fact]
    public void External_actions_are_guarded()
    {
        var pack = Read("src/Crystal.UI.Demo/ViewModels/PackIconViewModel.cs");
        Assert.Contains("catch", pack);
        Assert.Contains("Could not open the Lucide website", pack);

        var colors = Read("src/Crystal.UI.Demo/ViewModels/ColorsViewModel.cs");
        Assert.Contains("Copy failed", colors);

        var display = Read("src/Crystal.UI.Demo/XamlDisplayEx.cs");
        var count = 0;
        var at = 0;
        while ((at = display.IndexOf("TriggerCopyFailedVisualFeedback(display)", at, StringComparison.Ordinal)) >= 0)
        {
            count++;
            at++;
        }

        Assert.Equal(2, count);
    }

    [Fact]
    public void Sample_previews_carry_no_retired_universe_literals()
    {
        // Round-22 F22-UXW-01 widened in round-23 F23-UXW-01: the HTML previews (and the screenshots rendered from them)
        // present the same computed 7-clash universe as the live windows.
        foreach (var rel in new[]
        {
            "samples/CrystalClashRevitDemo/preview/01-search.html",
            "samples/CrystalClashRevitDemo/preview/02-results.html",
            "samples/CrystalClashRevitDemo/preview/03-detail.html",
            "samples/CrystalClashRevitDemo/preview/04-rules-dark.html",
            "samples/CrystalClashRevitDemo/screenshots.html",
            "samples/CrystalClashRevitDemo/Windows/ClashSearchWindow.xaml",
            "samples/CrystalClashRevitDemo/Windows/ClashRulesWindow.xaml",
            "samples/CrystalClashRevitDemo/Windows/ClashResultsWindow.xaml",
            "samples/CrystalClashRevitDemo/Windows/ClashResultsWindow.xaml.cs",
        })
        {
            var text = Read(rel);
            Assert.DoesNotContain("47 clashes", text);
            Assert.DoesNotContain("1,842", text);
            Assert.DoesNotContain("saved into the model", text);
            Assert.DoesNotContain("47 rows", text);
            Assert.DoesNotContain("Showing 7 of 47", text);
            Assert.DoesNotContain("47 total", text);
            Assert.DoesNotContain("12 Critical", text);
            Assert.DoesNotContain("35 Minor", text);
        }
    }

    [Fact]
    public void Sample_detail_preview_position_matches_the_live_window()
    {
        // Round-26 F26-UXW-03: the detail preview subtitle is the live window runtime
        // IntersectionText for C-012, not invented model coordinates.
        var preview = Read("samples/CrystalClashRevitDemo/preview/03-detail.html");
        Assert.Contains("Level 3 \u00B7 Walls vs Pipes \u00B7 depth 42 mm", preview);
        Assert.DoesNotContain("Intersection point:", preview);
        Assert.DoesNotContain("18,420", preview);

        var code = Read("samples/CrystalClashRevitDemo/Windows/ClashDetailWindow.xaml.cs");
        Assert.Contains("depth {row.Depth}", code);
    }

    [Fact]
    public void Sample_window_titles_are_functional_not_host_years()
    {
        // Round-28 F28-UXW-01: the net10 sample cannot run on Revit 2024, so no
        // window may title itself with a host year; titles pin verbatim.
        Assert.Contains("Title=\"ClashCheck · Clash search\"", Read("samples/CrystalClashRevitDemo/Windows/ClashSearchWindow.xaml"));
        Assert.Contains("Title=\"ClashCheck · Clash card\"", Read("samples/CrystalClashRevitDemo/Windows/ClashDetailWindow.xaml"));
        Assert.Contains("Title=\"ClashCheck · Clash search results (demo data)\"", Read("samples/CrystalClashRevitDemo/Windows/ClashResultsWindow.xaml"));
        Assert.Contains("Title=\"ClashCheck · Clash rules\"", Read("samples/CrystalClashRevitDemo/Windows/ClashRulesWindow.xaml"));
        Assert.DoesNotContain("Revit 2024", Read("samples/CrystalClashRevitDemo/Windows/ClashSearchWindow.xaml"));
        Assert.DoesNotContain("Revit 2024", Read("samples/CrystalClashRevitDemo/preview/01-search.html"));
        Assert.DoesNotContain("Revit 2024", Read("samples/CrystalClashRevitDemo/screenshots.html"));
        // Round-29 F29-UXW-01: preview 04 keeps both live honesty disclaimers (the
        // subtitle tail and the footer text) and never inverts the footer one.
        var rules = Read("samples/CrystalClashRevitDemo/preview/04-rules-dark.html");
        Assert.Contains("demo only: changes are not saved", rules);
        Assert.Contains("changes are not saved and apply to no run", rules);
        Assert.DoesNotContain("Changes apply to the next run", rules);
        // Round-29 F29-UXW-02: preview 01 keeps the live banner qualifier verbatim.
        Assert.Contains("Found 7 clashes in the demo data:", Read("samples/CrystalClashRevitDemo/preview/01-search.html"));
    }

    [Fact]
    public void Sample_detail_preview_rows_and_export_titles_match_the_live_windows()
    {
        // Round-28 F28-UXW-02/03: preview pair cards carry the live Category/Level/
        // Element rows and demo-default captions; Export titles match live verbatim.
        var detail = Read("samples/CrystalClashRevitDemo/preview/03-detail.html");
        Assert.Contains("Category", detail);
        Assert.Contains("Cast-in-place wall 300", detail);
        Assert.Contains("Drainage pipe Ø 110", detail);
        Assert.Contains("(demo default for every row)", detail);
        Assert.Contains("Demo only — resolution edits are not saved.", detail);
        Assert.Contains("Demo only — comments are not saved in the demo.", detail);
        Assert.DoesNotContain("Concrete B25", detail);
        Assert.DoesNotContain("Thickness", detail);
        Assert.DoesNotContain("K1 — domestic drainage", detail);
        Assert.DoesNotContain("Slope", detail);

        var results = Read("samples/CrystalClashRevitDemo/preview/02-results.html");
        Assert.Contains("exports the 7 rows to Excel.", results);
        Assert.Contains("exports the 7 rows as an HTML report.", results);
        Assert.DoesNotContain("7 demo rows", results);
    }

    private static string RepoRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir is not null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }
        }

        throw new DirectoryNotFoundException("Crystal.UI.slnx not found above the test output directory.");
    }
}
