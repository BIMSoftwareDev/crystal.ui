using System.IO;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Visual regression: a fixed scene of controls is rendered offscreen to PNG
/// (Light/Dark, 100%/150% DPI) and compared against the baseline in VisualBaselines.
/// The baseline is updated deliberately — with the contents of *.actual.png, written on a mismatch.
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
                "The visual baseline was missing and has been created: " + baselinePath +
                ". Commit it and re-run the tests.");
        }

        var expected = VisualTestHost.DecodePng(File.ReadAllBytes(baselinePath));
        var actual = VisualTestHost.DecodePng(actualPng);

        if (expected.Width != actual.Width || expected.Height != actual.Height)
        {
            var actualPath = Path.Combine(BaselinesDir, name + ".actual.png");
            File.WriteAllBytes(actualPath, actualPng);
            Assert.Fail(
                $"The rendered scene size {actual.Width}×{actual.Height} does not match the baseline " +
                $"{expected.Width}×{expected.Height} ({name}). Actual PNG: {actualPath}");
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
                $"The visual scene '{name}' differs from the baseline: {diffPixels} pixels out of {total} " +
                $"differ (allowed {allowed}), maximum channel deviation {maxDelta}. " +
                $"If the change is intentional, replace {Path.GetFileName(baselinePath)} with {Path.GetFileName(actualPath)} " +
                $"and describe the change in CHANGELOG.");
        }
    }
}
