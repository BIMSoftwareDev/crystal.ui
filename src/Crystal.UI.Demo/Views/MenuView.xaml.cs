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
            // Ctrl+D, F2) stay display text: a binding there belongs to the owning
            // surface, not to this showcase page. Round-23 F23-UXW-05: Del is bound
            // below like the Ctrl shortcuts, and Alt+F4 is deliberately not shown on
            // Exit: it is the OS-owned window-close gesture, not a binding of this
            // page, so advertising it as one would be untrue.
            void Bind(Key key, string header) => InputBindings.Add(new KeyBinding(
                new DelegateCommand(() => EchoMenuAction(header)), key, ModifierKeys.Control));

            Bind(Key.N, "New project");
            Bind(Key.O, "Open\u2026");
            Bind(Key.S, "Save");
            Bind(Key.C, "Copy");
            Bind(Key.Z, "Cancel");
            Bind(Key.K, "Hotkeys");
            Bind(Key.OemComma, "Profile settings");

            // Round-23 F23-UXW-05: Del is the Edit menu's advertised gesture; bind it
            // to the same echo its click uses.
            InputBindings.Add(new KeyBinding(
                new DelegateCommand(() => EchoMenuAction("Delete the selected")), Key.Delete, ModifierKeys.None));

            // Round-21 F21-UXW-05: Ctrl+B toggles the checkable Side panel item and
            // Shift+Q is the advertised Sign out gesture. Cut/Paste have no menu items
            // and Retry is disabled, so none of them carries a binding any more.
            InputBindings.Add(new KeyBinding(
                new DelegateCommand(ToggleSidePanel), Key.B, ModifierKeys.Control));
            // Shift+Q cannot be a KeyBinding (KeyGesture rejects Shift+letter), so it
            // is matched in the key-down handler below instead.
            PreviewKeyDown += OnPreviewKeyDown;
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Q && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                EchoMenuAction("Sign out");
                e.Handled = true;
            }
        }

        private void ToggleSidePanel()
        {
            SidePanelMenuItem.IsChecked = !SidePanelMenuItem.IsChecked;
            EchoMenuAction("Side panel");
        }

        private void EchoMenuAction(string header)
            => MenuStatusText.Text = $"Menu action: {header} (demo echo \u2014 nothing is executed).";

        private void OnMenuItemClick(object sender, RoutedEventArgs e)
            => EchoMenuAction((sender as MenuItem)?.Header?.ToString() ?? "Menu item");
    }
}