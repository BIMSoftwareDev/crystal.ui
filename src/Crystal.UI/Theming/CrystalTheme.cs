using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Root Crystal dictionary. Included once in App.xaml.
    /// Contains Metrics, the radius scale, the current theme (Light/Dark), the brush palette and optionally control styles.
    /// </summary>
    public sealed class CrystalTheme : ResourceDictionary, ISupportInitialize
    {
        /// <summary>Gets the base radius of the theme in device independent pixels, from which the radius scale is derived; six by default.</summary>
        public const double DefaultBaseRadius = 6;

        private const string _paletteColorPrefix = "Crystal.Palette.";
        private const string _paletteBrushPrefix = "Crystal.Brush.Palette.";

        private static readonly Uri _metricsUri = Pack("Themes/Tokens/Metrics.xaml");
        private static readonly Uri _lightPaletteUri = Pack("Themes/Palette/Palette.Light.xaml");
        private static readonly Uri _defaultsUri = Pack("Themes/Crystal.Defaults.xaml");
        private static readonly Uri _lightUri = Pack("Themes/Schemes/Light.xaml");
        private static readonly Uri _darkUri = Pack("Themes/Schemes/Dark.xaml");
        private static readonly Uri _highContrastUri = Pack("Themes/Schemes/HighContrast.xaml");

        private readonly Dictionary<CrystalThemeVariant, ResourceDictionary> _themeCache = new();
        private ResourceDictionary? _currentTheme;

        private CrystalThemeVariant? _appliedVariant;

        /// <summary>The variant this instance applied last, if any (the elevation resolver verifies its hint against it).</summary>
        internal CrystalThemeVariant? AppliedVariant => _appliedVariant;

        /// <summary>The scheme dictionary currently applied to this theme, if any (the elevation resolver's active-instance source).</summary>
        internal ResourceDictionary? CurrentScheme => _currentTheme;
        private ResourceDictionary? _controlsDictionary;

        private double _baseRadius = DefaultBaseRadius;
        private bool _includeControls = true;
        private bool _isInitializing;
        private bool _isInitialized;

        /// <summary>
        /// Constructor for the XAML parser (initialization finishes in EndInit after the properties are set).
        /// </summary>
        public CrystalTheme()
        {
        }

        /// <summary>
        /// Constructor for building the dictionary from C# code in a single pass, with no double load.
        /// </summary>
        /// <param name="theme">The theme variant the dictionary is built for.</param>
        /// <param name="baseRadius">The base corner radius the theme uses, a finite number greater than or equal to zero.</param>
        /// <param name="includeControls">Whether the keys of the control library are included in the dictionary.</param>
        /// <remarks>Creating a theme initializes it first, then selects it globally through
        /// <see cref="ThemeManager.SetTheme" /> for the given variant (round-11 F11-ARCH-01; a failed
        /// switch leaves it on the previously active variant); construct themes through
        /// <see cref="ThemeManager" /> when that is not wanted.</remarks>
        public CrystalTheme(
            CrystalThemeVariant theme,
            double baseRadius = DefaultBaseRadius,
            bool includeControls = true)
        {
            if (double.IsNaN(baseRadius) || double.IsInfinity(baseRadius) || baseRadius < 0)
                throw new ArgumentOutOfRangeException(nameof(baseRadius), baseRadius, "Radius must be a finite number >= 0.");

            _baseRadius = baseRadius;
            _includeControls = includeControls;
            EnsureInitialized();
            ThemeManager.SetTheme(theme);
        }

        /// <summary>
        /// Active theme (Light by default). This property is a process-wide setting: getting it returns
        /// <see cref="ThemeManager.Theme" /> and setting it calls <see cref="ThemeManager.SetTheme" />, so
        /// assigning it (including through the constructor) re-themes every window that shares the theme.
        /// </summary>
        public CrystalThemeVariant Theme
        {
            get => ThemeManager.Theme;
            set => ThemeManager.SetTheme(value);
        }

        /// <summary>
        /// Base corner radius (>= 0, default 6).
        /// </summary>
        public double BaseRadius
        {
            get => _baseRadius;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Radius must be a finite number >= 0.");

                if (Math.Abs(_baseRadius - value) < double.Epsilon)
                    return;

                _baseRadius = value;
                if (_isInitialized)
                    ApplyRadiusScale(value);
            }
        }

        /// <summary>
        /// Automatically merge Themes/Crystal.Defaults.xaml (true by default).
        /// Lets you include the whole library with one tag in App.xaml.
        /// </summary>
        public bool IncludeControls
        {
            get => _includeControls;
            set
            {
                if (_includeControls == value)
                    return;

                _includeControls = value;
                if (_isInitialized)
                    UpdateControlsDictionary();
            }
        }

        void ISupportInitialize.BeginInit()
        {
            base.BeginInit();
            _isInitializing = true;
        }

        void ISupportInitialize.EndInit()
        {
            _isInitializing = false;
            EnsureInitialized();
            base.EndInit();
        }

        private void EnsureInitialized()
        {
            if (_isInitialized || _isInitializing)
                return;

            MergedDictionaries.Clear();

            MergedDictionaries.Add(new ResourceDictionary { Source = _metricsUri });

            // 2. Radius scale
            ApplyRadiusScale(_baseRadius);

            // 3. Theme registration and application (Light by default, or the one set through the Theme property)
            ThemeManager.Register(this);

            // 4. Controls always come after the tokens and the theme
            UpdateControlsDictionary();

            // Only now, after every fallible step: a throwing Register must leave the theme retryable (F7-ARCH-10).
            _isInitialized = true;
        }

        /// <summary>
        /// Applies the Windows animation setting to the duration tokens: while
        /// <see cref="SystemParameters.ClientAreaAnimation" /> is off, the finite motion durations
        /// (<c>Instant</c>, <c>Fast</c>, <c>Normal</c>, <c>Slow</c>, <c>Long</c>) are zero, so every
        /// transition completes instantly for animations begun after the refresh (template storyboards resolve durations at template load, so the refresh reaches controls created afterwards; DialogHost durations bind dynamically). A running timeline keeps the duration it began with. The indeterminate-progress duration is left alone:
        /// a progress indicator that does not move tells the user nothing.
        /// </summary>
        internal void RefreshMotionDurations()
        {
            foreach (var key in new[]
                     {
                         CrystalThemeKeys.Motion.Instant, CrystalThemeKeys.Motion.Fast,
                         CrystalThemeKeys.Motion.Normal, CrystalThemeKeys.Motion.Slow,
                         CrystalThemeKeys.Motion.Long,
                     })
            {
                if (SystemParameters.ClientAreaAnimation)
                    Remove(key);
                else
                    this[key] = new Duration(TimeSpan.Zero);
            }
        }

        internal void ApplyTheme(CrystalThemeVariant theme)
        {
            RefreshMotionDurations();
            if (!_themeCache.TryGetValue(theme, out var next))
            {
                next = new ResourceDictionary
                {
                    Source = theme switch
                    {
                        CrystalThemeVariant.Dark => _darkUri,
                        CrystalThemeVariant.HighContrast => _highContrastUri,
                        _ => _lightUri
                    }
                };
                EnsurePaletteBrushes(next);
                _themeCache[theme] = next;
            }

            if (ReferenceEquals(_currentTheme, next))
                return;

            // Preload before the commit point (round-14 F14-ARCH-02): an unreadable scheme
            // fails the apply while this instance still reports the old variant, so
            // ThemeManager.SetTheme can abort/roll back instead of stranding a half-applied
            // theme that reports the new variant while the global one stayed old.
            ElevationInfo.Preload(theme, next);

            if (_currentTheme is null)
            {
                if (_controlsDictionary is not null)
                {
                    var controlsIndex = MergedDictionaries.IndexOf(_controlsDictionary);
                    MergedDictionaries.Insert(controlsIndex >= 0 ? controlsIndex : MergedDictionaries.Count, next);
                }
                else
                {
                    MergedDictionaries.Add(next);
                }
            }
            else
            {
                var index = MergedDictionaries.IndexOf(_currentTheme);
                if (index >= 0)
                    MergedDictionaries[index] = next;
                else
                    MergedDictionaries.Add(next);
            }

            _currentTheme = next;
            _appliedVariant = theme;
        }

        /// <summary>
        /// Automatically generates frozen SolidColorBrush instances (Crystal.Brush.Palette.*)
        /// for each Color (Crystal.Palette.*) of the connected theme palette.
        /// </summary>
        private static void EnsurePaletteBrushes(ResourceDictionary themeDictionary)
        {
            var generated = new List<(string Key, SolidColorBrush Brush)>();

            CollectPaletteColors(themeDictionary, generated);

            // The High Contrast scheme defines no palette colours, so PaletteBrush lookups would miss:
            // synthesize them from the Light palette names mapped onto system colours.
            if (generated.Count == 0)
                CollectHighContrastPaletteBrushes(generated);

            foreach (var (key, brush) in generated)
            {
                if (!themeDictionary.Contains(key))
                    themeDictionary[key] = brush;
            }
        }


        private static void CollectHighContrastPaletteBrushes(List<(string Key, SolidColorBrush Brush)> target)
        {
            var lightPalette = new ResourceDictionary { Source = _lightPaletteUri };

            foreach (DictionaryEntry entry in lightPalette)
            {
                if (entry.Key is not string key ||
                    !key.StartsWith(_paletteColorPrefix, StringComparison.Ordinal) ||
                    entry.Value is not Color)
                {
                    continue;
                }

                var suffix = key.Substring(_paletteColorPrefix.Length);
                var color = HighContrastPaletteColor(suffix);
                var brush = new SolidColorBrush(color);
                brush.Freeze();
                target.Add((_paletteBrushPrefix + suffix, brush));
            }
        }

        private static Color HighContrastPaletteColor(string suffix)
        {
            const string neutralPrefix = "Neutral.";
            if (suffix.StartsWith(neutralPrefix, StringComparison.Ordinal) &&
                int.TryParse(suffix.Substring(neutralPrefix.Length), out var shade))
            {
                return shade >= 6 ? SystemColors.WindowTextColor : SystemColors.GrayTextColor;
            }

            return SystemColors.HighlightColor;
        }

        private static void CollectPaletteColors(
            ResourceDictionary dictionary,
            List<(string Key, SolidColorBrush Brush)> target) =>
            CollectPaletteColors(dictionary, target, new HashSet<ResourceDictionary>());

        private static void CollectPaletteColors(
            ResourceDictionary dictionary,
            List<(string Key, SolidColorBrush Brush)> target,
            HashSet<ResourceDictionary> visited)
        {
            if (!visited.Add(dictionary))
                return;

            foreach (var merged in dictionary.MergedDictionaries)
                CollectPaletteColors(merged, target, visited);

            foreach (DictionaryEntry entry in dictionary)
            {
                if (entry.Key is string key &&
                    key.StartsWith(_paletteColorPrefix, StringComparison.Ordinal) &&
                    entry.Value is Color color)
                {
                    var suffix = key.Substring(_paletteColorPrefix.Length);
                    var brushKey = _paletteBrushPrefix + suffix;

                    var brush = new SolidColorBrush(color);
                    brush.Freeze();

                    target.Add((brushKey, brush));
                }
            }
        }

        private void UpdateControlsDictionary()
        {
            if (_includeControls)
            {
                if (_controlsDictionary is not null)
                    return;

                _controlsDictionary = new ResourceDictionary { Source = _defaultsUri };
                MergedDictionaries.Add(_controlsDictionary);
            }
            else if (_controlsDictionary is not null)
            {
                MergedDictionaries.Remove(_controlsDictionary);
                _controlsDictionary = null;
            }
        }

        // Fixed optical corner sizes stay literal in templates by design (round-8 F8-DSGN-03):
        // sub-2dp micro radii (switch tracks, splitter grips), the 8/10dp tag and tab accents and
        // the PopupBox 24dp corner below are optical sizes, not scale steps; they do not follow BaseRadius.
        private void ApplyRadiusScale(double r)
        {
            var sm = r * 0.6;
            var md = r * 0.8;
            var lg = r;
            var xl = r * 1.4;
            var xl2 = r * 1.8;
            var xl3 = r * 2.2;
            var xl4 = r * 2.6;

            this[CrystalThemeKeys.Radius.Base] = r;

            // CornerRadius
            this[CrystalThemeKeys.Radius.Sm] = new CornerRadius(sm);
            this[CrystalThemeKeys.Radius.Md] = new CornerRadius(md);
            this[CrystalThemeKeys.Radius.Lg] = new CornerRadius(lg);
            this[CrystalThemeKeys.Radius.Xl] = new CornerRadius(xl);
            this[CrystalThemeKeys.Radius.Xl2] = new CornerRadius(xl2);
            this[CrystalThemeKeys.Radius.Xl3] = new CornerRadius(xl3);
            this[CrystalThemeKeys.Radius.Xl4] = new CornerRadius(xl4);

            // Double equivalents (for UniformCornerRadius and geometries)
            this[CrystalThemeKeys.Radius.SmValue] = sm;
            this[CrystalThemeKeys.Radius.MdValue] = md;
            this[CrystalThemeKeys.Radius.LgValue] = lg;
            this[CrystalThemeKeys.Radius.XlValue] = xl;
            this[CrystalThemeKeys.Radius.Xl2Value] = xl2;
            this[CrystalThemeKeys.Radius.Xl3Value] = xl3;
            this[CrystalThemeKeys.Radius.Xl4Value] = xl4;

            // Component aliases
            this[CrystalThemeKeys.Radius.Control] = new CornerRadius(lg);
            this[CrystalThemeKeys.Radius.ControlValue] = lg;

            this[CrystalThemeKeys.Radius.Card] = new CornerRadius(xl);
            this[CrystalThemeKeys.Radius.CardValue] = xl;

            this[CrystalThemeKeys.Radius.Window] = new CornerRadius(xl2);
            // PopupBox keeps its fixed 24dp corner (round-7 F7-DSGN-05, previously a template literal).
            this[CrystalThemeKeys.Radius.PopupBox] = new CornerRadius(24);
            this[CrystalThemeKeys.Radius.PopupBoxValue] = 24.0;
            this[CrystalThemeKeys.Radius.WindowValue] = xl2;

            this[CrystalThemeKeys.Radius.Button] = new CornerRadius(lg);
            this[CrystalThemeKeys.Radius.ButtonXs] = new CornerRadius(Math.Min(md, 10));
            this[CrystalThemeKeys.Radius.ButtonSm] = new CornerRadius(Math.Min(md, 12));
            this[CrystalThemeKeys.Radius.ButtonRing] = new CornerRadius(lg + 3);
            this[CrystalThemeKeys.Radius.ButtonRingCompact] = new CornerRadius(Math.Min(md, 12) + 3);

            this[CrystalThemeKeys.Radius.ToolTip] = new CornerRadius(md);
            this[CrystalThemeKeys.Radius.ToolTipRich] = new CornerRadius(xl);
            this[CrystalThemeKeys.Radius.Kbd] = new CornerRadius(sm);

            this[CrystalThemeKeys.Radius.TagSm] = new CornerRadius(Math.Min(md, 8));
            this[CrystalThemeKeys.Radius.Tag] = new CornerRadius(Math.Min(lg, 10));
            this[CrystalThemeKeys.Radius.TagRing] = new CornerRadius(Math.Min(lg, 10) + 3);

            this[CrystalThemeKeys.Radius.Popover] = new CornerRadius(xl);
            this[CrystalThemeKeys.Radius.PopoverValue] = xl;
            this[CrystalThemeKeys.Radius.MenuItem] = new CornerRadius(md);

            this[CrystalThemeKeys.Radius.Actionbar] = new CornerRadius(xl);
            this[CrystalThemeKeys.Radius.ActionbarValue] = xl;
        }

        private static Uri Pack(string path)
            => new($"pack://application:,,,/Crystal.UI;component/{path}", UriKind.Absolute);
    }
}