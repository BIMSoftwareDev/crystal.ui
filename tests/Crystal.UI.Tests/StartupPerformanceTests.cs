using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;
using Xunit.Abstractions;

namespace Crystal.UI.Tests;

/// <summary>
/// Cold start budget: parsing Icons.json (2.9 MB after trimming) and building the theme.
/// The budgets are ~3x the values recorded in <c>docs/PERF.md</c> (windows-latest): Icons.json parses in
/// about 145 ms on net8 and 121 ms on net48, the theme + controls build takes about 290 ms on net8 and
/// 529 ms on net48. The test catches a regression of an order of magnitude on a noisy runner.
/// The actual milliseconds go to the test output and to <c>startup-perf-*.md</c> next to the test assembly,
/// which the CI step "Startup performance summary" appends to the job summary.
/// </summary>
public class StartupPerformanceTests
{
    private static readonly bool IsNetFramework =
        RuntimeInformation.FrameworkDescription.StartsWith(".NET Framework", StringComparison.Ordinal);

    private const long IconBudgetMs = 600;

    private static long ThemeBudgetMs => IsNetFramework ? 1600 : 1000;

    private readonly ITestOutputHelper _output;

    public StartupPerformanceTests(ITestOutputHelper output) => _output = output;

    /// <summary>Writes a line to the per-framework markdown file the CI job summary is built from.</summary>
    private static void WriteSummary(string line)
    {
        try
        {
            var directory = AppContext.BaseDirectory;
            var framework = RuntimeInformation.FrameworkDescription
                .Replace(' ', '-')
                .Replace('/', '-');
            var path = Path.Combine(directory, $"startup-perf-{framework}.md");
            File.AppendAllText(path, "- " + line + Environment.NewLine);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    [Fact]
    public void Icon_data_parse_fits_budget()
    {
        var sw = Stopwatch.StartNew();
        var data = PackIconDataFactory.CreateIcons();
        sw.Stop();

        var iconsLine = $"Icons.json: {data.Count} icons, parsed in {sw.ElapsedMilliseconds} ms (budget {IconBudgetMs} ms)";
        _output.WriteLine(iconsLine);
        WriteSummary(iconsLine);

        Assert.NotEmpty(data);
        Assert.True(sw.ElapsedMilliseconds < IconBudgetMs, $"Parsing Icons.json took {sw.ElapsedMilliseconds} ms (budget {IconBudgetMs} ms)");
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
                var sw = Stopwatch.StartNew();
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                sw.Stop();
                elapsed = sw.ElapsedMilliseconds;

                Assert.NotNull(theme);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var themeLine = $"CrystalTheme + controls: created in {elapsed} ms (budget {ThemeBudgetMs} ms)";
        _output.WriteLine(themeLine);
        WriteSummary(themeLine);

        Assert.True(elapsed < ThemeBudgetMs, $"Theme creation took {elapsed} ms (budget {ThemeBudgetMs} ms)");
    }
}
