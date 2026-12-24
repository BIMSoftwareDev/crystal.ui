using System.Reflection;
using System.Windows;
using Crystal.UI.Controls;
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

    private static Dictionary<CrystalThemeVariant, ResourceDictionary> ThemeCacheOf(CrystalTheme theme)
    {
        var field = typeof(CrystalTheme).GetField("_themeCache", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return (Dictionary<CrystalThemeVariant, ResourceDictionary>)field!.GetValue(theme)!;
    }

    private static void PoisonScheme(CrystalTheme theme, CrystalThemeVariant variant)
    {
        // Setting Source loads immediately, so plant the missing URI in the backing
        // field instead: the load is deferred to the first lookup (inside ApplyTheme),
        // which is what makes the apply fail in SetTheme/Register, not here.
        var broken = new ResourceDictionary();

        // Private fields may live on a base class (ResourceDictionaryBase), which
        // GetFields on the derived type does not return — walk the hierarchy.
        var fields = new List<FieldInfo>();
        for (var type = typeof(ResourceDictionary); type is not null; type = type.BaseType)
        {
            fields.AddRange(type.GetFields(
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
        }
        var sourceField = fields.FirstOrDefault(field =>
                field.FieldType == typeof(Uri) &&
                field.Name.IndexOf("source", StringComparison.OrdinalIgnoreCase) >= 0)
            ?? fields.FirstOrDefault(field => field.FieldType == typeof(Uri));
        Assert.NotNull(sourceField);
        var missingUri = new Uri("pack://application:,,,/Crystal.UI;component/Themes/Schemes/__missing__.xaml", UriKind.Absolute);
        sourceField!.SetValue(broken, missingUri);
        Assert.Equal(missingUri, broken.Source);

        // The field-only Source does not load by itself: the dictionary still looks
        // initialized, so mark every init/state field uninitialized to make the first
        // lookup load (and fail). Field shapes differ across TFMs, hence the broad match.
        var initFields = fields.Where(field =>
                (field.FieldType == typeof(bool) &&
                 field.Name.IndexOf("init", StringComparison.OrdinalIgnoreCase) >= 0) ||
                (field.FieldType.IsEnum &&
                 (field.Name.IndexOf("initial", StringComparison.OrdinalIgnoreCase) >= 0 ||
                  field.Name.IndexOf("state", StringComparison.OrdinalIgnoreCase) >= 0)))
            .ToList();
        Assert.True(
            initFields.Count > 0,
            "ResourceDictionary fields: " + string.Join(", ", fields.Select(field => field.Name + ":" + field.FieldType.Name)));
        foreach (var initField in initFields)
        {
            initField.SetValue(
                broken,
                initField.FieldType == typeof(bool) ? false : Enum.ToObject(initField.FieldType, 0));
        }
        ThemeCacheOf(theme)[variant] = broken;
    }

    /// <summary>Round-11 F11-ARCH-01: a partial apply failure aborts the switch — no flip,
    /// no ThemeChanged, applied themes rolled back; removing the fault lets the retry succeed.</summary>
    [Fact]
    public void SetTheme_partial_failure_rolls_back_without_flipping_or_announcing()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            var target = initial == CrystalThemeVariant.Dark ? CrystalThemeVariant.Light : CrystalThemeVariant.Dark;
            var good = new CrystalTheme(initial, includeControls: false);
            var faulty = new CrystalTheme(initial, includeControls: false);
            PoisonScheme(faulty, target);

            CrystalThemeChangedEventArgs? raised = null;
            void Handler(object? sender, CrystalThemeChangedEventArgs e) => raised = e;
            ThemeManager.ThemeChanged += Handler;
            try
            {
                ThemeManager.SetTheme(target);

                Assert.Equal(initial, ThemeManager.Theme);
                Assert.Null(raised);
                Assert.Same(ThemeCacheOf(good)[initial], good.CurrentScheme);

                ThemeCacheOf(faulty).Remove(target);
                ThemeManager.SetTheme(target);

                Assert.Equal(target, ThemeManager.Theme);
                Assert.NotNull(raised);
                Assert.Equal(initial, raised!.OldTheme);
                Assert.Equal(target, raised.NewTheme);
            }
            finally
            {
                ThemeManager.ThemeChanged -= Handler;
                ThemeCacheOf(faulty).Remove(target);
                ThemeCacheOf(faulty).Remove(initial);
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-11 F11-ARCH-01: a theme whose first apply throws is not registered
    /// (registration happens after application), and registering it works once fixed.</summary>
    [Fact]
    public void Register_with_a_throwing_apply_does_not_register_the_theme()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            var theme = new CrystalTheme();
            PoisonScheme(theme, initial);
            try
            {
                Assert.ThrowsAny<Exception>(() => ThemeManager.Register(theme));
                Assert.NotSame(theme, ThemeManager.FindCurrentInstance());

                ThemeCacheOf(theme).Remove(initial);
                ThemeManager.Register(theme);
                Assert.Same(theme, ThemeManager.ElevationTheme);
            }
            finally
            {
                ThemeCacheOf(theme).Remove(initial);
            }
        });
    }

    private static WeakReference<CrystalTheme> CreateWeakTheme(CrystalThemeVariant variant)
    {
        var theme = new CrystalTheme(variant, includeControls: false);
        return new WeakReference<CrystalTheme>(theme);
    }

    /// <summary>Round-11 F11-PERF-02: ElevationInfo caches the scheme dictionary, not the
    /// theme root — once superseded, the first theme is collectable while shadows still resolve.</summary>
    [Fact]
    public void ElevationCache_does_not_retain_the_theme_root()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                var weak = CreateWeakTheme(CrystalThemeVariant.Light);

                // A second registration replaces the elevation hint (and preloads its scheme).
                _ = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Assert.False(weak.TryGetTarget(out _), "the superseded theme root should be collectable");
                Assert.NotNull(ElevationAssist.GetDropShadow(Elevation.Small));
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

}
