using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Round-20 F20-DSGN-04 pin: C# dependency-property defaults that are literals bypass
/// the BaseRadius scale and the Motion tokens, and sat outside every XAML literal
/// inventory. The inventories below pin them exactly (file=value multisets, sorted):
/// a new literal default, a changed value or a removed site fails here until the
/// design accepts it consciously (resolve from the theme at template-apply time or
/// update these lists). Classification: corner radii are optical defaults like the
/// XAML inventory in CornerRadiusLiteralTests; the motion defaults 250 ms equals the
/// Motion.Slow token value and 200 ms the Motion.Normal value today, retuning a
/// token without touching these literals is a conscious pin update. The DrawerHost
/// static durations are pinned by field (300 ms open has no token; 250 ms close
/// equals Motion.Slow; 40 ms is the shadow fade). Pure filesystem/string checks,
/// any OS.
/// </summary>
public sealed class CSharpLiteralDefaultsTests
{
    [Fact]
    public void CornerRadius_dp_defaults_match_the_pinned_inventory()
    {
        var found = Scan(@"(PropertyMetadata|FrameworkPropertyMetadata)\(new CornerRadius\(([\d.]+)d?\)");
        found.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedCornerRadii, found);
    }

    [Fact]
    public void Motion_dp_defaults_match_the_pinned_inventory()
    {
        var found = Scan(@"PropertyMetadata\((new Duration\()?TimeSpan\.FromMilliseconds\((\d+)\)");
        found.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedMotionDefaults, found);
    }

    [Fact]
    public void DrawerHost_static_duration_defaults_match_the_pinned_values()
    {
        var text = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Crystal.UI", "Controls", "DrawerHost.cs"));
        Assert.Equal("300", FieldValue(text, "_defaultOpenTimeSpan"));
        Assert.Equal("250", FieldValue(text, "_defaultCloseTimeSpan"));
        Assert.Equal("40", FieldValue(text, "_shadowFadeTimeSpan"));
    }

    private static string FieldValue(string text, string field)
    {
        var match = Regex.Match(text, Regex.Escape(field) + @"\s*=\s*TimeSpan\.FromMilliseconds\((\d+)\)");
        Assert.True(match.Success, field + " declaration not found");
        return match.Groups[1].Value;
    }

    private static List<string> Scan(string pattern)
    {
        var root = Path.Combine(RepoRoot(), "src", "Crystal.UI");
        var found = new List<string>();
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            var normalized = file.Replace('\\', '/');
            if (normalized.Contains("/obj/") || normalized.Contains("/bin/"))
                continue;

            var text = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(text, pattern))
            {
                var value = match.Groups[match.Groups.Count - 1].Value;
                found.Add(Path.GetFileName(file) + "=" + value);
            }
        }

        return found;
    }

    private static readonly string[] ExpectedCornerRadii =
    [
        "Badge.Appearance.cs=9",
        "Badge.State.cs=9",
        "Badge.State.cs=9",
        "CheckBoxAssist.Properties.cs=4.0",
        "ComboBoxAssist.Chrome.cs=6.0",
        "PackIconContainer.Properties.cs=6.0",
        "ProgressBarAssist.cs=3",
        "ProgressBarAssist.cs=3",
        "RadioButtonAssist.Indicator.cs=8.0",
        "ScrollBarAssist.cs=4",
        "SideNavigation.cs=8",
        "Snackbar.Appearance.cs=8",
        "TextBoxAssist.Properties.cs=0.0",
        "TextBoxAssist.Properties.cs=6.0",
    ];

    private static readonly string[] ExpectedMotionDefaults =
    [
        "ProgressBarAssist.cs=200",
        "Snackbar.Animation.cs=250",
        "Snackbar.Animation.cs=250",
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
