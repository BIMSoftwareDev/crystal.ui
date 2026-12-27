using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Windows;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-15 close-semantics facts (F15-CMP-03/04/05/07/08/10/11/12/13): "closed" means
/// closed on every entry point — refusing commands veto before Closing, vetoed closes
/// publish no result, DialogClosing handlers observe a live session, and superseded
/// banner callbacks complete exactly once.
/// </summary>
public class CloseSemanticsSlice15Tests
{
    private sealed class StubCommand : ICommand
    {
        private readonly bool _canExecute;
        private readonly Action<object?>? _execute;

        public StubCommand(bool canExecute, Action<object?>? execute = null)
        {
            _canExecute = canExecute;
            _execute = execute;
        }

        public int ExecuteCount { get; private set; }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => _canExecute;

        public void Execute(object? parameter)
        {
            ExecuteCount++;
            _execute?.Invoke(parameter);
        }
    }

    private static void Pump()
    {
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, () => { });
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, () => { });
    }

    private static void PumpUntil(Func<bool> condition, string because)
    {
        var frame = new DispatcherFrame();
        for (var i = 0; i < 250 && !condition(); i++)
        {
            Dispatcher.CurrentDispatcher.BeginInvoke(
                DispatcherPriority.Background,
                () => frame.Continue = false);
            Dispatcher.PushFrame(frame);
            frame.Continue = true;
        }

        Assert.True(condition(), because);
    }

    private static DialogHost RealizeDialogHost(DialogHost host)
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var border = new Border { Width = 800, Height = 600, Child = host };
        border.Measure(new Size(800, 600));
        border.Arrange(new Rect(0, 0, 800, 600));
        host.ApplyTemplate();
        if (host.Template is null)
        {
            host.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.DialogHost");
            host.ApplyTemplate();
        }

        border.UpdateLayout();
        return host;
    }

    // ---------- F15-CMP-05: TabAssist ----------

    private static (Window Window, TabControl Tabs, TabItem First, TabItem Second) RealizeTabs()
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var first = new TabItem { Header = "First", Content = new Border() };
        var second = new TabItem { Header = "Second", Content = new Border() };
        var tabs = new TabControl();
        tabs.Items.Add(first);
        tabs.Items.Add(second);
        TabItemAssist.SetIsClosable(first, true);
        TabItemAssist.SetIsClosable(second, true);
        var window = new Window { Content = tabs, Width = 700, Height = 450 };
        window.Show();
        window.Activate();
        tabs.UpdateLayout();
        PumpUntil(() => first.IsLoaded && second.IsLoaded, "tabs are realized");
        return (window, tabs, first, second);
    }

    [Fact]
    public void TabAssist_auto_remove_actually_removes_and_raises_Closed_once()
    {
        StaRunner.Run(() =>
        {
            var (window, tabs, first, _) = RealizeTabs();
            try
            {
                TabAssist.SetAutoRemoveOnClose(tabs, true);
                var closed = 0;
                tabs.AddHandler(TabAssist.TabItemClosedEvent, new RoutedEventHandler((_, _) => closed++));

                Assert.True(TabAssist.RequestCloseTab(first));
                Assert.Equal(1, closed);
                Assert.False(tabs.Items.Contains(first));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TabAssist_close_without_removal_returns_false_and_raises_no_Closed()
    {
        StaRunner.Run(() =>
        {
            var (window, tabs, first, _) = RealizeTabs();
            try
            {
                // No command and AutoRemoveOnClose explicitly off: nothing closes the tab
                // (the attached property defaults to true). 
                TabAssist.SetAutoRemoveOnClose(tabs, false);
                var closed = 0;
                tabs.AddHandler(TabAssist.TabItemClosedEvent, new RoutedEventHandler((_, _) => closed++));

                Assert.False(TabAssist.RequestCloseTab(first));
                Assert.Equal(0, closed);
                Assert.True(tabs.Items.Contains(first));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TabAssist_refusing_command_prevents_the_Closing_event()
    {
        StaRunner.Run(() =>
        {
            var (window, tabs, first, _) = RealizeTabs();
            try
            {
                var stub = new StubCommand(false);
                TabItemAssist.SetCloseCommand(first, stub);
                var closing = 0;
                tabs.AddHandler(TabAssist.TabItemClosingEvent, new RoutedEventHandler((_, _) => closing++));

                Assert.False(TabAssist.RequestCloseTab(first));
                Assert.Equal(0, closing);
                Assert.Equal(0, stub.ExecuteCount);
                Assert.True(tabs.Items.Contains(first));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TabAssist_command_that_removes_the_tab_counts_as_closed()
    {
        StaRunner.Run(() =>
        {
            var (window, tabs, first, _) = RealizeTabs();
            try
            {
                var stub = new StubCommand(true, _ => tabs.Items.Remove(first));
                TabItemAssist.SetCloseCommand(first, stub);
                var closed = 0;
                tabs.AddHandler(TabAssist.TabItemClosedEvent, new RoutedEventHandler((_, _) => closed++));

                Assert.True(TabAssist.RequestCloseTab(first));
                Assert.Equal(1, stub.ExecuteCount);
                Assert.Equal(1, closed);
            }
            finally
            {
                window.Close();
            }
        });
    }

    // ---------- F15-CMP-07: Tag ----------

    [Fact]
    public void Tag_noop_close_raises_no_Closed()
    {
        StaRunner.Run(() =>
        {
            var tag = new Tag();
            var closing = 0;
            var closed = 0;
            tag.Closing += (_, _) => closing++;
            tag.Closed += (_, _) => closed++;

            tag.Close();

            // Closing is the request/veto point and fires; Closed means the close
            // took effect, so a no-op close (no command, no collapse) raises no Closed.
            Assert.Equal(1, closing);
            Assert.Equal(0, closed);
            Assert.Equal(Visibility.Visible, tag.Visibility);
        });
    }

    [Fact]
    public void Tag_collapsing_close_raises_Closed_once()
    {
        StaRunner.Run(() =>
        {
            var tag = new Tag { AutoCollapseOnClose = true };
            var closed = 0;
            tag.Closed += (_, _) => closed++;

            tag.Close();

            Assert.Equal(Visibility.Collapsed, tag.Visibility);
            Assert.Equal(1, closed);
        });
    }

    [Fact]
    public void Tag_refusing_command_suppresses_Closing_and_Closed()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(false);
            var tag = new Tag { CloseButtonCommand = stub, AutoCollapseOnClose = true };
            var closing = 0;
            var closed = 0;
            tag.Closing += (_, _) => closing++;
            tag.Closed += (_, _) => closed++;

            tag.Close();

            Assert.Equal(0, closing);
            Assert.Equal(0, closed);
            Assert.Equal(0, stub.ExecuteCount);
            Assert.Equal(Visibility.Visible, tag.Visibility);
        });
    }

    // ---------- F15-CMP-08: Banner ----------

    [Fact]
    public void Banner_refusing_close_command_keeps_it_open_and_silent()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(false);
            var banner = new Banner { IsOpen = true, CloseCommand = stub };
            var closing = 0;
            var closed = 0;
            banner.Closing += (_, _) => closing++;
            banner.Closed += (_, _) => closed++;

            banner.Close();

            Assert.True(banner.IsOpen);
            Assert.Equal(0, closing);
            Assert.Equal(0, closed);
            Assert.Equal(0, stub.ExecuteCount);
        });
    }

    [Fact]
    public void Banner_dp_driven_close_honors_the_Closing_veto()
    {
        StaRunner.Run(() =>
        {
            var banner = new Banner { IsOpen = true };
            var veto = true;
            var closed = 0;
            banner.Closing += (_, args) =>
            {
                if (veto)
                    args.Cancel = true;
            };
            banner.Closed += (_, _) => closed++;

            banner.IsOpen = false;
            Assert.True(banner.IsOpen);
            Assert.Equal(0, closed);

            veto = false;
            banner.IsOpen = false;
            Assert.False(banner.IsOpen);
            Assert.Equal(1, closed);
        });
    }

    // ---------- F15-CMP-12: Snackbar ----------

    [Fact]
    public void Snackbar_close_command_executes_the_button_command_and_still_closes()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true);
            var snackbar = new Snackbar { CloseButtonCommand = stub, IsActive = true };

            ((RoutedCommand)Snackbar.CloseCommand).Execute(null, snackbar);

            Assert.Equal(1, stub.ExecuteCount);
            Assert.False(snackbar.IsActive);
        });
    }

    [Fact]
    public void Snackbar_refusing_button_command_keeps_the_snackbar_shown()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(false);
            var snackbar = new Snackbar { CloseButtonCommand = stub, IsActive = true };

            ((RoutedCommand)Snackbar.CloseCommand).Execute(null, snackbar);

            Assert.Equal(0, stub.ExecuteCount);
            Assert.True(snackbar.IsActive);
        });
    }

    // ---------- F15-CMP-03: DialogHostControlBase ----------

    private static void InvokeAccept(DialogHostControlBase control)
    {
        var method = typeof(DialogHostControlBase).GetMethod(
            "AcceptButtonClick",
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(method);
        method!.Invoke(control, new object[] { control, new RoutedEventArgs() });
    }

    [Fact]
    public void DialogHostControl_refusing_accept_command_keeps_the_dialog_open()
    {
        StaRunner.Run(() =>
        {
            var host = RealizeDialogHost(new DialogHost());
            var stub = new StubCommand(false);
            var control = new DialogHostControl { AcceptCommand = stub };
            var showTask = host.ShowInternalAsync(control, null, null, null, CancellationToken.None);
            try
            {
                PumpUntil(() => host.IsOpen, "the dialog opens");

                InvokeAccept(control);
                Pump();

                Assert.True(host.IsOpen);
                Assert.False(showTask.IsCompleted);
                Assert.Equal(0, stub.ExecuteCount);
            }
            finally
            {
                if (host.IsOpen)
                    host.CurrentSession!.Close();
            }
        });
    }

    [Fact]
    public void DialogHostControl_executing_accept_command_closes_with_true()
    {
        StaRunner.Run(() =>
        {
            var host = RealizeDialogHost(new DialogHost());
            var stub = new StubCommand(true);
            var control = new DialogHostControl { AcceptCommand = stub };
            var showTask = host.ShowInternalAsync(control, null, null, null, CancellationToken.None);

            PumpUntil(() => host.IsOpen, "the dialog opens");
            InvokeAccept(control);
            PumpUntil(() => showTask.IsCompleted, "the show completes after the accepted close");

            Assert.Equal(1, stub.ExecuteCount);
            Assert.Equal(true, showTask.Result);
        });
    }

    // ---------- F15-CMP-04: CrystalDialogBase ----------

    [Fact]
    public void CrystalDialog_vetoed_close_publishes_no_stale_result()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var dialog = new CrystalDialog();
            try
            {
                dialog.Show();
                dialog.Activate();
                PumpUntil(() => dialog.IsLoaded && dialog.IsVisible, "the dialog is shown");

                var cancelNext = true;
                dialog.Closing += (_, args) =>
                {
                    if (cancelNext)
                    {
                        cancelNext = false;
                        args.Cancel = true;
                    }
                };

                var onAccept = typeof(CrystalDialogBase).GetMethod(
                    "OnAccept",
                    BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.NotNull(onAccept);

                onAccept!.Invoke(dialog, null);
                Pump();

                Assert.True(dialog.IsVisible);
                Assert.Equal(CrystalDialogResult.Canceled, dialog.Result);

                onAccept.Invoke(dialog, null);
                PumpUntil(() => !dialog.IsVisible, "the second accept closes the dialog");
                Assert.Equal(CrystalDialogResult.Accepted, dialog.Result);
            }
            finally
            {
                if (dialog.IsVisible)
                    dialog.Close();
            }
        });
    }

    // ---------- F15-CMP-10: DialogHost session during closing ----------

    [Fact]
    public void DialogClosing_handlers_observe_a_live_session_and_can_cooperate()
    {
        StaRunner.Run(() =>
        {
            var host = RealizeDialogHost(new DialogHost());
            bool? endedInHandler = null;
            var updateOk = false;
            var reentrantThrew = false;
            var showTask = host.ShowInternalAsync(
                "content",
                null,
                (_, _) =>
                {
                    var session = host.CurrentSession!;
                    endedInHandler = session.IsEnded;
                    try
                    {
                        session.UpdateContent("updated");
                        updateOk = true;
                    }
                    catch
                    {
                        // recorded by the asserts below
                    }

                    try
                    {
                        session.Close();
                    }
                    catch
                    {
                        reentrantThrew = true;
                    }
                },
                null,
                CancellationToken.None);

            PumpUntil(() => host.IsOpen, "the dialog opens");
            host.CurrentSession!.Close("done");
            PumpUntil(() => showTask.IsCompleted, "the show completes");

            Assert.False(endedInHandler);
            Assert.True(updateOk);
            Assert.False(reentrantThrew);
            Assert.Equal("done", showTask.Result);
        });
    }

    [Fact]
    public void DialogClosing_reentrant_IsOpen_false_does_not_defeat_the_veto()
    {
        StaRunner.Run(() =>
        {
            var host = RealizeDialogHost(new DialogHost());
            var veto = true;
            var showTask = host.ShowInternalAsync(
                "content",
                null,
                (_, args) =>
                {
                    if (!veto)
                        return;

                    host.IsOpen = false;
                    args.Cancel();
                },
                null,
                CancellationToken.None);
            try
            {
                PumpUntil(() => host.IsOpen, "the dialog opens");

                host.CurrentSession!.Close("first");
                Pump();

                Assert.True(host.IsOpen);
                Assert.False(showTask.IsCompleted);

                veto = false;
                host.CurrentSession!.Close("second");
                PumpUntil(() => showTask.IsCompleted, "the second close completes the show");

                Assert.Equal("second", showTask.Result);
            }
            finally
            {
                if (host.IsOpen)
                    host.CurrentSession!.Close();
            }
        });
    }

    /// <summary>Round-18 F18-CMP-07: a reentrant session.Close(other) during Closing
    /// dispatch wins as the dialog result (latest wins); the outer close parameter
    /// must not silently overwrite it.</summary>
    [Fact]
    public void DialogClosing_reentrant_session_close_result_wins_over_the_outer_close()
    {
        StaRunner.Run(() =>
        {
            var host = RealizeDialogHost(new DialogHost());
            var showTask = host.ShowInternalAsync(
                "content",
                null,
                (_, _) =>
                {
                    host.CurrentSession!.Close("inner");
                },
                null,
                CancellationToken.None);
            try
            {
                PumpUntil(() => host.IsOpen, "the dialog opens");

                host.CurrentSession!.Close("outer");
                PumpUntil(() => showTask.IsCompleted, "the show completes");

                Assert.Equal("inner", showTask.Result);
            }
            finally
            {
                if (host.IsOpen)
                    host.CurrentSession!.Close();
            }
        });
    }

    // ---------- F15-CMP-11: CrystalWindow banner callback ----------

    [Fact]
    public void CrystalWindow_banner_callback_completes_exactly_once_on_replace_and_on_dismiss()
    {
        StaRunner.Run(() =>
        {
            var window = new CrystalWindow();
            try
            {
                var first = 0;
                var second = 0;
                window.ShowBanner(options => options.OnClosed = () => first++);
                window.ShowBanner(options => options.OnClosed = () => second++);

                // Replacing the banner completes the previous callback instead of dropping it.
                Assert.Equal(1, first);
                Assert.Equal(0, second);

                window.CloseBanner();

                Assert.Equal(1, first);
                Assert.Equal(1, second);
            }
            finally
            {
                window.Close();
            }
        });
    }

    // ---------- F15-CMP-13: SideNavigation ----------

    private static SideNavigation RealizeNavigation(SideNavigation navigation)
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var host = new Border { Width = 900, Height = 600, Child = navigation };
        host.Measure(new Size(900, 600));
        host.Arrange(new Rect(0, 0, 900, 600));
        navigation.ApplyTemplate();
        if (navigation.Template is null)
        {
            navigation.SetResourceReference(FrameworkElement.StyleProperty, "Crystal." + navigation.GetType().Name);
            navigation.ApplyTemplate();
        }

        navigation.Items = navigation.Items.Cast<object>().ToArray();
        host.Measure(new Size(900, 600));
        host.Arrange(new Rect(0, 0, 900, 600));
        host.UpdateLayout();
        return navigation;
    }

    [Fact]
    public void SideNavigation_throwing_selected_handler_does_not_suppress_the_command()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = RealizeNavigation(new SideNavigation { Items = new[] { first, second } });
            var stub = new StubCommand(true);
            navigation.NavigationItemSelectedCommand = stub;
            navigation.NavigationItemSelected += (_, _) => throw new InvalidOperationException("handler-boom");

            navigation.SelectedItem = second;

            Assert.Equal(1, stub.ExecuteCount);
            Assert.Same(second, navigation.SelectedItem);
            Assert.True(second.IsSelected);
        });
    }

    [Fact]
    public void SideNavigation_throwing_selected_command_is_traced_not_thrown()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = RealizeNavigation(new SideNavigation { Items = new[] { first, second } });
            var stub = new StubCommand(true, _ => throw new InvalidOperationException("command-boom"));
            navigation.NavigationItemSelectedCommand = stub;
            var handlerCalls = 0;
            navigation.NavigationItemSelected += (_, _) => handlerCalls++;

            navigation.SelectedItem = second;

            Assert.Equal(1, handlerCalls);
            Assert.Equal(1, stub.ExecuteCount);
            Assert.Same(second, navigation.SelectedItem);
            Assert.True(second.IsSelected);
        });
    }
}
