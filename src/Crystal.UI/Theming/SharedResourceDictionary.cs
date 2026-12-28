using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Resource dictionary that loads each source URI once per process into a bounded LRU cache
    /// (round-16 F16-ARCH-05) and merges a private copy of
    /// the shared snapshot into every instance that asks for the same URI. The cached snapshot
    /// itself never escapes (F10-ARCH-02), so no consumer can mutate another instance's view by
    /// editing an entry through <c>MergedDictionaries</c>. Copies are shallow and flattened
    /// (round-11 F11-ARCH-03): values are shared by reference and the merged graph's structure
    /// and dictionary identity are not preserved in the copy, so consumers must not mutate
    /// shared values (the theme brushes are frozen).
    /// </summary>
    public sealed class SharedResourceDictionary : ResourceDictionary
    {
        // Bounded retention (round-11 F11-ARCH-03, refined round-15 F15-PERF-13,
        // made process-wide round-16 F16-ARCH-05): past MaxCachedSnapshots the
        // least-recently-used entry is evicted; snapshots reload lazily. The bound is
        // process-wide (not per thread), so aggregate retention stays capped no matter
        // how many threads touch the cache; snapshots themselves never escape, only
        // per-instance copies are merged, so sharing the read-only snapshot across
        // threads under the cache lock is safe.
        private const int MaxCachedSnapshots = 64;

        private static readonly Dictionary<Uri, ResourceDictionary> _sharedCache = new();

        private static readonly Dictionary<Uri, LinkedListNode<Uri>> _cacheNodes = new();

        private static readonly LinkedList<Uri> _cacheOrder = new();

        private static readonly object _cacheLock = new();

        // Transitive merged-descendant closure per snapshot, computed once (F10-PERF-06): snapshot
        // graphs do not change after a successful load, so the cycle verdict stays valid.
        private static readonly ConditionalWeakTable<ResourceDictionary, HashSet<ResourceDictionary>> _descendants = new();

        private Uri? _source;

        private ResourceDictionary? _mergedCached;

        /// <summary>
        /// Gets or sets the URI of the dictionary. The change is transactional: on a load failure
        /// or a detected cycle the previous source and merged contribution are restored and the
        /// exception propagates, so the instance never sits on a half-switched state (F10-ARCH-02).
        /// </summary>
        public new Uri? Source
        {
            get => _source;
            set
            {
                if (value is null)
                {
                    // Match ResourceDictionary.Source: null clears the contribution
                    // instead of throwing (round-11 F11-ARCH-03).
                    if (_mergedCached is not null)
                    {
                        MergedDictionaries.Remove(_mergedCached);
                        _mergedCached = null;
                    }

                    if (base.Source is not null)
                        base.Source = null;

                    _source = null;
                    return;
                }

                // Re-setting the same URI while its snapshot copy is merged is a no-op.
                if (_source == value && _mergedCached is not null)
                    return;

                var previousSource = _source;
                var previousMerged = _mergedCached;

                // Round-20 F20-ARCH-07: remember where the previous copy sat so a failed
                // switch rolls back into the same merged position instead of appending
                // last and flipping precedence over dictionaries that overrode it.
                var previousMergedIndex = previousMerged is not null
                    ? MergedDictionaries.IndexOf(previousMerged)
                    : -1;

                // Switching sources replaces what this dictionary contributes: drop the
                // previously merged copy first (snapshots stay private to the cache).
                if (_mergedCached is not null)
                {
                    MergedDictionaries.Remove(_mergedCached);
                    _mergedCached = null;
                }

                if (base.Source is not null)
                    base.Source = null;

                try
                {
                    // A DependencyObject belongs to the thread that created it, so the design-mode probe
                    // cannot be a shared static instance; this runs rarely (design time), so create one per call.
                    if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                    {
                        base.Source = value;
                        _source = value;
                        return;
                    }

                    if (!TryGetSnapshot(value, out var cached))
                    {
                        // Load into a separate snapshot and cycle-check it BEFORE caching
                        // (round-11 F11-ARCH-03): a rolled-back cyclic graph must not stay
                        // cached, or the next request would merge the poisoned snapshot.
                        // The load runs outside the cache lock (it may parse for a while
                        // and reenter through nested dictionary loads); a racing insert
                        // wins and this load is discarded. The cache never holds a
                        // requesting instance.
                        var loaded = new ResourceDictionary();
                        loaded.Source = value;

                        // Transitive cycle guard: never merge a snapshot whose merged descendants
                        // already contain this instance (A->B->A would loop resource lookups).
                        if (ContainsTransitively(loaded, this))
                            throw new InvalidOperationException(
                                $"Crystal.UI: resource dictionary cycle detected: '{value}' (transitively) contains this dictionary; the source change was rolled back.");

                        cached = InsertSnapshot(value, loaded);

                        if (ContainsTransitively(cached, this))
                            throw new InvalidOperationException(
                                $"Crystal.UI: resource dictionary cycle detected: '{value}' (transitively) contains this dictionary; the source change was rolled back.");
                    }
                    else if (ContainsTransitively(cached, this))
                    {
                        throw new InvalidOperationException(
                            $"Crystal.UI: resource dictionary cycle detected: '{value}' (transitively) contains this dictionary; the source change was rolled back.");
                    }

                    // Merge an instance-local copy of the snapshot: the cached snapshot itself
                    // never escapes, so editing an entry through this instance's
                    // MergedDictionaries cannot mutate co-sharers' views (F10-ARCH-02).
                    var copy = CopySnapshot(cached);
                    MergedDictionaries.Add(copy);
                    _mergedCached = copy;
                    _source = value;
                }
                catch
                {
                    _source = previousSource;
                    _mergedCached = previousMerged;
                    if (previousMerged is not null && !MergedDictionaries.Contains(previousMerged))
                    {
                        MergedDictionaries.Insert(
                            previousMergedIndex >= 0
                                ? Math.Min(previousMergedIndex, MergedDictionaries.Count)
                                : MergedDictionaries.Count,
                            previousMerged);
                    }

                    if (previousSource is not null
                        && DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                    {
                        try
                        {
                            base.Source = previousSource;
                        }
                        catch (Exception)
                        {
                            // Best effort: the design-mode restore must not mask the original failure.
                        }
                    }

                    throw;
                }
            }
        }

        private static ResourceDictionary CopySnapshot(ResourceDictionary snapshot)
        {
            var copy = new ResourceDictionary();
            CopyEntries(snapshot, copy);
            return copy;
        }

        // Work budget for one snapshot copy (round-15 F15-ARCH-06): a layered diamond
        // merged graph revisits shared dictionaries per path (the path set guards cycles,
        // not revisits), so unbounded diamonds would copy exponentially. Past the budget
        // the copy throws the same rollback InvalidOperationException as a cycle.
        private const int MaxCopyWork = 100_000;

        // Depth bound (round-16 F16-ARCH-06): the work budget caps total work but not
        // depth, and a deep acyclic merged chain would overflow the process stack
        // before the budget trips. Past the bound the copy throws into the setter's
        // existing rollback path.
        private const int MaxCopyDepth = 256;

        private static void CopyEntries(ResourceDictionary source, ResourceDictionary target) =>
            CopyEntries(source, target, new HashSet<ResourceDictionary>(), new int[1], 0);

        private static void CopyEntries(ResourceDictionary source, ResourceDictionary target, HashSet<ResourceDictionary> path, int[] budget, int depth)
        {
            // Flatten in lookup-precedence order: earlier merged dictionaries are overridden by
            // later ones, and the dictionary's own entries win last.
            // The path set (not a global visited set) guards cycles inside the snapshot's own
            // merged graph: a cycle wholly inside the graph (A->B->A among merged children)
            // passes the instance-cycle check in the Source setter and would otherwise recurse
            // to a process-fatal StackOverflowException that no rollback can catch
            // (round-14 F14-ARCH-06). Throwing lets the setter's existing rollback handle it.
            // A diamond (the same dictionary merged under two parents) is not a cycle: the
            // path entry is removed when the branch finishes, so it is copied at each site
            // exactly as the previously unguarded recursion did.
            if (!path.Add(source))
            {
                throw new InvalidOperationException("Crystal.UI: the theme snapshot contains a cyclic merged-dictionary graph; refusing to copy it.");
            }

            if (depth > MaxCopyDepth)
            {
                throw new InvalidOperationException("Crystal.UI: the theme snapshot exceeds the merged-dictionary depth bound (256); refusing to copy it.");
            }

            if (++budget[0] > MaxCopyWork)
            {
                throw new InvalidOperationException("Crystal.UI: the theme snapshot copy exceeded its work budget (possible diamond merged graph); refusing to copy it.");
            }

            try
            {
                foreach (var merged in source.MergedDictionaries)
                    CopyEntries(merged, target, path, budget, depth + 1);
            }
            finally
            {
                path.Remove(source);
            }

            foreach (DictionaryEntry entry in source)
            {
                if (++budget[0] > MaxCopyWork)
                {
                    throw new InvalidOperationException("Crystal.UI: the theme snapshot copy exceeded its work budget (possible diamond merged graph); refusing to copy it.");
                }

                target[entry.Key] = entry.Value;
            }
        }

        private static bool ContainsTransitively(ResourceDictionary root, ResourceDictionary target) =>
            GetDescendants(root).Contains(target);

        private static HashSet<ResourceDictionary> GetDescendants(ResourceDictionary root) =>
            _descendants.GetValue(root, static dictionary =>
            {
                var result = new HashSet<ResourceDictionary>();
                var pending = new Stack<ResourceDictionary>();
                pending.Push(dictionary);
                while (pending.Count > 0)
                {
                    var current = pending.Pop();
                    foreach (var merged in current.MergedDictionaries)
                    {
                        if (result.Add(merged))
                            pending.Push(merged);
                    }
                }

                return result;
            });

        private static bool TryGetSnapshot(Uri uri, out ResourceDictionary snapshot)
        {
            lock (_cacheLock)
            {
                if (_cacheNodes.TryGetValue(uri, out var node))
                {
                    // Access-ordered (round-16 F16-ARCH-05): a hit makes the entry most-recently-used.
                    _cacheOrder.Remove(node);
                    _cacheOrder.AddLast(node);
                    snapshot = _sharedCache[uri];
                    return true;
                }
            }

            snapshot = null!;
            return false;
        }

        private static ResourceDictionary InsertSnapshot(Uri uri, ResourceDictionary snapshot)
        {
            lock (_cacheLock)
            {
                if (_sharedCache.TryGetValue(uri, out var existing))
                {
                    // A racing insert won while this snapshot loaded outside the lock:
                    // keep the stored instance so every sharer copies the same graph.
                    var existingNode = _cacheNodes[uri];
                    _cacheOrder.Remove(existingNode);
                    _cacheOrder.AddLast(existingNode);
                    return existing;
                }

                // Trim back to the bound one entry at a time (round-15 F15-PERF-13),
                // least-recently-used first (round-16 F16-ARCH-05): never a wholesale
                // clear of every other theme snapshot.
                while (_sharedCache.Count >= MaxCachedSnapshots)
                {
                    var first = _cacheOrder.First!;
                    _cacheOrder.RemoveFirst();
                    _cacheNodes.Remove(first.Value);
                    _sharedCache.Remove(first.Value);
                }

                _cacheNodes[uri] = _cacheOrder.AddLast(uri);
                _sharedCache[uri] = snapshot;
                return snapshot;
            }
        }

        /// <summary>Drops every cached snapshot (process-wide). The startup measurement clears the
        /// cache so a theme build is timed the way the first theme in a process is built.</summary>
        internal static void ClearCache()
        {
            lock (_cacheLock)
            {
                _sharedCache.Clear();
                _cacheNodes.Clear();
                _cacheOrder.Clear();
            }
        }
    }
}
