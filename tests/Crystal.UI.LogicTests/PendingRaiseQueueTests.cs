using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// The raise-queue discipline of the template clash search handler (per-raise
/// entries, denial rollback removes only its own entry, pane teardown removes by
/// owner, FIFO consumption), executed on any OS. The queue is generic over the
/// entry/owner types, so the handler's plumbing stays the only Revit-coupled part
/// (round-11 slice 11-D follow-up).
/// </summary>
public sealed class PendingRaiseQueueTests
{
    private sealed class Entry(object owner)
    {
        public object Owner { get; } = owner;
    }

    private static RaiseQueue<Entry, object> NewQueue() => new(entry => entry.Owner);

    [Fact]
    public void TakeNext_is_fifo_and_reports_empty()
    {
        var queue = NewQueue();
        var owner = new object();
        var first = new Entry(owner);
        var second = new Entry(owner);
        queue.Add(first);
        queue.Add(second);

        Assert.True(queue.TryTakeNext(out var takenFirst));
        Assert.Same(first, takenFirst);
        Assert.True(queue.TryTakeNext(out var takenSecond));
        Assert.Same(second, takenSecond);
        Assert.False(queue.TryTakeNext(out _));
        Assert.Equal(0, queue.Count);
    }

    [Fact]
    public void Remove_drops_only_that_entry_not_an_earlier_one_for_the_same_owner()
    {
        var queue = NewQueue();
        var owner = new object();
        var accepted = new Entry(owner);
        var denied = new Entry(owner);
        queue.Add(accepted);
        queue.Add(denied);

        queue.Remove(denied);

        Assert.Equal(1, queue.Count);
        Assert.True(queue.TryTakeNext(out var taken));
        Assert.Same(accepted, taken);
    }

    [Fact]
    public void RemoveAllFor_drops_only_that_owner_by_reference()
    {
        var queue = NewQueue();
        var pane = new object();
        var otherPane = new object();
        var mine1 = new Entry(pane);
        var mine2 = new Entry(pane);
        var theirs = new Entry(otherPane);
        queue.Add(mine1);
        queue.Add(theirs);
        queue.Add(mine2);

        queue.RemoveAllFor(pane);

        Assert.Equal(1, queue.Count);
        Assert.True(queue.TryTakeNext(out var taken));
        Assert.Same(theirs, taken);
    }

    [Fact]
    public void Clear_empties_the_queue()
    {
        var queue = NewQueue();
        var owner = new object();
        queue.Add(new Entry(owner));
        queue.Add(new Entry(owner));

        queue.Clear();

        Assert.Equal(0, queue.Count);
        Assert.False(queue.TryTakeNext(out _));
    }

    [Fact]
    public async Task Parallel_adds_are_all_queued_once()
    {
        var queue = NewQueue();
        var owner = new object();
        var tasks = Enumerable.Range(0, 8)
            .Select(_ => Task.Run(() =>
            {
                for (var i = 0; i < 125; i++)
                {
                    queue.Add(new Entry(owner));
                }
            }))
            .ToArray();

        await Task.WhenAll(tasks);

        Assert.Equal(1000, queue.Count);
        var drained = new List<Entry>();
        while (queue.TryTakeNext(out var entry))
        {
            drained.Add(entry);
        }

        Assert.Equal(1000, drained.Distinct().Count());
    }
}
