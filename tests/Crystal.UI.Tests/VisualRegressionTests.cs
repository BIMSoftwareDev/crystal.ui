using System.IO;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Визуальная регрессия: фиксированная сцена контролов рендерится offscreen в PNG
/// (Light/Dark, 100%/150% DPI) и сравнивается с эталоном из VisualBaselines.
/// Эталон обновляется осознанно — содержимым *.actual.png, который пишется при расхождении.
/// </summary>
public class VisualRegressionTests
{
    private static string BaselinesDir =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines");

    [Theory]
    [InlineData(CrystalThemeVariant.Light, 96)]
    [InlineData(CrystalThemeVariant.Dark, 96)]
    [InlineData(CrystalThemeVariant.Light, 144)]
    [InlineData(CrystalThemeVariant.Dark, 144)]
    public void Showcase_scene_matches_baseline(CrystalThemeVariant variant, int dpi)
    {
        var dpiLabel = dpi == 96 ? "100" : "150";
        var name = $"showcase-{variant.ToString().ToLowerInvariant()}-{dpiLabel}";
        var baselinePath = Path.Combine(BaselinesDir, name + ".png");

        byte[]? png = null;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(variant, includeControls: true);
                VisualTestHost.UseTheme(theme);
                var root = VisualScene.BuildShowcase();
                var bitmap = VisualTestHost.Render(root, dpi);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        var actualPng = png!;
        Directory.CreateDirectory(BaselinesDir);

        if (!File.Exists(baselinePath))
        {
            File.WriteAllBytes(baselinePath, actualPng);
            Assert.Fail(
                "Визуальный эталон отсутствовал и был создан: " + baselinePath +
                ". Закоммитьте его и перезапустите тесты.");
        }

        var expected = VisualTestHost.DecodePng(File.ReadAllBytes(baselinePath));
        var actual = VisualTestHost.DecodePng(actualPng);

        if (expected.Width != actual.Width || expected.Height != actual.Height)
        {
            var actualPath = Path.Combine(BaselinesDir, name + ".actual.png");
            File.WriteAllBytes(actualPath, actualPng);
            Assert.Fail(
                $"Размер отрендеренной сцены {actual.Width}×{actual.Height} не совпадает с эталоном " +
                $"{expected.Width}×{expected.Height} ({name}). Фактический PNG: {actualPath}");
        }

        var (diffPixels, maxDelta) = VisualTestHost.Compare(
            expected.Pixels, expected.Width, expected.Height,
            actual.Pixels, actual.Width, actual.Height);

        var total = (long)actual.Width * actual.Height;
        var allowed = (long)(total * VisualTestHost.AllowedDiffFraction);

        if (diffPixels < 0 || diffPixels > allowed)
        {
            var actualPath = Path.Combine(BaselinesDir, name + ".actual.png");
            File.WriteAllBytes(actualPath, actualPng);

            Assert.Fail(
                $"Визуальная сцена «{name}» разошлась с эталоном: {diffPixels} пикселей из {total} " +
                $"отличаются (допустимо {allowed}), максимальное отклонение канала {maxDelta}. " +
                $"Если изменение намеренное — замените {Path.GetFileName(baselinePath)} на {Path.GetFileName(actualPath)} " +
                $"и опишите изменение в CHANGELOG.");
        }
    }
}
