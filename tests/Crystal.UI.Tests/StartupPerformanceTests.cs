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
/// The thresholds are ~5-10x the observed values (CI runners are noisy); the test catches a regression of an order of magnitude.
/// The actual milliseconds go to the test output and to <c>TestResults/startup-perf-*.md</c>, which the CI step
/// "Startup performance summary" appends to the job summary.
/// </summary>
public class StartupPerformanceTests
{
    private const long BudgetMs = 2000;

    private readonly ITestOutputHelper _output;

    public StartupPerformanceTests(ITestOutputHelper output) => _output = output;

    /// <summary>Writes a line to the per-framework markdown file the CI job summary is built from.</summary>
    private static void WriteSummary(string line)
    {
        try
        {
            var directory = Path.Combine(RepoPaths.Root, "TestResults");
            Directory.CreateDirectory(directory);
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

        var iconsLine = $"Icons.json: {data.Count} icons, parsed in {sw.ElapsedMilliseconds} ms (budget {BudgetMs} ms)";
        _output.WriteLine(iconsLine);
        WriteSummary(iconsLine);

        Assert.NotEmpty(data);
        Assert.True(sw.ElapsedMilliseconds < BudgetMs, $"Parsing Icons.json took {sw.ElapsedMilliseconds} ms (budget {BudgetMs} ms)");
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

        var themeLine = $"CrystalTheme + controls: created in {elapsed} ms (budget {BudgetMs} ms)";
        _output.WriteLine(themeLine);
        WriteSummary(themeLine);

        Assert.True(elapsed < BudgetMs, $"Theme creation took {elapsed} ms (budget {BudgetMs} ms)");
    }
}
