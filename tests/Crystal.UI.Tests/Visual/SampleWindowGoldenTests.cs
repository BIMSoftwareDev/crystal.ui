#if CRYSTAL_GOLDENS
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using CrystalClashRevitDemo.Windows;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Visual regression of the clash-detection sample windows (samples/CrystalClashRevitDemo): the content of
/// every window is rendered offscreen in the light and dark themes (round-22 F22-QA-06: the dark renders
/// joined the light ones) at the size the window declares and compared with a
/// golden image in VisualBaselines/samples resp. VisualBaselines/samples-dark. The window chrome (CrystalWindow header) is the template of the
/// library and is covered by the dedicated CrystalWindow chrome goldens (round-20 F20-QA-04); these goldens
/// guard the page content of the sample itself.
/// </summary>
public class SampleWindowGoldenTests
{
    public static IEnumerable<object[]> Windows => new[]
    {
        "ClashSearchWindow", "ClashResultsWindow", "ClashDetailWindow", "ClashRulesWindow"
    }.Select(name => new object[] { name });

    /// <summary>The baseline file names of the sample windows, without the extension. Derived from the
    /// window list above (code), NOT from the folder: folder-derived lists are circular and cannot
    /// catch a stale or missing golden (round-8 F8-QA-01).</summary>
    public static string[] BaselineNames => Windows.Select(w => ((string)w[0]).ToLowerInvariant()).ToArray();

    private static CrystalWindow Create(string name) => name switch
    {
        "ClashSearchWindow" => new ClashSearchWindow(),
        "ClashResultsWindow" => new ClashResultsWindow(),
        "ClashDetailWindow" => new ClashDetailWindow(),
        "ClashRulesWindow" => new ClashRulesWindow(),
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown sample window.")
    };

    [Fact]
    public void Every_sample_window_has_a_golden()
    {
        // Derived from the sample assembly (mirrors Every_demo_view_has_a_scene): a new
        // sample window without a golden entry fails here instead of shipping untested (F9-QA-01).
        // Widest-predicate enumeration with exclusion pins (round-12 F12-QA-02): a window in a
        // sub-namespace, a generic window, or a window without a public parameterless
        // constructor fails here until it is pinned/reviewed and wired into Create + Windows.
        var all = typeof(ClashSearchWindow).Assembly.GetTypes()
            .Where(t => (t.Namespace == "CrystalClashRevitDemo.Windows"
                         || (t.Namespace?.StartsWith("CrystalClashRevitDemo.Windows.", StringComparison.Ordinal) ?? false))
                        && !t.IsAbstract && typeof(Window).IsAssignableFrom(t))
            .ToArray();

        string[] Names(Func<Type, bool> predicate) => all
            .Where(predicate)
            .Select(t => t.FullName!)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new string[0], Names(t => t.IsGenericTypeDefinition));
        Assert.Equal(new string[0], Names(t => t.GetConstructor(Type.EmptyTypes) is null));

        var derived = all
            .Select(t => t.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(
            Windows.Select(w => (string)w[0]).OrderBy(n => n, StringComparer.Ordinal).ToArray(),
            derived);
    }

    [Theory]
    [MemberData(nameof(Windows))]
    public void Sample_window_matches_baseline(string name)
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var window = Create(name);
                var content = (FrameworkElement)window.Content;
                window.Content = null;

                var host = new Border { Width = window.Width, Height = window.Height };
                host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
                host.Child = content;

                var bitmap = VisualTestHost.Render(host, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            VisualBaseline.FolderDir("samples"),
            name.ToLowerInvariant(),
            png!);
    }
    [Theory]
    [MemberData(nameof(Windows))]
    public void Dark_sample_window_matches_baseline(string name)
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true));

                var window = Create(name);
                var content = (FrameworkElement)window.Content;
                window.Content = null;

                var host = new Border { Width = window.Width, Height = window.Height };
                host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
                host.Child = content;

                var bitmap = VisualTestHost.Render(host, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(
            VisualBaseline.FolderDir("samples-dark"),
            name.ToLowerInvariant(),
            png!);
    }
}
#endif
