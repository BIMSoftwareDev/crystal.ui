using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public static partial class HintProxyFabric
    {
        private sealed class HintProxyBuilder(Func<Control, bool> canBuild, Func<Control, IHintProxy> build)
        {
            private readonly Func<Control, bool> _canBuild = canBuild ?? throw new ArgumentNullException(nameof(canBuild));
            private readonly Func<Control, IHintProxy> _build = build ?? throw new ArgumentNullException(nameof(build));

            public bool CanBuild(Control control) => _canBuild(control);

            public IHintProxy Build(Control control) => _build(control);
        }

        private static readonly object _syncRoot = new();
        private static readonly List<HintProxyBuilder> _builders = [];

        static HintProxyFabric()
        {
            _builders.Add(new HintProxyBuilder(static c => c is ComboBox, static c => new ComboBoxHintProxy((ComboBox)c)));
            _builders.Add(new HintProxyBuilder(static c => c is TextBox, static c => new TextBoxHintProxy((TextBox)c)));
            _builders.Add(new HintProxyBuilder(static c => c is PasswordBox, static c => new PasswordBoxHintProxy((PasswordBox)c)));
        }

        public static void RegisterBuilder(Func<Control, bool> canBuild, Func<Control, IHintProxy> build)
        {
            var builder = new HintProxyBuilder(canBuild, build);
            lock (_syncRoot)
            {
                _builders.Insert(0, builder);
            }
        }

        public static IHintProxy? Get(Control? control)
        {
            if (control is null)
                return null;

            lock (_syncRoot)
            {
                for (var i = 0; i < _builders.Count; i++)
                {
                    var builder = _builders[i];
                    if (builder.CanBuild(control))
                        return builder.Build(control);
                }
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