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

                _source = value;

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
                else
                {
                    MergedDictionaries.Add(cached);
                }
            }
        }

        /// <summary>Drops every dictionary cached on the current thread. The startup measurement clears the
        /// cache so a theme build is timed the way the first theme in a process is built.</summary>
        internal static void ClearCache() => _sharedCache?.Clear();
    }
}