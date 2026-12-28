using System;
using System.Threading;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-20 F20-CMP-05: per-message snackbar durations follow the same
/// contract as the queue constructor (positive or Timeout.InfiniteTimeSpan).</summary>
public class SnackbarDurationValidationTests
{
    [Fact]
    public void Negative_message_duration_throws_instead_of_becoming_persistent()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SnackbarMessageQueueItem("x", TimeSpan.FromSeconds(-5)));
    }

    [Fact]
    public void Zero_message_duration_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SnackbarMessageQueueItem("x", TimeSpan.Zero));
    }

    [Fact]
    public void Infinite_duration_is_persistent_and_positive_is_timed()
    {
        Assert.True(new SnackbarMessageQueueItem("x", Timeout.InfiniteTimeSpan).IsPersistent);
        Assert.False(new SnackbarMessageQueueItem("x", TimeSpan.FromSeconds(1)).IsPersistent);
    }

    [Fact]
    public void Enqueue_with_a_negative_duration_from_configure_throws()
    {
        StaRunner.Run(() =>
        {
            using var queue = new SnackbarMessageQueue(TimeSpan.FromSeconds(2), Dispatcher.CurrentDispatcher);
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                queue.Enqueue("x", configure: o => o.Duration = TimeSpan.FromSeconds(-5)));
            Assert.Empty(queue.QueuedMessages);
        });
    }

    [Fact]
    public void Negative_snackbar_durations_are_rejected_by_the_dependency_properties()
    {
        StaRunner.Run(() =>
        {
            var snackbar = new Snackbar();
            Assert.Throws<ArgumentException>(() => snackbar.ActivateDuration = TimeSpan.FromSeconds(-1));
            Assert.Throws<ArgumentException>(() => snackbar.DeactivateDuration = TimeSpan.FromSeconds(-1));
        });
    }
}
