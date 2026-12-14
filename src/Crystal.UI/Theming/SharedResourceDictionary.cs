using System.ComponentModel;
using System.Windows;

namespace Crystal.UI.Theming
{
    public sealed class SharedResourceDictionary : ResourceDictionary
    {
        [ThreadStatic]
        private static Dictionary<Uri, ResourceDictionary>? _sharedCache;

        private static readonly DependencyObject _designModeProbe = new();

        public new Uri? Source
        {
            get;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value));

                field = value;

                if (DesignerProperties.GetIsInDesignMode(_designModeProbe))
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
    }
}