#if NET8_0_OR_GREATER
using System.IO;
using System.Windows;
using Crystal.UI.Demo.Views;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Visual regression of the demo application pages: every page of src/Crystal.UI.Demo is rendered
/// offscreen in the light theme and compared with a golden image in VisualBaselines/views.
/// The demo application is net8.0-windows only, so these cases exist on that target framework alone.
/// </summary>
public class DemoViewGoldenTests
{
    public static IEnumerable<object[]> Views => DemoViewScene.Names.Select(name => new object[] { name });

    [Theory]
    [MemberData(nameof(Views))]
    public void View_matches_baseline(string name)
    {
        byte[]? png = null;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var root = DemoViewScene.Build(name, CrystalThemeVariant.Light);
                var bitmap = VisualTestHost.Render(root, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "views"),
            name.ToLowerInvariant(),
            png!);
    }

    /// <summary>
    /// The pages rendered in the dark theme as well: one of each control family (the same six pages as the
    /// README screenshots). A dark-theme regression is caught there without a golden for every page.
    /// </summary>
    public static IEnumerable<object[]> DarkViews => new[]
    {
        "Home", "Button", "Card", "Input", "TreeView", "Snackbar"
    }.Select(name => new object[] { name });

    [Theory]
    [MemberData(nameof(DarkViews))]
    public void Dark_view_matches_baseline(string name)
    {
        Assert.Contains(name, DemoViewScene.Names);

        byte[]? png = null;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var root = DemoViewScene.Build(name, CrystalThemeVariant.Dark);
                var bitmap = VisualTestHost.Render(root, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "views-dark"),
            name.ToLowerInvariant(),
            png!);
    }

    [Fact]
    public void Every_demo_view_has_a_scene()
    {
        var views = typeof(HomeView).Assembly.GetTypes()
            .Where(t => t.Namespace == "Crystal.UI.Demo.Views" && !t.IsAbstract && typeof(FrameworkElement).IsAssignableFrom(t))
            .Select(t => t.Name.EndsWith("View", StringComparison.Ordinal) ? t.Name[..^4] : t.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        var scenes = DemoViewScene.Names.OrderBy(n => n, StringComparer.Ordinal).ToArray();

        Assert.Equal(views, scenes);
    }
}
#endif
