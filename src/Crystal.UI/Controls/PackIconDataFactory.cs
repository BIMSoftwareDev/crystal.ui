using Crystal.UI.Internal;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Lookup of the SVG path data of every <c>PackIconKind</c>, loaded from the embedded icon resource.</summary>
    public static class PackIconDataFactory
    {
        private static volatile Lazy<Dictionary<PackIconKind, string>> _dataIndex =
            new(CreateIcons, LazyThreadSafetyMode.ExecutionAndPublication);

        private static Dictionary<PackIconKind, string> GetDataIndex()
        {
            var index = _dataIndex;
            try
            {
                return index.Value;
            }
            catch
            {
                // Evict only the exact Lazy that failed (round-15 F15-ARCH-02,
                // identity-checked replace): a retry that already installed a
                // healthy replacement is never evicted by a delayed waiter, and a
                // transient failure no longer poisons every lookup for the process.
                Interlocked.CompareExchange(
                    ref _dataIndex,
                    new Lazy<Dictionary<PackIconKind, string>>(CreateIcons, LazyThreadSafetyMode.ExecutionAndPublication),
                    index);
                throw;
            }
        }

        // Bounded LRU geometry cache (round-19 F19-PERF-03): the previous unbounded
        // ConcurrentDictionary retained every kind ever shown for the process lifetime.
        // Eviction only drops the cache's reference - geometries consumers hold stay
        // alive and an evicted kind simply re-parses on next use.
        private const int MaxCachedGeometries = 512;
        private static readonly object _geometryCacheLock = new();
        private static readonly Dictionary<PackIconKind, Geometry?> _geometryCache = new(EqualityComparer<PackIconKind>.Default);
        private static readonly LinkedList<PackIconKind> _geometryOrder = new();
        private static readonly Dictionary<PackIconKind, LinkedListNode<PackIconKind>> _geometryNodes = new(EqualityComparer<PackIconKind>.Default);

        private static readonly ScaleTransform _flipYTransform = CreateFrozenFlipYTransform();

        private static Lazy<KeyValuePair<PackIconKind, string>[]>? _searchIndex;

        // The all-kinds array handed out for empty queries (round-19 F19-PERF-04): built once
        // with the search index instead of allocating a fresh copy per call.
        private static volatile Lazy<PackIconKind[]> _allKinds = new(BuildAllKinds, LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>Drops the search index and the cached all-kinds array: the test hook for
        /// cold first-search measurement (round-19 F19-PERF-04).</summary>
        internal static void ClearSearchIndexForTests()
        {
            _searchIndex = null;
            _allKinds = new Lazy<PackIconKind[]>(BuildAllKinds, LazyThreadSafetyMode.ExecutionAndPublication);
        }

        private static PackIconKind[] BuildAllKinds()
        {
            var index = EnsureSearchIndex();
            var all = new PackIconKind[index.Length];
            for (var i = 0; i < index.Length; i++)
                all[i] = index[i].Key;

            return all;
        }

        // One wrapper for the process (round-19 F19-PERF-03): the view allocates nothing per access.
        private static readonly Lazy<IReadOnlyDictionary<PackIconKind, string>> _iconsView =
            new(() => new System.Collections.ObjectModel.ReadOnlyDictionary<PackIconKind, string>(GetDataIndex()), LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>Path data of every icon, keyed by icon kind; the index is loaded on first use.</summary>
        public static IReadOnlyDictionary<PackIconKind, string> Icons => _iconsView.Value;

        /// <summary>Drops every cached geometry: the test hook for cold-cache measurement (round-8 F8-PERF-03).</summary>
        internal static void ClearGeometryCache()
        {
            lock (_geometryCacheLock)
            {
                _geometryCache.Clear();
                _geometryOrder.Clear();
                _geometryNodes.Clear();
            }
        }

        /// <summary>Current geometry-cache size (round-15 F15-PERF-06 observability:
        /// mirrors the mask/clone counters so cache growth is measurable in tests).</summary>
        internal static int CachedGeometryCount
        {
            get
            {
                lock (_geometryCacheLock)
                {
                    return _geometryCache.Count;
                }
            }
        }

        // One-time missing-icon diagnostic (round-16 F16-UP-09): a subset Icons.json
        // that lacks a kind renders blank glyphs silently; warn once per process.
        private static int _missingIconWarningShown;


        /// <summary>Loads the icon index from the embedded <c>Icons.json</c> resource, returning an empty dictionary when the resource is missing.</summary>
        public static Dictionary<PackIconKind, string> CreateIcons()
        {
            using var stream = TryOpenIconsStream();
            if (stream is null)
                return new Dictionary<PackIconKind, string>(EqualityComparer<PackIconKind>.Default);

            // Buffered read (round-12 F12-PERF-05): the previous char-at-a-time TextReader
            // scan over 2.9 MB carried the thinnest icon-budget headroom; the parser below
            // slices one buffered string instead.
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 65536);
            return ParseIconsJson(reader.ReadToEnd());
        }

        private static Stream? TryOpenIconsStream()
        {
            try
            {
                return typeof(PackIconDataFactory).Assembly.OpenResourceStream("Icons.json");
            }
            catch (FileNotFoundException)
            {
                // Missing-resource contract (round-15 F15-ARCH-02): the reader throws
                // when no manifest resource matches, so the documented empty index
                // is produced by returning null here instead of poisoning the Lazy.
                return null;
            }
        }

        /// <summary>Tries to get the path data of the given icon kind; returns <c>false</c> for <c>None</c> and for icons without path data.</summary>
        /// <param name="kind">The icon kind whose path data is looked up.</param>
        /// <param name="pathData">The path data of the icon, or null when it has none.</param>
        public static bool TryGetPathData(PackIconKind kind, out string? pathData)
        {
            if (kind == PackIconKind.None)
            {
                pathData = null;
                return false;
            }

            var found = GetDataIndex().TryGetValue(kind, out pathData) && !string.IsNullOrEmpty(pathData);
            if (!found && Interlocked.Exchange(ref _missingIconWarningShown, 1) == 0)
            {
                System.Diagnostics.Trace.TraceWarning(
                    $"Crystal.UI: no path data for icon kind '{kind}'; it renders blank. Icon-subset builds must include every kind referenced by the used styles (see tools/trim_icons.py).");
            }

            return found;
        }

        /// <summary>
        /// Returns the cached, frozen icon geometry flipped to screen axes (<c>ScaleY = -1</c>).
        /// Parsing happens lazily, at most once per used <see cref="PackIconKind"/>.
        /// </summary>
        /// <param name="kind">The icon kind whose geometry is returned.</param>
        public static Geometry? GetOrCreateGeometry(PackIconKind kind)
        {
            if (kind == PackIconKind.None)
                return null;

            lock (_geometryCacheLock)
            {
                if (_geometryCache.TryGetValue(kind, out var cached))
                {
                    // LRU hit-refresh (round-19 F19-PERF-03): kinds in active use survive eviction.
                    if (_geometryNodes.TryGetValue(kind, out var node))
                    {
                        _geometryOrder.Remove(node);
                        _geometryOrder.AddLast(node);
                    }

                    return cached;
                }
            }

            Geometry? geometry = null;
            if (TryGetPathData(kind, out var rawData) && !string.IsNullOrWhiteSpace(rawData))
            {
                try
                {
                    var parsed = Geometry.Parse(rawData);
                    if (!parsed.IsEmpty())
                    {
                        // Clone first (round-19 F19-PERF-03 correction): Parse returns a
                        // StreamGeometry, which rejects property sets such as Transform;
                        // the clone is a writable PathGeometry that takes the flip and
                        // freezes. One clone per kind, retained by the bounded cache.
                        var flipped = parsed.Clone();
                        flipped.Transform = _flipYTransform;
                        if (flipped.CanFreeze)
                            flipped.Freeze();

                        geometry = flipped;
                    }
                }
                catch (FormatException)
                {
                    geometry = null;
                }
            }

            lock (_geometryCacheLock)
            {
                if (_geometryCache.TryGetValue(kind, out var raced))
                {
                    if (_geometryNodes.TryGetValue(kind, out var racedNode))
                    {
                        _geometryOrder.Remove(racedNode);
                        _geometryOrder.AddLast(racedNode);
                    }

                    return raced;
                }

                _geometryNodes[kind] = _geometryOrder.AddLast(kind);
                _geometryCache[kind] = geometry;
                while (_geometryCache.Count > MaxCachedGeometries && _geometryOrder.Count > 0)
                {
                    var evicted = _geometryOrder.First!.Value;
                    _geometryOrder.RemoveFirst();
                    _geometryNodes.Remove(evicted);
                    _geometryCache.Remove(evicted);
                }
            }

            return geometry;
        }

        /// <summary>
        /// Icon search by name and keywords from the <see cref="DescriptionAttribute"/> attributes on <see cref="PackIconKind"/>.
        /// </summary>
        /// <param name="query">The text to search for in icon names and keywords, or null to list every icon.</param>
        public static IReadOnlyList<PackIconKind> Search(string? query)
        {
            var index = EnsureSearchIndex();

            if (string.IsNullOrWhiteSpace(query))
                return _allKinds.Value;

            var trimmed = query!.Trim();
            var matches = new List<PackIconKind>();

            for (var i = 0; i < index.Length; i++)
            {
                var entry = index[i];
                if (entry.Value.IndexOf(trimmed, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    matches.Add(entry.Key);
                }
            }

            return matches;
        }

        private static KeyValuePair<PackIconKind, string>[] EnsureSearchIndex()
        {
            var lazy = Volatile.Read(ref _searchIndex);
            if (lazy is null)
            {
                var created = new Lazy<KeyValuePair<PackIconKind, string>[]>(
                    BuildSearchIndex,
                    LazyThreadSafetyMode.ExecutionAndPublication);
                lazy = Interlocked.CompareExchange(ref _searchIndex, created, null) ?? created;
            }

            return lazy.Value;
        }

        private static KeyValuePair<PackIconKind, string>[] BuildSearchIndex()
        {
            var fields = typeof(PackIconKind).GetFields(BindingFlags.Public | BindingFlags.Static);
            var list = new List<KeyValuePair<PackIconKind, string>>(fields.Length);

            for (var i = 0; i < fields.Length; i++)
            {
                var field = fields[i];
                var kind = (PackIconKind)field.GetValue(null)!;
                if (kind == PackIconKind.None)
                    continue;

                var descAttr = (DescriptionAttribute?)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
                list.Add(new KeyValuePair<PackIconKind, string>(
                    kind,
                    kind.ToString() + " " + (descAttr?.Description ?? string.Empty)));
            }

            return list.ToArray();
        }

        private static ScaleTransform CreateFrozenFlipYTransform()
        {
            var transform = new ScaleTransform(1.0, -1.0);
            transform.Freeze();
            return transform;
        }

        #region Lightweight JSON Object Parser over the buffered resource text (Zero-Dependency for net48 + net8.0)

        // Case-insensitive name -> kind map (round-12 F12-PERF-05): the index keys are enum
        // names, so a dictionary lookup replaces a per-key Enum.TryParse over ~1500 entries.
        // The Enum.TryParse fallback in TryParseKind keeps the old semantics for any key that
        // is not a plain enum name (numeric or comma-list keys).
        private static readonly Dictionary<string, PackIconKind> _kindByName = BuildKindByName();

        private static Dictionary<string, PackIconKind> BuildKindByName()
        {
            var map = new Dictionary<string, PackIconKind>(1600, StringComparer.OrdinalIgnoreCase);
            foreach (PackIconKind kind in Enum.GetValues(typeof(PackIconKind)))
            {
                var name = Enum.GetName(typeof(PackIconKind), kind);
                if (name is not null)
                    map[name] = kind;
            }

            return map;
        }

        private static Dictionary<PackIconKind, string> ParseIconsJson(string json)
        {
            var result = new Dictionary<PackIconKind, string>(1600, EqualityComparer<PackIconKind>.Default);
            var sb = new StringBuilder(512);
            var pos = 0;

            var ch = SkipWhitespaceAndComments(json, ref pos);
            if (ch != '{')
                return result;

            while (true)
            {
                ch = SkipWhitespaceAndComments(json, ref pos);
                if (ch == -1 || ch == '}')
                    break;

                if (ch == ',')
                {
                    ch = SkipWhitespaceAndComments(json, ref pos);
                    if (ch == -1 || ch == '}')
                        break;
                }

                if (ch != '"')
                    break;

                var key = ReadJsonString(json, ref pos, sb);

                ch = SkipWhitespaceAndComments(json, ref pos);
                if (ch != ':')
                    break;

                ch = SkipWhitespaceAndComments(json, ref pos);
                if (ch == -1)
                    break;

                string? value = null;
                if (ch == '"')
                {
                    value = ReadJsonString(json, ref pos, sb);
                }
                else
                {
                    SkipNonStringJsonValue(json, ref pos, ch);
                }

                if (!string.IsNullOrEmpty(value) &&
                    TryParseKind(key, out var kind) &&
                    kind != PackIconKind.None)
                {
                    result[kind] = value!;
                }
            }

            return result;
        }

        private static bool TryParseKind(string key, out PackIconKind kind) =>
            _kindByName.TryGetValue(key, out kind) || Enum.TryParse(key, ignoreCase: true, out kind);

        private static int SkipWhitespaceAndComments(string json, ref int pos)
        {
            while (pos < json.Length)
            {
                var ch = json[pos++];

                if (char.IsWhiteSpace(ch))
                    continue;

                if (ch == '/')
                {
                    if (pos < json.Length && json[pos] == '/')
                    {
                        pos++;
                        while (pos < json.Length && json[pos++] != '\n') { }
                        continue;
                    }

                    if (pos < json.Length && json[pos] == '*')
                    {
                        pos++;
                        while (pos < json.Length)
                        {
                            if (json[pos] == '*' && pos + 1 < json.Length && json[pos + 1] == '/')
                            {
                                pos += 2;
                                break;
                            }

                            pos++;
                        }

                        continue;
                    }
                }

                return ch;
            }

            return -1;
        }

        private static string ReadJsonString(string json, ref int pos, StringBuilder sb)
        {
            // Fast path: no escapes — slice the substring instead of appending char by char
            // (round-12 F12-PERF-05). The opening quote has already been consumed.
            var start = pos;
            var i = pos;
            while (i < json.Length)
            {
                var c = json[i];
                if (c == '"')
                {
                    pos = i + 1;
                    return json.Substring(start, i - start);
                }

                if (c == '\\')
                {
                    sb.Clear();
                    sb.Append(json.Substring(start, i - start));
                    pos = i;
                    break;
                }

                i++;
            }

            if (i >= json.Length)
            {
                pos = json.Length;
                return json.Substring(start);
            }

            // Slow path: process escapes (mirrors the previous TextReader parser).
            while (pos < json.Length)
            {
                var ch = json[pos++];
                if (ch == '"')
                    break;

                if (ch == '\\')
                {
                    if (pos >= json.Length)
                        break;

                    var escaped = json[pos++];
                    switch (escaped)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            var available = Math.Min(4, json.Length - pos);
                            if (available == 4 &&
                                ushort.TryParse(json.Substring(pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code))
                            {
                                sb.Append((char)code);
                            }

                            pos += available;
                            break;

                        default:
                            sb.Append(escaped);
                            break;
                    }
                }
                else
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }

        private static void SkipNonStringJsonValue(string json, ref int pos, int firstChar)
        {
            if (firstChar == '{' || firstChar == '[')
            {
                var open = (char)firstChar;
                var close = open == '{' ? '}' : ']';
                var depth = 1;
                var inString = false;

                while (depth > 0 && pos < json.Length)
                {
                    var ch = json[pos++];

                    if (inString)
                    {
                        if (ch == '\\')
                        {
                            if (pos < json.Length)
                                pos++;
                        }
                        else if (ch == '"')
                        {
                            inString = false;
                        }
                    }
                    else if (ch == '"')
                    {
                        inString = true;
                    }
                    else if (ch == open)
                    {
                        depth++;
                    }
                    else if (ch == close)
                    {
                        depth--;
                    }
                }

                return;
            }

            while (pos < json.Length)
            {
                var peek = json[pos];
                if (peek == ',' || peek == '}' || char.IsWhiteSpace(peek))
                    break;
                pos++;
            }
        }

        #endregion Lightweight Streaming JSON Object Parser (Zero-Dependency for net48 + net8.0)
    }

    /// <summary>
    /// Utility extensions for <see cref="PackIconKind"/>.
    /// </summary>
    public static class PackIconKindExtensions
    {
        /// <summary>Returns the SVG path data of the icon kind, or <c>null</c> when it has none.</summary>
        /// <param name="kind">The icon kind whose path data is returned.</param>
        public static string? GetPathData(this PackIconKind kind)
            => PackIconDataFactory.TryGetPathData(kind, out var data) ? data : null;

        /// <summary>Returns the cached geometry of the icon kind, or <c>null</c> when it has no path data.</summary>
        /// <param name="kind">The icon kind whose geometry is returned.</param>
        public static Geometry? GetGeometry(this PackIconKind kind)
            => PackIconDataFactory.GetOrCreateGeometry(kind);

        /// <summary>Returns the description of the icon kind, or an empty string when it has none.</summary>
        /// <param name="kind">The icon kind whose description is returned.</param>
        public static string GetDescription(this PackIconKind kind)
        {
            var field = typeof(PackIconKind).GetField(kind.ToString(), BindingFlags.Public | BindingFlags.Static);
            if (field is null)
                return string.Empty;

            var attr = (DescriptionAttribute?)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attr?.Description ?? string.Empty;
        }

        /// <summary>
        /// Creates a frozen square <see cref="DrawingImage"/> (for example, for <c>Window.Icon</c> or <c>Image.Source</c>)
        /// without distorting the proportions of narrow/tall glyphs.
        /// </summary>
        /// <param name="kind">The icon kind to draw.</param>
        /// <param name="foreground">The brush that fills the icon, or null for black.</param>
        /// <param name="paddingRatio">The padding around the icon as a fraction of its size.</param>
        public static ImageSource? ToImageSource(this PackIconKind kind, Brush? foreground = null, double paddingRatio = 0.08)
        {
            var geometry = PackIconDataFactory.GetOrCreateGeometry(kind);
            if (geometry is null)
                return null;

            var bounds = geometry.Bounds;
            if (bounds.IsEmpty || bounds.Width <= 0.0 && bounds.Height <= 0.0)
                return null;

            var effectiveBrush = foreground ?? Brushes.Black;
            if (!effectiveBrush.IsFrozen && effectiveBrush.CanFreeze)
            {
                effectiveBrush = effectiveBrush.Clone();
                effectiveBrush.Freeze();
            }

            var maxSide = Math.Max(bounds.Width, bounds.Height);
            var clampedRatio = Math.Max(0.0, paddingRatio);
            var canvasSide = maxSide * (1.0 + (2.0 * clampedRatio));
            var cx = bounds.Left + (bounds.Width * 0.5);
            var cy = bounds.Top + (bounds.Height * 0.5);
            var squareBounds = new Rect(cx - (canvasSide * 0.5), cy - (canvasSide * 0.5), canvasSide, canvasSide);

            var frameGeometry = new RectangleGeometry(squareBounds);
            frameGeometry.Freeze();

            var group = new DrawingGroup();
            group.Children.Add(new GeometryDrawing(Brushes.Transparent, null, frameGeometry));
            group.Children.Add(new GeometryDrawing(effectiveBrush, null, geometry));
            group.Freeze();

            var image = new DrawingImage(group);
            image.Freeze();
            return image;
        }
    }
}