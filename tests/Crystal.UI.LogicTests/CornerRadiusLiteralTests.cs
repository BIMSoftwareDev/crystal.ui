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
