using System.Collections.Generic;
using System.Linq;
using System.Threading;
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

    private sealed class EquatableEntry(object owner, int id)
    {
        public object Owner { get; } = owner;

        public int Id { get; } = id;

        public override bool Equals(object? obj) =>
            obj is EquatableEntry other && other.Id == Id && ReferenceEquals(other.Owner, Owner);

        public override int GetHashCode() => Id;
    }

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
    public void Remove_drops_by_reference_not_by_equality()
    {
        var queue = new RaiseQueue<EquatableEntry, object>(entry => entry.Owner);
        var owner = new object();
        var queued = new EquatableEntry(owner, 7);
        var twin = new EquatableEntry(owner, 7);
        Assert.True(queued.Equals(twin));

        queue.Add(queued);
        queue.Add(twin);
        queue.Remove(twin);

        Assert.Equal(1, queue.Count);
        Assert.True(queue.TryTakeNext(out var taken));
        Assert.Same(queued, taken);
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

        var all = Task.WhenAll(tasks);
        var winner = await Task.WhenAny(all, Task.Delay(TimeSpan.FromSeconds(30)));
        Assert.Same(all, winner);
        await all;

        Assert.Equal(1000, queue.Count);
        var drained = new List<Entry>();
        while (queue.TryTakeNext(out var entry))
        {
            drained.Add(entry);
        }

        Assert.Equal(1000, drained.Distinct().Count());
    }

    [Fact]
    public async Task AddAndRaise_pairs_the_accepted_raise_with_its_own_entry_under_parallel_raises()
    {
        var queue = NewQueue();
        var owner = new object();
        var mismatches = 0;

        var tasks = Enumerable.Range(0, 8).Select(_ => Task.Run(() =>
        {
            for (var i = 0; i < 125; i++)
            {
                var entry = new Entry(owner);

                // The raise callback runs under the queue lock and simulates the handler
                // Execute popping the head: the head must be this raise's own entry
                // (round-12 F12-CON-05), never a concurrent raise's.
                var accepted = queue.AddAndRaise(entry, () =>
                {
                    if (!queue.TryTakeNext(out var head) || !ReferenceEquals(head, entry))
                    {
                        Interlocked.Increment(ref mismatches);
                    }

                    return true;
                });
                Assert.True(accepted);
            }
        })).ToArray();

        // Round-29 F29-QA-06: bounded async wait (the sibling-fact shape plus a
        // named deadlock failure instead of a hang to the job timeout).
        var all = Task.WhenAll(tasks);
        var winner = await Task.WhenAny(all, Task.Delay(TimeSpan.FromSeconds(30)));
        Assert.Same(all, winner);
        await all;

        Assert.Equal(0, mismatches);
        Assert.Equal(0, queue.Count);
    }

    [Fact]
    public void AddAndRaise_denied_raise_rolls_back_only_its_own_entry()
    {
        var queue = NewQueue();
        var owner = new object();
        var acceptedEntry = new Entry(owner);
        queue.Add(acceptedEntry);
        var deniedEntry = new Entry(owner);

        Assert.False(queue.AddAndRaise(deniedEntry, () => false));

        Assert.Equal(1, queue.Count);
        Assert.True(queue.TryTakeNext(out var taken));
        Assert.Same(acceptedEntry, taken);
    }

    [Fact]
    public void AddAndRaise_faulting_raise_rolls_back_and_propagates()
    {
        var queue = NewQueue();
        var owner = new object();
        var entry = new Entry(owner);

        Assert.Throws<InvalidOperationException>(() => queue.AddAndRaise(entry, () => throw new InvalidOperationException("boom")));
        Assert.Equal(0, queue.Count);
    }

    private sealed class EqualEntry(string id)
    {
        public override bool Equals(object? obj) => obj is EqualEntry other && other._id == _id;
        public override int GetHashCode() => _id.GetHashCode();
        private readonly string _id = id;
    }

    [Fact]
    public void AddAndRaise_denial_rolls_back_only_its_own_reference_equal_entry()
    {
        var queue = new RaiseQueue<EqualEntry, object>(_ => new object());
        var first = new EqualEntry("same");
        queue.Add(first);

        var twin = new EqualEntry("same");
        Assert.False(queue.AddAndRaise(twin, () => false));

        Assert.Equal(1, queue.Count);
        Assert.True(queue.TryTakeNext(out var head));
        Assert.Same(first, head);
    }

    [Fact]
    public void AddAndRaise_fault_rolls_back_only_its_own_reference_equal_entry()
    {
        var queue = new RaiseQueue<EqualEntry, object>(_ => new object());
        var first = new EqualEntry("same");
        queue.Add(first);

        var twin = new EqualEntry("same");
        Assert.Throws<InvalidOperationException>(
            () => queue.AddAndRaise(twin, () => throw new InvalidOperationException("raise blew up")));

        Assert.Equal(1, queue.Count);
        Assert.True(queue.TryTakeNext(out var head));
        Assert.Same(first, head);
    }
}
