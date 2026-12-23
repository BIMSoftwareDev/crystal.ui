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
/// every window is rendered offscreen in the light theme at the size the window declares and compared with a
/// golden image in VisualBaselines/samples. The window chrome (CrystalWindow header) is the template of the
/// library and is covered by the scene goldens; these goldens guard the page content of the sample itself.
/// </summary>
public class SampleWindowGoldenTests
{
    public static IEnumerable<object[]> Windows => new[]
    {
        "ClashSearchWindow", "ClashResultsWindow", "ClashDetailWindow", "ClashRulesWindow"
    }.Select(name => new object[] { name });

    /// <summary>The baseline file names of the sample windows, without the extension, derived from the
    /// VisualBaselines/samples folder itself (round-7 F7-QA-06: no second hand-kept list to drift;
    /// the theory above stays explicit because each case is a window type in <see cref="Create"/>).</summary>
    public static string[] BaselineNames => Directory
        .GetFiles(Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "samples"), "*.png")
        .Select(f => Path.GetFileNameWithoutExtension(f)!)
        .OrderBy(n => n, StringComparer.Ordinal)
        .ToArray();

    private static CrystalWindow Create(string name) => name switch
    {
        "ClashSearchWindow" => new ClashSearchWindow(),
        "ClashResultsWindow" => new ClashResultsWindow(),
        "ClashDetailWindow" => new ClashDetailWindow(),
        "ClashRulesWindow" => new ClashRulesWindow(),
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown sample window.")
    };

    [Theory]
    [MemberData(nameof(Windows))]
    public void Sample_window_matches_baseline(string name)
    {
        byte[]? png = null;

        StaRunner.Run(() =>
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
            Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "samples"),
            name.ToLowerInvariant(),
            png!);
    }
}
#endif
