using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Round-19 F19-DSGN-05 pin: literal CornerRadius values in the shipped templates are
/// optical sizes that deliberately bypass the BaseRadius scale (see the design comment
/// in CrystalTheme.ApplyRadiusScale). The inventory is pinned exactly — a new literal,
/// a changed value or a removed site fails here until the design accepts it consciously
/// (tokenize the site or update this list). Pure filesystem/string checks, any OS.
/// </summary>
public sealed class CornerRadiusLiteralTests
{
    [Fact]
    public void Literal_corner_radii_match_the_pinned_inventory()
    {
        var themes = Path.Combine(RepoRoot(), "src", "Crystal.UI", "Themes");
        var found = new List<string>();

        foreach (var file in Directory.EnumerateFiles(themes, "*.xaml", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(text, "CornerRadius=\"([0-9.]+)\""))
            {
                found.Add(Path.GetFileName(file) + "=" + match.Groups[1].Value);
            }
        }

        found.Sort(StringComparer.Ordinal);
        Assert.Equal(Expected, found);
    }

    [Fact]
    public void Demo_corner_radii_match_the_pinned_inventory_and_sample_template_are_tokenized()
    {
        // Round-21 F21-DSGN-03: the demo keeps its optical literals, pinned exactly
        // below (the 999 pill, the TokensView swatch geometry, zeros and size-variant
        // nudges included consciously). The sample and the shipped template carry no
        // literal CornerRadius any more: every site binds Crystal.Radius.Xl, so a
        // BaseRadius retune reaches the surfaces consumers copy from.
        var root = RepoRoot();
        var demo = ScanLiterals(Path.Combine(root, "src", "Crystal.UI.Demo"));
        demo.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedDemo, demo);
        Assert.Empty(ScanLiterals(Path.Combine(root, "samples")));
        Assert.Empty(ScanLiterals(Path.Combine(root, "templates")));
    }

    private static List<string> ScanLiterals(string dir)
    {
        var found = new List<string>();
        foreach (var file in Directory.EnumerateFiles(dir, "*.xaml", SearchOption.AllDirectories))
        {
            var normalized = file.Replace('\\', '/');
            if (normalized.Contains("/obj/") || normalized.Contains("/bin/"))
                continue;

            var text = StripXamlComments(File.ReadAllText(file));
            foreach (Match match in Regex.Matches(text, "CornerRadius=\"([0-9][^\"]*)\""))
            {
                found.Add(Path.GetFileName(file) + "=" + match.Groups[1].Value);
            }
        }

        return found;
    }

    private static string StripXamlComments(string text)
        => Regex.Replace(text, "<!--[\\s\\S]*?-->", m => new string('\n', m.Value.Count(c => c == '\n')));

    private static readonly string[] Expected =
    [
        "CheckBox.SwitchGH.xaml=0.75",
        "DataGrid.Cells.xaml=1.5",
        "DialogHost.Control.xaml=8",
        "GridSplitter.xaml=2",
        "GridSplitter.xaml=2",
        "GridSplitter.xaml=4",
        "Tab.Item.Template.xaml=1",
        "Tab.Item.Template.xaml=10",
        "Tag.Parts.xaml=8",
        "Tag.Parts.xaml=8",
        "TreeView.Item.xaml=10",
        "TreeView.Item.xaml=2",
        "Window.xaml=4",
    ];

    private static readonly string[] ExpectedDemo =
    {
        "BadgeView.xaml=20",
        "BadgeView.xaml=4",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=6",
        "BannerView.xaml=8",
        "BannerView.xaml=8",
        "BannerView.xaml=8",
        "BannerView.xaml=8",
        "ButtonView.xaml=0",
        "ButtonView.xaml=999",
        "CardView.xaml=0",
        "CardView.xaml=12",
        "CardView.xaml=16",
        "ColorsView.xaml=6",
        "ColorsView.xaml=6",
        "ColorsView.xaml=6",
        "ColorsView.xaml=6",
        "ColorsView.xaml=6",
        "ColorsView.xaml=6",
        "ColorsView.xaml=8",
        "ColorsView.xaml=8",
        "ColorsView.xaml=8",
        "ColorsView.xaml=8",
        "DividerView.xaml=6",
        "DividerView.xaml=6",
        "DrawerHostView.xaml=6",
        "Generic.xaml=10",
        "GroupBoxView.xaml=16",
        "HomeView.xaml=10",
        "HomeView.xaml=10",
        "HomeView.xaml=10",
        "HomeView.xaml=10",
        "HomeView.xaml=12",
        "HomeView.xaml=22",
        "ListViewView.xaml=8",
        "ListViewView.xaml=8",
        "ListViewView.xaml=8",
        "ListViewView.xaml=8",
        "ListViewView.xaml=8",
        "ListViewView.xaml=8",
        "ListViewView.xaml=8",
        "MenuView.xaml=8",
        "MenuView.xaml=8",
        "MenuView.xaml=8",
        "ModelBrowserView.xaml=8",
        "ProgressBarView.xaml=2",
        "RulesEditorView.xaml=8",
        "ScrollViewerView.xaml=0",
        "ScrollViewerView.xaml=3",
        "TokensView.xaml=3",
        "TokensView.xaml=3",
        "TokensView.xaml=3",
        "TokensView.xaml=3",
        "TokensView.xaml=3",
        "TokensView.xaml=3",
        "TreeViewView.xaml=8",
    };

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "templates", "crystal-revit-plugin")) &&
                File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory}");
    }
}
