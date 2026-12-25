using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Behavior of the snackbar notification queue: ordering, duplicates, promotion, clearing and disposal;
/// and of the queue item value semantics.
/// </summary>
public class SnackbarQueueTests
{
    private static SnackbarMessageQueue NewQueue(TimeSpan? duration = null) =>
        new(duration ?? TimeSpan.FromSeconds(2), Dispatcher.CurrentDispatcher);

    [Fact]
    public void Queue_preserves_fifo_order()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();
            queue.Enqueue("first");
            queue.Enqueue("second");
            queue.Enqueue("third");

            Assert.Equal(new object[] { "first", "second", "third" },
                queue.QueuedMessages.Select(m => m.Content).ToArray());
        });
    }

    [Fact]
    public void Queue_discards_duplicates_when_DiscardDuplicates_is_on()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();
            queue.DiscardDuplicates = true;

            queue.Enqueue("same");
            queue.Enqueue("same");
            queue.Enqueue("other");
            queue.Enqueue("same");

            Assert.Equal(new object[] { "same", "other" },
                queue.QueuedMessages.Select(m => m.Content).ToArray());
        });
    }

    [Fact]
    public void Queue_keeps_duplicates_when_DiscardDuplicates_is_off()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();
            queue.DiscardDuplicates = false;

            queue.Enqueue("same");
            queue.Enqueue("same");

            Assert.Equal(2, queue.QueuedMessages.Count);
        });
    }

    [Fact]
    public void Queue_does_not_treat_always_show_messages_as_duplicates()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();
            queue.Enqueue("same");
            queue.Enqueue("same", SnackbarKind.Default, o => o.AlwaysShow = true);

            Assert.Equal(2, queue.QueuedMessages.Count);
        });
    }

    [Fact]
    public void Promoted_item_is_placed_before_non_promoted_items()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();
            queue.Enqueue("normal");
            queue.Enqueue("urgent", SnackbarKind.Error, o => o.Promote = true);
            queue.Enqueue("normal-2");

            Assert.Equal(new object[] { "urgent", "normal", "normal-2" },
                queue.QueuedMessages.Select(m => m.Content).ToArray());
        });
    }

    [Fact]
    public void Queue_uses_the_configured_duration_and_kind()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue(TimeSpan.FromSeconds(7));
            queue.Enqueue("default");
            queue.Enqueue("custom", SnackbarKind.Success, o => o.Duration = TimeSpan.FromSeconds(1));

            Assert.Equal(TimeSpan.FromSeconds(7), queue.QueuedMessages[0].Duration);
            Assert.Equal(SnackbarKind.Default, queue.QueuedMessages[0].Kind);
            Assert.Equal(TimeSpan.FromSeconds(1), queue.QueuedMessages[1].Duration);
            Assert.Equal(SnackbarKind.Success, queue.QueuedMessages[1].Kind);
        });
    }

    [Fact]
    public void Clear_removes_every_queued_message()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();
            queue.Enqueue("a");
            queue.Enqueue("b");

            queue.Clear();

            Assert.Empty(queue.QueuedMessages);
        });
    }

    [Fact]
    public void Dispose_stops_the_queue_and_ignores_later_messages()
    {
        StaRunner.Run(() =>
        {
            var queue = NewQueue();
            queue.Enqueue("a");

            queue.Dispose();
            queue.Enqueue("b");

            Assert.Empty(queue.QueuedMessages);
        });
    }

    [Fact]
    public void Queue_rejects_a_negative_default_duration()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SnackbarMessageQueue(TimeSpan.FromSeconds(-1), Dispatcher.CurrentDispatcher));
    }

    [Fact]
    public void Queue_rejects_null_content()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();

            Assert.Throws<ArgumentNullException>(() => queue.Enqueue(null!));
            Assert.Throws<ArgumentNullException>(() => queue.Enqueue((SnackbarMessageQueueItem)null!));
        });
    }

    [Fact]
    public void Queue_rejects_null_duration_and_dispatcher_arguments()
    {
        Assert.Throws<ArgumentNullException>(
            () => new SnackbarMessageQueue(TimeSpan.FromSeconds(1), null!));
    }

    [Fact]
    public void Pause_scope_is_reentrant_and_safe_to_dispose_twice()
    {
        StaRunner.Run(() =>
        {
            using var queue = NewQueue();

            var outer = queue.PauseScope();
            var inner = queue.PauseScope();

            outer.Dispose();
            outer.Dispose();
            inner.Dispose();

            queue.Enqueue("still works");
            Assert.Single(queue.QueuedMessages);
            outer.Dispose();
        });
    }

    [Fact]
    public void Queue_item_compares_by_kind_title_content_and_action()
    {
        var first = new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1));
        var same = new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(5));
        var otherKind = new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1), SnackbarKind.Error);
        var otherTitle = new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1), title: "Title");
        var otherAction = new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1), actionContent: "Retry", actionHandler: _ => { });

        Assert.Equal(first, same);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.NotEqual(first, otherKind);
        Assert.NotEqual(first, otherTitle);
        Assert.NotEqual(first, otherAction);
        Assert.False(first.Equals((object?)"hello"));
    }

    [Fact]
    public void Queue_item_always_show_is_never_a_duplicate()
    {
        var always = new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1), alwaysShow: true);
        var normal = new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1));

        Assert.False(always.IsDuplicate(normal));
        Assert.False(normal.IsDuplicate(always));
        Assert.True(normal.IsDuplicate(new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1))));
        Assert.Throws<ArgumentNullException>(() => normal.IsDuplicate(null!));
    }

    private static void PumpFrames(int count)
    {
        var frame = new DispatcherFrame();
        var remaining = count;
        void Tick()
        {
            if (--remaining <= 0)
            {
                frame.Continue = false;
                return;
            }

            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(Tick));
        }

        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(Tick));
        Dispatcher.PushFrame(frame);
    }

    private static void PumpUntil(Func<bool> condition, string because)
    {
        // Wall-clock budget as well as frames: queue processing involves real timers
        // (snackbar availability polling), which a pure frame loop can outrun.
        var frame = new DispatcherFrame();
        var deadline = DateTime.UtcNow.AddSeconds(10);
        for (var i = 0; i < 500 && !condition() && DateTime.UtcNow < deadline; i++)
        {
            Dispatcher.CurrentDispatcher.BeginInvoke(
                DispatcherPriority.Background,
                () => frame.Continue = false);
            Dispatcher.PushFrame(frame);
            frame.Continue = true;
            if (!condition())
            {
                System.Threading.Thread.Sleep(10);
            }
        }

        Assert.True(condition(), because);
    }

    private static bool HasText(DependencyObject root, string text)
    {
        var found = false;
        void Walk(DependencyObject node)
        {
            if (node is TextBlock { Text: var t } && t == text)
            {
                found = true;
            }

            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                Walk(System.Windows.Media.VisualTreeHelper.GetChild(node, i));
            }
        }

        Walk(root);
        return found;
    }

    [Fact]
    public void Pause_scope_holds_messages_until_released()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            using var queue = NewQueue(TimeSpan.FromSeconds(30));
            var snackbar = new Snackbar { MessageQueue = queue };
            var window = new Window { Width = 600, Height = 400, Content = snackbar };
            window.Show();
            try
            {
                PumpUntil(() => snackbar.IsLoaded, "the snackbar is loaded");

                using (queue.PauseScope())
                {
                    queue.Enqueue("held");
                    PumpFrames(40);

                    Assert.Single(queue.QueuedMessages);
                    Assert.False(HasText(snackbar, "held"));
                }

                PumpUntil(() => HasText(snackbar, "held"), "the held message shows once the pause scope is released");
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-14 F14-CMP-08: a PauseScope taken while the loop is waiting for a
    /// snackbar to pair must still hold the next message (pause re-checked after the wait).</summary>
    [Fact]
    public void Pause_taken_while_waiting_for_a_snackbar_holds_the_next_message()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            using var queue = NewQueue(TimeSpan.FromSeconds(30));
            var snackbar = new Snackbar { MessageQueue = queue };
            var window = new Window { Width = 600, Height = 400, Content = snackbar };
            try
            {
                queue.Enqueue("held-race");
                var pause = queue.PauseScope();
                window.Show();

                PumpUntil(() => snackbar.IsLoaded, "the snackbar is loaded");
                PumpFrames(60);

                Assert.Single(queue.QueuedMessages);
                Assert.False(HasText(snackbar, "held-race"));

                pause.Dispose();
                PumpUntil(() => HasText(snackbar, "held-race"), "the held message shows once the pause scope is released");
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-14 F14-CMP-08: disposing the queue while a PauseScope is alive signals
    /// the pause wait, so the processing loop exits instead of staying parked forever.</summary>
    [Fact]
    public void Dispose_while_paused_releases_the_processing_loop()
    {
        StaRunner.Run(() =>
        {
            var queue = NewQueue(TimeSpan.FromSeconds(30));
            var pause = queue.PauseScope();
            queue.Enqueue("never shown");
            PumpFrames(20);

            queue.Dispose();

            PumpUntil(() => !IsProcessing(queue), "the processing loop exits after dispose while paused");
            pause.Dispose();
        });
    }

    private static bool IsProcessing(SnackbarMessageQueue queue)
    {
        var field = typeof(SnackbarMessageQueue).GetField(
            "_isProcessing",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return field is not null && field.GetValue(queue) is true;
    }

    [Fact]
    public void Queue_item_requires_action_content_and_handler_together()
    {
        Assert.Throws<ArgumentException>(
            () => new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1), actionContent: "Retry"));
        Assert.Throws<ArgumentException>(
            () => new SnackbarMessageQueueItem("hello", TimeSpan.FromSeconds(1), actionHandler: _ => { }));
        Assert.Throws<ArgumentNullException>(
            () => new SnackbarMessageQueueItem(null!, TimeSpan.FromSeconds(1)));
    }

    [Theory]
    [InlineData(SnackbarKind.Persistent, 3, true)]
    [InlineData(SnackbarKind.Default, 3, false)]
    [InlineData(SnackbarKind.Default, -1, true)]
    public void Queue_item_is_persistent_for_persistent_kind_or_infinite_or_negative_duration(
        SnackbarKind kind, int durationSeconds, bool expected)
    {
        var item = new SnackbarMessageQueueItem(
            "hello",
            durationSeconds < 0 ? Timeout.InfiniteTimeSpan : TimeSpan.FromSeconds(durationSeconds),
            kind);

        Assert.Equal(expected, item.IsPersistent);
    }
}
