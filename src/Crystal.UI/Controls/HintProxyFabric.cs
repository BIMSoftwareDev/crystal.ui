using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Registry of builders that create the hint proxy observed by the hint and label layer of a text input template.
    /// </summary>
    public static partial class HintProxyFabric
    {
        private sealed class HintProxyBuilder(Func<Control, bool> canBuild, Func<Control, IHintProxy> build)
        {
            private readonly Func<Control, bool> _canBuild = canBuild ?? throw new ArgumentNullException(nameof(canBuild));
            private readonly Func<Control, IHintProxy> _build = build ?? throw new ArgumentNullException(nameof(build));

            /// <summary>
            /// Returns a value indicating whether this builder can handle the given control.
            /// </summary>
            /// <param name="control">The control the builder is asked for.</param>
            public bool CanBuild(Control control) => _canBuild(control);

            /// <summary>
            /// Creates the hint proxy for the given control.
            /// </summary>
            /// <param name="control">The control the proxy is created for.</param>
            public IHintProxy Build(Control control) => _build(control);

            internal bool Matches(Func<Control, bool> canBuild, Func<Control, IHintProxy> build) =>
                _canBuild == canBuild && _build == build;
        }

        private static readonly object _syncRoot = new();
        private static readonly List<HintProxyBuilder> _builders = [];

        // Copy-on-write snapshot published on every registry mutation (round-17 F17-PERF-02):
        // Get reads it lock-free, so a lookup pays no lock and no array allocation.
        private static volatile HintProxyBuilder[] _snapshot = [];

        // Registration bound (round-16 F16-ARCH-10): the registry is process-global, so
        // an unbounded list would grow (and slow every lookup) for the host lifetime.
        private const int MaxBuilders = 64;

        static HintProxyFabric()
        {
            _builders.Add(new HintProxyBuilder(static c => c is ComboBox, static c => new ComboBoxHintProxy((ComboBox)c)));
            _builders.Add(new HintProxyBuilder(static c => c is TextBox, static c => new TextBoxHintProxy((TextBox)c)));
            _builders.Add(new HintProxyBuilder(static c => c is PasswordBox, static c => new PasswordBoxHintProxy((PasswordBox)c)));
            _snapshot = _builders.ToArray();
        }

        /// <summary>
        /// Registers a builder for the kinds of control it accepts. It is inserted at the front of the list and therefore takes precedence over the builders registered before it.
        /// Registration is deduplicated by delegate pair and capped (round-16 F16-ARCH-10); see <see cref="UnregisterBuilder" />.
        /// </summary>
        /// <param name="canBuild">The predicate that tells whether a control is handled by the new builder.</param>
        /// <param name="build">The factory that creates the hint proxy for a control the predicate accepts.</param>
        public static void RegisterBuilder(Func<Control, bool> canBuild, Func<Control, IHintProxy> build)
        {
            var builder = new HintProxyBuilder(canBuild, build);
            lock (_syncRoot)
            {
                // Identical delegate pairs dedupe (round-16 F16-ARCH-10): re-registering
                // the same pair refreshes its precedence instead of growing the list.
                _builders.RemoveAll(existing => existing.Matches(canBuild, build));
                if (_builders.Count >= MaxBuilders)
                {
                    throw new InvalidOperationException(
                        $"Crystal.UI: the hint-proxy builder registry is capped at {MaxBuilders} builders; unregister a builder before registering another.");
                }

                _builders.Insert(0, builder);
                _snapshot = _builders.ToArray();
            }
        }

        /// <summary>
        /// Removes the builder registered with the identical delegate pair, if any.
        /// </summary>
        /// <param name="canBuild">The predicate of the builder to remove.</param>
        /// <param name="build">The factory of the builder to remove.</param>
        /// <returns><c>true</c> when a matching builder was registered and removed.</returns>
        public static bool UnregisterBuilder(Func<Control, bool> canBuild, Func<Control, IHintProxy> build)
        {
            if (canBuild is null)
                throw new ArgumentNullException(nameof(canBuild));
            if (build is null)
                throw new ArgumentNullException(nameof(build));

            lock (_syncRoot)
            {
                var removed = _builders.RemoveAll(existing => existing.Matches(canBuild, build)) > 0;
                if (removed)
                {
                    _snapshot = _builders.ToArray();
                }

                return removed;
            }
        }

        /// <summary>
        /// Returns a new hint proxy for the given control, or <c>null</c> when the control is null or no registered builder accepts it.
        /// </summary>
        /// <param name="control">The control a hint proxy is looked up for; may be <c>null</c>.</param>
        public static IHintProxy? Get(Control? control)
        {
            if (control is null)
                return null;

            // Lock-free snapshot read (round-17 F17-PERF-02): the volatile snapshot is
            // republished on every registration change, and user callbacks still never
            // run under the registry lock.
            foreach (var builder in _snapshot)
            {
                if (builder.CanBuild(control))
                    return builder.Build(control);
            }

            return null;
        }

        internal static bool IsEmpty(Control? control)
        {
            if (control is null)
                return true;

            return control switch
            {
                TextBox textBox => string.IsNullOrEmpty(textBox.Text),
                PasswordBox passwordBox => string.IsNullOrEmpty(passwordBox.Password),
                ComboBox comboBox => comboBox.IsEditable
                    ? string.IsNullOrEmpty(comboBox.Text)
                    : comboBox.SelectedItem is null && string.IsNullOrEmpty(comboBox.Text),
                _ => CheckEmptyWithTransientProxy(control)
            };
        }

        internal static bool IsFocused(Control? control) => control switch
        {
            null => false,
            ComboBox comboBox => comboBox.IsKeyboardFocusWithin || comboBox.IsDropDownOpen,
            _ => control.IsKeyboardFocusWithin
        };

        private static bool CheckEmptyWithTransientProxy(Control control)
        {
            using var proxy = Get(control);
            return proxy?.IsEmpty() ?? true;
        }
    }
}