using System;
using System.Collections.Generic;

namespace CrystalRevitPlugin;

/// <summary>
/// Thread-safe FIFO queue of pending ExternalEvent raises, extracted from the clash
/// search handler so the queue discipline (per-raise entries, denial rollback,
/// pane-teardown removal, FIFO consumption) runs in the plain-net8.0 logic suite
/// (<c>tests/Crystal.UI.LogicTests</c>) on any OS: the queue itself touches no WPF
/// or Revit types, only the handler's raise/execute plumbing does.
/// </summary>
/// <typeparam name="TEntry">One queued raise.</typeparam>
/// <typeparam name="TOwner">The object a raise belongs to (the pane ViewModel).</typeparam>
internal sealed class RaiseQueue<TEntry, TOwner>
    where TEntry : class
{
    private readonly List<TEntry> _entries = [];
    private readonly Func<TEntry, TOwner> _ownerOf;

    /// <summary>Creates an empty queue; <paramref name="ownerOf"/> reads an entry's owner.
    /// It runs under the queue lock (<see cref="RemoveAllFor"/>), so it must be a cheap pure projection.</summary>
    internal RaiseQueue(Func<TEntry, TOwner> ownerOf) => _ownerOf = ownerOf;

    /// <summary>The number of queued entries.</summary>
    internal int Count
    {
        get
        {
            lock (_entries)
            {
                return _entries.Count;
            }
        }
    }

    /// <summary>Appends one raise entry at the tail.</summary>
    internal void Add(TEntry entry)
    {
        if (entry is null)
        {
            throw new ArgumentNullException(nameof(entry));
        }

        lock (_entries)
        {
            _entries.Add(entry);
        }
    }

    /// <summary>Adds <paramref name="entry"/> and invokes <paramref name="raise"/> while holding
    /// the queue lock, rolling the entry back when the raise is denied or faults — so an accepted
    /// raise always corresponds to the entry at the head of the FIFO, even under concurrent
    /// raises (round-12 F12-CON-05). The callback runs under the lock: it must be a cheap raise
    /// call (ExternalEvent.Raise), never an operation on another queue. A faulting raise
    /// propagates after the rollback.</summary>
    internal bool AddAndRaise(TEntry entry, Func<bool> raise)
    {
        if (entry is null)
        {
            throw new ArgumentNullException(nameof(entry));
        }

        if (raise is null)
        {
            throw new ArgumentNullException(nameof(raise));
        }

        lock (_entries)
        {
            _entries.Add(entry);
            bool accepted;
            try
            {
                accepted = raise();
            }
            catch
            {
                RemoveByReference(entry);
                throw;
            }

            if (!accepted)
            {
                RemoveByReference(entry);
            }

            return accepted;
        }
    }

    /// <summary>Removes the first reference-identical entry. Caller must hold the lock
    /// (<c>lock (_entries)</c>): AddAndRaise's rollback shares this helper with
    /// <see cref="Remove"/> so denial/fault rollback and explicit removal can never
    /// disagree on identity (round-15 F15-CON-09).</summary>
    private void RemoveByReference(TEntry entry)
    {
        var index = _entries.FindIndex(candidate => ReferenceEquals(candidate, entry));
        if (index >= 0)
        {
            _entries.RemoveAt(index);
        }
    }

    /// <summary>Drops exactly this entry (a denied or faulted raise must not delete an
    /// earlier accepted entry for the same owner). Matching is by reference
    /// (round-14 F14-QA-07): an equal-but-distinct entry is never dropped in place of
    /// the caller's own queued entry.</summary>
    internal void Remove(TEntry entry)
    {
        if (entry is null)
        {
            throw new ArgumentNullException(nameof(entry));
        }

        lock (_entries)
        {
            var index = _entries.FindIndex(candidate => ReferenceEquals(candidate, entry));
            if (index >= 0)
            {
                _entries.RemoveAt(index);
            }
        }
    }

    /// <summary>Drops every queued entry belonging to <paramref name="owner"/> (pane
    /// teardown); owners compare by reference.</summary>
    internal void RemoveAllFor(TOwner owner)
    {
        lock (_entries)
        {
            _entries.RemoveAll(candidate => ReferenceEquals(_ownerOf(candidate), owner));
        }
    }

    /// <summary>Drops all queued entries (plugin teardown).</summary>
    internal void Clear()
    {
        lock (_entries)
        {
            _entries.Clear();
        }
    }

    /// <summary>Removes and returns the oldest entry, or <see langword="false"/> when empty.</summary>
    internal bool TryTakeNext(out TEntry entry)
    {
        lock (_entries)
        {
            if (_entries.Count == 0)
            {
                entry = default!;
                return false;
            }

            entry = _entries[0];
            _entries.RemoveAt(0);
            return true;
        }
    }
}
