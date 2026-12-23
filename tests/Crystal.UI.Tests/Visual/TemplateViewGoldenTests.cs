#if CRYSTAL_GOLDENS
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Theming;
using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Visual regression of the Revit plugin template views (templates/crystal-revit-plugin): the clash pane
/// (a DockablePane UserControl) and the content of the results window are rendered offscreen in the light
/// theme by the host project Crystal.UI.TemplateHost, which compiles those template files without the Revit
/// API, and compared with a golden image in VisualBaselines/template.
/// </summary>
public class TemplateViewGoldenTests
{
    private const double PaneWidth = 420;

    /// <summary>The baseline file names of the template views, without the extension, derived from the
    /// VisualBaselines/template folder itself (round-7 F7-QA-06: no second hand-kept list to drift).</summary>
    public static readonly string[] Baselines = Directory
        .GetFiles(Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "template"), "*.png")
        .Select(f => Path.GetFileNameWithoutExtension(f)!)
        .OrderBy(n => n, StringComparer.Ordinal)
        .ToArray();

    [Fact]
    public void Clash_pane_matches_baseline()
    {
        byte[]? png = null;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var host = new Border { Width = PaneWidth };
                host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
                host.Child = new ClashPaneView();

                host.Measure(new Size(PaneWidth, double.PositiveInfinity));
                host.Height = Math.Ceiling(host.DesiredSize.Height);

                var bitmap = VisualTestHost.Render(host, 96);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(TemplateBaselinesDir(), Baselines[0], png!);
    }

    [Fact]
    public void Clash_results_window_content_matches_baseline()
    {
        byte[]? png = null;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var window = new ClashResultsWindow();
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

        VisualBaseline.AssertMatches(TemplateBaselinesDir(), Baselines[1], png!);
    }

    private static string TemplateBaselinesDir() =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "template");
}
#endif
