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

    /// <summary>Creates an empty queue; <paramref name="ownerOf"/> reads an entry's owner.</summary>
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
        lock (_entries)
        {
            _entries.Add(entry);
        }
    }

    /// <summary>Drops exactly this entry (a denied or faulted raise must not delete an
    /// earlier accepted entry for the same owner).</summary>
    internal void Remove(TEntry entry)
    {
        lock (_entries)
        {
            _entries.Remove(entry);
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
