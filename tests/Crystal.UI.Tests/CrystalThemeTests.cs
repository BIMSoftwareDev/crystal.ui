using System.Windows;
using System.Windows.Media;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

public class CrystalThemeTests
{
    [Fact]
    public void BaseRadius_scales_radius_tokens()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, baseRadius: 8, includeControls: false);

            Assert.Equal(8d, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.Base]));
            Assert.Equal(new CornerRadius(8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Lg]));
            Assert.Equal(8 * 0.6, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.SmValue]), 6);
            Assert.Equal(new CornerRadius(8 * 1.4), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Card]));
        });
    }

    [Fact]
    public void Changing_BaseRadius_updates_radius_tokens_in_place()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, baseRadius: 6, includeControls: false);

            theme.BaseRadius = 10;

            Assert.Equal(10d, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.Base]));
            Assert.Equal(new CornerRadius(10), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Lg]));
        });
    }

    [Fact]
    public void BaseRadius_rejects_negative_and_non_finite_values()
    {
        StaRunner.Run(() =>
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CrystalTheme(CrystalThemeVariant.Light, baseRadius: -1));

            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);
            Assert.Throws<ArgumentOutOfRangeException>(() => theme.BaseRadius = double.NaN);
            Assert.Throws<ArgumentOutOfRangeException>(() => theme.BaseRadius = double.PositiveInfinity);
        });
    }

    /// <summary>Round-20 F20-ARCH-03: reapplying the cached scheme after it was cleared
    /// from the merged dictionaries (a retrying initialization) reinserts it at the
    /// scheme position instead of early-returning on the same instance.</summary>
    [Fact]
    public void ApplyTheme_reinserts_a_cleared_scheme_instance()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            var scheme = theme.CurrentScheme;
            Assert.NotNull(scheme);
            Assert.Contains(scheme, theme.MergedDictionaries);

            theme.MergedDictionaries.Remove(scheme!);
            Assert.DoesNotContain(scheme, theme.MergedDictionaries);

            theme.ApplyTheme(CrystalThemeVariant.Light);

            Assert.Contains(scheme, theme.MergedDictionaries);
            // Scheme position: immediately before the controls dictionary (last merged).
            Assert.Equal(theme.MergedDictionaries.Count - 2, theme.MergedDictionaries.IndexOf(scheme!));
        });
    }

    /// <summary>Round-20 F20-ARCH-04: a HighContrast cache hit re-derives the synthesized
    /// palette brushes; with unchanged system colours the existing frozen instances are
    /// kept (no churn) and the synthesized entries exist and stay frozen.</summary>
    [Fact]
    public void HighContrast_reapply_keeps_unchanged_synthesized_palette_brushes()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);
            theme.ApplyTheme(CrystalThemeVariant.HighContrast);
            var scheme = theme.CurrentScheme;
            Assert.NotNull(scheme);

            var key = CrystalThemeKeys.PaletteBrushes.Get(CrystalPaletteColor.Neutral, 10);
            var before = Assert.IsType<SolidColorBrush>(scheme![key]);
            Assert.True(before.IsFrozen);

            theme.ApplyTheme(CrystalThemeVariant.Dark);
            theme.ApplyTheme(CrystalThemeVariant.HighContrast);

            Assert.Same(scheme, theme.CurrentScheme);
            Assert.Same(before, scheme[key]);
        });
    }
}
