using System.Windows;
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
}
