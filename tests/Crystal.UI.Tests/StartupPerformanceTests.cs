using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows;
using System.IO;
using System.Runtime.InteropServices;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;
using Xunit.Abstractions;

namespace Crystal.UI.Tests;

/// <summary>
/// Cold start budget: parsing Icons.json (2.9 MB after trimming) and building the theme.
/// Every measurement warms up first (untimed) and then takes the minimum of three timed runs —
/// a single stopwatch reading on a shared runner measures the loudest neighbour, not the library
/// (round-6 F6-QA-12, F6-PERF-04). The theme measurement clears the per-thread shared-dictionary
/// cache before each timed build (F6-PERF-05), so the XAML parse the first theme in a process
/// pays is measured, whatever ran before it.
/// Budgets are set from the values recorded in <c>docs/PERF.md</c> (windows-latest) with a wide
/// margin for a noisy runner — they catch an order-of-magnitude regression, not jitter:
/// Icons.json parses in under 600 ms; the theme builds in under 200 ms on net8/net48 and 350 ms
/// on net10 (recorded ~29/~22/~32 ms).
/// The window budget has no floor (round-6 F6-QA-03, F6-PERF-02): a window must cost less than
/// half of the theme build measured in the same run, so a window that secretly rebuilt the theme
/// fails on every framework. The window timing is ApplyTemplate plus a Measure/Arrange pass —
/// not a real Show/render, whose layered-window price stays unmeasured (docs/PERF.md).
/// The actual milliseconds go to the test output and to one <c>startup-perf-*.md</c> file per
/// measurement next to the test assembly (overwritten, not appended), which the CI step
/// "Startup performance summary" collects into the job summary.
/// The numbers are warm-JIT in-process numbers; the cold process start (CLR + assembly load) is not part of
/// the unit test run.
/// </summary>
public class StartupPerformanceTests
{
    private static readonly bool IsNetFramework =
        RuntimeInformation.FrameworkDescription.StartsWith(".NET Framework", StringComparison.Ordinal);

    private const long IconBudgetMs = 600;

    /// <summary>Memory budget for the icon index: the trimmed JSON path data as chars (`docs/PERF.md` records ~2.89M).</summary>
    private const long IconCharsBudget = 3_100_000;

    /// <summary>A window must cost less than this share of the theme build measured in the same run.</summary>
    private const int WindowShareOfTheme = 2;

    private static long ThemeBudgetMs => IsNetFramework ? 200 : Environment.Version.Major >= 10 ? 350 : 200;

    private readonly ITestOutputHelper _output;

    public StartupPerformanceTests(ITestOutputHelper output) => _output = output;

    /// <summary>Writes one markdown file per measurement for the CI job summary.</summary>
    private static void WriteSummary(string slug, string line)
    {
        try
        {
            var framework = RuntimeInformation.FrameworkDescription
                .Replace(' ', '-')
                .Replace('/', '-');
            var path = Path.Combine(AppContext.BaseDirectory, $"startup-perf-{framework}-{slug}.md");
            File.WriteAllText(path, "- " + line + Environment.NewLine);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    /// <summary>Warms up, then builds the theme three times with a cleared cache; the minimum is the measurement.</summary>
    private static (long BestMs, CrystalTheme Theme) MeasureTheme()
    {
        _ = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);

        CrystalTheme? first = null;
        var best = long.MaxValue;
        for (var i = 0; i < 3; i++)
        {
            SharedResourceDictionary.ClearCache();
            var sw = Stopwatch.StartNew();
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            sw.Stop();
            first ??= theme;
            best = Math.Min(best, sw.ElapsedMilliseconds);
        }

        return (best, first!);
    }

    [Fact]
    public void Icon_data_parse_fits_budget()
    {
        var data = PackIconDataFactory.CreateIcons();
        var best = long.MaxValue;
        for (var i = 0; i < 3; i++)
        {
            var sw = Stopwatch.StartNew();
            data = PackIconDataFactory.CreateIcons();
            sw.Stop();
            best = Math.Min(best, sw.ElapsedMilliseconds);
        }

        long chars = 0;
        foreach (var value in data.Values)
            chars += value.Length;

        var iconsLine = $"Icons.json: {data.Count} icons, {chars} chars of path data, parsed in {best} ms (budget {IconBudgetMs} ms)";
        _output.WriteLine(iconsLine);
        WriteSummary("icons", iconsLine);

        Assert.NotEmpty(data);
        Assert.True(chars < IconCharsBudget, $"The icon index grew to {chars} chars (budget {IconCharsBudget}) — it is kept for the process lifetime (docs/PERF.md)");
        Assert.True(best < IconBudgetMs, $"Parsing Icons.json took {best} ms (budget {IconBudgetMs} ms)");
    }

    [Fact]
    public void Theme_creation_fits_budget()
    {
        var elapsed = 0L;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                (elapsed, _) = MeasureTheme();
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var themeLine = $"CrystalTheme + controls: created in {elapsed} ms (min of 3, cache cleared; budget {ThemeBudgetMs} ms)";
        _output.WriteLine(themeLine);
        WriteSummary("theme", themeLine);

        Assert.True(elapsed < ThemeBudgetMs, $"Theme creation took {elapsed} ms (budget {ThemeBudgetMs} ms)");
    }

    [Fact]
    public void Window_creation_fits_budget()
    {
        var perWindow = 0L;
        var themeElapsed = 0L;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                // One theme shared by the windows: the way a plugin keeps it (docs/PERF.md). Its build time is
                // the scale of the window budget of this run.
                var measured = MeasureTheme();
                themeElapsed = measured.BestMs;
                VisualTestHost.UseTheme(measured.Theme);

                // Warm up: the first window of a process pays the JIT of the template code and the style lookup.
                var warmup = new CrystalWindow();
                warmup.ApplyTemplate();
                warmup.Close();

                var best = long.MaxValue;
                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    var window = new CrystalWindow();
                    window.ApplyTemplate();
                    window.Measure(new System.Windows.Size(1200, 800));
                    window.Arrange(new System.Windows.Rect(0, 0, 1200, 800));
                    sw.Stop();
                    window.Close();
                    best = Math.Min(best, sw.ElapsedMilliseconds);
                }

                perWindow = best;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var budget = Math.Max(1L, themeElapsed / WindowShareOfTheme);
        var windowLine = $"CrystalWindow: {perWindow} ms per window (min of 3, ApplyTemplate + Measure/Arrange; budget {budget} ms per window = {themeElapsed} ms theme build / {WindowShareOfTheme})";
        _output.WriteLine(windowLine);
        WriteSummary("window", windowLine);

        Assert.True(perWindow < budget, $"Creating a CrystalWindow took {perWindow} ms per window (budget {budget} ms per window, theme build {themeElapsed} ms)");
    }

    [Fact]
    public void Cards_with_default_elevation_fit_budget()
    {
        var elapsed = 0L;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var host = new WrapPanel
                {
                    Width = 800,
                    Height = 600,
                    Background = Brushes.White,
                };
                for (var i = 0; i < 50; i++)
                {
                    host.Children.Add(new Card
                    {
                        Content = new TextBlock { Text = "Card" },
                        Width = 150,
                        Height = 90,
                        Margin = new Thickness(4),
                    });
                }

                VisualTestHost.Render(host, 96);

                var best = long.MaxValue;
                for (var i = 0; i < 3; i++)
                {
                    host.InvalidateMeasure();
                    host.InvalidateArrange();
                    var sw = Stopwatch.StartNew();
                    VisualTestHost.Render(host, 96);
                    sw.Stop();
                    best = Math.Min(best, sw.ElapsedMilliseconds);
                }

                elapsed = best;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var line = $"50 Cards (default Medium elevation): rendered in {elapsed} ms (budget 2000 ms)";
        _output.WriteLine(line);
        WriteSummary("cards", line);

        Assert.True(elapsed < 2000, $"Rendering 50 default-elevation Cards took {elapsed} ms (budget 2000 ms)");
    }
}
