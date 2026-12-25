using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-15 DrawerHost facts (F15-CMP-01/02/09): Opened/Closed fire exactly once when a
/// transition completes (including the immediate, transitions-disabled path), throwing
/// handlers are fault-isolated like DialogHost's, and drawer commands ignore undefined
/// dock parameters instead of throwing out of the routed command.
/// </summary>
public class DrawerHostSlice15Tests
{
    private static DrawerHost Realize(DrawerHost host)
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var border = new Border { Width = 800, Height = 600, Child = host };
        border.Measure(new Size(800, 600));
        border.Arrange(new Rect(0, 0, 800, 600));
        host.ApplyTemplate();
        if (host.Template is null)
        {
            host.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.DrawerHost");
            host.ApplyTemplate();
        }

        border.UpdateLayout();
        return host;
    }

    [Fact]
    public void Opened_and_Closed_fire_once_per_completed_immediate_transition()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DrawerHost());
            var opened = 0;
            var closed = 0;
            host.DrawerOpened += (_, _) => opened++;
            host.DrawerClosed += (_, _) => closed++;

            // Not loaded, so ShouldUseTransitions() is false: the immediate path must
            // still complete the events exactly once (F15-CMP-01 regression: Closed
            // never fired here, Opened fired synchronously at transition start).
            host.OpenDrawer(Dock.Left);
            Assert.Equal(1, opened);
            Assert.Equal(0, closed);

            host.OpenDrawer(Dock.Left);
            Assert.Equal(1, opened);

            host.CloseDrawer(Dock.Left);
            Assert.Equal(1, closed);

            host.CloseDrawer(Dock.Left);
            Assert.Equal(1, closed);

            host.OpenDrawer(Dock.Left);
            host.CloseDrawer(Dock.Left);
            Assert.Equal(2, opened);
            Assert.Equal(2, closed);
        });
    }

    [Fact]
    public void Throwing_closing_handler_cannot_strand_the_aggregate_state()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DrawerHost());
            host.OpenDrawer(Dock.Left);
            Assert.True(host.IsAnyDrawerOpen);

            host.DrawerClosing += (_, _) => throw new InvalidOperationException("closing-boom");

            // Must not throw out of the DP callback, and aggregates must follow the
            // already-committed DP value (F15-CMP-02).
            host.CloseDrawer(Dock.Left);

            Assert.False(host.IsDrawerOpen(Dock.Left));
            Assert.False(host.IsAnyDrawerOpen);
            Assert.False(host.IsAnyModalDrawerOpen);
        });
    }

    [Fact]
    public void Throwing_opened_handler_is_isolated_and_state_stays_consistent()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DrawerHost());
            host.DrawerOpened += (_, _) => throw new InvalidOperationException("opened-boom");

            host.OpenDrawer(Dock.Left);

            Assert.True(host.IsDrawerOpen(Dock.Left));
            Assert.True(host.IsAnyDrawerOpen);
        });
    }

    [Fact]
    public void Vetoed_close_keeps_the_drawer_open_and_fires_no_Closed()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DrawerHost());
            var veto = true;
            var closed = 0;
            host.DrawerClosing += (_, args) =>
            {
                if (veto)
                    args.Cancel();
            };
            host.DrawerClosed += (_, _) => closed++;

            host.OpenDrawer(Dock.Left);
            host.CloseDrawer(Dock.Left);

            Assert.True(host.IsDrawerOpen(Dock.Left));
            Assert.Equal(0, closed);

            veto = false;
            host.CloseDrawer(Dock.Left);

            Assert.False(host.IsDrawerOpen(Dock.Left));
            Assert.Equal(1, closed);
        });
    }

    [Fact]
    public void Drawer_commands_ignore_undefined_dock_parameters_without_throwing()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DrawerHost());
            var open = (RoutedCommand)DrawerHost.OpenDrawerCommand;

            // Previously: "999" and (Dock)999 threw ArgumentOutOfRangeException out of
            // the routed command; "Left,Top" parsed to an unintended dock (F15-CMP-09).
            open.Execute("999", host);
            open.Execute("Left,Top", host);
            open.Execute((Dock)999, host);
            open.Execute("Banana", host);
            Assert.False(host.IsDrawerOpen(Dock.Left));
            Assert.False(host.IsDrawerOpen(Dock.Top));

            open.Execute("Left", host);
            Assert.True(host.IsDrawerOpen(Dock.Left));

            open.Execute(Dock.Left, host);
            Assert.True(host.IsDrawerOpen(Dock.Left));
        });
    }
}
