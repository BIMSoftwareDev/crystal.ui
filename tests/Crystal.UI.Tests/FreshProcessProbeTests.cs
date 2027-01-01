using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Xunit;
using Xunit.Abstractions;

namespace Crystal.UI.Tests;

/// <summary>Round-23 F23-PERF-02: spawns the Crystal.UI.FreshProbe scenario executable so
/// first icons + first theme + first show are timed in a cold process (cold JIT,
/// embedded-resource and font loads) — the Revit add-in first-window cost every
/// warm-process budget in StartupPerformanceTests cannot see. Three cold spawns per run are reduced to per-segment medians (ranges ride the
/// summary line, round-24 F24-PERF-02); the fact asserts each spawn produced finite
/// segments and that the medians sit inside loose smoke budgets calibrated in
/// round-24 F24-QA-07 and tightened in round-25 F25-QA-06 (about 2.5-2.8x the recorded
/// maxima: icons 236.4, theme 554.0, show 704.5, total 1455.8 ms; the budgets are
/// the Fresh*BudgetMs constants below, also read by the PERF recorder). The recorded
/// medians ride the startup-perf artifact into docs/PERF.md and are transcribed
/// report-only values: the smoke budgets above are the asserted guard, the
/// transcribed medians are not regression budgets.</summary>
public sealed class FreshProcessProbeTests
{
    private readonly ITestOutputHelper _output;

    // Fresh-process smoke budgets (round-25 F25-QA-06): about 2.5-2.8x the recorded maxima
    // (icons 236.4, theme 554.0, show 704.5, total 1455.8 ms); the PERF recorder
    // reads these constants for its sanity backstop instead of detached literals.
    private const int FreshIconsBudgetMs = 600;
    private const int FreshThemeBudgetMs = 1500;
    private const int FreshShowBudgetMs = 2000;
    private const int FreshTotalBudgetMs = 4000;

    public FreshProcessProbeTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Fresh_process_first_window_reported()
    {
        // Round-24 F24-PERF-02: three cold spawns, median per segment (range in the
        // summary line) - a single sample could not separate runner weather from drift.
        var spawns = new List<double[]>();
        for (var spawn = 0; spawn < 3; spawn++)
        {
            spawns.Add(RunOnce());
        }

        var medians = new double[4];
        var ranges = new double[4];
        for (var segment = 0; segment < 4; segment++)
        {
            var values = spawns.Select(s => s[segment]).OrderBy(v => v).ToArray();
            medians[segment] = values[1];
            ranges[segment] = values[2] - values[0];
        }

        var summary = "Fresh process first window (spawned probe, smoke-budgeted medians): "
            + $"FRESH-PROCESS icons {Format(medians[0])} ms, theme {Format(medians[1])} ms, show {Format(medians[2])} ms, total {Format(medians[3])} ms "
            + $"(ranges over 3 cold spawns: icons {Format(ranges[0])} ms, theme {Format(ranges[1])} ms, show {Format(ranges[2])} ms, total {Format(ranges[3])} ms; "
            + "round-24 F24-PERF-02 median of 3, round-23 F23-PERF-02; warm minima stay the regression budgets)";
        _output.WriteLine(summary);
        WriteSummary(summary);

        // Loose smoke budgets (round-24 F24-QA-07, tightened round-25 F25-QA-06): about
        // 2.5-2.8x the recorded maxima, so a cold regression still trips loudly without
        // flaking on runner weather.
        Assert.True(medians[0] < FreshIconsBudgetMs, $"fresh probe median icons = {medians[0]} ms is outside the loose smoke budget");
        Assert.True(medians[1] < FreshThemeBudgetMs, $"fresh probe median theme = {medians[1]} ms is outside the loose smoke budget");
        Assert.True(medians[2] < FreshShowBudgetMs, $"fresh probe median show = {medians[2]} ms is outside the loose smoke budget");
        Assert.True(medians[3] < FreshTotalBudgetMs, $"fresh probe median total = {medians[3]} ms is outside the loose smoke budget");
        // Round-26 F26-PERF-01: ranges are asserted in the fact too (recorder-only sanity was the hole).
        Assert.True(ranges[0] <= FreshIconsBudgetMs, $"fresh probe range icons = {ranges[0]} ms exceeds the loose smoke budget");
        Assert.True(ranges[1] <= FreshThemeBudgetMs, $"fresh probe range theme = {ranges[1]} ms exceeds the loose smoke budget");
        Assert.True(ranges[2] <= FreshShowBudgetMs, $"fresh probe range show = {ranges[2]} ms exceeds the loose smoke budget");
        Assert.True(ranges[3] <= FreshTotalBudgetMs, $"fresh probe range total = {ranges[3]} ms exceeds the loose smoke budget");
    }

    private static string Format(double value) => value.ToString("F1", CultureInfo.InvariantCulture);

    private double[] RunOnce()
    {
        var exe = Path.Combine(AppContext.BaseDirectory, "Crystal.UI.FreshProbe.exe");
        var dll = Path.Combine(AppContext.BaseDirectory, "Crystal.UI.FreshProbe.dll");
        var psi = new ProcessStartInfo
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        if (File.Exists(exe))
        {
            psi.FileName = exe;
        }
        else
        {
            psi.FileName = "dotnet";
            psi.ArgumentList.Add(dll);
        }

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("fresh probe process did not start");
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();
        var exited = process.WaitForExit(120_000);
        if (!exited)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
                // The process exited between the timeout and the kill; the assert below reports it.
            }
        }

        Assert.True(exited, "fresh probe did not exit within 120 s");
        var stdout = stdoutTask.GetAwaiter().GetResult();
        var stderr = stderrTask.GetAwaiter().GetResult();
        Assert.True(process.ExitCode == 0, $"fresh probe failed ({process.ExitCode}): {stderr}");

        var match = Regex.Match(stdout,
            @"FRESH-PROCESS icons (?<icons>[\d.]+) ms, theme (?<theme>[\d.]+) ms, show (?<show>[\d.]+) ms, total (?<total>[\d.]+) ms");
        Assert.True(match.Success, $"fresh probe output unparseable: {stdout.Trim()}");

        var values = new double[4];
        var names = new[] { "icons", "theme", "show", "total" };
        // Round-26 F26-QA-04: per-spawn sanity derives from the segment budgets
        // (10x), distinct from the 120 s hang guard on WaitForExit above.
        var budgets = new[] { FreshIconsBudgetMs, FreshThemeBudgetMs, FreshShowBudgetMs, FreshTotalBudgetMs };
        for (var i = 0; i < names.Length; i++)
        {
            values[i] = double.Parse(match.Groups[names[i]].Value, CultureInfo.InvariantCulture);
            Assert.True(values[i] >= 0 && values[i] < 10 * budgets[i], $"fresh probe segment {names[i]} = {values[i]} ms is outside 10x the loose smoke budget");
        }

        return values;
    }

    /// <summary>Same startup-perf file contract as StartupPerformanceTests.WriteSummary,
    /// under the fresh-process slug the recorder parses (round-23 F23-PERF-02).</summary>
    private static void WriteSummary(string line)
    {
        try
        {
            var framework = RuntimeInformation.FrameworkDescription
                .Replace(' ', '-')
                .Replace('/', '-');
            var path = Path.Combine(AppContext.BaseDirectory, $"startup-perf-{framework}-fresh-process.md");
            File.WriteAllText(path, "- " + line + Environment.NewLine);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
