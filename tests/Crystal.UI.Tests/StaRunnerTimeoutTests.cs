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
            StaRunner.RunWithTimeout(() => Thread.Sleep(2000), TimeSpan.FromMilliseconds(150)));
        Assert.Contains(nameof(RunWithTimeout_names_the_timed_out_action), ex.Message);
    }

    [Fact]
    public void RunWithTimeout_propagates_the_action_exception()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            StaRunner.RunWithTimeout(() => throw new InvalidOperationException("boom"), TimeSpan.FromSeconds(5)));
        Assert.Equal("boom", ex.Message);
    }
}
