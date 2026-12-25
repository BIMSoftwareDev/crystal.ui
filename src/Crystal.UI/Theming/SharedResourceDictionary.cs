using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Resource dictionary that loads each source URI once per thread and merges a private copy of
    /// the shared snapshot into every instance that asks for the same URI. The cached snapshot
    /// itself never escapes (F10-ARCH-02), so no consumer can mutate another instance's view by
    /// editing an entry through <c>MergedDictionaries</c>. Copies are shallow and flattened
    /// (round-11 F11-ARCH-03): values are shared by reference and the merged graph's structure
    /// and dictionary identity are not preserved in the copy, so consumers must not mutate
    /// shared values (the theme brushes are frozen).
    /// </summary>
    public sealed class SharedResourceDictionary : ResourceDictionary
    {
        // Bounded retention (round-11 F11-ARCH-03, refined round-15 F15-PERF-13):
        // past MaxCachedSnapshots a single entry is evicted; snapshots reload lazily.
        private const int MaxCachedSnapshots = 64;

        // Per-thread by design: WPF resource dictionaries are thread-affine, so no lock is needed.
        // Snapshots are retained per thread (one per theme URI), bounded as above.
        [ThreadStatic]
        private static Dictionary<Uri, ResourceDictionary>? _sharedCache;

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

                    _sharedCache ??= new Dictionary<Uri, ResourceDictionary>();

                    if (!_sharedCache.TryGetValue(value, out var cached))
                    {
                        // Load into a separate snapshot and cycle-check it BEFORE caching
                        // (round-11 F11-ARCH-03): a rolled-back cyclic graph must not stay
                        // cached, or the next request would merge the poisoned snapshot.
                        // A reentrant request during the load loads its own complete
                        // snapshot (theme file graphs are acyclic), and a failed load
                        // caches nothing. The cache never holds a requesting instance.
                        cached = new ResourceDictionary();
                        cached.Source = value;

                        // Transitive cycle guard: never merge a snapshot whose merged descendants
                        // already contain this instance (A->B->A would loop resource lookups).
                        if (ContainsTransitively(cached, this))
                            throw new InvalidOperationException(
                                $"Crystal.UI: resource dictionary cycle detected: '{value}' (transitively) contains this dictionary; the source change was rolled back.");

                        // Evict a single entry instead of clearing wholesale (round-15
                        // F15-PERF-13): one new URI must not flush every other theme snapshot.
                        if (_sharedCache.Count >= MaxCachedSnapshots)
                        {
                            foreach (var stale in _sharedCache.Keys)
                            {
                                _sharedCache.Remove(stale);
                                break;
                            }
                        }

                        _sharedCache[value] = cached;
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
                        MergedDictionaries.Add(previousMerged);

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

        private static void CopyEntries(ResourceDictionary source, ResourceDictionary target) =>
            CopyEntries(source, target, new HashSet<ResourceDictionary>(), new int[1]);

        private static void CopyEntries(ResourceDictionary source, ResourceDictionary target, HashSet<ResourceDictionary> path, int[] budget)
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

            if (++budget[0] > MaxCopyWork)
            {
                throw new InvalidOperationException("Crystal.UI: the theme snapshot copy exceeded its work budget (possible diamond merged graph); refusing to copy it.");
            }

            try
            {
                foreach (var merged in source.MergedDictionaries)
                    CopyEntries(merged, target, path, budget);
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

        /// <summary>Drops every dictionary cached on the current thread. The startup measurement clears the
        /// cache so a theme build is timed the way the first theme in a process is built.</summary>
        internal static void ClearCache() => _sharedCache?.Clear();
    }
}
