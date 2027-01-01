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

            // Round-27 F27-DSGN-02: the full scale table at base 8 (sm 0.6, md 0.8,
            // lg 1.0, xl 1.4, xl2 1.8, xl3 2.2, xl4 2.6), the caps and rings, the
            // fixed PopupBox 24, and every component alias.
            Assert.Equal(new CornerRadius(8 * 0.6), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Sm]));
            Assert.Equal(new CornerRadius(8 * 0.8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Md]));
            Assert.Equal(new CornerRadius(8 * 1.4), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Xl]));
            Assert.Equal(new CornerRadius(8 * 1.8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Xl2]));
            Assert.Equal(new CornerRadius(8 * 2.2), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Xl3]));
            Assert.Equal(new CornerRadius(8 * 2.6), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Xl4]));
            Assert.Equal(8 * 0.8, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.MdValue]), 6);
            Assert.Equal(8d, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.LgValue]), 6);
            Assert.Equal(8 * 1.4, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.XlValue]), 6);
            Assert.Equal(8 * 1.8, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.Xl2Value]), 6);
            Assert.Equal(8 * 2.2, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.Xl3Value]), 6);
            Assert.Equal(8 * 2.6, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.Xl4Value]), 6);
            Assert.Equal(new CornerRadius(8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Control]));
            Assert.Equal(8d, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.ControlValue]), 6);
            Assert.Equal(8 * 1.4, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.CardValue]), 6);
            Assert.Equal(new CornerRadius(8 * 1.8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Window]));
            Assert.Equal(8 * 1.8, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.WindowValue]), 6);
            Assert.Equal(new CornerRadius(24), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.PopupBox]));
            Assert.Equal(24d, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.PopupBoxValue]), 6);
            Assert.Equal(new CornerRadius(8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Button]));
            Assert.Equal(new CornerRadius(Math.Min(8 * 0.8, 10)), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.ButtonXs]));
            Assert.Equal(new CornerRadius(Math.Min(8 * 0.8, 12)), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.ButtonSm]));
            Assert.Equal(new CornerRadius(8 + 3), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.ButtonRing]));
            Assert.Equal(new CornerRadius(Math.Min(8 * 0.8, 12) + 3), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.ButtonRingCompact]));
            Assert.Equal(new CornerRadius(8 * 0.8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.ToolTip]));
            Assert.Equal(new CornerRadius(8 * 1.4), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.ToolTipRich]));
            Assert.Equal(new CornerRadius(8 * 0.6), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Kbd]));
            Assert.Equal(new CornerRadius(Math.Min(8 * 0.8, 8)), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.TagSm]));
            Assert.Equal(new CornerRadius(Math.Min(8d, 10)), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Tag]));
            Assert.Equal(new CornerRadius(Math.Min(8d, 10) + 3), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.TagRing]));
            Assert.Equal(new CornerRadius(8 * 1.4), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Popover]));
            Assert.Equal(8 * 1.4, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.PopoverValue]), 6);
            Assert.Equal(new CornerRadius(8 * 0.8), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.MenuItem]));
            Assert.Equal(new CornerRadius(8 * 1.4), Assert.IsType<CornerRadius>(theme[CrystalThemeKeys.Radius.Actionbar]));
            Assert.Equal(8 * 1.4, Assert.IsType<double>(theme[CrystalThemeKeys.Radius.ActionbarValue]), 6);

            // Round-28 F28-DSGN-03: at base 20 (md 16, lg 20) the caps bind, so an
            // upward cap retune that the base-8 table above cannot see fails here.
            var capped = new CrystalTheme(CrystalThemeVariant.Light, baseRadius: 20, includeControls: false);
            Assert.Equal(new CornerRadius(10), Assert.IsType<CornerRadius>(capped[CrystalThemeKeys.Radius.ButtonXs]));
            Assert.Equal(new CornerRadius(12), Assert.IsType<CornerRadius>(capped[CrystalThemeKeys.Radius.ButtonSm]));
            Assert.Equal(new CornerRadius(15), Assert.IsType<CornerRadius>(capped[CrystalThemeKeys.Radius.ButtonRingCompact]));
            Assert.Equal(new CornerRadius(8), Assert.IsType<CornerRadius>(capped[CrystalThemeKeys.Radius.TagSm]));
            Assert.Equal(new CornerRadius(10), Assert.IsType<CornerRadius>(capped[CrystalThemeKeys.Radius.Tag]));
            Assert.Equal(new CornerRadius(13), Assert.IsType<CornerRadius>(capped[CrystalThemeKeys.Radius.TagRing]));

            // The default base itself is pinned at 6 (the 8.4 consts and the 12.0
            // literals hang on that value; changing DefaultBaseRadius must fail here).
            var defaults = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);
            Assert.Equal(6d, Assert.IsType<double>(defaults[CrystalThemeKeys.Radius.Base]));
            Assert.Equal(CrystalTheme.DefaultBaseRadius, Assert.IsType<double>(defaults[CrystalThemeKeys.Radius.Base]));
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
