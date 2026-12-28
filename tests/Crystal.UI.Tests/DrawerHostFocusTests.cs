using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-20 F20-CMP-04 / F20-A11Y-03: DrawerHost focus restore is revalidated at
/// dispatch time (the shared FocusRestoreHelper contract with DialogHost); an
/// opener disabled while the modal drawer was open falls back to the host instead
/// of stranding keyboard focus on the dead element.
/// </summary>
public class DrawerHostFocusTests
{
    [Fact]
    public void Restore_focus_falls_back_to_the_host_when_the_opener_was_disabled()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var button = new Button { Content = "Open" };
            var host = new DrawerHost
            {
                Content = button,
                LeftDrawerOpenMode = DrawerHostOpenMode.Modal,
                LeftDrawerContent = new Border { Width = 200, Height = 200 },
            };
            var window = new Window { Content = host, Width = 800, Height = 600 };
            window.Show();
            window.Activate();
            try
            {
                StaRunner.PumpUntil(() => button.IsLoaded && host.IsLoaded, "the window content is loaded");
                button.Focus();
                Assert.Same(button, Keyboard.FocusedElement);

                host.IsLeftDrawerOpen = true;
                StaRunner.PumpUntil(() => host.IsAnyModalDrawerOpen, "the modal drawer opens");

                // The opener dies while the drawer is open, before the restore dispatch.
                button.IsEnabled = false;
                host.IsLeftDrawerOpen = false;
                StaRunner.PumpUntil(() => !host.IsAnyModalDrawerOpen, "the modal drawer closes");
                StaRunner.PumpUntil(
                    () => ReferenceEquals(Keyboard.FocusedElement, host),
                    "focus falls back to the drawer host");
                Assert.Same(host, Keyboard.FocusedElement);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
