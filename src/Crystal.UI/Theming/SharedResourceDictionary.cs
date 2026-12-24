using System.ComponentModel;
using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Resource dictionary that loads each source URI once per thread and shares the loaded dictionary between all instances that ask for the same URI.
    /// </summary>
    public sealed class SharedResourceDictionary : ResourceDictionary
    {
        // Per-thread by design: WPF resource dictionaries are thread-affine, so no lock is needed.
        [ThreadStatic]
        private static Dictionary<Uri, ResourceDictionary>? _sharedCache;

        private Uri? _source;

        private ResourceDictionary? _mergedCached;

        /// <summary>
        /// Gets or sets the URI of the dictionary. A dictionary already loaded for the same URI on this thread is merged into <c>MergedDictionaries</c> instead of being loaded again; in design mode the dictionary is loaded directly.
        /// </summary>
        public new Uri? Source
        {
            get => _source;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value));

                var previousSource = _source;
                _source = value;

                // Re-setting the same URI while its snapshot is merged is a no-op.
                if (previousSource == value && _mergedCached is not null)
                    return;

                // Switching sources replaces what this dictionary contributes: drop the
                // previously merged snapshot. Snapshots are immutable and shared, so other
                // instances merging the same URI keep their view (F9-ARCH-02).
                if (_mergedCached is not null)
                {
                    MergedDictionaries.Remove(_mergedCached);
                    _mergedCached = null;
                }

                if (base.Source is not null)
                    base.Source = null;

                // A DependencyObject belongs to the thread that created it, so the design-mode probe
                // cannot be a shared static instance; this runs rarely (design time), so create one per call.
                if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                {
                    base.Source = value;
                    return;
                }

                _sharedCache ??= new Dictionary<Uri, ResourceDictionary>();

                if (!_sharedCache.TryGetValue(value, out var cached))
                {
                    // Load into a separate snapshot dictionary, registered before the load so a
                    // reentrant request for the same URI merges the snapshot instead of recursing;
                    // the cache never holds a requesting instance, so switching one instance's
                    // source cannot mutate what co-sharers see (F9-ARCH-02).
                    cached = new ResourceDictionary();
                    _sharedCache[value] = cached;
                    try
                    {
                        cached.Source = value;
                    }
                    catch
                    {
                        _sharedCache.Remove(value);
                        throw;
                    }
                }

                if (!MergedDictionaries.Contains(cached))
                {
                    // Transitive cycle guard: never merge a dictionary whose merged
                    // descendants already contain this instance (A->B->A would loop
                    // resource lookups; the direct check only stops A->A).
                    if (ContainsTransitively(cached, this))
                        return;

                    MergedDictionaries.Add(cached);
                }

                _mergedCached = cached;
            }
        }

        private static bool ContainsTransitively(ResourceDictionary root, ResourceDictionary target)
        {
            var visited = new HashSet<ResourceDictionary>();
            var pending = new Stack<ResourceDictionary>();
            pending.Push(root);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                if (!visited.Add(current))
                    continue;

                foreach (var merged in current.MergedDictionaries)
                {
                    if (ReferenceEquals(merged, target))
                        return true;

                    pending.Push(merged);
                }
            }

            return false;
        }
        /// <summary>Drops every dictionary cached on the current thread. The startup measurement clears the
        /// cache so a theme build is timed the way the first theme in a process is built.</summary>
        internal static void ClearCache() => _sharedCache?.Clear();
    }
}