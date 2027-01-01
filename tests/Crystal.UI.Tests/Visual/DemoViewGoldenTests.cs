#if CRYSTAL_GOLDENS
using System.IO;
using System.Windows;
using Crystal.UI.Demo.ViewModels;
using Crystal.UI.Demo.Views;
using Crystal.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Visual regression of the demo application pages: every page of src/Crystal.UI.Demo is rendered
/// offscreen in the light theme and compared with a golden image in VisualBaselines/views.
/// The demo application is net10.0-windows; the goldens run on the single net10 leg
/// against the committed baselines (round-20 F20-QA-03).
/// </summary>
public class DemoViewGoldenTests
{
    public static IEnumerable<object[]> Views => DemoViewScene.Names.Select(name => new object[] { name });

    [Theory]
    [MemberData(nameof(Views))]
    public void View_matches_baseline(string name)
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var root = DemoViewScene.Build(name, CrystalThemeVariant.Light);
                // Round-28 F28-QA-02: renders at t=0 deliberately - the 27-A pump settle was
                // reverted (64334fd) because pumping destabilizes time-based demo pockets;
                // the evidenced decision lives in the drift ledger (docs/EXECUTED-COVERAGE.md).
                var bitmap = VisualTestHost.Render(root, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            VisualBaseline.FolderDir("views"),
            name.ToLowerInvariant(),
            png!);
    }

    /// <summary>
    /// Every page rendered in the dark theme as well (round-20 F20-QA-05 widened this from
    /// the six README-screenshot pages to all views): a dark-theme regression in any page
    /// now fails a golden instead of passing unseen.
    /// </summary>
    public static IEnumerable<object[]> DarkViews => Views;

    [Theory]
    [MemberData(nameof(DarkViews))]
    public void Dark_view_matches_baseline(string name)
    {
        Assert.Contains(name, DemoViewScene.Names);

        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var root = DemoViewScene.Build(name, CrystalThemeVariant.Dark);
                // Round-28 F28-QA-02: renders at t=0 deliberately - the 27-A pump settle was
                // reverted (64334fd) because pumping destabilizes time-based demo pockets;
                // the evidenced decision lives in the drift ledger (docs/EXECUTED-COVERAGE.md).
                var bitmap = VisualTestHost.Render(root, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            VisualBaseline.FolderDir("views-dark"),
            name.ToLowerInvariant(),
            png!);
    }

    /// <summary>Round-22 F22-QA-06: the six README-screenshot pages (docs/1.png through
    /// docs/6.png: Home, Button, Card, Input, TreeView, Snackbar) also render in High
    /// Contrast - the pocket the Light/Dark pair left invisible.</summary>
    public static IEnumerable<object[]> HighContrastViews => new[]
    {
        "Home", "Button", "Card", "Input", "TreeView", "Snackbar"
    }.Select(name => new object[] { name });

    [Theory]
    [MemberData(nameof(HighContrastViews))]
    public void HighContrast_view_matches_baseline(string name)
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var root = DemoViewScene.Build(name, CrystalThemeVariant.HighContrast);
                // Round-28 F28-QA-02: renders at t=0 deliberately - the 27-A pump settle was
                // reverted (64334fd) because pumping destabilizes time-based demo pockets;
                // the evidenced decision lives in the drift ledger (docs/EXECUTED-COVERAGE.md).
                var bitmap = VisualTestHost.Render(root, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            VisualBaseline.FolderDir("views-highcontrast"),
            name.ToLowerInvariant(),
            png!);
    }

    /// <summary>Round-20 F20-QA-05: one narrow-width render guards small-window layout
    /// (the standard goldens all use the 1160px host width).</summary>
    [Theory]
    [InlineData("Input", CrystalThemeVariant.Light)]
    [InlineData("Input", CrystalThemeVariant.Dark)]
    public void Narrow_view_matches_baseline(string name, CrystalThemeVariant variant)
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var root = DemoViewScene.Build(name, variant, 480);
                // Round-28 F28-QA-02: renders at t=0 deliberately - the 27-A pump settle was
                // reverted (64334fd) because pumping destabilizes time-based demo pockets;
                // the evidenced decision lives in the drift ledger (docs/EXECUTED-COVERAGE.md).
                var bitmap = VisualTestHost.Render(root, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            VisualBaseline.FolderDir("views-narrow"),
            name.ToLowerInvariant() + "-narrow" + (variant == CrystalThemeVariant.Dark ? "-dark" : string.Empty),
            png!);
    }

    [Fact]
    public void Every_demo_view_has_a_scene()
    {
        // Widest-predicate enumeration with exclusion pins (round-12 F12-QA-02): a new demo
        // page in a sub-namespace (Views.<Folder>) or any other FrameworkElement shape must
        // fail here until it is pinned as an exclusion or added as a scene, instead of
        // silently getting no golden (DemoSection below was exactly that blind spot).
        var all = typeof(HomeView).Assembly.GetTypes()
            .Where(t => (t.Namespace == "Crystal.UI.Demo.Views"
                         || (t.Namespace?.StartsWith("Crystal.UI.Demo.Views.", StringComparison.Ordinal) ?? false))
                        && !t.IsAbstract && typeof(FrameworkElement).IsAssignableFrom(t))
            .ToArray();

        string[] Names(Func<Type, bool> predicate) => all
            .Where(predicate)
            .Select(t => t.FullName!)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        // The one helper under Views that is not a page: the section wrapper in Views.Controls.
        Assert.Equal(
            new[] { "Crystal.UI.Demo.Views.Controls.DemoSection" },
            Names(t => (t.Namespace?.StartsWith("Crystal.UI.Demo.Views.", StringComparison.Ordinal) ?? false)));
        Assert.Equal(new string[0], Names(t => t.IsGenericTypeDefinition));

        var views = all
            .Where(t => t.Namespace == "Crystal.UI.Demo.Views")
            .Select(t => t.Name.EndsWith("View", StringComparison.Ordinal) ? t.Name[..^4] : t.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        var scenes = DemoViewScene.Names.OrderBy(n => n, StringComparer.Ordinal).ToArray();

        Assert.Equal(views, scenes);
    }
    [Fact]
    public void Catalogue_matches_scenes_and_views()
    {
        // Round-25 F25-UXW-05: the third side of Every_demo_view_has_a_scene - the live
        // catalogue (MainWindowViewModel DemoItems, constructed on the drawer-fact temp-
        // settings seam) must reach exactly the pages that have a scene and a view type,
        // so a page with a golden but no CreatePage entry (or the reverse) fails here.
        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            var settingsDir = Path.Combine(Path.GetTempPath(), "Crystal.UI.Demo.CatalogueTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(settingsDir);
            MainWindowViewModel.SettingsFilePathOverride = Path.Combine(settingsDir, "settings.json");
            MainWindowViewModel? viewModel = null;
            try
            {
                using var services = new ServiceCollection().BuildServiceProvider();
                viewModel = new MainWindowViewModel(services);

                var catalogue = viewModel.DemoItems
                    .Select(item => item.Name)
                    .OrderBy(n => n, StringComparer.Ordinal)
                    .ToArray();
                var scenes = DemoViewScene.Names.OrderBy(n => n, StringComparer.Ordinal).ToArray();
                var views = typeof(HomeView).Assembly.GetTypes()
                    .Where(t => t.Namespace == "Crystal.UI.Demo.Views"
                                && !t.IsAbstract && typeof(FrameworkElement).IsAssignableFrom(t))
                    .Select(t => t.Name.EndsWith("View", StringComparison.Ordinal) ? t.Name[..^4] : t.Name)
                    .OrderBy(n => n, StringComparer.Ordinal)
                    .ToArray();

                Assert.Equal(scenes, catalogue);
                Assert.Equal(views, catalogue);
            }
            finally
            {
                viewModel?.DetachThemeChanged();
                ThemeManager.SetTheme(initial);
                MainWindowViewModel.SettingsFilePathOverride = null;
                try { Directory.Delete(settingsDir, recursive: true); } catch { }
            }
        });
    }
}
#endif
