using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Prism.Commands;

namespace Crystal.UI.Demo.Views
{
    public partial class MenuView
    {
        public MenuView()
        {
            InitializeComponent();

            // Round-20 F20-UXW-04: the advertised Ctrl shortcuts are real bindings to
            // the same echo the clicks use. Context-menu-only gestures (Ctrl+Enter,
            // Ctrl+D, F2, Del) stay display text: a binding there belongs to the
            // owning surface, not to this showcase page.
            void Bind(Key key, string header) => InputBindings.Add(new KeyBinding(
                new DelegateCommand(() => EchoMenuAction(header)), key, ModifierKeys.Control));

            Bind(Key.N, "New project");
            Bind(Key.O, "Open\u2026");
            Bind(Key.S, "Save");
            Bind(Key.C, "Copy");
            Bind(Key.X, "Cut");
            Bind(Key.V, "Paste");
            Bind(Key.Z, "Cancel");
            Bind(Key.Y, "Retry");
            Bind(Key.B, "Bold");
            Bind(Key.K, "Hotkeys");
            Bind(Key.OemComma, "Profile settings");
        }

        private void EchoMenuAction(string header)
            => MenuStatusText.Text = $"Menu action: {header} (demo echo \u2014 nothing is executed).";

        private void OnMenuItemClick(object sender, RoutedEventArgs e)
            => EchoMenuAction((sender as MenuItem)?.Header?.ToString() ?? "Menu item");
    }
}