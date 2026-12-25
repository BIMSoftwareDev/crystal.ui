using System.Windows.Data;
using System.Collections.Generic;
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
/// margin for a noisy runner — they catch an order-of-magnitude regression, not jitter. The
/// current budgets (docs/PERF.md is the source of truth): Icons.json parse 400 ms (+ index under
/// 3.1M chars); theme build 200 ms on net8/net48 and 350 ms on net10; 50 Cards creation 600 ms /
/// resize 300 ms; theme switch 150 ms per direction; cache-cleared geometry re-parse 25 ms;
/// window Show 500 ms.
/// The window budget is relative with an absolute cap (round-6 F6-QA-03, F6-PERF-02, retuned
/// round-9 F9-PERF-01): a window must cost less than half of the theme build measured in the same
/// run AND less than ThemeBudget/4 (50/87/50 ms), so a window that secretly rebuilt the theme
/// fails on every framework while a fast runner cannot flake on a near-zero floor. The window timing is ApplyTemplate plus a Measure/Arrange pass —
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

    private const long IconBudgetMs = 400;

    /// <summary>Memory budget for the icon index: the trimmed JSON path data as chars (`docs/PERF.md` records ~2.89M).</summary>
    private const long IconCharsBudget = 3_100_000;

    /// <summary>A window must cost less than this share of the theme build measured in the same run.</summary>
    private const int WindowShareOfTheme = 2;

    private static long ThemeBudgetMs => IsNetFramework ? 200 : Environment.Version.Major >= 10 ? 350 : 200;

    /// <summary>Absolute per-window ceiling (round-7 F7-PERF-02, retuned round-8 F8-PERF-02): a quarter
    /// of the theme budget (50 ms net8/net48, 87 ms net10) — tight enough that a window regressing
    /// toward a full theme build fails even when the theme build itself also regressed.</summary>
    private static long WindowCeilingMs => ThemeBudgetMs / 4;

    /// <summary>Budget for one Light&lt;-&gt;Dark switch of an already-built theme (round-7 F7-PERF-03).</summary>
    private const long ThemeSwitchBudgetMs = 150;

    /// <summary>Budget for a cache-cleared re-parse of sampled PackIcon geometries (round-9 F9-PERF-05).</summary>
    private const long FirstGeometryBudgetMs = 25;

    /// <summary>Budget for showing a CrystalWindow (layered window) and closing it (round-7 F7-PERF-03).</summary>
    private const long ShowWindowBudgetMs = 500;

    /// <summary>Budgets for 50 default-elevation Cards: construction + first render, and a resize
    /// that recreates every elevation shadow (round-9 F9-PERF-02/03; construction is timed).</summary>
    private const long CardCreationBudgetMs = 600;

    private const long CardResizeBudgetMs = 300;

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
    private static (double BestMs, CrystalTheme Theme) MeasureTheme()
    {
        _ = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);

        CrystalTheme? first = null;
        var best = double.MaxValue;
        for (var i = 0; i < 3; i++)
        {
            SharedResourceDictionary.ClearCache();
            var sw = Stopwatch.StartNew();
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            sw.Stop();
            first ??= theme;
            best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
        }

        return (best, first!);
    }

    [Fact]
    public void Icon_data_parse_fits_budget()
    {
        var data = PackIconDataFactory.CreateIcons();
        var best = double.MaxValue;
        for (var i = 0; i < 3; i++)
        {
            var sw = Stopwatch.StartNew();
            data = PackIconDataFactory.CreateIcons();
            sw.Stop();
            best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
        }

        long chars = 0;
        foreach (var value in data.Values)
            chars += value.Length;

        var iconsLine = $"Icons.json: {data.Count} icons, {chars} chars of path data, parsed in {best:F1} ms (budget {IconBudgetMs} ms)";
        _output.WriteLine(iconsLine);
        WriteSummary("icons", iconsLine);

        Assert.NotEmpty(data);
        Assert.True(chars < IconCharsBudget, $"The icon index grew to {chars} chars (budget {IconCharsBudget}) — it is kept for the process lifetime (docs/PERF.md)");
        Assert.True(best < IconBudgetMs, $"Parsing Icons.json took {best:F1} ms (budget {IconBudgetMs} ms)");
    }

    [Fact]
    public void Theme_creation_fits_budget()
    {
        var elapsed = 0.0;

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

        var themeLine = $"CrystalTheme + controls: created in {elapsed:F1} ms (min of 3, cache cleared; budget {ThemeBudgetMs} ms)";
        _output.WriteLine(themeLine);
        WriteSummary("theme", themeLine);

        Assert.True(elapsed < ThemeBudgetMs, $"Theme creation took {elapsed:F1} ms (budget {ThemeBudgetMs} ms)");
    }

    [Fact]
    public void Window_creation_fits_budget()
    {
        var perWindow = 0.0;
        var themeElapsed = 0.0;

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

                var best = double.MaxValue;
                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    var window = new CrystalWindow();
                    window.ApplyTemplate();
                    window.Measure(new System.Windows.Size(1200, 800));
                    window.Arrange(new System.Windows.Rect(0, 0, 1200, 800));
                    sw.Stop();
                    window.Close();
                    best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
                }

                perWindow = best;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var budget = Math.Max(1.0, themeElapsed / WindowShareOfTheme);
        var windowLine = $"CrystalWindow: {perWindow:F1} ms per window (min of 3, ApplyTemplate + Measure/Arrange; budget {budget} ms per window = {themeElapsed:F1} ms theme build / {WindowShareOfTheme})";
        _output.WriteLine(windowLine);
        WriteSummary("window", windowLine);

        Assert.True(perWindow < budget, $"Creating a CrystalWindow took {perWindow:F1} ms per window (budget {budget} ms per window, theme build {themeElapsed:F1} ms)");
        Assert.True(perWindow < WindowCeilingMs, $"Creating a CrystalWindow took {perWindow:F1} ms per window (absolute ceiling {WindowCeilingMs} ms, round-7 F7-PERF-02)");
        Assert.True(themeElapsed < ThemeBudgetMs, $"Theme build took {themeElapsed:F1} ms (budget {ThemeBudgetMs} ms)");
    }

    [Fact]
    public void Cards_with_default_elevation_fit_budget()
    {
        var creationMs = 0.0;
        var resizeMs = 0.0;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                WrapPanel MakeHost()
                {
                    var created = new WrapPanel
                    {
                        Width = 800,
                        Height = 600,
                        Background = Brushes.White,
                    };
                    for (var i = 0; i < 50; i++)
                    {
                        created.Children.Add(new Card
                        {
                            Content = new TextBlock { Text = "Card" },
                            Width = 150,
                            Height = 90,
                            Margin = new Thickness(4),
                        });
                    }

                    return created;
                }

                // Construction + first render (elevation bitmaps included), fresh cards per rep
                // (round-9 F9-PERF-03: host construction is inside the timed region).
                var bestCreation = double.MaxValue;
                WrapPanel host = null!;
                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    host = MakeHost();
                    VisualTestHost.Render(host, 96);
                    sw.Stop();
                    bestCreation = Math.Min(bestCreation, sw.Elapsed.TotalMilliseconds);
                }

                creationMs = bestCreation;

                // Resize: every card's elevation bitmap is recreated (round-8 F8-PERF-01) — the
                // same-size re-render this test used to measure never paid that cost. Sizes are
                // distinct per card (round-12 F12-PERF-06): drop-shadow effects are frozen and
                // shared, so only the per-size shadow masks are recreated — a homogeneous resize
                // would pay for exactly one mask and understate a real drag-resize.
                var bestResize = double.MaxValue;
                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    var cardIndex = 0;
                    foreach (Card card in host.Children)
                    {
                        card.Width = 150 + ((i + 1) * 10) + (cardIndex % 10) * 4;
                        card.Height = 90 + ((i + 1) * 10) + (cardIndex % 10) * 3;
                        cardIndex++;
                    }

                    VisualTestHost.Render(host, 96);
                    sw.Stop();
                    bestResize = Math.Min(bestResize, sw.Elapsed.TotalMilliseconds);
                }

                resizeMs = bestResize;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var line = $"50 Cards (default Medium elevation): created+rendered in {creationMs:F1} ms, resized+re-rendered in {resizeMs:F1} ms (budgets {CardCreationBudgetMs}/{CardResizeBudgetMs} ms)";
        _output.WriteLine(line);
        WriteSummary("cards", line);

        Assert.True(creationMs < CardCreationBudgetMs, $"Creating/rendering 50 default-elevation Cards took {creationMs:F1} ms (budget {CardCreationBudgetMs} ms)");
        Assert.True(resizeMs < CardResizeBudgetMs, $"Resizing 50 default-elevation Cards took {resizeMs:F1} ms (budget {CardResizeBudgetMs} ms)");
    }

    /// <summary>SetTheme switch cost (round-7 F7-PERF-03): switching between already-built Light/Dark
    /// themes must stay a dictionary swap, not a re-parse.</summary>
    [Fact]
    public void Theme_switch_fits_budget()
    {
        var bestToDark = double.MaxValue;
        var bestToLight = double.MaxValue;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            Window? window = null;
            try
            {
                var light = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                var dark = new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true);
                VisualTestHost.UseTheme(light);

                // A populated live tree (round-8 F8-PERF-03): switching with a shown window
                // pays template/style invalidation across it, unlike an empty application.
                var listBox = new ListBox();
                for (var n = 0; n < 12; n++)
                {
                    listBox.Items.Add($"Item {n}");
                }

                var grid = new DataGrid
                {
                    AutoGenerateColumns = false,
                    ItemsSource = new[]
                    {
                        new { Name = "Alpha" },
                        new { Name = "Beta" },
                        new { Name = "Gamma" },
                    },
                };
                grid.Columns.Add(new DataGridTextColumn { Header = "Name", Binding = new Binding("Name") });

                window = new CrystalWindow
                {
                    Width = 480,
                    Height = 320,
                    Content = new StackPanel
                    {
                        Children =
                        {
                            new TextBlock { Text = "probe" },
                            new Button { Content = "Probe" },
                            new Card { Content = new TextBlock { Text = "Card" }, Width = 150, Height = 90 },
                            new Card { Content = new TextBlock { Text = "Card 2" }, Width = 150, Height = 90 },
                            listBox,
                            grid,
                        },
                    },
                };
                window.Show();

                // Warm up both directions: the first switch to a variant pays its scheme parse.
                ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                ThemeManager.SetTheme(CrystalThemeVariant.Light);

                // Per-direction bests with a render pump after each switch (round-9 F9-PERF-04):
                // the stopwatch now covers the invalidation actually rendering, and neither
                // direction can hide behind the other in a shared minimum.
                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                    window!.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() => { }));
                    sw.Stop();
                    bestToDark = Math.Min(bestToDark, sw.Elapsed.TotalMilliseconds);

                    sw.Restart();
                    ThemeManager.SetTheme(CrystalThemeVariant.Light);
                    window!.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() => { }));
                    sw.Stop();
                    bestToLight = Math.Min(bestToLight, sw.Elapsed.TotalMilliseconds);
                }
            }
            finally
            {
                window?.Close();
                ThemeManager.SetTheme(initial);
            }
        });

        var switchLine = $"Theme switch (populated window, pumped): Light->Dark {bestToDark:F1} ms, Dark->Light {bestToLight:F1} ms (budget {ThemeSwitchBudgetMs} ms each)";
        _output.WriteLine(switchLine);
        WriteSummary("theme-switch", switchLine);

        Assert.True(bestToDark < ThemeSwitchBudgetMs, $"Switching Light->Dark over a populated window took {bestToDark:F1} ms (budget {ThemeSwitchBudgetMs} ms)");
        Assert.True(bestToLight < ThemeSwitchBudgetMs, $"Switching Dark->Light over a populated window took {bestToLight:F1} ms (budget {ThemeSwitchBudgetMs} ms)");
    }

    /// <summary>Cache-cleared PackIcon geometry re-parse (round-9 F9-PERF-05): sampled kinds pay the
    /// StreamGeometry parse again after ClearGeometryCache. The sample is the 18 kinds with the
    /// longest path data, `None` excluded (round-12 F12-PERF-04 de-bias: a fixed enum stride
    /// over-sampled short paths and never touched the long tail). The JSON index itself stays
    /// warm, so this measures geometry parsing, not a cold index.</summary>
    [Fact]
    public void Cache_cleared_pack_icon_geometries_reparse_fits_budget()
    {
        var parsed = 0;
        var elapsed = 0.0;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var kinds = PackIconDataFactory.Icons
                    .Where(kv => kv.Key != PackIconKind.None && kv.Value.Length > 0)
                    .OrderByDescending(kv => kv.Value.Length)
                    .Take(18)
                    .Select(kv => kv.Key)
                    .ToList();

                PackIconDataFactory.ClearGeometryCache();
                foreach (var kind in kinds) // warm-up rep (untimed): JIT and first-touch paths
                {
                    PackIconDataFactory.GetOrCreateGeometry(kind);
                }

                var best = double.MaxValue;
                for (var rep = 0; rep < 3; rep++)
                {
                    PackIconDataFactory.ClearGeometryCache();
                    var sw = Stopwatch.StartNew();
                    foreach (var kind in kinds)
                    {
                        PackIconDataFactory.GetOrCreateGeometry(kind);
                    }

                    sw.Stop();
                    best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
                }

                elapsed = best;
                parsed = kinds.Count;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var geometryLine = $"Cache-cleared PackIcon geometry re-parse (index warm, longest-path kinds): {parsed} sampled kinds in {elapsed:F1} ms (budget {FirstGeometryBudgetMs} ms)";
        _output.WriteLine(geometryLine);
        WriteSummary("first-geometry", geometryLine);

        Assert.True(parsed >= 8 && elapsed < FirstGeometryBudgetMs,
            $"Cache-cleared geometry re-parse took {elapsed:F1} ms for {parsed} sampled kinds (budget {FirstGeometryBudgetMs} ms)");
    }

    /// <summary>Real Show/render price (round-7 F7-PERF-03): CrystalWindow is a layered window
    /// (WindowStyle None + AllowsTransparency), whose creation the ApplyTemplate timing cannot see.</summary>
    [Fact]
    public void Showing_a_crystal_window_fits_budget()
    {
        var best = double.MaxValue;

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
                    window.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() => { }));
                    window.UpdateLayout();
                    var renderTarget = new System.Windows.Media.Imaging.RenderTargetBitmap((int)window.Width, (int)window.Height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
                    renderTarget.Render(window.Content as System.Windows.Media.Visual);
                    window.Close();
                }

                ShowClose(); // warm up the layered-window path

                for (var i = 0; i < 3; i++)
                {
                    var sw = Stopwatch.StartNew();
                    ShowClose();
                    sw.Stop();
                    best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var showLine = $"CrystalWindow Show+render+Close: best {best:F1} ms (budget {ShowWindowBudgetMs} ms)";
        _output.WriteLine(showLine);
        WriteSummary("show-window", showLine);

        Assert.True(best < ShowWindowBudgetMs, $"Showing a CrystalWindow took best {best:F1} ms (budget {ShowWindowBudgetMs} ms)");
    }

}
