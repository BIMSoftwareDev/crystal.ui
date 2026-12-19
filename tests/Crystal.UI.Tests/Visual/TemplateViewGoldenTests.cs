#if NET8_0_OR_GREATER
using System.IO;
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

        VisualBaseline.AssertMatches(TemplateBaselinesDir(), "clash-pane", png!);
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

        VisualBaseline.AssertMatches(TemplateBaselinesDir(), "clash-results-window", png!);
    }

    private static string TemplateBaselinesDir() =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "template");
}
#endif
