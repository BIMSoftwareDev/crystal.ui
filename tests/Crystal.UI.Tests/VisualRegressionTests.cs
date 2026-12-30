using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Visual regression: a fixed scene of controls is rendered offscreen to PNG
/// (Light/Dark at 100%/150% DPI for showcase/inputs/content, plus a HighContrast subset
/// at 100% including the disabled and error scenes — round-19 F19-DSGN-01, widened round-20 F20-QA-05)
/// and compared against the baseline in VisualBaselines.
/// The baseline is updated deliberately — with the contents of *.actual.png, written on a mismatch.
/// </summary>
public class VisualRegressionTests
{
    private static FrameworkElement BuildScene(string scene) => scene switch
    {
        "showcase" => VisualScene.BuildShowcase(),
        "inputs" => VisualScene.BuildInputs(),
        "content" => VisualScene.BuildContent(),
        "disabled" => VisualScene.BuildDisabled(),
        "error" => VisualScene.BuildError(),
        _ => throw new ArgumentOutOfRangeException(nameof(scene), scene, "Unknown visual scene."),
    };

    // Baselines are the net10.0-windows renders (round-19 F19-QA-05): the single
    // net10 leg matches them exactly, with no tolerance borrowed from another leg.
    private static string BaselinesDir =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines");

    /// <summary>
    /// The scene cases: scene, theme variant, DPI. Read by the theory below and by the baseline inventory test,
    /// so the expected baseline names have one source.
    /// </summary>
    public static IEnumerable<object[]> Scenes => new[]
    {
        new object[] { "showcase", CrystalThemeVariant.Light, 96 },
        new object[] { "showcase", CrystalThemeVariant.Dark, 96 },
        new object[] { "showcase", CrystalThemeVariant.Light, 144 },
        new object[] { "showcase", CrystalThemeVariant.Dark, 144 },
        new object[] { "inputs", CrystalThemeVariant.Light, 96 },
        new object[] { "inputs", CrystalThemeVariant.Dark, 96 },
        new object[] { "content", CrystalThemeVariant.Light, 96 },
        new object[] { "content", CrystalThemeVariant.Dark, 96 },
        new object[] { "showcase", CrystalThemeVariant.HighContrast, 96 },
        new object[] { "inputs", CrystalThemeVariant.HighContrast, 96 },
        new object[] { "content", CrystalThemeVariant.HighContrast, 96 },
        new object[] { "disabled", CrystalThemeVariant.Light, 96 },
        new object[] { "disabled", CrystalThemeVariant.Dark, 96 },
        new object[] { "error", CrystalThemeVariant.Light, 96 },
        new object[] { "error", CrystalThemeVariant.Dark, 96 },
        new object[] { "inputs", CrystalThemeVariant.Light, 144 },
        new object[] { "inputs", CrystalThemeVariant.Dark, 144 },
        new object[] { "content", CrystalThemeVariant.Light, 144 },
        new object[] { "content", CrystalThemeVariant.Dark, 144 },
        new object[] { "disabled", CrystalThemeVariant.HighContrast, 96 },
        new object[] { "error", CrystalThemeVariant.HighContrast, 96 },
        new object[] { "disabled", CrystalThemeVariant.Light, 144 },
        new object[] { "disabled", CrystalThemeVariant.Dark, 144 },
        new object[] { "error", CrystalThemeVariant.Light, 144 },
        new object[] { "error", CrystalThemeVariant.Dark, 144 },
    };

    /// <summary>The baseline file name of a scene case, without the extension.</summary>
    public static string CaseName(string scene, CrystalThemeVariant variant, int dpi) =>
        $"{scene}-{variant.ToString().ToLowerInvariant()}-{(dpi == 96 ? "100" : "150")}";

    [Theory]
    [MemberData(nameof(Scenes))]
    public void Scene_matches_baseline(string scene, CrystalThemeVariant variant, int dpi)
    {
        var name = CaseName(scene, variant, dpi);

        byte[]? png = null;

        StaRunner.RunVisual(() =>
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
