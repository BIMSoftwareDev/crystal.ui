using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

public class ThemeManagerTests
{
    [Fact]
    public void SetTheme_raises_ThemeChanged_with_old_and_new_values()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                CrystalThemeChangedEventArgs? raised = null;

                void Handler(object? sender, CrystalThemeChangedEventArgs e) => raised = e;
                ThemeManager.ThemeChanged += Handler;
                try
                {
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);

                    Assert.Equal(CrystalThemeVariant.Dark, ThemeManager.Theme);
                    Assert.NotNull(raised);
                    Assert.Equal(CrystalThemeVariant.Light, raised!.OldTheme);
                    Assert.Equal(CrystalThemeVariant.Dark, raised.NewTheme);
                }
                finally
                {
                    ThemeManager.ThemeChanged -= Handler;
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [Fact]
    public void SetTheme_with_same_value_does_not_raise_ThemeChanged()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                var raised = false;

                void Handler(object? sender, CrystalThemeChangedEventArgs e) => raised = true;
                ThemeManager.ThemeChanged += Handler;
                try
                {
                    ThemeManager.SetTheme(CrystalThemeVariant.Light);
                }
                finally
                {
                    ThemeManager.ThemeChanged -= Handler;
                }

                Assert.False(raised);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [Fact]
    public void Toggle_switches_between_light_and_dark()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                ThemeManager.Toggle();
                Assert.Equal(CrystalThemeVariant.Dark, ThemeManager.Theme);

                ThemeManager.Toggle();
                Assert.Equal(CrystalThemeVariant.Light, ThemeManager.Theme);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }
}
