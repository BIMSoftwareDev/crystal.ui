using System;
using System.IO;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Directional margin matrix completeness (round-14 F14-ARCH-12): every side
/// (Left/Top/Right/Bottom) x step (Dp2/Dp6/Xs/Sm/Md/Lg/Xl) exists both as a Metrics.xaml
/// key and as a <see cref="CrystalThemeKeys.Margins"/> constant with the exact key
/// value, so the token surface and the constants cannot drift apart.
/// </summary>
public class DirectionalMarginTokenCompletenessTests
{
    private static readonly string[] Sides = ["Left", "Top", "Right", "Bottom"];
    private static readonly string[] Steps = ["Dp2", "Dp6", "Xs", "Sm", "Md", "Lg", "Xl"];

    private static string RepoRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            for (var i = 0; i < 12 && dir is not null; i++, dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")) &&
                    Directory.Exists(Path.Combine(dir.FullName, "tests")))
                {
                    return dir.FullName;
                }
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory} or {Directory.GetCurrentDirectory()}");
    }

    [Fact]
    public void Directional_margin_matrix_is_complete_in_metrics_and_theme_keys()
    {
        var metrics = File.ReadAllText(Path.Combine(
            RepoRoot(), "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml"));

        foreach (var side in Sides)
        {
            var nested = typeof(CrystalThemeKeys.Margins).GetNestedType(side, System.Reflection.BindingFlags.Public);
            Assert.NotNull(nested);
            foreach (var step in Steps)
            {
                var key = $"Crystal.Margin.{side}.{step}";
                Assert.Contains($"x:Key=\"{key}\"", metrics);
                var field = nested!.GetField(step, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                Assert.NotNull(field);
                Assert.Equal(key, field!.GetRawConstantValue());
            }
        }
    }
}
