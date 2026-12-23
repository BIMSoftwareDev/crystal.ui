using Crystal.UI.Internal;
using System.Collections.Concurrent;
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
        private static readonly Lazy<Dictionary<PackIconKind, string>> _dataIndex =
            new(CreateIcons, LazyThreadSafetyMode.ExecutionAndPublication);

        private static readonly ConcurrentDictionary<PackIconKind, Geometry?> _geometryCache =
            new(EqualityComparer<PackIconKind>.Default);

        private static readonly ScaleTransform _flipYTransform = CreateFrozenFlipYTransform();

        private static Lazy<KeyValuePair<PackIconKind, string>[]>? _searchIndex;

        /// <summary>Path data of every icon, keyed by icon kind; the index is loaded on first use.</summary>
        public static IReadOnlyDictionary<PackIconKind, string> Icons => _dataIndex.Value;

        /// <summary>Drops every cached geometry: the test hook for cold-cache measurement (round-8 F8-PERF-03).</summary>
        internal static void ClearGeometryCache() => _geometryCache.Clear();


        /// <summary>Loads the icon index from the embedded <c>Icons.json</c> resource, returning an empty dictionary when the resource is missing.</summary>
        public static Dictionary<PackIconKind, string> CreateIcons()
        {
            using var stream = typeof(PackIconDataFactory).Assembly.OpenResourceStream("Icons.json");
            if (stream is null)
                return new Dictionary<PackIconKind, string>(EqualityComparer<PackIconKind>.Default);

            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 4096);
            return ParseIconsJson(reader);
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

            return _dataIndex.Value.TryGetValue(kind, out pathData) && !string.IsNullOrEmpty(pathData);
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

            return _geometryCache.GetOrAdd(kind, static k =>
            {
                if (!TryGetPathData(k, out var rawData) || string.IsNullOrWhiteSpace(rawData))
                    return null;

                try
                {
                    var parsed = Geometry.Parse(rawData);
                    if (parsed.IsEmpty())
                        return null;

                    var flipped = parsed.Clone();
                    flipped.Transform = _flipYTransform;
                    if (flipped.CanFreeze)
                        flipped.Freeze();

                    return flipped;
                }
                catch (FormatException)
                {
                    return null;
                }
            });
        }

        /// <summary>
        /// Icon search by name and keywords from the <see cref="DescriptionAttribute"/> attributes on <see cref="PackIconKind"/>.
        /// </summary>
        /// <param name="query">The text to search for in icon names and keywords, or null to list every icon.</param>
        public static IReadOnlyList<PackIconKind> Search(string? query)
        {
            var index = EnsureSearchIndex();

            if (string.IsNullOrWhiteSpace(query))
            {
                var all = new PackIconKind[index.Length];
                for (var i = 0; i < index.Length; i++)
                    all[i] = index[i].Key;
                return all;
            }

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

        #region Lightweight Streaming JSON Object Parser (Zero-Dependency for net48 + net8.0)

        private static Dictionary<PackIconKind, string> ParseIconsJson(TextReader reader)
        {
            var result = new Dictionary<PackIconKind, string>(1600, EqualityComparer<PackIconKind>.Default);
            var sb = new StringBuilder(512);

            var ch = SkipWhitespaceAndComments(reader);
            if (ch != '{')
                return result;

            while (true)
            {
                ch = SkipWhitespaceAndComments(reader);
                if (ch == -1 || ch == '}')
                    break;

                if (ch == ',')
                {
                    ch = SkipWhitespaceAndComments(reader);
                    if (ch == -1 || ch == '}')
                        break;
                }

                if (ch != '"')
                    break;

                var key = ReadJsonString(reader, sb);

                ch = SkipWhitespaceAndComments(reader);
                if (ch != ':')
                    break;

                ch = SkipWhitespaceAndComments(reader);
                if (ch == -1)
                    break;

                string? value = null;
                if (ch == '"')
                {
                    value = ReadJsonString(reader, sb);
                }
                else
                {
                    SkipNonStringJsonValue(reader, ch);
                }

                if (!string.IsNullOrEmpty(value) &&
                    Enum.TryParse(key, ignoreCase: true, out PackIconKind kind) &&
                    kind != PackIconKind.None)
                {
                    result[kind] = value!;
                }
            }

            return result;
        }

        private static int SkipWhitespaceAndComments(TextReader reader)
        {
            while (true)
            {
                var ch = reader.Read();
                if (ch == -1)
                    return -1;

                if (char.IsWhiteSpace((char)ch))
                    continue;

                if (ch == '/')
                {
                    var next = reader.Peek();
                    if (next == '/')
                    {
                        reader.Read();
                        while ((ch = reader.Read()) != -1 && ch != '\n') { }
                        continue;
                    }

                    if (next == '*')
                    {
                        reader.Read();
                        while ((ch = reader.Read()) != -1)
                        {
                            if (ch == '*' && reader.Peek() == '/')
                            {
                                reader.Read();
                                break;
                            }
                        }
                        continue;
                    }
                }

                return ch;
            }
        }

        private static string ReadJsonString(TextReader reader, StringBuilder sb)
        {
            sb.Clear();
            while (true)
            {
                var ch = reader.Read();
                if (ch == -1 || ch == '"')
                    break;

                if (ch == '\\')
                {
                    var escaped = reader.Read();
                    if (escaped == -1)
                        break;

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
                            SpanOrCharsUnicode(reader, sb);
                            break;

                        default:
                            sb.Append((char)escaped);
                            break;
                    }
                }
                else
                {
                    sb.Append((char)ch);
                }
            }

            return sb.ToString();
        }

        private static void SpanOrCharsUnicode(TextReader reader, StringBuilder sb)
        {
            var hex = new char[4];
            var read = reader.ReadBlock(hex, 0, 4);
            if (read == 4 &&
                ushort.TryParse(new string(hex), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code))
            {
                sb.Append((char)code);
            }
        }

        private static void SkipNonStringJsonValue(TextReader reader, int firstChar)
        {
            if (firstChar == '{' || firstChar == '[')
            {
                var open = (char)firstChar;
                var close = open == '{' ? '}' : ']';
                var depth = 1;
                var inString = false;

                while (depth > 0)
                {
                    var ch = reader.Read();
                    if (ch == -1)
                        break;

                    if (inString)
                    {
                        if (ch == '\\')
                            reader.Read();
                        else if (ch == '"')
                            inString = false;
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

            while (true)
            {
                var peek = reader.Peek();
                if (peek == -1 || peek == ',' || peek == '}' || char.IsWhiteSpace((char)peek))
                    break;
                reader.Read();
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