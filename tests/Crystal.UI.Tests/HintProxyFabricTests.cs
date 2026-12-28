using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Controls;
using Crystal.UI.Controls;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-16 F16-ARCH-10 facts for the hint-proxy builder registry: callbacks run
/// outside the registry lock, identical delegate pairs deduplicate, unregistration
/// removes the single entry, and the process-global registry is capped.
/// Round-18 F18-ARCH-03 adds: a throwing CanBuild/Build is skipped, not propagated.
/// </summary>
public class HintProxyFabricTests
{
    private sealed class StubHintProxy : IHintProxy
    {
        public bool IsLoaded => false;

        public bool IsVisible => false;

        public bool IsEmpty() => true;

        public bool IsFocused() => false;

        public void Dispose()
        {
        }

        public event EventHandler? ContentChanged
        {
            add { }
            remove { }
        }

        public event EventHandler? IsVisibleChanged
        {
            add { }
            remove { }
        }

        public event EventHandler? Loaded
        {
            add { }
            remove { }
        }

        public event EventHandler? FocusedChanged
        {
            add { }
            remove { }
        }
    }

    private sealed class ThrowingHintProxy : IHintProxy
    {
        public bool IsLoaded => true;

        public bool IsVisible => throw new InvalidOperationException("poisoned IsVisible");

        public bool IsEmpty() => throw new InvalidOperationException("poisoned IsEmpty");

        public bool IsFocused() => throw new InvalidOperationException("poisoned IsFocused");

        public void Dispose()
        {
        }

        public event EventHandler? ContentChanged
        {
            add { }
            remove { }
        }

        public event EventHandler? IsVisibleChanged
        {
            add { }
            remove { }
        }

        public event EventHandler? Loaded
        {
            add { }
            remove { }
        }

        public event EventHandler? FocusedChanged
        {
            add { }
            remove { }
        }
    }

    // Round-20 F20-ARCH-05 stub: the Loaded subscription and the IsVisibleChanged
    // removal throw; the other accessors count their subscribers for real.
    private sealed class SelectiveThrowingProxy : IHintProxy
    {
        private EventHandler? _contentChanged;
        private EventHandler? _isVisibleChanged;
        private EventHandler? _focusedChanged;

        public int ContentSubscribers => _contentChanged?.GetInvocationList().Length ?? 0;

        public int VisibleSubscribers => _isVisibleChanged?.GetInvocationList().Length ?? 0;

        public int FocusedSubscribers => _focusedChanged?.GetInvocationList().Length ?? 0;

        public bool IsLoaded => false;

        public bool IsVisible => false;

        public bool IsEmpty() => true;

        public bool IsFocused() => false;

        public void Dispose()
        {
        }

        public event EventHandler? ContentChanged
        {
            add => _contentChanged += value;
            remove => _contentChanged -= value;
        }

        public event EventHandler? IsVisibleChanged
        {
            add => _isVisibleChanged += value;
            remove => throw new InvalidOperationException("poisoned IsVisibleChanged removal");
        }

        public event EventHandler? Loaded
        {
            add => throw new InvalidOperationException("poisoned Loaded subscription");
            remove { }
        }

        public event EventHandler? FocusedChanged
        {
            add => _focusedChanged += value;
            remove => _focusedChanged -= value;
        }
    }

    private sealed class CountingDisposeProxy : IHintProxy
    {
        public int DisposeCount;

        public bool IsLoaded => true;

        public bool IsVisible => true;

        public bool IsEmpty() => true;

        public bool IsFocused() => false;

        public void Dispose() => DisposeCount++;

        public event EventHandler? ContentChanged
        {
            add { }
            remove { }
        }

        public event EventHandler? IsVisibleChanged
        {
            add { }
            remove { }
        }

        public event EventHandler? Loaded
        {
            add { }
            remove { }
        }

        public event EventHandler? FocusedChanged
        {
            add { }
            remove { }
        }
    }

    /// <summary>Round-19 F19-ARCH-05: a consumer proxy whose members throw is
    /// traced and falls back to the fabric checks on the target.</summary>
    [Fact]
    public void SmartHint_tolerates_a_proxy_whose_members_throw()
    {
        StaRunner.Run(() =>
        {
            var target = new TextBox();
            var hint = new SmartHint { Target = target, Hint = "hint" };

            var ex = Record.Exception(() => hint.HintProxy = new ThrowingHintProxy());
            Assert.Null(ex);
            Assert.True(hint.IsContentNullOrEmpty);

            target.Text = "x";
            ex = Record.Exception(() => hint.HintProxy = new ThrowingHintProxy());
            Assert.Null(ex);
            Assert.False(hint.IsContentNullOrEmpty);
        });
    }

    /// <summary>Round-19 F19-ARCH-06: SmartHint never disposes an externally
    /// supplied proxy, on replacement or on clearing it.</summary>
    [Fact]
    public void SmartHint_never_disposes_an_externally_supplied_proxy()
    {
        StaRunner.Run(() =>
        {
            var hint = new SmartHint { Hint = "hint" };
            var first = new CountingDisposeProxy();
            var second = new CountingDisposeProxy();

            hint.HintProxy = first;
            hint.HintProxy = second;
            hint.HintProxy = null;

            Assert.Equal(0, first.DisposeCount);
            Assert.Equal(0, second.DisposeCount);
        });
    }

    /// <summary>Round-20 F20-ARCH-05: proxy event accessors are isolated per accessor:
    /// a throwing Loaded subscribe does not strand the FocusedChanged subscription,
    /// and a throwing IsVisibleChanged removal does not skip the remaining removals.</summary>
    [Fact]
    public void SmartHint_isolates_throwing_proxy_event_accessors()
    {
        StaRunner.Run(() =>
        {
            var hint = new SmartHint { Hint = "hint" };
            var proxy = new SelectiveThrowingProxy();

            var subscribe = typeof(SmartHint).GetMethod("SubscribeProxy", BindingFlags.Instance | BindingFlags.NonPublic);
            var unsubscribe = typeof(SmartHint).GetMethod("UnsubscribeProxy", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(subscribe);
            Assert.NotNull(unsubscribe);

            subscribe!.Invoke(hint, new object[] { proxy });
            Assert.Equal(1, proxy.ContentSubscribers);
            Assert.Equal(1, proxy.VisibleSubscribers);
            Assert.Equal(1, proxy.FocusedSubscribers);

            unsubscribe!.Invoke(hint, new object[] { proxy });
            Assert.Equal(0, proxy.ContentSubscribers);
            Assert.Equal(0, proxy.FocusedSubscribers);
            // The throwing removal itself stays subscribed by definition.
            Assert.Equal(1, proxy.VisibleSubscribers);
        });
    }

    private static int BuilderCount()
    {
        var field = typeof(HintProxyFabric).GetField("_builders", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(field);
        return ((System.Collections.IList)field!.GetValue(null)!).Count;
    }

    [Fact]
    public void Get_invokes_builders_outside_the_registry_lock()
    {
        StaRunner.Run(() =>
        {
            // CanBuild runs on a snapshot outside the registry lock, so a callback that
            // registers another builder from a second thread completes instead of
            // deadlocking against the lookup in progress. Both builders match only this
            // marker instance, so no other test observes them.
            var marker = new Button();
            Func<Control, bool> never = static _ => false;
            Func<Control, IHintProxy> build = static _ => new StubHintProxy();
            var otherRegistered = false;
            Func<Control, bool> reentrant = control =>
            {
                if (!ReferenceEquals(control, marker))
                {
                    return false;
                }

                var registration = Task.Run(() => HintProxyFabric.RegisterBuilder(never, build));
                otherRegistered = registration.Wait(TimeSpan.FromSeconds(10));
                return false;
            };

            HintProxyFabric.RegisterBuilder(reentrant, build);
            try
            {
                Assert.Null(HintProxyFabric.Get(marker));
                Assert.True(otherRegistered, "registration from a second thread deadlocked against the in-flight lookup");
            }
            finally
            {
                HintProxyFabric.UnregisterBuilder(reentrant, build);
                HintProxyFabric.UnregisterBuilder(never, build);
            }
        });
    }

    [Fact]
    public void RegisterBuilder_deduplicates_the_same_delegate_pair_and_UnregisterBuilder_removes_it()
    {
        StaRunner.Run(() =>
        {
            var marker = new Button();
            var builds = 0;
            Func<Control, bool> canBuild = control => ReferenceEquals(control, marker);
            Func<Control, IHintProxy> build = _ =>
            {
                builds++;
                return new StubHintProxy();
            };

            var before = BuilderCount();
            try
            {
                HintProxyFabric.RegisterBuilder(canBuild, build);
                HintProxyFabric.RegisterBuilder(canBuild, build);

                Assert.Equal(before + 1, BuilderCount());

                using var proxy = HintProxyFabric.Get(marker);
                Assert.NotNull(proxy);
                Assert.Equal(1, builds);
            }
            finally
            {
                Assert.True(HintProxyFabric.UnregisterBuilder(canBuild, build));
                Assert.False(HintProxyFabric.UnregisterBuilder(canBuild, build));
                Assert.Equal(before, BuilderCount());
            }
        });
    }

    [Fact]
    public void Get_skips_a_builder_whose_CanBuild_throws()
    {
        StaRunner.Run(() =>
        {
            var marker = new Button();
            var builds = 0;
            Func<Control, bool> goodCanBuild = control => ReferenceEquals(control, marker);
            Func<Control, IHintProxy> goodBuild = _ =>
            {
                builds++;
                return new StubHintProxy();
            };
            Func<Control, bool> throwingCanBuild = control =>
            {
                if (ReferenceEquals(control, marker))
                {
                    throw new InvalidOperationException("poisoned CanBuild");
                }

                return false;
            };
            Func<Control, IHintProxy> build = static _ => new StubHintProxy();

            // Registration inserts at the front, so the throwing builder takes
            // precedence over the good one; the lookup must skip it (traced) and
            // fall through instead of letting the throw escape into template code.
            HintProxyFabric.RegisterBuilder(goodCanBuild, goodBuild);
            HintProxyFabric.RegisterBuilder(throwingCanBuild, build);
            try
            {
                using var proxy = HintProxyFabric.Get(marker);
                Assert.NotNull(proxy);
                Assert.Equal(1, builds);
            }
            finally
            {
                HintProxyFabric.UnregisterBuilder(throwingCanBuild, build);
                HintProxyFabric.UnregisterBuilder(goodCanBuild, goodBuild);
            }
        });
    }

    [Fact]
    public void Get_skips_a_builder_whose_Build_throws()
    {
        StaRunner.Run(() =>
        {
            var marker = new Button();
            var builds = 0;
            Func<Control, bool> goodCanBuild = control => ReferenceEquals(control, marker);
            Func<Control, IHintProxy> goodBuild = _ =>
            {
                builds++;
                return new StubHintProxy();
            };
            Func<Control, bool> throwingCanBuild = control => ReferenceEquals(control, marker);
            Func<Control, IHintProxy> throwingBuild = _ => throw new InvalidOperationException("poisoned Build");

            HintProxyFabric.RegisterBuilder(goodCanBuild, goodBuild);
            HintProxyFabric.RegisterBuilder(throwingCanBuild, throwingBuild);
            try
            {
                using var proxy = HintProxyFabric.Get(marker);
                Assert.NotNull(proxy);
                Assert.Equal(1, builds);
            }
            finally
            {
                HintProxyFabric.UnregisterBuilder(throwingCanBuild, throwingBuild);
                HintProxyFabric.UnregisterBuilder(goodCanBuild, goodBuild);
            }
        });
    }

    [Fact]
    public void RegisterBuilder_throws_at_the_registry_cap()
    {
        StaRunner.Run(() =>
        {
            // The process-global registry is capped; the next distinct builder past the
            // cap fails loud instead of growing retention for the host lifetime. The
            // dummies never match, so other lookups are unaffected while it is full.
            var registered = new List<(Func<Control, bool> CanBuild, Func<Control, IHintProxy> Build)>();
            try
            {
                var index = 0;
                while (true)
                {
                    var captured = index++;
                    Func<Control, bool> canBuild = _ => captured < 0;
                    Func<Control, IHintProxy> build = static _ => new StubHintProxy();
                    HintProxyFabric.RegisterBuilder(canBuild, build);
                    registered.Add((canBuild, build));
                }
            }
            catch (InvalidOperationException)
            {
                Assert.Equal(64, BuilderCount());
            }
            finally
            {
                foreach (var pair in registered)
                {
                    HintProxyFabric.UnregisterBuilder(pair.CanBuild, pair.Build);
                }
            }

            Assert.NotEmpty(registered);
        });
    }
}
