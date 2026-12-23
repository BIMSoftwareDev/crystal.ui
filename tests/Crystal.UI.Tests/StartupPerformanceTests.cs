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

    /// <summary>Absolute per-window ceiling (round-7 F7-PERF-02): the proportional budget alone would
    /// loosen when the theme build regresses toward its own budget.</summary>
    private const long WindowCeilingMs = 500;

    /// <summary>Budget for one Light&lt;-&gt;Dark switch of an already-built theme (round-7 F7-PERF-03).</summary>
    private const long ThemeSwitchBudgetMs = 250;

    /// <summary>Budget for parsing the first 24 PackIcon geometries (round-7 F7-PERF-03).</summary>
    private const long FirstGeometryBudgetMs = 1000;

    /// <summary>Budget for showing a CrystalWindow (layered window) and closing it (round-7 F7-PERF-03).</summary>
    private const long ShowWindowBudgetMs = 2000;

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
        Assert.True(perWindow < WindowCeilingMs, $"Creating a CrystalWindow took {perWindow} ms per window (absolute ceiling {WindowCeilingMs} ms, round-7 F7-PERF-02)");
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
    /// <summary>SetTheme switch cost (round-7 F7-PERF-03): switching between already-built Light/Dark
    /// themes must stay a dictionary swap, not a re-parse.</summary>
    [Fact]
    public void Theme_switch_fits_budget()
    {
        var best = long.MaxValue;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var light = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                var dark = new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true);
                VisualTestHost.UseTheme(light);

                // Warm up both directions: the first switch to a variant pays its scheme parse.
                ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                ThemeManager.SetTheme(CrystalThemeVariant.Light);

                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                    sw.Stop();
                    best = Math.Min(best, sw.ElapsedMilliseconds);

                    sw.Restart();
                    ThemeManager.SetTheme(CrystalThemeVariant.Light);
                    sw.Stop();
                    best = Math.Min(best, sw.ElapsedMilliseconds);
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var switchLine = $"Theme switch Light<->Dark: best {best} ms (budget {ThemeSwitchBudgetMs} ms)";
        _output.WriteLine(switchLine);
        WriteSummary("theme-switch", switchLine);

        Assert.True(best < ThemeSwitchBudgetMs, $"Switching the theme took best {best} ms (budget {ThemeSwitchBudgetMs} ms)");
    }

    /// <summary>First PackIcon geometry parse (round-7 F7-PERF-03): the first distinct kinds pay the
    /// stream lookup and the StreamGeometry parse with no cache reuse.</summary>
    [Fact]
    public void First_pack_icon_geometry_parse_fits_budget()
    {
        var parsed = 0;
        var elapsed = 0L;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var values = Enum.GetValues(typeof(PackIconKind));
                var sw = Stopwatch.StartNew();
                for (var i = 0; i < values.Length && parsed < 24; i++)
                {
                    if (PackIconDataFactory.GetOrCreateGeometry((PackIconKind)values.GetValue(i)!) is not null)
                        parsed++;
                }

                sw.Stop();
                elapsed = sw.ElapsedMilliseconds;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var geometryLine = $"First PackIcon geometry parses: {parsed} kinds in {elapsed} ms (budget {FirstGeometryBudgetMs} ms)";
        _output.WriteLine(geometryLine);
        WriteSummary("first-geometry", geometryLine);

        Assert.True(parsed >= 20 && elapsed < FirstGeometryBudgetMs,
            $"Parsing the first geometries took {elapsed} ms for {parsed} kinds (budget {FirstGeometryBudgetMs} ms for 24 kinds)");
    }

    /// <summary>Real Show/render price (round-7 F7-PERF-03): CrystalWindow is a layered window
    /// (WindowStyle None + AllowsTransparency), whose creation the ApplyTemplate timing cannot see.</summary>
    [Fact]
    public void Showing_a_crystal_window_fits_budget()
    {
        var best = long.MaxValue;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                void ShowClose()
                {
                    var window = new CrystalWindow
                    {
                        Width = 480,
                        Height = 320,
                        Content = new Button { Content = "Probe" },
                    };
                    window.Show();
                    window.UpdateLayout();
                    window.Close();
                }

                ShowClose(); // warm up the layered-window path

                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    ShowClose();
                    sw.Stop();
                    best = Math.Min(best, sw.ElapsedMilliseconds);
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var showLine = $"CrystalWindow Show+layout+Close: best {best} ms (budget {ShowWindowBudgetMs} ms)";
        _output.WriteLine(showLine);
        WriteSummary("show-window", showLine);

        Assert.True(best < ShowWindowBudgetMs, $"Showing a CrystalWindow took best {best} ms (budget {ShowWindowBudgetMs} ms)");
    }

}
