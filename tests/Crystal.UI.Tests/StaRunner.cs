using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Runs an action on an STA thread with a live WPF Dispatcher — without it WPF types cannot be created.</summary>
internal static class StaRunner
{
    private static readonly Lazy<Dispatcher> _dispatcher = new(Start, LazyThreadSafetyMode.ExecutionAndPublication);

    public static void Run(Action action)
    {
        var dispatcher = _dispatcher.Value;
        Exception? error = null;

        dispatcher.Invoke(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });

        if (error is not null)
            ExceptionDispatchInfo.Capture(error).Throw();
    }

    /// <summary>Runs an action on the STA thread under a wall-clock timeout (round-22
    /// F22-QA-10): a hung action names itself in a TimeoutException instead of hanging
    /// the leg until the CI job timeout. The timed-out action still occupies the shared
    /// STA thread until it finishes, so budgets must stay short.</summary>
    public static void RunWithTimeout(Action action, TimeSpan timeout, [CallerMemberName] string caller = "")
    {
        var dispatcher = _dispatcher.Value;
        var task = dispatcher.InvokeAsync(action).Task;
        if (Task.WhenAny(task, Task.Delay(timeout)).GetAwaiter().GetResult() != task)
        {
            throw new TimeoutException(
                $"StaRunner action '{caller}' did not complete within {timeout.TotalSeconds:0.#} s on the STA dispatcher (round-22 F22-QA-10).");
        }

        // Surface the action's own exception unchanged.
        task.GetAwaiter().GetResult();
    }

    /// <summary>Visual-golden entry point (round-23 F23-QA-05): a hung render names its
    /// test via the timeout instead of hanging the leg. Thirty seconds is generous for a
    /// golden render; the remaining unit tests keep the unbounded Run.</summary>
    public static void RunVisual(Action action, [CallerMemberName] string caller = "")
        => RunWithTimeout(action, TimeSpan.FromSeconds(30), caller);

    /// <summary>Pumps the Dispatcher on a wall-clock budget (round-19 F19-QA-03): a pure
    /// frame-count budget elapses in ~0 ms of real time and outruns conditions gated on
    /// timers or Task.Delay, so the deadline is wall-clock (15 s, generous frame cap).</summary>
    public static void PumpUntil(Func<bool> condition, string because, Func<string>? state = null)
    {
        var frame = new DispatcherFrame();
        var deadline = DateTime.UtcNow.AddSeconds(15);
        for (var i = 0; i < 5000 && !condition() && DateTime.UtcNow < deadline; i++)
        {
            Dispatcher.CurrentDispatcher.BeginInvoke(
                DispatcherPriority.Background,
                () => frame.Continue = false);
            Dispatcher.PushFrame(frame);
            frame.Continue = true;
            if (!condition())
                System.Threading.Thread.Sleep(5);
        }

        Assert.True(condition(), state is null ? because : $"{because} [{state()}]");
    }

    /// <summary>Pumps a fixed number of Background frames (settle waits; round-19 F19-QA-03:
    /// the one shared implementation, replacing the per-file copies).</summary>
    public static void PumpFrames(int count)
    {
        var frame = new DispatcherFrame();
        var remaining = count;
        var timedOut = false;
        var deadline = DateTime.UtcNow.AddSeconds(15);
        void Tick()
        {
            if (DateTime.UtcNow > deadline)
            {
                timedOut = true;
                frame.Continue = false;
                return;
            }

            if (--remaining <= 0)
            {
                frame.Continue = false;
                return;
            }

            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(Tick));
        }

        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(Tick));
        Dispatcher.PushFrame(frame);
        Assert.True(!timedOut && remaining <= 0,
            "PumpFrames did not drain within its 15 s wall-clock budget (round-27 F27-QA-07)");
    }

    /// <summary>Pumps a fixed number of Background passes, optionally acting after each pass
    /// (round-19 F19-QA-03: the one shared implementation).</summary>
    public static void PumpBackgroundPasses(int passes, Action? afterPass = null)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        for (var i = 0; i < passes && DateTime.UtcNow <= deadline; i++)
        {
            var frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(
                DispatcherPriority.Background,
                () => frame.Continue = false);
            Dispatcher.PushFrame(frame);
            frame.Continue = true;
            afterPass?.Invoke();
        }

        Assert.True(DateTime.UtcNow <= deadline,
            "PumpBackgroundPasses exceeded its 15 s wall-clock budget (round-27 F27-QA-07)");
    }

    private static Dispatcher Start()
    {
        var ready = new ManualResetEventSlim();
        Dispatcher? dispatcher = null;

        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
            dispatcher = Dispatcher.CurrentDispatcher;

            // One Application per process, like App.xaml in a real WPF application:
            // without Application.Current WPF does not look up implicit styles in the application resources
            // (ShouldLookupImplicitStyles), and a control with a DefaultStyleKey (Tag, for example) falls back
            // to the ThemeStyle from Themes/Generic.xaml, where the Style sets OverridesDefaultStyle.
            if (System.Windows.Application.Current is null)
                _ = new System.Windows.Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };

            ready.Set();
            Dispatcher.Run();
        })
        {
            IsBackground = true,
            Name = "Crystal.UI.Tests STA"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        ready.Wait();
        return dispatcher!;
    }
}
