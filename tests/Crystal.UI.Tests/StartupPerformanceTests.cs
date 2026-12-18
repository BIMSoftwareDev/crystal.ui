using System.Diagnostics;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;
using Xunit.Abstractions;

namespace Crystal.UI.Tests;

/// <summary>
/// Бюджет холодного старта: разбор Icons.json (2.9 МБ после тримминга) и построение темы.
/// Пороги нарочно щедрые (CI-раннер шумит), тест ловит регрессию на порядок,
/// а фактические миллисекунды пишет в вывод теста.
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

        _output.WriteLine($"Icons.json: {data.Count} иконок, разбор {sw.ElapsedMilliseconds} мс");

        Assert.NotEmpty(data);
        Assert.True(sw.ElapsedMilliseconds < BudgetMs, $"Разбор Icons.json занял {sw.ElapsedMilliseconds} мс (бюджет {BudgetMs} мс)");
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

        _output.WriteLine($"CrystalTheme + контролы: создание {elapsed} мс");

        Assert.True(elapsed < BudgetMs, $"Создание темы заняло {elapsed} мс (бюджет {BudgetMs} мс)");
    }
}
