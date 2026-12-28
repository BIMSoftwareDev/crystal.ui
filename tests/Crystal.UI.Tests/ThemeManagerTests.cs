using System.Diagnostics;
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

    [Fact]
    public void SetTheme_nested_request_coalesces_and_applies_after_outer_notifications()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                var events = new List<CrystalThemeChangedEventArgs>();
                using var subscription = ThemeManager.Subscribe(e => events.Add(e));

                // Round-16 F16-ARCH-04: a handler that requests another theme while the
                // Dark switch is notifying must not reenter the apply; the newest pending
                // request applies after the outer notifications, as an ordered second pair.
                void Handler(object? sender, CrystalThemeChangedEventArgs e)
                {
                    if (e.NewTheme == CrystalThemeVariant.Dark)
                    {
                        ThemeManager.SetTheme(CrystalThemeVariant.Light);
                    }
                }

                ThemeManager.ThemeChanged += Handler;
                try
                {
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                }
                finally
                {
                    ThemeManager.ThemeChanged -= Handler;
                }

                Assert.Equal(CrystalThemeVariant.Light, ThemeManager.Theme);
                Assert.Equal(2, events.Count);
                Assert.Equal(CrystalThemeVariant.Light, events[0].OldTheme);
                Assert.Equal(CrystalThemeVariant.Dark, events[0].NewTheme);
                Assert.Equal(CrystalThemeVariant.Dark, events[1].OldTheme);
                Assert.Equal(CrystalThemeVariant.Light, events[1].NewTheme);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-17 F17-ARCH-01: a theme constructed from a consumer callback that
    /// runs while a switch is applying (DynamicResource re-resolution) registers the
    /// outgoing variant; the repair pass must bring it onto the committed variant
    /// instead of dropping its coalesced follow-up as equal to the committed one.</summary>
    [Fact]
    public void Theme_constructed_during_apply_ends_on_committed_variant()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                Crystal.UI.Tests.Visual.VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                ThemeConstructingHost.Constructed = null;
                ThemeConstructingHost.Armed = false;
                var host = new ThemeConstructingHost();
                host.SetResourceReference(ThemeConstructingHost.MarkerProperty, "Crystal.Brush.Background");
                var window = new Window { Content = host, Width = 200, Height = 100 };
                try
                {
                    window.Show();
                    window.Activate();
                    window.UpdateLayout();
                    StaRunner.PumpUntil(() => host.IsVisible, "the marker host is visible before the switch");

                    ThemeConstructingHost.Armed = true;
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);

                    Assert.Equal(CrystalThemeVariant.Dark, ThemeManager.Theme);
                    Assert.NotNull(ThemeConstructingHost.Constructed);
                    Assert.Equal(CrystalThemeVariant.Dark, ThemeConstructingHost.Constructed!.AppliedVariant);
                }
                finally
                {
                    ThemeConstructingHost.Armed = false;
                    window.Close();
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-18 F18-ARCH-01: constructing the registered-only fallback theme
    /// during a switch apply must not write the pending slot with the outgoing variant:
    /// exactly one (old, new) pair is announced and the fallback converges via repair.</summary>
    [Fact]
    public void Fallback_theme_constructed_during_apply_does_not_clobber_the_pending_switch()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                Visual.VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                FallbackConstructingHost.Constructed = null;
                FallbackConstructingHost.Armed = false;
                var host = new FallbackConstructingHost();
                host.SetResourceReference(FallbackConstructingHost.MarkerProperty, "Crystal.Brush.Background");
                var window = new Window { Content = host, Width = 200, Height = 100 };
                try
                {
                    window.Show();
                    window.Activate();
                    window.UpdateLayout();
                    StaRunner.PumpUntil(() => host.IsVisible, "the marker host is visible before the switch");

                    var pairs = new List<(CrystalThemeVariant, CrystalThemeVariant)>();
                    void Handler(object? sender, CrystalThemeChangedEventArgs e) => pairs.Add((e.OldTheme, e.NewTheme));
                    ThemeManager.ThemeChanged += Handler;
                    try
                    {
                        FallbackConstructingHost.Armed = true;
                        ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                    }
                    finally
                    {
                        ThemeManager.ThemeChanged -= Handler;
                    }

                    Assert.Equal(CrystalThemeVariant.Dark, ThemeManager.Theme);
                    Assert.Single(pairs);
                    Assert.Equal((CrystalThemeVariant.Light, CrystalThemeVariant.Dark), pairs[0]);
                    Assert.NotNull(FallbackConstructingHost.Constructed);
                    Assert.Equal(CrystalThemeVariant.Dark, FallbackConstructingHost.Constructed!.AppliedVariant);
                }
                finally
                {
                    FallbackConstructingHost.Armed = false;
                    window.Close();
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-18 F18-ARCH-02: a repair apply that fails leaves the mid-switch
    /// theme stranded on the outgoing variant, but the next same-variant SetTheme
    /// retries repair and converges it once the fault is removed.</summary>
    [Fact]
    public void Failed_repair_is_retried_by_the_next_same_variant_SetTheme()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                Visual.VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                RepairPoisonHost.Constructed = null;
                RepairPoisonHost.Armed = false;
                var host = new RepairPoisonHost();
                host.SetResourceReference(RepairPoisonHost.MarkerProperty, "Crystal.Brush.Background");
                var window = new Window { Content = host, Width = 200, Height = 100 };
                try
                {
                    window.Show();
                    window.Activate();
                    window.UpdateLayout();
                    StaRunner.PumpUntil(() => host.IsVisible, "the marker host is visible before the switch");

                    RepairPoisonHost.Armed = true;
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);

                    Assert.Equal(CrystalThemeVariant.Dark, ThemeManager.Theme);
                    Assert.NotNull(RepairPoisonHost.Constructed);
                    Assert.Equal(CrystalThemeVariant.Light, RepairPoisonHost.Constructed!.AppliedVariant);

                    ThemeCacheOf(RepairPoisonHost.Constructed!).Remove(CrystalThemeVariant.Dark);
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);

                    Assert.Equal(CrystalThemeVariant.Dark, RepairPoisonHost.Constructed!.AppliedVariant);
                }
                finally
                {
                    RepairPoisonHost.Armed = false;
                    window.Close();
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    private sealed class ThemeConstructingHost : FrameworkElement
    {
        public static readonly DependencyProperty MarkerProperty = DependencyProperty.Register(
            "Marker", typeof(object), typeof(ThemeConstructingHost), new PropertyMetadata(null, OnMarkerChanged));

        public static CrystalTheme? Constructed;

        public static bool Armed;

        private static void OnMarkerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (Armed && Constructed is null && e.NewValue is not null)
            {
                Constructed = new CrystalTheme(CrystalThemeVariant.Dark);
            }
        }

        protected override Size MeasureOverride(Size availableSize) => new Size(10, 10);

        protected override Size ArrangeOverride(Size finalSize) => finalSize;
    }

    private sealed class FallbackConstructingHost : FrameworkElement
    {
        public static readonly DependencyProperty MarkerProperty = DependencyProperty.Register(
            "Marker", typeof(object), typeof(FallbackConstructingHost), new PropertyMetadata(null, OnMarkerChanged));

        public static CrystalTheme? Constructed;

        public static bool Armed;

        private static void OnMarkerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (Armed && Constructed is null && e.NewValue is not null)
            {
                Constructed = CrystalTheme.CreateRegisteredFallback();
            }
        }

        protected override Size MeasureOverride(Size availableSize) => new Size(10, 10);

        protected override Size ArrangeOverride(Size finalSize) => finalSize;
    }

    private sealed class PendingPublishingHost : FrameworkElement
    {
        public static readonly DependencyProperty MarkerProperty = DependencyProperty.Register(
            "Marker", typeof(object), typeof(PendingPublishingHost), new PropertyMetadata(null, OnMarkerChanged));

        public static bool Armed;

        public static bool Requested;

        private static void OnMarkerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (Armed && e.NewValue is not null)
            {
                Armed = false;
                Requested = true;
                // Nested request published while the doomed apply is in flight: the
                // pending slot holds Light when the switch fails and discards it.
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
            }
        }

        protected override Size MeasureOverride(Size availableSize) => new Size(10, 10);

        protected override Size ArrangeOverride(Size finalSize) => finalSize;
    }

    private sealed class CollectingTraceListener : TraceListener
    {
        private readonly List<string> _messages = new();

        public IReadOnlyList<string> Messages
        {
            get
            {
                lock (_messages)
                {
                    return _messages.ToArray();
                }
            }
        }

        public override void Write(string? message)
        {
            if (message is not null)
            {
                lock (_messages)
                {
                    _messages.Add(message);
                }
            }
        }

        public override void WriteLine(string? message)
        {
            if (message is not null)
            {
                lock (_messages)
                {
                    _messages.Add(message);
                }
            }
        }

        public override void WriteLine(string? message, string? category)
        {
            if (message is not null)
            {
                lock (_messages)
                {
                    _messages.Add(message);
                }
            }
        }
    }

    private sealed class RepairPoisonHost : FrameworkElement
    {
        public static readonly DependencyProperty MarkerProperty = DependencyProperty.Register(
            "Marker", typeof(object), typeof(RepairPoisonHost), new PropertyMetadata(null, OnMarkerChanged));

        public static CrystalTheme? Constructed;

        public static bool Armed;

        private static void OnMarkerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (Armed && Constructed is null && e.NewValue is not null)
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Dark);
                PoisonScheme(theme, CrystalThemeVariant.Dark);
                Constructed = theme;
            }
        }

        protected override Size MeasureOverride(Size availableSize) => new Size(10, 10);

        protected override Size ArrangeOverride(Size finalSize) => finalSize;
    }

    /// <summary>Round-18 F18-ARCH-05: a pending request published during a doomed apply
    /// is discarded with a trace naming it, instead of being cleared silently.</summary>
    [Fact]
    public void Failed_switch_traces_the_discarded_coalesced_pending_request()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            var good = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);
            var faulty = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);
            PoisonScheme(faulty, CrystalThemeVariant.Dark);
            Visual.VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            PendingPublishingHost.Armed = false;
            PendingPublishingHost.Requested = false;
            var host = new PendingPublishingHost();
            host.SetResourceReference(PendingPublishingHost.MarkerProperty, "Crystal.Brush.Background");
            var window = new Window { Content = host, Width = 200, Height = 100 };
            var listener = new CollectingTraceListener();
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Light);
                window.Show();
                window.Activate();
                window.UpdateLayout();
                StaRunner.PumpUntil(() => host.IsVisible, "the marker host is visible before the switch");

                PendingPublishingHost.Armed = true;
                Trace.Listeners.Add(listener);
                try
                {
                    ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                }
                finally
                {
                    Trace.Listeners.Remove(listener);
                }

                Assert.Equal(CrystalThemeVariant.Light, ThemeManager.Theme);
                Assert.True(PendingPublishingHost.Requested, "the host must publish its nested request during the doomed apply");
                Assert.Contains(listener.Messages, m => m.Contains("discarding the coalesced pending request for Light"));
            }
            finally
            {
                PendingPublishingHost.Armed = false;
                window.Close();
                ThemeCacheOf(faulty).Remove(CrystalThemeVariant.Dark);
                ThemeCacheOf(faulty).Remove(CrystalThemeVariant.Light);
                ThemeManager.SetTheme(initial);
            }
        });
    }

    private static Dictionary<CrystalThemeVariant, ResourceDictionary> ThemeCacheOf(CrystalTheme theme)
    {
        var field = typeof(CrystalTheme).GetField("_themeCache", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return (Dictionary<CrystalThemeVariant, ResourceDictionary>)field!.GetValue(theme)!;
    }

    private static void PoisonScheme(CrystalTheme theme, CrystalThemeVariant variant)
    {
        // A null cached scheme makes ApplyTheme dereference null in the shadow preload
        // (ElevationInfo.Preload -> ShadowsFrom), so the apply fails deterministically
        // on every TFM without depending on WPF dictionary internals. The theme must
        // already have another variant applied (_currentTheme non-null) or ApplyTheme
        // would early-return on ReferenceEquals(null, null).
        ThemeCacheOf(theme)[variant] = null!;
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

    /// <summary>Round-19 F19-ARCH-01: a theme whose rollback to the outgoing
    /// variant throws is stranded on the aborted variant, but the stale-repair
    /// flag makes the next same-variant SetTheme retry repair onto the
    /// still-committed variant instead of stranding it.</summary>
    [Fact]
    public void Failed_rollback_is_repaired_by_the_next_same_variant_SetTheme()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            var target = initial == CrystalThemeVariant.Dark ? CrystalThemeVariant.Light : CrystalThemeVariant.Dark;
            var good = new CrystalTheme(initial, includeControls: false);
            var faulty = new CrystalTheme(initial, includeControls: false);
            PoisonScheme(faulty, target);
            PoisonScheme(good, initial);
            try
            {
                ThemeManager.SetTheme(target);

                Assert.Equal(initial, ThemeManager.Theme);
                Assert.Equal(target, good.AppliedVariant);

                ThemeCacheOf(good).Remove(initial);
                ThemeCacheOf(faulty).Remove(target);
                ThemeManager.SetTheme(initial);

                Assert.Equal(initial, good.AppliedVariant);
            }
            finally
            {
                ThemeCacheOf(good).Remove(initial);
                ThemeCacheOf(good).Remove(target);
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
            theme.ApplyTheme(initial == CrystalThemeVariant.Dark ? CrystalThemeVariant.Light : CrystalThemeVariant.Dark);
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

                // The elevation hint is weak (round-12 F12-ARCH-01): dropping the last strong
                // reference collects the theme even without a superseding registration — the
                // old strong hint pinned it for the process lifetime.

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Assert.False(weak.TryGetTarget(out _), "the dropped theme root should be collectable");
                Assert.NotNull(ElevationAssist.GetDropShadow(Elevation.Small));
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }



    [Fact]
    public void Motion_refresh_announces_inline_immediately_and_queued_only_after_completion()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            Crystal.UI.Tests.Visual.VisualTestHost.UseTheme(theme);

            var notified = 0;
            System.Action handler = () => notified++;
            MotionDurations.ReducedMotionRefreshed += handler;
            try
            {
                // Inline path: raised on the registering dispatcher, announced synchronously.
                ThemeManager.RefreshAllMotionDurations();
                Assert.Equal(1, notified);

                // Queued path: raised off that dispatcher, the refresh queues and the
                // announcement must not fire until the queued work has completed
                // (round-13 F13-ARCH-01) \u2014 the STA thread is blocked in Wait below, so
                // nothing queued can run yet.
                notified = 0;
                System.Threading.Tasks.Task.Run(() => ThemeManager.RefreshAllMotionDurations()).Wait();
                Assert.Equal(0, notified);

                StaRunner.PumpUntil(() => notified == 1, "the announcement fires after the queued refresh completes");
            }
            finally
            {
                MotionDurations.ReducedMotionRefreshed -= handler;
            }
        });
    }

    [Fact]
    public void Motion_refresh_overlapping_calls_announce_once_for_the_latest_generation()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            Crystal.UI.Tests.Visual.VisualTestHost.UseTheme(theme);

            var notified = 0;
            System.Action handler = () => System.Threading.Interlocked.Increment(ref notified);
            MotionDurations.ReducedMotionRefreshed += handler;
            try
            {
                // Two overlapping refreshes raised off the registering dispatcher: both
                // queue work there, but only the newest generation may announce
                // (round-14 F14-ARCH-03) — exactly one announcement after pumping.
                System.Threading.Tasks.Task.Run(() =>
                {
                    ThemeManager.RefreshAllMotionDurations();
                    ThemeManager.RefreshAllMotionDurations();
                }).Wait();

                StaRunner.PumpUntil(() => notified >= 1, "the latest generation announces");

                StaRunner.PumpBackgroundPasses(50);

                Assert.Equal(1, notified);
            }
            finally
            {
                MotionDurations.ReducedMotionRefreshed -= handler;
            }
        });
    }

    [Fact]
    public void Reduced_motion_zeroes_the_finite_tokens_but_keeps_the_indeterminate_duration()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            Crystal.UI.Tests.Visual.VisualTestHost.UseTheme(theme);
            try
            {
                var indeterminateBefore = Assert.IsType<System.Windows.Duration>(
                    theme[CrystalThemeKeys.Motion.ProgressIndeterminate]);

                theme.RefreshMotionDurations(reducedMotion: true);

                Assert.Equal(new System.Windows.Duration(System.TimeSpan.Zero), Assert.IsType<System.Windows.Duration>(theme[CrystalThemeKeys.Motion.Instant]));
                Assert.Equal(new System.Windows.Duration(System.TimeSpan.Zero), Assert.IsType<System.Windows.Duration>(theme[CrystalThemeKeys.Motion.Fast]));
                Assert.Equal(new System.Windows.Duration(System.TimeSpan.Zero), Assert.IsType<System.Windows.Duration>(theme[CrystalThemeKeys.Motion.Normal]));
                Assert.Equal(new System.Windows.Duration(System.TimeSpan.Zero), Assert.IsType<System.Windows.Duration>(theme[CrystalThemeKeys.Motion.Slow]));
                Assert.Equal(new System.Windows.Duration(System.TimeSpan.Zero), Assert.IsType<System.Windows.Duration>(theme[CrystalThemeKeys.Motion.Long]));
                Assert.Equal(indeterminateBefore, Assert.IsType<System.Windows.Duration>(theme[CrystalThemeKeys.Motion.ProgressIndeterminate]));
            }
            finally
            {
                // Re-sync the token state with the OS setting for later facts.
                theme.RefreshMotionDurations();
            }
        });
    }

    [Fact]
    public void Elevation_snapshot_factory_failure_is_evicted_and_retried()
    {
        StaRunner.Run(() =>
        {
            // Force the factory path deterministically: ResolveSource prefers the active
            // instance's scheme when it matches the requested variant, so a leftover
            // HighContrast global theme from another fact would skip the poisoned factory.
            var initialTheme = ThemeManager.Theme;
            try
            {
            ThemeManager.SetTheme(CrystalThemeVariant.Light);
            var field = typeof(ElevationInfo).GetField("_snapshotFactories", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(field);
            var factories = (System.Collections.Concurrent.ConcurrentDictionary<CrystalThemeVariant, Lazy<System.Windows.ResourceDictionary>>)field!.GetValue(null)!;
            var resolve = typeof(ElevationInfo).GetMethod("ResolveSource", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(resolve);

            var variant = CrystalThemeVariant.HighContrast;
            factories[variant] = new Lazy<System.Windows.ResourceDictionary>(
                () => throw new InvalidOperationException("poisoned snapshot factory"));
            try
            {
                var ex = Assert.Throws<System.Reflection.TargetInvocationException>(
                    () => resolve!.Invoke(null, new object[] { variant }));
                Assert.IsType<InvalidOperationException>(ex.InnerException);
                Assert.False(factories.ContainsKey(variant));

                var snapshot = Assert.IsType<System.Windows.ResourceDictionary>(
                    resolve.Invoke(null, new object[] { variant }));
                Assert.NotNull(snapshot);
            }
            finally
            {
                factories.TryRemove(variant, out _);
            }
            }
            finally
            {
                ThemeManager.SetTheme(initialTheme);
            }
        });
    }

    [Fact]
    public void Theme_read_is_visible_from_a_worker_after_a_handshake()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                ThemeManager.SetTheme(CrystalThemeVariant.Dark);
                var gate = new System.Threading.ManualResetEventSlim(false);
                var observed = CrystalThemeVariant.Light;
                var worker = System.Threading.Tasks.Task.Run(() =>
                {
                    gate.Wait();
                    observed = ThemeManager.Theme;
                });
                gate.Set();
                worker.Wait();

                Assert.Equal(CrystalThemeVariant.Dark, observed);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [Fact]
    public void Elevation_shadow_read_from_a_background_thread_returns_the_cached_effect()
    {
        StaRunner.Run(() =>
        {
            Crystal.UI.Tests.Visual.VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

            var expected = ElevationInfo.GetDropShadow(2);
            var actual = System.Threading.Tasks.Task.Run(() => ElevationInfo.GetDropShadow(2)).Result;

            Assert.NotNull(expected);
            Assert.Same(expected, actual);
        });
    }

    /// <summary>Round-20 F20-ARCH-06: an undefined variant value fails fast at the
    /// SetTheme entry instead of becoming the global theme with Light rendering.</summary>
    [Fact]
    public void SetTheme_rejects_an_undefined_variant_value()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var ex = Assert.Throws<ArgumentOutOfRangeException>(
                    () => ThemeManager.SetTheme((CrystalThemeVariant)999));

                Assert.Equal("theme", ex.ParamName);
                Assert.Equal(initial, ThemeManager.Theme);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-20 F20-ARCH-06: the CrystalTheme constructor and the Theme
    /// property setter forward to SetTheme, so the same entry validation covers them.</summary>
    [Fact]
    public void CrystalTheme_constructor_and_Theme_setter_reject_an_undefined_variant()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                Assert.Throws<ArgumentOutOfRangeException>(
                    () => new CrystalTheme((CrystalThemeVariant)999, includeControls: false));

                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: false);
                Assert.Equal(CrystalThemeVariant.Light, ThemeManager.Theme);
                Assert.Throws<ArgumentOutOfRangeException>(() => theme.Theme = (CrystalThemeVariant)999);
                Assert.Equal(CrystalThemeVariant.Light, ThemeManager.Theme);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }
}
