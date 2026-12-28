using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Collections.Generic;
using System.Windows.Threading;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows;
using System.IO;
using System.Runtime.InteropServices;
using Crystal.UI.Controls;
using Crystal.UI.Converters;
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
/// window Show 500 ms; theme switch 150 ms dispatcher-drained per direction plus an 80 ms
/// SetTheme-only sub-budget; allocation budgets (net8/net10) icons 48 MB, theme 24 MB,
/// cards 24 MB, theme switch 6 MB; TreeView absent-pending settle: 250 ms charter assert (750 ms rerun-guidance ceiling).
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

    /// <summary>SetTheme-only sub-budget (round-14 F14-PERF-01): the dictionary swap itself,
    /// pump excluded, so a slow composition thread on a shared runner cannot flake the
    /// library-cost half of the theme-switch measurement. The pumped total stays 150 ms.</summary>
    private const long ThemeSwitchSetThemeBudgetMs = 80;

    /// <summary>Allocation budgets in MB (round-14 F14-PERF-04): GC.GetTotalAllocatedBytes delta
    /// around one warm call on net8/net10; net48 has no such API and reports n/a instead.</summary>
    private const long IconAllocBudgetMb = 48;

    private const long ThemeAllocBudgetMb = 24;

    private const long CardsAllocBudgetMb = 24;

    private const long ThemeSwitchAllocBudgetMb = 6;

    /// <summary>Charter ceiling for the absent-target pending-selection settle (round-14
    /// F14-PERF-02): a hard ceiling for slow pools; docs/PERF.md records the best-of-3 against
    /// a 250 ms charter target.</summary>
    private const long TreeViewAbsentBudgetMs = 750;

    /// <summary>Charter target for the same settle (round-16 F16-PERF-01): the hard assert binds
    /// here; the 750 ms ceiling above is rerun guidance only, and PERF.md quotes this charter
    /// as the row budget.</summary>
    private const long TreeViewCharterMs = 250;

    private const long TreeViewCascadeBudgetMs = 750;

    /// <summary>Full icon-set materialization (round-19 F19-PERF-03): every kind with path
    /// data parsed+transformed+frozen once, cache bounded meanwhile.</summary>
    private const long FullIconSetBudgetMs = 5000;

    /// <summary>Cold PackIcon.Search first call (round-19 F19-PERF-04): reflection index build.</summary>
    private const long IconSearchFirstCallBudgetMs = 1000;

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

    /// <summary>Allocated MB of one call (net8/net10): minimum of three probes with the
    /// max-min spread (round-20 F20-PERF-02: a single process-wide sample on a shared
    /// runner is not attributable to the library). Process-wide by default; the
    /// theme-switch probes keep that semantics because composition-thread work is part
    /// of their cost. -1 where the API is unavailable (net48).</summary>
    private static (double MinMb, double SpreadMb) MeasuredAllocMb(Action action)
        => MeasuredAllocCore(action, threadOnly: false);

    /// <summary>Current-thread allocation probe for the UI-thread measurements (icons,
    /// theme builds, Cards): excludes WPF composition/render-thread noise that a
    /// process-wide delta cannot attribute (round-20 F20-PERF-02).</summary>
    private static (double MinMb, double SpreadMb) MeasuredThreadAllocMb(Action action)
        => MeasuredAllocCore(action, threadOnly: true);

    private static (double MinMb, double SpreadMb) MeasuredAllocCore(Action action, bool threadOnly)
    {
#if NET48
        action();
        return (-1, -1);
#else
        var best = double.MaxValue;
        var worst = 0.0;
        for (var i = 0; i < 3; i++)
        {
            var before = threadOnly ? GC.GetAllocatedBytesForCurrentThread() : GC.GetTotalAllocatedBytes(true);
            action();
            var after = threadOnly ? GC.GetAllocatedBytesForCurrentThread() : GC.GetTotalAllocatedBytes(true);
            var mb = (after - before) / (1024.0 * 1024.0);
            best = Math.Min(best, mb);
            worst = Math.Max(worst, mb);
        }

        return (best, worst - best);
#endif
    }

    private static string AllocText(double allocMb, long budgetMb, double spreadMb = -1)
        => allocMb < 0 ? "allocated n/a (net48)"
            : $"allocated {allocMb:F1} MB (budget {budgetMb} MB" + (spreadMb >= 0 ? $", min of 3, spread {spreadMb:F1} MB" : "") + ")";

    /// <summary>Retained MB after a full GC around one call (round-19 F19-PERF-06): the net48
    /// allocation proxy - GC.GetTotalAllocatedBytes does not exist there, so live retained
    /// bytes are measured instead (different semantics from allocated bytes).</summary>
    private static double MeasuredRetainedMb(Action action)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var before = GC.GetTotalMemory(forceFullCollection: true);
        action();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        return Math.Max(0.0, GC.GetTotalMemory(forceFullCollection: true) - before) / (1024.0 * 1024.0);
    }

    /// <summary>Per-direction warm-switch allocation probe (round-20 F20-PERF-02): each
    /// rep first switches to the opposite variant (untimed), so the bracketed call is a
    /// real switch every time - probing SetTheme(target) three times in a row would
    /// measure two no-ops and the minimum would read ~0 MB. Process-wide delta, like
    /// the timing probe's pumped total, because composition-thread work is part of
    /// the cost.</summary>
    private static (double MinMb, double SpreadMb) MeasuredSwitchAllocMb(CrystalThemeVariant target)
    {
#if NET48
        ThemeManager.SetTheme(target);
        return (-1, -1);
#else
        var opposite = target == CrystalThemeVariant.Dark ? CrystalThemeVariant.Light : CrystalThemeVariant.Dark;
        var best = double.MaxValue;
        var worst = 0.0;
        for (var i = 0; i < 3; i++)
        {
            ThemeManager.SetTheme(opposite);
            var before = GC.GetTotalAllocatedBytes(true);
            ThemeManager.SetTheme(target);
            var mb = (GC.GetTotalAllocatedBytes(true) - before) / (1024.0 * 1024.0);
            best = Math.Min(best, mb);
            worst = Math.Max(worst, mb);
        }

        return (best, worst - best);
#endif
    }

    private static string AllocOrRetainedText(double allocMb, double retainedMb, long budgetMb, double spreadMb = -1)
#if NET48
        => $"allocated n/a (net48), retained {retainedMb:F1} MB (budget {budgetMb} MB)";
#else
        => AllocText(allocMb, budgetMb, spreadMb);
#endif

    private static void AssertAllocBudget(double allocMb, double retainedMb, long budgetMb, string what)
    {
#if NET48
        Assert.True(retainedMb >= 0 && retainedMb < budgetMb, $"{what} retained {retainedMb:F1} MB on net48 (retained budget {budgetMb} MB; allocation is not measurable on net48, round-19 F19-PERF-06)");
#else
        Assert.True(allocMb < budgetMb, $"{what} allocated {allocMb:F1} MB (budget {budgetMb} MB)");
#endif
    }

    /// <summary>Warms up, then builds the given variant three times with a cleared cache; the
    /// minimum is the measurement. Every variant is timed against the same budget since
    /// round-15 F15-PERF-01 (a Dark first theme / first HighContrast apply pays palette
    /// synthesis the Light build never sees). The warmup build itself (the first build of
    /// the variant in this measurement) and one cache-hit build with the cache NOT
    /// cleared are also timed and returned for reporting (round-20 F20-PERF-07); neither
    /// is asserted.</summary>
    private static (double BestMs, CrystalTheme Theme, double FirstBuildMs, double CacheHitMs) MeasureTheme(CrystalThemeVariant variant)
    {
        var firstWatch = Stopwatch.StartNew();
        _ = new CrystalTheme(variant, includeControls: true);
        firstWatch.Stop();
        var firstBuildMs = firstWatch.Elapsed.TotalMilliseconds;

        CrystalTheme? first = null;
        var best = double.MaxValue;
        for (var i = 0; i < 3; i++)
        {
            SharedResourceDictionary.ClearCache();
            var sw = Stopwatch.StartNew();
            var theme = new CrystalTheme(variant, includeControls: true);
            sw.Stop();
            first ??= theme;
            best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
        }

        // Cache-hit rep (round-20 F20-PERF-07): a second-instance build with the
        // shared snapshot cache NOT cleared - the copy-on-hit path a real app pays.
        var hitWatch = Stopwatch.StartNew();
        _ = new CrystalTheme(variant, includeControls: true);
        hitWatch.Stop();

        return (best, first!, firstBuildMs, hitWatch.Elapsed.TotalMilliseconds);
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

        var (allocMb, allocSpreadMb) = MeasuredThreadAllocMb(() => PackIconDataFactory.CreateIcons());
        var retainedMb = -1.0;
#if NET48
        // The probe must hold the built index across the measurement (round-21
        // F21-PERF-02): reassigning `data` lets the probe's own GC collect the
        // replaced dictionary, so the delta reads ~0 regardless of index size.
        Dictionary<PackIconKind, string>? keptIcons = null;
        retainedMb = MeasuredRetainedMb(() => keptIcons = PackIconDataFactory.CreateIcons());
#endif
        var iconsLine = $"Icons.json: {data.Count} icons, {chars} chars of path data, parsed in {best:F1} ms (budget {IconBudgetMs} ms; {AllocOrRetainedText(allocMb, retainedMb, IconAllocBudgetMb, allocSpreadMb)})";
        _output.WriteLine(iconsLine);
        WriteSummary("icons", iconsLine);

        Assert.NotEmpty(data);
        Assert.True(chars < IconCharsBudget, $"The icon index grew to {chars} chars (budget {IconCharsBudget}) — it is kept for the process lifetime (docs/PERF.md)");
        Assert.True(best < IconBudgetMs, $"Parsing Icons.json took {best:F1} ms (budget {IconBudgetMs} ms)");
        AssertAllocBudget(allocMb, retainedMb, IconAllocBudgetMb, "Parsing Icons.json");
#if NET48
        Assert.NotNull(keptIcons);
        Assert.True(retainedMb > 1.0, $"net48 retained icon index measured {retainedMb:F1} MB - a near-zero delta means the probe retained nothing (round-21 F21-PERF-02)");
#endif
    }

    [Fact]
    public void Theme_creation_fits_budget()
    {
        var lightMs = 0.0;
        var darkMs = 0.0;
        var highContrastMs = 0.0;
        var lightAllocMb = -1.0;
        var darkAllocMb = -1.0;
        var lightAllocSpreadMb = -1.0;
        var darkAllocSpreadMb = -1.0;
        var lightRetainedMb = -1.0;
        var darkRetainedMb = -1.0;
        var hcAllocMb = -1.0;
        var hcAllocSpreadMb = -1.0;
        var hcRetainedMb = -1.0;
        var highContrastFirstMs = 0.0;
        var lightCacheHitMs = 0.0;
#if NET48
        // Retained probes must hold the constructed graph across the measurement
        // (round-20 F20-PERF-01): a discarded instance is collected by the probe's
        // own full GC and the delta reads ~0 regardless of what was built.
        CrystalTheme? lightKeptTheme = null;
        CrystalTheme? darkKeptTheme = null;
        CrystalTheme? hcKeptTheme = null;
#endif

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                // Every variant timed (round-15 F15-PERF-01): a Dark first theme or a first
                // HighContrast apply pays scheme parse + palette synthesis + shadow preload
                // that a Light-only budget never saw. Same budget for each variant.
                // Each alloc probe runs right after its own variant's timing loop, in the
                // same warm state the Light-only probe historically measured (round-15
                // F15-PERF-02): probing after all three variants inflated the delta with
                // registrations/caches from the other variants' builds.
                (lightMs, _, _, lightCacheHitMs) = MeasureTheme(CrystalThemeVariant.Light);
                (lightAllocMb, lightAllocSpreadMb) = MeasuredThreadAllocMb(() =>
                {
                    SharedResourceDictionary.ClearCache();
                    _ = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                });
#if NET48
                lightRetainedMb = MeasuredRetainedMb(() =>
                {
                    SharedResourceDictionary.ClearCache();
                    lightKeptTheme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                });
#endif
                (darkMs, _, _, _) = MeasureTheme(CrystalThemeVariant.Dark);
                (darkAllocMb, darkAllocSpreadMb) = MeasuredThreadAllocMb(() =>
                {
                    SharedResourceDictionary.ClearCache();
                    _ = new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true);
                });
#if NET48
                darkRetainedMb = MeasuredRetainedMb(() =>
                {
                    SharedResourceDictionary.ClearCache();
                    darkKeptTheme = new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true);
                });
#endif
                (highContrastMs, _, highContrastFirstMs, _) = MeasureTheme(CrystalThemeVariant.HighContrast);
                // HighContrast allocation probe (round-21 F21-PERF-07): palette synthesis
                // allocating past the theme budget previously passed unmeasured.
                (hcAllocMb, hcAllocSpreadMb) = MeasuredThreadAllocMb(() =>
                {
                    SharedResourceDictionary.ClearCache();
                    _ = new CrystalTheme(CrystalThemeVariant.HighContrast, includeControls: true);
                });
#if NET48
                hcRetainedMb = MeasuredRetainedMb(() =>
                {
                    SharedResourceDictionary.ClearCache();
                    hcKeptTheme = new CrystalTheme(CrystalThemeVariant.HighContrast, includeControls: true);
                });
#endif
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var themeLine = $"CrystalTheme + controls: Light created in {lightMs:F1} ms, Dark {darkMs:F1} ms, HighContrast {highContrastMs:F1} ms (min of 3 each, cache cleared; budget {ThemeBudgetMs} ms each; Light {AllocOrRetainedText(lightAllocMb, lightRetainedMb, ThemeAllocBudgetMb, lightAllocSpreadMb)}, Dark {AllocOrRetainedText(darkAllocMb, darkRetainedMb, ThemeAllocBudgetMb, darkAllocSpreadMb)}, HighContrast {AllocOrRetainedText(hcAllocMb, hcRetainedMb, ThemeAllocBudgetMb, hcAllocSpreadMb)}; first HighContrast build {highContrastFirstMs:F1} ms (report only), cache-hit Light build {lightCacheHitMs:F1} ms (report only)";
        _output.WriteLine(themeLine);
        WriteSummary("theme", themeLine);

        Assert.True(lightMs < ThemeBudgetMs, $"Light theme creation took {lightMs:F1} ms (budget {ThemeBudgetMs} ms)");
        Assert.True(darkMs < ThemeBudgetMs, $"Dark theme creation took {darkMs:F1} ms (budget {ThemeBudgetMs} ms)");
        Assert.True(highContrastMs < ThemeBudgetMs, $"HighContrast theme creation took {highContrastMs:F1} ms (budget {ThemeBudgetMs} ms)");
        AssertAllocBudget(lightAllocMb, lightRetainedMb, ThemeAllocBudgetMb, "Light theme creation");
        AssertAllocBudget(darkAllocMb, darkRetainedMb, ThemeAllocBudgetMb, "Dark theme creation");
        AssertAllocBudget(hcAllocMb, hcRetainedMb, ThemeAllocBudgetMb, "HighContrast theme creation");
#if NET48
        Assert.NotNull(lightKeptTheme);
        Assert.NotNull(darkKeptTheme);
        Assert.NotNull(hcKeptTheme);
#endif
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
                var measured = MeasureTheme(CrystalThemeVariant.Light);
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

        // Capped relative budget (round-19 F19-QA-04): a theme-build regression must not
        // inflate the window allowance proportionally - half the absolute ceiling binds.
        var budget = Math.Max(1.0, Math.Min(themeElapsed / WindowShareOfTheme, WindowCeilingMs / 2.0));
        var windowLine = $"CrystalWindow: {perWindow:F1} ms per window (min of 3, ApplyTemplate + Measure/Arrange; budget {budget:F1} ms per window = min(theme {themeElapsed:F1} ms / {WindowShareOfTheme}, ceiling {WindowCeilingMs} ms / 2, round-19 F19-QA-04))";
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
        var coldCreationMs = 0.0;
        var cardsAllocMb = -1.0;
        var cardsAllocSpreadMb = -1.0;
        var cardsRetainedMb = -1.0;
        var resize144Ms = 0.0;
#if NET48
        // The retained probe's host must live in an outer variable across the
        // measurement (round-20 F20-PERF-01): a lambda-local host is unreachable
        // once the action returns, so the probe's full GC collects it and the
        // retained delta reads ~0 regardless of what was built.
        WrapPanel? retainedHost = null;
#endif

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
                    if (i == 0)
                    {
                        coldCreationMs = sw.Elapsed.TotalMilliseconds;
                    }

                    bestCreation = Math.Min(bestCreation, sw.Elapsed.TotalMilliseconds);
                }

                creationMs = bestCreation;

                // Resize (round-14 F14-PERF-03 honesty): every card gets a genuinely distinct,
                // non-round size (50 distinct pairs per rep, asserted below) and the shadow-mask
                // cache is cleared before each timed rep, so every rep pays 50 mask builds the
                // way a real drag-resize through fractional sizes does. Drop-shadow effects stay
                // frozen and shared; only the per-size masks are recreated.
                var bestResize = double.MaxValue;
                for (var i = 0; i < 3; i++)
                {
                    ShadowOpacityMaskConverter.ClearMaskCache();
                    // Distinctness precomputed outside the timed region (round-15 F15-PERF-11):
                    // the 50 fractional pairs are built and asserted first, so the stopwatch
                    // below measures only the resize assignments + render.
                    var plannedSizes = new List<(double Width, double Height)>();
                    for (var plannedIndex = 0; plannedIndex < 50; plannedIndex++)
                    {
                        var index = (i * 50) + plannedIndex;
                        plannedSizes.Add((150 + (index * 3.7), 90 + (index * 1.31)));
                    }

                    Assert.Equal(50, plannedSizes.Distinct().Count());

                    var sw = Stopwatch.StartNew();
                    var cardIndex = 0;
                    foreach (Card card in host.Children)
                    {
                        var (width, height) = plannedSizes[cardIndex];
                        card.Width = width;
                        card.Height = height;
                        cardIndex++;
                    }

                    VisualTestHost.Render(host, 96);
                    sw.Stop();
                    bestResize = Math.Min(bestResize, sw.Elapsed.TotalMilliseconds);
                }

                resizeMs = bestResize;

                // 144-DPI rep (round-20 F20-PERF-07): one resize+render at 150% DPI,
                // reported in the summary but not asserted (no budget binds HiDPI yet).
                ShadowOpacityMaskConverter.ClearMaskCache();
                var planned144 = new List<(double Width, double Height)>();
                for (var planned144Index = 0; planned144Index < 50; planned144Index++)
                {
                    planned144.Add((150 + (planned144Index * 3.7), 90 + (planned144Index * 1.31)));
                }

                var sw144 = Stopwatch.StartNew();
                var card144Index = 0;
                foreach (Card card in host.Children)
                {
                    var (width144, height144) = planned144[card144Index];
                    card.Width = width144;
                    card.Height = height144;
                    card144Index++;
                }

                VisualTestHost.Render(host, 144);
                sw144.Stop();
                resize144Ms = sw144.Elapsed.TotalMilliseconds;

                (cardsAllocMb, cardsAllocSpreadMb) = MeasuredThreadAllocMb(() =>
                {
                    ShadowOpacityMaskConverter.ClearMaskCache();
                    var allocHost = MakeHost();
                    VisualTestHost.Render(allocHost, 96);
                    var allocIndex = 0;
                    foreach (Card card in allocHost.Children)
                    {
                        card.Width = 150 + ((1000 + allocIndex) * 3.7);
                        card.Height = 90 + ((1000 + allocIndex) * 1.31);
                        allocIndex++;
                    }

                    VisualTestHost.Render(allocHost, 96);
                });
#if NET48
                cardsRetainedMb = MeasuredRetainedMb(() =>
                {
                    ShadowOpacityMaskConverter.ClearMaskCache();
                    retainedHost = MakeHost();
                    VisualTestHost.Render(retainedHost!, 96);
                    var retainedIndex = 0;
                    foreach (Card card in retainedHost!.Children)
                    {
                        card.Width = 150 + ((1000 + retainedIndex) * 3.7);
                        card.Height = 90 + ((1000 + retainedIndex) * 1.31);
                        retainedIndex++;
                    }

                    VisualTestHost.Render(retainedHost!, 96);
                });
#endif
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var line = $"50 Cards (default Medium elevation): created+rendered in {creationMs:F1} ms, resized+re-rendered in {resizeMs:F1} ms (first creation rep (process-warm) {coldCreationMs:F1} ms; budgets {CardCreationBudgetMs}/{CardResizeBudgetMs} ms; resize = 50 distinct fractional sizes, mask cache cleared per rep; {AllocOrRetainedText(cardsAllocMb, cardsRetainedMb, CardsAllocBudgetMb, cardsAllocSpreadMb)}; 144-DPI resize rep {resize144Ms:F1} ms (report only, round-20 F20-PERF-07))";
        _output.WriteLine(line);
        WriteSummary("cards", line);

        Assert.True(creationMs < CardCreationBudgetMs, $"Creating/rendering 50 default-elevation Cards took {creationMs:F1} ms (budget {CardCreationBudgetMs} ms)");
        AssertAllocBudget(cardsAllocMb, cardsRetainedMb, CardsAllocBudgetMb, "50 Cards create+resize");
#if NET48
        Assert.NotNull(retainedHost);
#endif
        Assert.True(resizeMs < CardResizeBudgetMs, $"Resizing 50 default-elevation Cards took {resizeMs:F1} ms (budget {CardResizeBudgetMs} ms)");
    }

    /// <summary>SetTheme switch cost (round-7 F7-PERF-03): switching between already-built Light/Dark
    /// themes must stay a dictionary swap, not a re-parse.</summary>
    [Fact]
    public void Theme_switch_fits_budget()
    {
        var bestToDark = double.MaxValue;
        var bestToLight = double.MaxValue;
        var bestSetToDark = double.MaxValue;
        var bestSetToLight = double.MaxValue;
        var worstToDark = 0.0;
        var worstToLight = 0.0;
        var switchAllocMb = -1.0;
        var switchAllocSpreadMb = -1.0;
        var switchRetainedMb = -1.0;
        var switchRetainedLightMb = -1.0;
#if NET48
        // The net48 switch probe builds and holds a fresh theme graph (round-21
        // F21-PERF-02): swapping prebuilt themes retains nothing new, so the delta
        // read ~0 and the 6 MB budget asserted nothing on the Revit 2024 leg. The
        // retained semantics are therefore theme-build retention, budgeted at the
        // 24 MB theme budget below; net8/net10 keep the 6 MB switch allocation probe.
        CrystalTheme? switchKeptTheme = null;
        CrystalTheme? switchKeptThemeLight = null;
#endif
        var switchAllocLightMb = -1.0;
        var switchAllocLightSpreadMb = -1.0;
        var coldFirstSwitchMs = 0.0;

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
                // Then pump once (round-14 F14-PERF-01): the first timed rep must not inherit
                // queued render work draining from warmup.
                var coldSwitchWatch = Stopwatch.StartNew();
                ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                coldSwitchWatch.Stop();
                coldFirstSwitchMs = coldSwitchWatch.Elapsed.TotalMilliseconds;
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                window.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() => { }));

                // Per-direction bests with the dispatcher drained after each switch (content render, round-15 F15-PERF-08; round-9 F9-PERF-04).
                // Round-14 F14-PERF-01 methodology: rep 0 is a settle rep whose timings are
                // discarded (composition after warmup is still draining); reps 1-3 take the
                // minima. The SetTheme-only duration is timed separately (pump excluded) and
                // asserted against its own sub-budget, so a slow composition thread on a shared
                // runner can flake the pumped total without masking the library-cost half.
                for (var i = 0; i < 4; i++)
                {
                    var swSet = Stopwatch.StartNew();
                    var swTotal = Stopwatch.StartNew();
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                    swSet.Stop();
                    window!.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() => { }));
                    swTotal.Stop();
                    if (i > 0)
                    {
                        bestToDark = Math.Min(bestToDark, swTotal.Elapsed.TotalMilliseconds);
                        worstToDark = Math.Max(worstToDark, swTotal.Elapsed.TotalMilliseconds);
                        bestSetToDark = Math.Min(bestSetToDark, swSet.Elapsed.TotalMilliseconds);
                    }

                    swSet.Restart();
                    swTotal.Restart();
                    ThemeManager.SetTheme(CrystalThemeVariant.Light);
                    swSet.Stop();
                    window!.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() => { }));
                    swTotal.Stop();
                    if (i > 0)
                    {
                        bestToLight = Math.Min(bestToLight, swTotal.Elapsed.TotalMilliseconds);
                        worstToLight = Math.Max(worstToLight, swTotal.Elapsed.TotalMilliseconds);
                        bestSetToLight = Math.Min(bestSetToLight, swSet.Elapsed.TotalMilliseconds);
                    }
                }

                // Both directions probed (round-15 F15-PERF-02): the budget binds per
                // direction, not only the warmed Dark switch.
                (switchAllocMb, switchAllocSpreadMb) = MeasuredSwitchAllocMb(CrystalThemeVariant.Dark);
                (switchAllocLightMb, switchAllocLightSpreadMb) = MeasuredSwitchAllocMb(CrystalThemeVariant.Light);
#if NET48
                switchRetainedMb = MeasuredRetainedMb(() => switchKeptTheme = new CrystalTheme(CrystalThemeVariant.Dark, includeControls: true));
                switchRetainedLightMb = MeasuredRetainedMb(() => switchKeptThemeLight = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
#endif
            }
            finally
            {
                window?.Close();
                ThemeManager.SetTheme(initial);
            }
        });

        var switchAllocBudgetMb = ThemeSwitchAllocBudgetMb;
#if NET48
        switchAllocBudgetMb = ThemeAllocBudgetMb;
#endif
        var switchLine = $"Theme switch (populated window, dispatcher-drained): Light->Dark {bestToDark:F1} ms, Dark->Light {bestToLight:F1} ms (budget {ThemeSwitchBudgetMs} ms each; SetTheme-only {bestSetToDark:F1}/{bestSetToLight:F1} ms, sub-budget {ThemeSwitchSetThemeBudgetMs} ms; {AllocOrRetainedText(switchAllocMb, switchRetainedMb, switchAllocBudgetMb, switchAllocSpreadMb)}, reversed {AllocOrRetainedText(switchAllocLightMb, switchRetainedLightMb, switchAllocBudgetMb, switchAllocLightSpreadMb)}; pumped max-of-reps Light->Dark {worstToDark:F1} ms, Dark->Light {worstToLight:F1} ms; first-ever switch over the populated window {coldFirstSwitchMs:F1} ms (report only, round-20 F20-PERF-07))";
        _output.WriteLine(switchLine);
        WriteSummary("theme-switch", switchLine);

        Assert.True(bestToDark < ThemeSwitchBudgetMs, $"Switching Light->Dark over a populated window took {bestToDark:F1} ms (budget {ThemeSwitchBudgetMs} ms)");
        Assert.True(bestToLight < ThemeSwitchBudgetMs, $"Switching Dark->Light over a populated window took {bestToLight:F1} ms (budget {ThemeSwitchBudgetMs} ms)");
        Assert.True(worstToDark < ThemeSwitchBudgetMs * 2 && worstToLight < ThemeSwitchBudgetMs * 2, $"Pumped worst-of-reps theme switch Light->Dark {worstToDark:F1} ms / Dark->Light {worstToLight:F1} ms (tripwire {ThemeSwitchBudgetMs * 2} ms = 2x budget, round-20 F20-PERF-08)");
        Assert.True(bestSetToDark < ThemeSwitchSetThemeBudgetMs, $"SetTheme-only Light->Dark took {bestSetToDark:F1} ms (sub-budget {ThemeSwitchSetThemeBudgetMs} ms)");
        Assert.True(bestSetToLight < ThemeSwitchSetThemeBudgetMs, $"SetTheme-only Dark->Light took {bestSetToLight:F1} ms (sub-budget {ThemeSwitchSetThemeBudgetMs} ms)");
        AssertAllocBudget(switchAllocMb, switchRetainedMb, switchAllocBudgetMb, "Theme switch");
        AssertAllocBudget(switchAllocLightMb, switchRetainedLightMb, switchAllocBudgetMb, "Theme switch (reversed)");
#if NET48
        Assert.NotNull(switchKeptTheme);
        Assert.NotNull(switchKeptThemeLight);
#endif
    }

    /// <summary>Absent-target pending selection settle charter (round-14 F14-PERF-02, carried
    /// F13-PERF-09): the progress-driven frontier retry (round-14 F14-CMP-05) must reach its
    /// armed/quiescent state quickly on a tree whose target does not exist, instead of spinning
    /// passes; the bound value stays armed for late-arriving data (asserted in the functional
    /// suite), so this measures time-to-quiet only.</summary>
    /// <summary>Round-19 F19-PERF-02: checking a realized tree root cascades through
    /// every realized descendant (a SetCurrentValue plus events per item); the
    /// cascade over the realized 10x10x5 shape carries a measured budget.</summary>
    [Fact]
    public void TreeView_checkbox_cascade_on_realized_tree_fits_budget()
    {
        var bestMs = double.MaxValue;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            CrystalTreeView? tree = null;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var roots = new System.Collections.ObjectModel.ObservableCollection<AbsentNode>();
                for (var r = 0; r < 10; r++)
                {
                    var root = new AbsentNode($"root{r}");
                    for (var c = 0; c < 10; c++)
                    {
                        var child = new AbsentNode($"child{r}-{c}");
                        for (var l = 0; l < 5; l++)
                        {
                            child.Children.Add(new AbsentNode($"leaf{r}-{c}-{l}"));
                        }

                        root.Children.Add(child);
                    }

                    roots.Add(root);
                }

                var template = new DataTemplate(typeof(AbsentNode));
                var factory = new FrameworkElementFactory(typeof(TextBlock));
                factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(AbsentNode.Name)));
                template.VisualTree = factory;
                var style = new Style(typeof(TreeViewItem));
                style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
                style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(AbsentNode.Children))));
                style.Setters.Add(new Setter(TreeViewItemAssist.IsCheckBoxVisibleProperty, true));

                tree = new CrystalTreeView { ItemsSource = roots, ItemContainerStyle = style };
                TreeViewAssist.SetIsCheckBoxCascading(tree, true);
                var host = new Border { Width = 900, Height = 600, Child = tree };
                host.Measure(new Size(900, 600));
                host.Arrange(new Rect(0, 0, 900, 600));
                tree.ApplyTemplate();
                if (tree.Template is null)
                {
                    tree.SetResourceReference(FrameworkElement.StyleProperty, "Crystal." + tree.GetType().Name);
                    tree.ApplyTemplate();
                }

                host.UpdateLayout();

                void ExpandAll(ItemsControl parent)
                {
                    for (var i = 0; i < parent.Items.Count; i++)
                    {
                        if (parent.ItemContainerGenerator.ContainerFromItem(parent.Items[i]) is TreeViewItem item)
                        {
                            item.IsExpanded = true;
                            if (item.HasItems)
                            {
                                ExpandAll(item);
                            }
                        }
                    }
                }

                for (var pass = 0; pass < 8; pass++)
                {
                    ExpandAll(tree);
                    tree.UpdateLayout();
                    PumpBackgroundOnce();
                }

                var rootContainer = tree.ItemContainerGenerator.ContainerFromItem(roots[0]) as TreeViewItem;
                Assert.NotNull(rootContainer);
                var childContainer = rootContainer!.ItemContainerGenerator.ContainerFromItem(roots[0].Children[0]) as TreeViewItem;
                var leafContainer = childContainer?.ItemContainerGenerator.ContainerFromItem(roots[0].Children[0].Children[0]) as TreeViewItem;
                Assert.NotNull(leafContainer);

                TreeViewItemAssist.SetIsChecked(rootContainer, true);
                for (var run = 0; run < 3; run++)
                {
                    TreeViewItemAssist.SetIsChecked(rootContainer, false);
                    var cascadeWatch = Stopwatch.StartNew();
                    TreeViewItemAssist.SetIsChecked(rootContainer, true);
                    cascadeWatch.Stop();
                    bestMs = Math.Min(bestMs, cascadeWatch.Elapsed.TotalMilliseconds);
                }

                Assert.True(TreeViewItemAssist.GetIsChecked(leafContainer!) == true, "the cascade reached the realized leaf");
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var cascadeLine = $"TreeView checkbox cascade: best {bestMs:F1} ms (budget {TreeViewCascadeBudgetMs} ms)";
        _output.WriteLine(cascadeLine);
        WriteSummary("treeview-cascade", cascadeLine);

        Assert.True(bestMs < TreeViewCascadeBudgetMs, $"Cascading a check over the realized tree took best {bestMs:F1} ms (budget {TreeViewCascadeBudgetMs} ms)");
    }

    [Fact]
    public void TreeView_absent_pending_selection_settles_fits_budget()
    {
        var bestMs = double.MaxValue;
        var nodes = 0;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            CrystalTreeView? tree = null;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var roots = new ObservableCollection<AbsentNode>();
                for (var r = 0; r < 10; r++)
                {
                    var root = new AbsentNode($"root{r}");
                    for (var c = 0; c < 10; c++)
                    {
                        var child = new AbsentNode($"child{r}-{c}");
                        for (var l = 0; l < 5; l++)
                        {
                            child.Children.Add(new AbsentNode($"leaf{r}-{c}-{l}"));
                        }

                        root.Children.Add(child);
                    }

                    roots.Add(root);
                }

                nodes = roots.Sum(root => 1 + root.Children.Sum(child => 1 + child.Children.Count));

                var template = new DataTemplate(typeof(AbsentNode));
                var factory = new FrameworkElementFactory(typeof(TextBlock));
                factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(AbsentNode.Name)));
                template.VisualTree = factory;
                var style = new Style(typeof(TreeViewItem));
                style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
                style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(AbsentNode.Children))));

                tree = new CrystalTreeView { ItemsSource = roots, ItemContainerStyle = style };
                var host = new Border { Width = 900, Height = 600, Child = tree };
                host.Measure(new Size(900, 600));
                host.Arrange(new Rect(0, 0, 900, 600));
                tree.ApplyTemplate();
                if (tree.Template is null)
                {
                    tree.SetResourceReference(FrameworkElement.StyleProperty, "Crystal." + tree.GetType().Name);
                    tree.ApplyTemplate();
                }

                host.UpdateLayout();

                var layoutEvents = 0;
                tree.LayoutUpdated += (_, _) => layoutEvents++;
                var absent = new AbsentNode("absent-target");

                void SettleOnce(bool timed)
                {
                    var layoutAtStart = layoutEvents;
                    tree!.BindableSelectedItem = null;
                    var sw = timed ? Stopwatch.StartNew() : null;
                    tree.BindableSelectedItem = absent;
                    var quietPasses = 0;
                    var deadline = Stopwatch.StartNew();
                    for (var pass = 0; pass < 200 && quietPasses < 3 && deadline.ElapsedMilliseconds < 10000; pass++)
                    {
                        var before = layoutEvents;
                        PumpBackgroundOnce();
                        quietPasses = layoutEvents == before ? quietPasses + 1 : 0;
                    }

                    sw?.Stop();
                    Assert.True(quietPasses >= 3, "the absent-target pending selection never settled (layout kept updating)");
                    Assert.True(layoutEvents > layoutAtStart, "no layout pass ran while settling the absent pending selection; the timed settle would be vacuous (round-17 F17-PERF-05)");
                    Assert.Null(tree.SelectedItem);
                    if (sw is not null)
                    {
                        bestMs = Math.Min(bestMs, sw.Elapsed.TotalMilliseconds);
                    }
                }

                SettleOnce(timed: false);
                for (var i = 0; i < 3; i++)
                {
                    SettleOnce(timed: true);
                }
            }
            finally
            {
                if (tree is not null)
                {
                    tree.BindableSelectedItem = null;
                }

                ThemeManager.SetTheme(initial);
            }
        });

        var line = $"TreeView absent pending selection settle ({nodes} data nodes, armed/quiescent): best {bestMs:F1} ms (budget {TreeViewAbsentBudgetMs} ms; charter target {TreeViewCharterMs} ms on the recorded run)";
        _output.WriteLine(line);
        WriteSummary("treeview-pending", line);

        // Charter assert (round-15 F15-PERF-09): 250 ms is still >20x the worst recorded
        // leg, so the settle budget binds; the 750 ms ceiling stays documented rerun
        // guidance for slow pools (mirrors the theme-switch protocol), not the assert.
        Assert.True(bestMs < TreeViewCharterMs, $"Absent-target pending selection took {bestMs:F1} ms to settle on a {nodes}-node tree (charter assert {TreeViewCharterMs} ms; rerun guidance ceiling {TreeViewAbsentBudgetMs} ms)");
    }

    private sealed class AbsentNode(string name)
    {
        public string Name { get; } = name;

        public ObservableCollection<AbsentNode> Children { get; } = [];

        public override string ToString() => Name;
    }

    private static void PumpBackgroundOnce()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () => frame.Continue = false);
        Dispatcher.PushFrame(frame);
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

        // Full-sample gate (round-15 F15-PERF-06): with the full icon set present the
        // sample is exactly the 18 longest-path kinds (None excluded), and the cache
        // observability counter must report at least the sampled kinds after the reps. A
        // trimmed-icon build samples fewer kinds on purpose (round-17 F17-PERF-04), so the
        // 18-count half is gated on the full set only; the timing budget applies to both.
        Assert.True((IconDataTests.IsIconSubset() || parsed == 18) && elapsed < FirstGeometryBudgetMs,
            $"Cache-cleared geometry re-parse took {elapsed:F1} ms for {parsed} sampled kinds (budget {FirstGeometryBudgetMs} ms; expected the full 18-kind sample unless the trimmed icon subset is embedded, round-17 F17-PERF-04)");
        StaRunner.Run(() => Assert.True(PackIconDataFactory.CachedGeometryCount >= parsed,
            $"Geometry cache should hold at least the {parsed} sampled kinds, holds {PackIconDataFactory.CachedGeometryCount}"));
    }

    /// <summary>Round-19 F19-PERF-04: the first icon search in a process builds the search
    /// index by reflection over every PackIconKind field; cold-build it under a budget and
    /// pin that the empty-query all-kinds array is the cached instance.</summary>
    [Fact]
    public void Search_first_call_builds_index_within_budget()
    {
        PackIconDataFactory.ClearSearchIndexForTests();
        var sw = Stopwatch.StartNew();
        var hits = PackIconDataFactory.Search("alien");
        sw.Stop();

        // Warm-query cost (round-21 F21-PERF-07): report-only min-of-3 over the built
        // index, the per-keystroke path in an icon picker; no budget until measured.
        var warmBest = double.MaxValue;
        var warmCount = 0;
        for (var i = 0; i < 3; i++)
        {
            var warmWatch = Stopwatch.StartNew();
            var warmHits = PackIconDataFactory.Search("alien");
            warmWatch.Stop();
            warmBest = Math.Min(warmBest, warmWatch.Elapsed.TotalMilliseconds);
            warmCount = warmHits.Count;
        }

        var line = $"PackIcon search first call (cold index): {hits.Count} hits in {sw.Elapsed.TotalMilliseconds:F1} ms (budget {IconSearchFirstCallBudgetMs} ms); warm search (report only): {warmCount} hits in {warmBest:F1} ms (min of 3, round-21 F21-PERF-07)";
        _output.WriteLine(line);
        WriteSummary("icon-search", line);

        Assert.True(sw.Elapsed.TotalMilliseconds < IconSearchFirstCallBudgetMs,
            $"Cold PackIcon.Search took {sw.Elapsed.TotalMilliseconds:F1} ms (budget {IconSearchFirstCallBudgetMs} ms)");
        Assert.Equal(hits.Count, warmCount);
        var all1 = PackIconDataFactory.Search("");
        var all2 = PackIconDataFactory.Search(null);
        Assert.Same(all1, all2);
        Assert.Equal(Enum.GetValues(typeof(PackIconKind)).Length - 1, all1.Count);
    }

    /// <summary>Round-19 F19-PERF-03: materializing every icon kind's geometry once stays
    /// within budget while the cache bound holds (512 entries, LRU-evicted meanwhile).</summary>
    [Fact]
    public void Full_icon_set_materialization_fits_budget()
    {
        var kindsCount = 0;
        var elapsed = 0.0;
        var cached = 0;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

                var kinds = PackIconDataFactory.Icons
                    .Where(kv => kv.Key != PackIconKind.None && kv.Value.Length > 0)
                    .Select(kv => kv.Key)
                    .ToList();
                kindsCount = kinds.Count;

                // Deterministic JIT warmth (round-21 F21-PERF-06): warm the geometry
                // path with a few kinds untimed, clear again, then time the single
                // full pass below (single-shot by design, no minimum-of-three).
                PackIconDataFactory.ClearGeometryCache();
                foreach (var kind in kinds.Take(8))
                {
                    PackIconDataFactory.GetOrCreateGeometry(kind);
                }

                PackIconDataFactory.ClearGeometryCache();
                var sw = Stopwatch.StartNew();
                foreach (var kind in kinds)
                {
                    PackIconDataFactory.GetOrCreateGeometry(kind);
                }

                sw.Stop();
                elapsed = sw.Elapsed.TotalMilliseconds;
                cached = PackIconDataFactory.CachedGeometryCount;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var line = $"Full PackIcon set materialization: {kindsCount} kinds in {elapsed:F1} ms (budget {FullIconSetBudgetMs} ms)";
        _output.WriteLine(line);
        WriteSummary("full-icon-set", line);

        Assert.True(elapsed < FullIconSetBudgetMs,
            $"Materializing {kindsCount} icon geometries took {elapsed:F1} ms (budget {FullIconSetBudgetMs} ms)");
        Assert.Equal(Math.Min(512, kindsCount), cached);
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
