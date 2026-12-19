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

    [Fact]
    public void Subscribe_receives_theme_changes_until_disposed()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                var events = new List<CrystalThemeChangedEventArgs>();
                var subscription = ThemeManager.Subscribe(e => events.Add(e));
                try
                {
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                    ThemeManager.SetTheme(CrystalThemeVariant.Light);

                    Assert.Equal(2, events.Count);
                    Assert.Equal(CrystalThemeVariant.Light, events[0].OldTheme);
                    Assert.Equal(CrystalThemeVariant.Dark, events[0].NewTheme);
                    Assert.Equal(CrystalThemeVariant.Dark, events[1].OldTheme);
                    Assert.Equal(CrystalThemeVariant.Light, events[1].NewTheme);
                }
                finally
                {
                    subscription.Dispose();
                }

                ThemeManager.SetTheme(CrystalThemeVariant.Dark);

                Assert.Equal(2, events.Count);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [Fact]
    public void Subscribe_supports_disposing_twice_and_rejects_null()
    {
        StaRunner.Run(() =>
        {
            var subscription = ThemeManager.Subscribe(_ => { });
            subscription.Dispose();
            subscription.Dispose();

            Assert.Throws<ArgumentNullException>(() => ThemeManager.Subscribe(null!));
        });
    }

    [Fact]
    public void Subscribe_keeps_a_static_handler_until_disposed()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                var calls = 0;
                var subscription = ThemeManager.Subscribe(StaticHandler);
                try
                {
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                    Assert.Equal(1, calls);
                }
                finally
                {
                    subscription.Dispose();
                }

                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                Assert.Equal(1, calls);

                void StaticHandler(CrystalThemeChangedEventArgs args) => calls++;
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [Fact]
    public void Subscribe_keeps_an_inline_lambda_alive_after_a_collection()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                var calls = 0;
                using var subscription = ThemeManager.Subscribe(_ => calls++);

                Collect();

                ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                ThemeManager.SetTheme(CrystalThemeVariant.Light);

                Assert.Equal(2, calls);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [Fact]
    public void SubscribeWeak_stops_calling_a_collected_lambda()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                var calls = SubscribeWeakLocal();

                Collect();

                ThemeManager.SetTheme(CrystalThemeVariant.Dark);

                Assert.Empty(calls);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static List<int> SubscribeWeakLocal()
    {
        var calls = new List<int>();
        ThemeManager.SubscribeWeak(_ => calls.Add(1));
        return calls;
    }

    private static void Collect()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
}
