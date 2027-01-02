using System;
using System.Threading;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-22 F22-QA-10: the STA timeout names the hung action instead of
/// hanging the leg; the action itself still finishes on the shared thread.</summary>
public class StaRunnerTimeoutTests
{
    [Fact]
    public void RunWithTimeout_names_the_timed_out_action()
    {
        var ex = Assert.Throws<TimeoutException>(() =>
            StaRunner.RunWithTimeout(() => Thread.Sleep(300), TimeSpan.FromMilliseconds(50)));
        Assert.Contains(nameof(RunWithTimeout_names_the_timed_out_action), ex.Message);
    }

    [Fact]
    public void PumpUntil_starvation_times_out_via_the_watchdog()
    {
        // Round-29 F29-QA-01: with no Background work queued ahead of it, the
        // watchdog's Normal-priority exit runs and the budget assert fires; the
        // shortened-budget seam keeps the fact fast, and the outer RunWithTimeout
        // guard names this fact itself if the watchdog ever regresses to a hang.
        var ex = Assert.Throws<Xunit.Sdk.TrueException>(() =>
            StaRunner.RunWithTimeout(
                () => StaRunner.PumpUntilCore(() => false, "starved pump must time out", null, TimeSpan.FromMilliseconds(300)),
                TimeSpan.FromSeconds(10)));
        Assert.Contains("starved pump must time out", ex.Message);
    }

    [Fact]
    public void RunWithTimeout_propagates_the_action_exception()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            StaRunner.RunWithTimeout(() => throw new InvalidOperationException("boom"), TimeSpan.FromSeconds(5)));
        Assert.Equal("boom", ex.Message);
    }
}
