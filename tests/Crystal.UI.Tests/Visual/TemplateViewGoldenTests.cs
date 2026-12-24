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

    /// <summary>The baseline file names of the template views, without the extension. An explicit
    /// list on purpose: the inventory guard compares it against the folder, so a stale or missing
    /// golden fails (round-8 F8-QA-01 — folder-derived lists are circular).</summary>
    public static readonly string[] Baselines = { "clash-pane", "clash-results-window" };

    [Fact]
    public void Every_template_view_has_a_golden()
    {
        // Derived from the template host assembly (the views TemplateHost compiles):
        // a new template view without a golden fails here instead of shipping untested (F9-QA-01).
        System.Type[] types;
        try
        {
            types = typeof(ClashPaneView).Assembly.GetTypes();
        }
        catch (System.Reflection.ReflectionTypeLoadException ex)
        {
            types = ex.Types.Where(t => t is not null).ToArray()!;
        }

        var derived = types
            .Where(t => t.Namespace == "CrystalRevitPlugin" && !t.IsAbstract
                        && t.GetConstructor(Type.EmptyTypes) is not null
                        && (typeof(UserControl).IsAssignableFrom(t) || typeof(Window).IsAssignableFrom(t)))
            .Select(ToBaselineName)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(Baselines.OrderBy(n => n, StringComparer.Ordinal).ToArray(), derived);
    }

    private static string ToBaselineName(System.Type type)
    {
        var name = type.Name.EndsWith("View", StringComparison.Ordinal) ? type.Name[..^4] : type.Name;
        var builder = new System.Text.StringBuilder();
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i > 0
                && (char.IsLower(name[i - 1]) || char.IsDigit(name[i - 1])
                    || (i + 1 < name.Length && char.IsLower(name[i + 1]))))
            {
                builder.Append('-');
            }

            builder.Append(char.ToLowerInvariant(c));
        }

        return builder.ToString();
    }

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
