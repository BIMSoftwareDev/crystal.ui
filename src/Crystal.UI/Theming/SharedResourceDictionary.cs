using System.ComponentModel;
using System.Windows;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Resource dictionary that loads each source URI once per thread and shares the loaded dictionary between all instances that ask for the same URI.
    /// </summary>
    public sealed class SharedResourceDictionary : ResourceDictionary
    {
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

                if (previousSource is not null && previousSource != value && _sharedCache is not null &&
                    _sharedCache.TryGetValue(previousSource, out var previous) &&
                    ReferenceEquals(previous, this))
                {
                    _sharedCache.Remove(previousSource);
                }

                // Re-setting the same URI on the owning instance is a no-op: its entries are
                // already loaded via base.Source (F8-ARCH-02).
                if (previousSource == value && base.Source is not null && _mergedCached is null)
                    return;

                // Switching sources replaces this dictionary's contents: drop the previously
                // merged shared dictionary and our own loaded entries (F8-ARCH-02).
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
                    base.Source = value;
                    _sharedCache[value] = this;
                }
                else if (!ReferenceEquals(cached, this))
                {
                    // Another instance owns the cached dictionary: merge it once instead of
                    // loading the URI again — and never merge ourselves (that would be a cycle).
                    if (!MergedDictionaries.Contains(cached))
                        MergedDictionaries.Add(cached);

                    _mergedCached = cached;
                }
                else
                {
                    // Our own URI again after a switch away: reload our entries from the source.
                    base.Source = value;
                }
            }
        }

        /// <summary>Drops every dictionary cached on the current thread. The startup measurement clears the
        /// cache so a theme build is timed the way the first theme in a process is built.</summary>
        internal static void ClearCache() => _sharedCache?.Clear();
    }
}