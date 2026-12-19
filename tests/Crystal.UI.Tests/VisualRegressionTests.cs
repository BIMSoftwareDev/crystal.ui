using System.IO;
using System.Windows;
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
    private static FrameworkElement BuildScene(string scene) => scene switch
    {
        "showcase" => VisualScene.BuildShowcase(),
        "inputs" => VisualScene.BuildInputs(),
        "content" => VisualScene.BuildContent(),
        _ => throw new ArgumentOutOfRangeException(nameof(scene), scene, "Unknown visual scene."),
    };

    private static string BaselinesDir =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines");

    [Theory]
    [InlineData("showcase", CrystalThemeVariant.Light, 96)]
    [InlineData("showcase", CrystalThemeVariant.Dark, 96)]
    [InlineData("showcase", CrystalThemeVariant.Light, 144)]
    [InlineData("showcase", CrystalThemeVariant.Dark, 144)]
    [InlineData("inputs", CrystalThemeVariant.Light, 96)]
    [InlineData("inputs", CrystalThemeVariant.Dark, 96)]
    [InlineData("content", CrystalThemeVariant.Light, 96)]
    [InlineData("content", CrystalThemeVariant.Dark, 96)]
    public void Scene_matches_baseline(string scene, CrystalThemeVariant variant, int dpi)
    {
        var dpiLabel = dpi == 96 ? "100" : "150";
        var name = $"{scene}-{variant.ToString().ToLowerInvariant()}-{dpiLabel}";

        byte[]? png = null;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(variant, includeControls: true);
                VisualTestHost.UseTheme(theme);
                var root = BuildScene(scene);
                var bitmap = VisualTestHost.Render(root, dpi);
                png = VisualTestHost.EncodePng(bitmap);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(BaselinesDir, name, png!);
    }
}
