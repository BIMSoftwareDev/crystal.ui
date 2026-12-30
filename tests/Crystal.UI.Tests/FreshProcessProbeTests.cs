using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Xunit;
using Xunit.Abstractions;

namespace Crystal.UI.Tests;

/// <summary>Round-23 F23-PERF-02: spawns the Crystal.UI.FreshProbe scenario executable so
/// first icons + first theme + first show are timed in a cold process (cold JIT,
/// embedded-resource and font loads) — the Revit add-in first-window cost every
/// warm-process budget in StartupPerformanceTests cannot see. Report-only: the fact
/// asserts the probe ran and produced finite segments; the recorded values ride the
/// startup-perf artifact into docs/PERF.md, and calibration budgets land once that
/// distribution is visible (smoke bounds only until then).</summary>
public sealed class FreshProcessProbeTests
{
    private readonly ITestOutputHelper _output;

    public FreshProcessProbeTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Fresh_process_first_window_reported()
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

        var summary = $"Fresh process first window (spawned probe, report only): {match.Value} (round-23 F23-PERF-02; warm minima stay the regression budgets)";
        _output.WriteLine(summary);
        WriteSummary(summary);

        foreach (var name in new[] { "icons", "theme", "show", "total" })
        {
            var value = double.Parse(match.Groups[name].Value, CultureInfo.InvariantCulture);
            Assert.True(value >= 0 && value < 120_000, $"fresh probe segment {name} = {value} ms is outside the smoke bounds");
        }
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
