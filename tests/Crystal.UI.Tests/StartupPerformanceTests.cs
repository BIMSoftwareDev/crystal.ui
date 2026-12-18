using System.Diagnostics;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;
using Xunit.Abstractions;

namespace Crystal.UI.Tests;

/// <summary>
/// Cold start budget: parsing Icons.json (2.9 MB after trimming) and building the theme.
/// The thresholds are deliberately generous (CI runners are noisy); the test catches a regression of an order of magnitude,
/// and writes the actual milliseconds to the test output.
/// </summary>
public class StartupPerformanceTests
{
    private const long BudgetMs = 5000;

    private readonly ITestOutputHelper _output;

    public StartupPerformanceTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Icon_data_parse_fits_budget()
    {
        var sw = Stopwatch.StartNew();
        var data = PackIconDataFactory.CreateIcons();
        sw.Stop();

        _output.WriteLine($"Icons.json: {data.Count} icons, parsed in {sw.ElapsedMilliseconds} ms");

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

        _output.WriteLine($"CrystalTheme + controls: created in {elapsed} ms");

        Assert.True(elapsed < BudgetMs, $"Theme creation took {elapsed} ms (budget {BudgetMs} ms)");
    }
}
