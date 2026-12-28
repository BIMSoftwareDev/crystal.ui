using System.Diagnostics;
using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>Light or dark variant of the Crystal theme.</summary>
    public enum CrystalThemeVariant
    {
        /// <summary>Light theme variant.</summary>
        Light,
        /// <summary>Dark theme variant.</summary>
        Dark,
        /// <summary>
        /// Windows High Contrast variant: every <c>Crystal.Brush.*</c> is a <c>SystemColors</c> brush
        /// (<c>Window</c>/<c>WindowText</c> for surfaces and text, <c>Highlight</c>/<c>HighlightText</c> for
        /// fills and the text on them, <c>HotTrack</c> for links and accent text, <c>GrayText</c> for muted
        /// text, <c>WindowFrame</c> for borders). Pick it with <c>SetTheme</c>, or with
        /// <see cref="ThemeManager.GetSystemTheme"/> to follow <c>SystemParameters.HighContrast</c>.
        /// </summary>
        HighContrast
    }

    /// <summary>Arguments of the <c>ThemeChanged</c> event: the variant that was active before and after the switch.</summary>
    public sealed class CrystalThemeChangedEventArgs(CrystalThemeVariant oldTheme, CrystalThemeVariant newTheme) : EventArgs
    {
        /// <summary>Theme variant that was active before the switch.</summary>
        public CrystalThemeVariant OldTheme { get; } = oldTheme;
        /// <summary>Theme variant that became active.</summary>
        public CrystalThemeVariant NewTheme { get; } = newTheme;
    }

    /// <summary>
    /// Application-wide theme switch. Call from the UI thread only.
    /// <see cref="CrystalThemeVariant.Light"/> is used by default.
    /// </summary>
    public static class ThemeManager
    {
        private static readonly List<TargetEntry> _targets = [];
        private static readonly object _targetsLock = new();
        private static readonly List<WeakThemeSubscription> _weakSubscriptions = [];
        private static readonly List<StrongThemeSubscription> _strongSubscriptions = [];

        // Volatile reads/writes (round-14 F14-ARCH-05): Theme is read cross-thread (e.g.
        // ElevationInfo.GetDropShadow on a setter thread), and a plain auto-property gave
        // no happens-before guarantee in dispatcher-less hosts.
        private static volatile CrystalThemeVariant _theme = CrystalThemeVariant.Light;

        // Generation of the latest RefreshAllMotionDurations call (round-14 F14-ARCH-03):
        // overlapping calls announce only for the newest generation.
        private static int _motionRefreshGeneration;

        // Switch-in-flight guard (round-16 F16-ARCH-04): a SetTheme requested from a
        // ThemeChanged handler (or by constructing a theme inside one) coalesces into
        // _pendingTheme - the newest requested variant wins - and is applied by the
        // outer call after its notifications, so subscribers never observe
        // out-of-order (old, new) pairs from a nested switch.
        private static int _themeSwitchInFlight;
        // Pending variant as int bits (-1 = none) behind volatile/interlocked access
        // (round-17 F17-ARCH-03): the plain nullable slot was written and read without
        // ordering against the Interlocked in-flight gate.
        private static int _pendingTheme = -1;

        // Incremented on every Register (round-17 F17-ARCH-01): SetTheme compares it
        // across an apply to detect themes registered mid-switch.
        private static int _registrationGeneration;

        // Set by a repair pass that could not converge every stale target
        // (round-18 F18-ARCH-02): the next outer SetTheme re-runs repair first,
        // even when it requests the already-active variant.
        private static bool _staleRepairNeeded;

        // Dispatcher of the first registered theme (round-14 F14-ARCH-05): in
        // dispatcher-less hosts (no Application.Current) VerifyAccess checks against it
        // and traces instead of throwing.
        private static System.Windows.Threading.Dispatcher? _registrationDispatcher;

        // The most recently registered/applied theme instance, as a cheap hint for
        // ElevationInfo's active-instance shortcut (round-11 F11-PERF-03): reading it is
        // a volatile reference read instead of a target-snapshot allocation per shadow
        // conversion. Replaced on every Register and successful SetTheme. Held WEAKLY
        // (round-12 F12-ARCH-01): a strong static would pin the whole last theme graph
        // for the process lifetime after every other reference is dropped.
        private static volatile WeakReference<CrystalTheme>? _elevationTheme;

        /// <summary>The most recently registered theme instance (the elevation resolver's active-instance hint), or null once it has been collected.</summary>
        internal static CrystalTheme? ElevationTheme =>
            _elevationTheme is { } hint && hint.TryGetTarget(out var theme) ? theme : null;

        /// <summary>Theme variant every registered element is currently using; <c>Light</c> until changed.</summary>
        public static CrystalThemeVariant Theme
        {
            get => _theme;
            private set => _theme = value;
        }

        /// <summary>Occurs after <c>SetTheme</c> switched the theme, once every registered element has been updated.</summary>
        public static event EventHandler<CrystalThemeChangedEventArgs>? ThemeChanged;

        static ThemeManager()
        {
            // The single OS-settings subscription in the library (F10-ARCH-01): MotionDurations
            // no longer subscribes itself, and no per-instance slot can steal the refresh.
            SystemParameters.StaticPropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(SystemParameters.ClientAreaAnimation))
                {
                    RefreshAllMotionDurations();
                }
            };
        }

        /// <summary>
        /// Refreshes motion durations on every registered theme after the OS reduced-motion
        /// setting changed (round-12 F12-ARCH-02 marshaling, round-13 F13-ARCH-01 completion):
        /// targets with a captured dispatcher are queued onto it, and subscribers are notified
        /// only after every inline and queued refresh has completed \u2014 from a captured
        /// dispatcher when one was queued to, never merely because queueing succeeded.
        /// </summary>
        internal static void RefreshAllMotionDurations()
        {
            // Generation guard (round-14 F14-ARCH-03): overlapping calls (e.g. invoked
            // from a worker thread while a queued refresh is still draining elsewhere)
            // must not announce out of order or twice; only the newest generation announces.
            var generation = Interlocked.Increment(ref _motionRefreshGeneration);
            var refreshed = true;
            var queued = new List<(CrystalTheme Theme, System.Windows.Threading.Dispatcher Dispatcher)>();

            foreach (var entry in SnapshotEntries())
            {
                if (!entry.Theme.TryGetTarget(out var theme))
                    continue;

                var dispatcher = entry.Dispatcher;
                if (dispatcher is null || dispatcher.CheckAccess())
                {
                    try
                    {
                        theme.RefreshMotionDurations();
                    }
                    catch (Exception ex)
                    {
                        refreshed = false;
                        Trace.TraceError($"Crystal.UI: refreshing motion durations failed: {ex}");
                    }
                }
                else
                {
                    queued.Add((theme, dispatcher));
                }
            }

            if (queued.Count == 0)
            {
                if (refreshed && generation == Volatile.Read(ref _motionRefreshGeneration))
                {
                    MotionDurations.NotifyReducedMotionRefreshed();
                }

                return;
            }

            var announceDispatcher = queued[0].Dispatcher;
            var pending = queued.Count;
            var failed = refreshed ? 0 : 1;

            void CompleteOne(bool ok)
            {
                if (!ok)
                {
                    Interlocked.Exchange(ref failed, 1);
                }

                if (Interlocked.Decrement(ref pending) != 0 || failed != 0)
                {
                    return;
                }

                try
                {
                    if (generation != Volatile.Read(ref _motionRefreshGeneration))
                    {
                        // Superseded by a newer refresh call: that call announces (or has
                        // announced) for its own generation (round-14 F14-ARCH-03).
                        return;
                    }

                    if (!announceDispatcher.CheckAccess())
                    {
                        announceDispatcher.BeginInvoke(new Action(MotionDurations.NotifyReducedMotionRefreshed));
                    }
                    else
                    {
                        MotionDurations.NotifyReducedMotionRefreshed();
                    }
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: announcing the reduced-motion refresh failed: {ex}");
                }
            }

            foreach (var (theme, dispatcher) in queued)
            {
                try
                {
                    var completed = 0;
                    void CompleteOperation(bool ok)
                    {
                        if (Interlocked.CompareExchange(ref completed, 1, 0) == 0)
                        {
                            CompleteOne(ok);
                        }
                    }

                    var operation = dispatcher.BeginInvoke(new Action(() =>
                    {
                        var ok = true;
                        try
                        {
                            theme.RefreshMotionDurations();
                        }
                        catch (Exception ex)
                        {
                            ok = false;
                            Trace.TraceError($"Crystal.UI: refreshing motion durations failed: {ex}");
                        }

                        CompleteOperation(ok);
                    }));
                    // An operation aborted by dispatcher teardown never runs its callback,
                    // so without this the pending count would never drain (round-14
                    // F14-ARCH-03): the aborted completion also marks the refresh failed,
                    // which deterministically suppresses the announcement.
                    operation.Aborted += (_, _) => CompleteOperation(false);
                    // Subscribed after BeginInvoke: an operation aborted in between never
                    // raises Aborted to this handler, so check the status explicitly
                    // (round-15 F15-ARCH-05). The gate keeps completion exactly-once.
                    if (operation.Status == System.Windows.Threading.DispatcherOperationStatus.Aborted)
                    {
                        CompleteOperation(false);
                    }
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: refreshing motion durations failed: {ex}");
                    CompleteOne(false);
                }
            }
        }

        /// <summary>
        /// Switches the application theme to the given variant, updates every registered theme and raises
        /// <c>ThemeChanged</c>. Does nothing when the variant is already active. Call from the UI thread only.
        /// If applying the variant fails for any registered theme, the switch is aborted
        /// (round-11 F11-ARCH-01): already-applied themes are rolled back to the old variant
        /// (best effort), <see cref="Theme"/> stays unchanged and <c>ThemeChanged</c> is not raised.
        /// A switch requested from a <see cref="ThemeChanged"/> handler (round-16 F16-ARCH-04)
        /// does not run nested: the newest requested variant is applied after the in-flight
        /// switch completes, so notifications stay in (old, new) order. A request published
        /// while the in-flight switch is settling is reconciled after the release instead of
        /// being lost (round-18 F18-ARCH-04), and a pending request discarded by a failed
        /// switch is traced (round-18 F18-ARCH-05).
        /// </summary>
        /// <param name="theme">The theme variant to switch to.</param>
        public static void SetTheme(CrystalThemeVariant theme)
        {
            VerifyAccess();

            // Round-20 F20-ARCH-06: an undefined variant (a cast of a parsed or persisted
            // integer, or a value from a newer library version) must fail fast instead of
            // rendering with the Light scheme while reporting itself as the global theme
            // and growing every per-variant cache without bound.
            if (!Enum.IsDefined(typeof(CrystalThemeVariant), theme))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(theme),
                    theme,
                    "Crystal.UI: the value must be a defined CrystalThemeVariant.");
            }

            if (Interlocked.CompareExchange(ref _themeSwitchInFlight, 1, 0) != 0)
            {
                // Nested switch requested mid-flight (from a ThemeChanged handler or a
                // theme constructor it triggers): record the newest request and let the
                // outer call apply it after its own notifications (F16-ARCH-04). The
                // publish is a CAS loop (round-18 F18-ARCH-04) so it cannot be lost
                // against the outer loop's exchange.
                PublishPendingTheme(theme);
                return;
            }

            var ownsSwitch = true;
            try
            {
                var requested = theme;
                var laps = 0;
                while (true)
                {
                    // A repair that failed last time gets another chance before this
                    // lap applies anything (round-18 F18-ARCH-02): same-variant calls
                    // must converge a stranded target instead of early-returning.
                    if (_staleRepairNeeded)
                    {
                        RepairStaleTargetsAfterSwitch();
                    }

                    var generationBefore = Volatile.Read(ref _registrationGeneration);
                    if (!ApplyThemeSwitch(requested))
                    {
                        // A failed switch discards whatever pending request landed
                        // during the doomed apply; trace the discard instead of
                        // dropping it silently (round-18 F18-ARCH-05).
                        var discardedBits = Interlocked.Exchange(ref _pendingTheme, -1);
                        if (discardedBits >= 0)
                        {
                            Trace.TraceError($"Crystal.UI: switching to {requested} failed; discarding the coalesced pending request for {(CrystalThemeVariant)discardedBits} (see the abort trace above).");
                        }

                        break;
                    }

                    if (Volatile.Read(ref _registrationGeneration) != generationBefore)
                    {
                        RepairStaleTargetsAfterSwitch();
                    }

                    var pendingBits = Interlocked.Exchange(ref _pendingTheme, -1);
                    CrystalThemeVariant? pending = pendingBits < 0 ? null : (CrystalThemeVariant)pendingBits;
                    if (pending is not null && pending.Value != Theme)
                    {
                        // Settle bound (round-17 F17-ARCH-03): subscribers forcing a
                        // different variant on every notification must not spin the UI
                        // thread forever applying full switches lap after lap.
                        if (++laps > 4)
                        {
                            Trace.TraceError($"Crystal.UI: theme switching did not settle after 4 coalesced rounds (last requested {pending.Value}, current {Theme}); stopping with {Theme}.");
                            break;
                        }

                        requested = pending.Value;
                        continue;
                    }

                    // Reconcile after the release (round-18 F18-ARCH-04): a request
                    // published between the exchange above and the in-flight release
                    // would otherwise sit stale in the slot and be consumed as an
                    // extra lap by the next unrelated call. Release ownership,
                    // re-check the slot, and re-acquire to apply a late request in
                    // this same call; if another outer call took ownership meanwhile,
                    // hand the request back to the slot (its owner reconciles the
                    // same way when it settles).
                    Interlocked.Exchange(ref _themeSwitchInFlight, 0);
                    ownsSwitch = false;
                    var lateBits = Interlocked.Exchange(ref _pendingTheme, -1);
                    if (lateBits < 0 || (CrystalThemeVariant)lateBits == Theme)
                    {
                        return;
                    }

                    var late = (CrystalThemeVariant)lateBits;
                    if (Interlocked.CompareExchange(ref _themeSwitchInFlight, 1, 0) != 0)
                    {
                        PublishPendingTheme(late);
                        return;
                    }

                    ownsSwitch = true;
                    if (++laps > 4)
                    {
                        Trace.TraceError($"Crystal.UI: theme switching did not settle after 4 coalesced rounds (last requested {late}, current {Theme}); stopping with {Theme}.");
                        return;
                    }

                    requested = late;
                }
            }
            finally
            {
                if (ownsSwitch)
                {
                    Interlocked.Exchange(ref _themeSwitchInFlight, 0);
                }
            }
        }

        // Pending publish (round-18 F18-ARCH-04): a bare volatile store can lose a
        // request that lands across the outer loop's exchange. The CAS loop retries
        // whenever the slot changed under it (a competing publish or the consumer's
        // exchange), so the write either lands for the in-flight loop's next exchange
        // or is reconciled after its release.
        private static void PublishPendingTheme(CrystalThemeVariant theme)
        {
            var bits = (int)theme;
            while (true)
            {
                var current = Volatile.Read(ref _pendingTheme);
                if (current == bits)
                {
                    return;
                }

                if (Interlocked.CompareExchange(ref _pendingTheme, bits, current) == current)
                {
                    return;
                }
            }
        }

        // Round-17 F17-ARCH-01: a theme registered while a switch was applying (its
        // constructor ran from a consumer callback mid-swap) was applied the outgoing
        // variant by Register and never joined the apply snapshot, and its coalesced
        // follow-up was dropped as equal to the committed variant. Bring any target
        // whose applied variant lags the committed one onto it before settling.
        private static void RepairStaleTargetsAfterSwitch()
        {
            foreach (var target in SnapshotTargets())
            {
                if (target.AppliedVariant == Theme)
                {
                    continue;
                }

                try
                {
                    target.ApplyTheme(Theme);
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: bringing a theme registered during a switch onto {Theme} failed: {ex}");
                }
            }

            // Remember any target still lagging the committed variant so the next
            // SetTheme retries repair instead of stranding it (round-18 F18-ARCH-02).
            _staleRepairNeeded = false;
            foreach (var target in SnapshotTargets())
            {
                if (target.AppliedVariant != Theme)
                {
                    _staleRepairNeeded = true;
                    break;
                }
            }
        }

        private static bool ApplyThemeSwitch(CrystalThemeVariant theme)
        {
            if (theme == Theme)
                return true;

            var old = Theme;
            var targets = SnapshotTargets();
            var applied = new List<CrystalTheme>();
            var failures = 0;
            for (var i = targets.Count - 1; i >= 0; i--)
            {
                try
                {
                    targets[i].ApplyTheme(theme);
                    applied.Add(targets[i]);
                }
                catch (Exception ex)
                {
                    failures++;
                    // Half-applied targets (round-14 F14-ARCH-02): a theme that already
                    // reports the new variant despite throwing must join the rollback set,
                    // or it stays silently divergent from ThemeManager.Theme.
                    if (targets[i].AppliedVariant == theme)
                    {
                        applied.Add(targets[i]);
                    }

                    // One faulty registered theme must not block the remaining applies;
                    // the failure is handled by the abort below (F8-ARCH-01, F11-ARCH-01).
                    Trace.TraceError($"Crystal.UI: applying the {theme} theme to a registered theme failed: {ex}");
                }
            }

            if (failures > 0)
            {
                // Partial failure is inconsistency, not a switch (round-11 F11-ARCH-01):
                // roll the applied targets back to the old variant (best effort), keep
                // reporting the old variant and raise nothing. Rollback failures are
                // traced per theme and flag the stale-repair retry below, so the
                // next SetTheme re-applies the committed variant to stranded targets.
                var rollbackFailures = 0;
                foreach (var appliedTheme in applied)
                {
                    try
                    {
                        appliedTheme.ApplyTheme(old);
                    }
                    catch (Exception ex)
                    {
                        rollbackFailures++;
                        Trace.TraceError($"Crystal.UI: rolling back a registered theme to {old} failed: {ex}");
                    }
                }

                if (rollbackFailures > 0)
                {
                    // Round-19 F19-ARCH-01: a target that could not roll back stays
                    // on the aborted variant; flag it so the next SetTheme lap
                    // re-runs repair onto the still-committed variant.
                    _staleRepairNeeded = true;
                }

                Trace.TraceError($"Crystal.UI: switching to {theme} was aborted because {failures} registered theme(s) failed to apply it; ThemeManager.Theme remains {old} ({rollbackFailures} rollback failure(s)).");
                return false;
            }

            Theme = theme;
            if (applied.Count > 0)
                _elevationTheme = new WeakReference<CrystalTheme>(applied[applied.Count - 1]);

            var args = new CrystalThemeChangedEventArgs(old, theme);
            if (ThemeChanged is not null)
            {
                foreach (EventHandler<CrystalThemeChangedEventArgs> handler in ThemeChanged.GetInvocationList())
                {
                    try
                    {
                        handler(null, args);
                    }
                    catch (Exception ex)
                    {
                        // One faulty subscriber must not block the remaining notifications (F7-ARCH-02);
                        // the theme has already switched by the time handlers run. The failure
                        // is traced (round-16 F16-ARCH-14), as on the motion-refresh path.
                        Trace.TraceError($"Crystal.UI: a ThemeChanged handler failed: {ex}");
                    }
                }
            }

            NotifySubscriptions(args);
            return true;
        }

        /// <summary>
        /// Subscribes a handler that is called after <c>SetTheme</c> switched the theme. The subscription
        /// holds the handler strongly — an inline lambda keeps working — until the returned token is disposed;
        /// a window or pane that subscribes should dispose the token when it closes (or use
        /// <see cref="SubscribeWeak"/> for a subscription that does not keep it alive).
        /// </summary>
        /// <param name="handler">The handler invoked with the old and the new theme variant.</param>
        /// <returns>A token that ends the subscription when disposed; disposing it twice is safe.</returns>
        public static IDisposable Subscribe(Action<CrystalThemeChangedEventArgs> handler)
        {
            if (handler is null)
                throw new ArgumentNullException(nameof(handler));

            // Opportunistic pruning (round-16 F16-ARCH-09): dead targets must not wait
            // for the next successful switch/snapshot to be dropped.
            _ = SnapshotEntries();

            var subscription = new StrongThemeSubscription(handler);
            lock (_strongSubscriptions)
            {
                _strongSubscriptions.Add(subscription);
            }

            return subscription;
        }

        /// <summary>
        /// Subscribes a handler that is called after <c>SetTheme</c> switched the theme and is held weakly:
        /// a window or pane that forgot to unsubscribe is not kept alive by the subscription. The handler stops
        /// being called once the object it is bound to (including a lambda closure) is collected; dispose the
        /// returned token to unsubscribe earlier. Handlers of static methods are held strongly until disposed.
        /// </summary>
        /// <param name="handler">The handler invoked with the old and the new theme variant.</param>
        /// <returns>A token that ends the subscription when disposed; disposing it twice is safe.</returns>
        public static IDisposable SubscribeWeak(Action<CrystalThemeChangedEventArgs> handler)
        {
            if (handler is null)
                throw new ArgumentNullException(nameof(handler));

            _ = SnapshotEntries();

            var subscription = new WeakThemeSubscription(handler);
            lock (_weakSubscriptions)
            {
                _weakSubscriptions.RemoveAll(s => !s.IsAlive);
                _weakSubscriptions.Add(subscription);
            }

            return subscription;
        }

        private static void NotifySubscriptions(CrystalThemeChangedEventArgs args)
        {
            StrongThemeSubscription[] strong;
            lock (_strongSubscriptions)
            {
                strong = [.. _strongSubscriptions];
            }

            foreach (var subscription in strong)
            {
                try
                {
                    subscription.Invoke(args);
                }
                catch (Exception ex)
                {
                    // Isolated per subscriber, as for the event above (F7-ARCH-02);
                    // traced (round-16 F16-ARCH-14) so field failures stay debuggable.
                    Trace.TraceError($"Crystal.UI: a theme-change subscriber failed: {ex}");
                }
            }

            WeakThemeSubscription[] weak;
            lock (_weakSubscriptions)
            {
                _weakSubscriptions.RemoveAll(s => !s.IsAlive);
                weak = [.. _weakSubscriptions];
            }

            foreach (var subscription in weak)
            {
                try
                {
                    subscription.Invoke(args);
                }
                catch (Exception ex)
                {
                    // Isolated per subscriber, as for the event above (F7-ARCH-02);
                    // traced (round-16 F16-ARCH-14) so field failures stay debuggable.
                    Trace.TraceError($"Crystal.UI: a theme-change subscriber failed: {ex}");
                }
            }
        }

        /// <summary>
        /// The variant that follows the Windows settings: <see cref="CrystalThemeVariant.HighContrast"/> while
        /// <c>SystemParameters.HighContrast</c> is on, otherwise <see cref="CrystalThemeVariant.Light"/>.
        /// The High Contrast variant is a static snapshot: it does not follow later
        /// <c>SystemParameters.HighContrast</c> changes by itself — re-read the system
        /// theme and call <see cref="SetTheme"/> again after a switch (round-15 F15-A11Y-11).
        /// </summary>
        /// <returns>The theme variant matching the current system settings.</returns>
        public static CrystalThemeVariant GetSystemTheme()
            => SystemParameters.HighContrast ? CrystalThemeVariant.HighContrast : CrystalThemeVariant.Light;

        /// <summary>Switches between the light and the dark variant.</summary>
        public static void Toggle()
            => SetTheme(Theme == CrystalThemeVariant.Light ? CrystalThemeVariant.Dark : CrystalThemeVariant.Light);

        /// <summary>
        /// Live registered themes in registration order; dead weak references are pruned under
        /// the lock so callers iterate a stable snapshot outside it (F10-ARCH-08).
        /// </summary>
        /// <summary>One registered theme: the weak target itself plus the dispatcher captured at
        /// registration (round-12 F12-ARCH-02), so automatic refreshes marshal per target.</summary>
        private sealed class TargetEntry(WeakReference<CrystalTheme> theme, System.Windows.Threading.Dispatcher? dispatcher)
        {
            public WeakReference<CrystalTheme> Theme { get; } = theme;

            public System.Windows.Threading.Dispatcher? Dispatcher { get; } = dispatcher;
        }

        // The theme's own dispatcher, captured at registration (round-12 F12-ARCH-02): the
        // automatic motion refresh marshals per target instead of running on whatever thread
        // raised SystemParameters.StaticPropertyChanged. A theme without dispatcher affinity
        // (dispatcher-less host) refreshes inline, as before.
        private static System.Windows.Threading.Dispatcher? CaptureDispatcher(CrystalTheme theme)
        {
            // ResourceDictionary is not a DispatcherObject, so the dispatcher's identity is
            // taken from the registering thread (Register already asserts UI-thread access
            // when an application dispatcher exists); FromThread never creates one.
            _ = theme;
            var dispatcher = System.Windows.Threading.Dispatcher.FromThread(System.Threading.Thread.CurrentThread);
            if (dispatcher is not null &&
                Interlocked.CompareExchange(ref _registrationDispatcher, dispatcher, null) == null)
            {
                // A shut-down first dispatcher must not pin the affinity check for the
                // process lifetime (round-15 F15-ARCH-01): clear the capture on shutdown
                // so the next registration re-captures the then-current dispatcher.
                var captured = dispatcher;
                captured.ShutdownStarted += (_, _) =>
                    Interlocked.CompareExchange(ref _registrationDispatcher, null, captured);
            }

            return dispatcher;
        }

        private static List<CrystalTheme> SnapshotTargets()
        {
            var entries = SnapshotEntries();
            var live = new List<CrystalTheme>(entries.Count);
            foreach (var entry in entries)
            {
                if (entry.Theme.TryGetTarget(out var theme))
                    live.Add(theme);
            }

            return live;
        }

        private static List<TargetEntry> SnapshotEntries()
        {
            lock (_targetsLock)
            {
                var live = new List<TargetEntry>(_targets.Count);
                for (var i = _targets.Count - 1; i >= 0; i--)
                {
                    if (_targets[i].Theme.TryGetTarget(out _))
                        live.Add(_targets[i]);
                    else
                        _targets.RemoveAt(i);
                }

                live.Reverse();
                return live;
            }
        }

        internal static void Register(CrystalTheme theme)
        {
            VerifyAccess();

            // Apply before registering (round-11 F11-ARCH-01): a throwing apply must not
            // leave a half-initialized theme in the target list.
            theme.ApplyTheme(Theme);

            lock (_targetsLock)
            {
                var alreadyRegistered = false;
                for (var i = _targets.Count - 1; i >= 0; i--)
                {
                    if (!_targets[i].Theme.TryGetTarget(out var existing))
                    {
                        _targets.RemoveAt(i);
                    }
                    else if (ReferenceEquals(existing, theme))
                    {
                        alreadyRegistered = true;
                    }
                }

                if (!alreadyRegistered)
                    _targets.Add(new TargetEntry(new WeakReference<CrystalTheme>(theme), CaptureDispatcher(theme)));
            }

            Interlocked.Increment(ref _registrationGeneration);

            _elevationTheme = new WeakReference<CrystalTheme>(theme);
        }

        /// <summary>
        /// A live theme instance registered with the manager, if one exists. <see cref="CrystalThemeFallback"/>
        /// reuses it instead of building a second full theme for an element that carries none.
        /// </summary>
        internal static CrystalTheme? FindCurrentInstance()
        {
            var targets = SnapshotTargets();
            return targets.Count > 0 ? targets[targets.Count - 1] : null;
        }

        /// <summary>
        /// A live theme registered on the given dispatcher, if one exists.
        /// <see cref="CrystalThemeFallback" /> reuses only such a theme, so a theme graph
        /// created on another thread is never handed across threads (round-15 F15-ARCH-01).
        /// </summary>
        internal static CrystalTheme? FindCurrentInstanceOnDispatcher(System.Windows.Threading.Dispatcher dispatcher)
        {
            var entries = SnapshotEntries();
            for (var i = entries.Count - 1; i >= 0; i--)
            {
                if (entries[i].Dispatcher == dispatcher && entries[i].Theme.TryGetTarget(out var theme))
                    return theme;
            }

            return null;
        }

        private static void VerifyAccess()
        {
            if (Application.Current?.Dispatcher is { } appDispatcher)
            {
                appDispatcher.VerifyAccess();
                return;
            }

            // Dispatcher-less host (round-14 F14-ARCH-05, hardened round-15 F15-ARCH-01):
            // no application dispatcher exists to assert against, so check against the
            // dispatcher captured at first registration. Once captured, a mismatch
            // throws: silently mutating thread-affine theme state from a wrong thread
            // surfaces later as corruption. Before any capture there is nothing to
            // assert against and the call defines the affinity by registering.
            var captured = Volatile.Read(ref _registrationDispatcher);
            if (captured is not null && !captured.CheckAccess())
            {
                throw new InvalidOperationException("Crystal.UI: theme API called from a thread other than the registered dispatcher thread (dispatcher-less host: call SetTheme/Register from the UI thread).");
            }
        }

        /// <summary>One <c>Subscribe</c> registration: the handler is held until the token is disposed.</summary>
        private sealed class StrongThemeSubscription(Action<CrystalThemeChangedEventArgs> handler) : IDisposable
        {
            public void Invoke(CrystalThemeChangedEventArgs args) => handler(args);

            public void Dispose()
            {
                lock (_strongSubscriptions)
                {
                    _strongSubscriptions.Remove(this);
                }
            }
        }

        /// <summary>One <c>SubscribeWeak</c> registration: a weak reference to the handler target (or the static handler until disposed).</summary>
        private sealed class WeakThemeSubscription : IDisposable
        {
            private readonly WeakReference? _target;
            private readonly System.Reflection.MethodInfo? _method;
            private readonly Action<CrystalThemeChangedEventArgs>? _staticHandler;

            public WeakThemeSubscription(Action<CrystalThemeChangedEventArgs> handler)
            {
                if (handler.Target is null)
                {
                    _staticHandler = handler;
                }
                else
                {
                    _target = new WeakReference(handler.Target);
                    _method = handler.Method;
                }
            }

            public bool IsAlive => _staticHandler is not null || _target?.IsAlive == true;

            public void Invoke(CrystalThemeChangedEventArgs args)
            {
                if (_staticHandler is not null)
                {
                    _staticHandler(args);
                    return;
                }

                if (_target?.Target is { } target)
                {
                    _method!.Invoke(target, [args]);
                }
            }

            public void Dispose()
            {
                lock (_weakSubscriptions)
                {
                    _weakSubscriptions.Remove(this);
                }
            }
        }
    }
}
