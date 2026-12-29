using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-21 slice 21-A facts: the held-key repeat sweep (F21-CMP-01/02), the
/// Tag Invoke peer (F21-CMP-03), DrawerHost focus-in revalidation (F21-CMP-09),
/// and the unload/generation windows in DialogHost, TreeViewAssist,
/// SideNavigation and Actionbar (F21-ARCH-01/02/03/06/07).
/// </summary>
public class Slice21InputFocusTests
{
    private static KeyEventArgs KeyArg(UIElement source, RoutedEvent routedEvent, Key key, bool repeat)
    {
        var args = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(source), 0, key)
        {
            RoutedEvent = routedEvent,
        };
        if (repeat)
        {
            var field = typeof(KeyEventArgs).GetField("_isRepeat", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(field);
            field!.SetValue(args, true);
        }

        return args;
    }

    [Fact]
    public void PopupBox_repeated_F4_does_not_toggle()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var popup = new PopupBox { Content = "Body" };
            var window = new Window { Content = popup, Width = 400, Height = 300 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => popup.IsLoaded, "the popup box is loaded");

                popup.RaiseEvent(KeyArg(popup, UIElement.PreviewKeyDownEvent, Key.F4, repeat: false));
                Assert.True(popup.IsPopupOpen);

                popup.RaiseEvent(KeyArg(popup, UIElement.PreviewKeyDownEvent, Key.F4, repeat: true));
                Assert.True(popup.IsPopupOpen);

                popup.RaiseEvent(KeyArg(popup, UIElement.PreviewKeyDownEvent, Key.F4, repeat: false));
                Assert.False(popup.IsPopupOpen);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Tag_repeated_Delete_does_not_reclose()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var tag = new Tag { Content = "X", ShowCloseButton = true };
            var window = new Window { Content = tag, Width = 400, Height = 200 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => tag.IsLoaded, "the tag is loaded");
                var closing = 0;
                tag.Closing += (_, _) => closing++;

                // Invoke the protected override directly: the routed-event route
                // depends on keyboard focus state, which is not what the repeat
                // guard is about.
                var onKeyDown = typeof(Tag).GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(onKeyDown);
                void RaiseDelete(bool repeat)
                    => onKeyDown!.Invoke(tag, new object[] { KeyArg(tag, UIElement.KeyDownEvent, Key.Delete, repeat) });

                RaiseDelete(repeat: false);
                Assert.Equal(1, closing);

                tag.Visibility = Visibility.Visible;
                RaiseDelete(repeat: true);
                Assert.Equal(1, closing);

                RaiseDelete(repeat: false);
                Assert.Equal(2, closing);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TagAutomationPeer_Invoke_pattern_is_gated()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var tag = new Tag { Content = "A", IsCheckable = true };
            var window = new Window { Content = tag, Width = 400, Height = 200 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => tag.IsLoaded, "the tag is loaded");
                var peer = new TagAutomationPeer(tag);
                Assert.Same(peer, peer.GetPattern(PatternInterface.Invoke));

                var clicks = 0;
                tag.Click += (_, _) => clicks++;
                peer.Invoke();
                Assert.Equal(1, clicks);

                tag.IsEnabled = false;
                Assert.Throws<ElementNotEnabledException>(() => peer.Invoke());
                Assert.Equal(1, clicks);

                tag.IsEnabled = true;
                tag.IsCheckable = false;
                Assert.Null(peer.GetPattern(PatternInterface.Invoke));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void DrawerHost_repeated_Escape_closes_one_drawer_per_press()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var host = new DrawerHost
            {
                Content = new Button { Content = "Open" },
                LeftDrawerOpenMode = DrawerHostOpenMode.Modal,
                LeftDrawerContent = new Border { Width = 200, Height = 200 },
            };
            var window = new Window { Content = host, Width = 800, Height = 600 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => host.IsLoaded, "the drawer host is loaded");

                host.IsLeftDrawerOpen = true;
                StaRunner.PumpUntil(() => host.IsAnyModalDrawerOpen, "the modal drawer opens");
                host.RaiseEvent(KeyArg(host, UIElement.KeyDownEvent, Key.Escape, repeat: false));
                StaRunner.PumpUntil(() => !host.IsAnyModalDrawerOpen, "the first press closes the drawer");

                host.IsLeftDrawerOpen = true;
                StaRunner.PumpUntil(() => host.IsAnyModalDrawerOpen, "the modal drawer reopens");
                host.RaiseEvent(KeyArg(host, UIElement.KeyDownEvent, Key.Escape, repeat: true));
                StaRunner.PumpBackgroundPasses(3);
                Assert.True(host.IsLeftDrawerOpen);

                host.RaiseEvent(KeyArg(host, UIElement.KeyDownEvent, Key.Escape, repeat: false));
                StaRunner.PumpUntil(() => !host.IsAnyModalDrawerOpen, "the next real press closes the drawer");
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void DrawerHost_focus_in_falls_back_when_drawer_root_is_disabled()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var opener = new Button { Content = "Open" };
            var host = new DrawerHost
            {
                Content = opener,
                LeftDrawerOpenMode = DrawerHostOpenMode.Modal,
                LeftDrawerContent = new Border { Width = 200, Height = 200 },
            };
            var window = new Window { Content = host, Width = 800, Height = 600 };
            window.Show();
            window.Activate();
            try
            {
                StaRunner.PumpUntil(() => host.IsLoaded && opener.IsLoaded, "the drawer host is loaded");

                // The drawer root template part is the element the focus-in entry
                // paths target; disabling it (a view-model disabling the drawer
                // surface as it opens) must fall back to the host, not strand
                // keyboard focus on the opener behind the modal drawer.
                var rootField = typeof(DrawerHost).GetField("_leftDrawerElement", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(rootField);
                StaRunner.PumpUntil(() => rootField!.GetValue(host) is FrameworkElement, "the drawer template part is realized");
                var drawerRoot = (FrameworkElement)rootField!.GetValue(host)!;
                drawerRoot.IsEnabled = false;

                opener.Focus();
                Assert.Same(opener, Keyboard.FocusedElement);

                host.IsLeftDrawerOpen = true;
                StaRunner.PumpUntil(() => host.IsAnyModalDrawerOpen, "the modal drawer opens");
                StaRunner.PumpUntil(
                    () => ReferenceEquals(Keyboard.FocusedElement, host),
                    "focus falls back to the drawer host instead of the disabled drawer root");
                Assert.Same(host, Keyboard.FocusedElement);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void DialogHost_repeated_Escape_fires_closing_once_when_vetoed()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var host = new DialogHost { DialogContent = "Body" };
            var panel = new StackPanel { Children = { host } };
            var window = new Window { Content = panel, Width = 800, Height = 600 };
            window.Show();
            var veto = true;
            var closing = 0;
            host.DialogClosing += (_, e) =>
            {
                closing++;
                if (veto)
                {
                    e.Cancel();
                }
            };
            try
            {
                StaRunner.PumpUntil(() => host.IsLoaded, "the dialog host is loaded");
                host.IsOpen = true;
                StaRunner.PumpUntil(() => host.IsOpen && host.CurrentSession is not null, "the dialog opens");

                host.RaiseEvent(KeyArg(host, UIElement.KeyDownEvent, Key.Escape, repeat: false));
                Assert.Equal(1, closing);
                Assert.True(host.IsOpen);

                host.RaiseEvent(KeyArg(host, UIElement.KeyDownEvent, Key.Escape, repeat: true));
                Assert.Equal(1, closing);

                host.RaiseEvent(KeyArg(host, UIElement.KeyDownEvent, Key.Escape, repeat: false));
                Assert.Equal(2, closing);

                veto = false;
                host.IsOpen = false;
                StaRunner.PumpUntil(() => !host.IsOpen, "the dialog closes once the veto lifts");
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void CrystalDialogBase_repeated_Escape_fires_closing_once_when_vetoed()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var dialog = new CrystalDialog { ShowCloseButton = true, ShowCancelButton = true };
            var veto = true;
            var closing = 0;
            dialog.Closing += (_, e) =>
            {
                closing++;
                if (veto)
                {
                    e.Cancel = true;
                }
            };
            dialog.Show();
            try
            {
                dialog.RaiseEvent(KeyArg(dialog, UIElement.PreviewKeyDownEvent, Key.Escape, repeat: false));
                Assert.Equal(1, closing);
                Assert.True(dialog.IsVisible);

                dialog.RaiseEvent(KeyArg(dialog, UIElement.PreviewKeyDownEvent, Key.Escape, repeat: true));
                Assert.Equal(1, closing);

                dialog.RaiseEvent(KeyArg(dialog, UIElement.PreviewKeyDownEvent, Key.Escape, repeat: false));
                Assert.Equal(2, closing);
            }
            finally
            {
                veto = false;
                dialog.Close();
            }
        });
    }

    [Fact]
    public void SideNavigation_selection_skipped_when_unloaded_during_WillSelect()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var first = new NavigationItem { Label = "First", IsSelected = true };
            var second = new NavigationItem { Label = "Second" };
            var items = new ObservableCollection<NavigationItem> { first, second };
            var navigation = new SideNavigation { Items = items };
            var window = new Window { Content = navigation, Width = 400, Height = 300 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => navigation.IsLoaded, "the navigation is loaded");
                StaRunner.PumpUntil(() => ReferenceEquals(navigation.SelectedItem, first), "the first item is selected");

                var completion = new TaskCompletionSource<bool>();
                navigation.WillSelectNavigationItemCallbackAsync = (_, _) => completion.Task;

                // Drive the selection pump directly: setting SelectedItem goes
                // through the toggle funnel, whose click simulation needs the
                // realized template toggles; the pump itself is the unit under
                // test (its post-await unload revalidation is F21-ARCH-03).
                var pump = typeof(SideNavigation).GetMethod(
                    "SelectNavigationItemAsync",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(pump);
                var selectTask = (Task)pump!.Invoke(navigation, new object[] { second })!;

                window.Content = null;
                StaRunner.PumpBackgroundPasses(2);
                completion.SetResult(true);
                StaRunner.PumpUntil(() => selectTask.IsCompleted, "the selection pump finishes");

                Assert.Same(first, navigation.SelectedItem);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void DialogHost_async_show_canceled_on_permanent_unload()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var host = new DialogHost();
            var panel = new StackPanel { Children = { host } };
            var window = new Window { Content = panel, Width = 800, Height = 600 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => host.IsLoaded, "the dialog host is loaded");

                var showTask = host.ShowInternalAsync("content", null, null, null, CancellationToken.None);
                StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");

                window.Content = null;
                StaRunner.PumpUntil(() => showTask.IsCanceled, "the pending show is canceled after permanent unload");
                Assert.True(showTask.IsCanceled);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void DialogHost_reopen_in_closed_handler_keeps_focus_in_new_dialog()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var opener = new Button { Content = "Opener" };
            var host = new DialogHost();
            var panel = new StackPanel { Children = { opener, host } };
            var window = new Window { Content = panel, Width = 800, Height = 600 };
            window.Show();
            window.Activate();
            var secondButton = new Button { Content = "Second" };
            try
            {
                StaRunner.PumpUntil(() => opener.IsLoaded && host.IsLoaded, "the window content is loaded");
                opener.Focus();
                Assert.Same(opener, Keyboard.FocusedElement);

                host.DialogClosedCallback = (_, _) =>
                {
                    host.DialogContent = secondButton;
                    host.IsOpen = true;
                };

                host.DialogContent = new Button { Content = "First" };
                host.IsOpen = true;
                StaRunner.PumpUntil(() => host.IsOpen, "the first dialog opens");

                host.IsOpen = false;
                StaRunner.PumpUntil(
                    () => ReferenceEquals(Keyboard.FocusedElement, secondButton),
                    "focus lands in the reopened dialog, not back on the opener");
                Assert.Same(secondButton, Keyboard.FocusedElement);
            }
            finally
            {
                host.DialogClosedCallback = null;
                if (host.IsOpen)
                {
                    host.IsOpen = false;
                }

                window.Close();
            }
        });
    }

    private static int HookSourceCount(TreeView tree)
    {
        var field = typeof(TreeViewAssist).GetField("_pendingRetryHooks", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(field);
        var table = field!.GetValue(null)!;
        var tryGetValue = table.GetType().GetMethod("TryGetValue")!;
        var arguments = new object?[] { tree, null };
        var found = (bool)tryGetValue.Invoke(table, arguments)!;
        if (!found)
        {
            return 0;
        }

        var hook = arguments[1]!;
        var sources = (System.Collections.IList)hook.GetType().GetProperty("Sources")!.GetValue(hook)!;
        return sources.Count;
    }

    [Fact]
    public void TreeView_pending_selection_does_not_rehook_while_unloaded()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var items = new ObservableCollection<string>();
            var tree = new TreeView { ItemsSource = items };
            var window = new Window { Content = tree, Width = 400, Height = 300 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => tree.IsLoaded, "the tree is loaded");

                TreeViewAssist.SetSelectedItem(tree, "target");
                StaRunner.PumpBackgroundPasses(3);
                Assert.True(HookSourceCount(tree) >= 1, "the retry hook is armed while loaded");

                window.Content = null;
                StaRunner.PumpBackgroundPasses(2);
                Assert.Equal(0, HookSourceCount(tree));

                TreeViewAssist.SetSelectedItem(tree, "target2");
                Assert.Equal(0, HookSourceCount(tree));

                window.Content = tree;
                items.Add("target2");
                StaRunner.PumpUntil(
                    () => Equals(tree.SelectedItem, "target2"),
                    "the pending selection applies after the reload");
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Actionbar_deferred_status_update_generation_guarded_and_reset_on_unload()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var bar = new Actionbar();
            var window = new Window { Content = bar, Width = 600, Height = 200 };
            window.Show();

            bool StatusPending()
                => (bool)typeof(Actionbar).GetField("_statusUpdatePending", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(bar)!;

            try
            {
                StaRunner.PumpUntil(() => bar.IsLoaded, "the actionbar is loaded");
                bar.IsOpen = true;
                bar.SelectionCount = 1;
                StaRunner.PumpUntil(() => !string.IsNullOrEmpty(bar.FormattedSelectionText), "the selection text is formatted");

                var formatted = bar.FormattedSelectionText;
                Assert.False(string.IsNullOrEmpty(formatted));

                bar.SelectionCount = 0;
                Assert.True(StatusPending());

                // A visual-state change since queueing supersedes the deferred
                // clear (F21-ARCH-07): bump the animation version the way
                // ApplyOpenVisualState does, then let the queued lambda run.
                var versionField = typeof(Actionbar).GetField("_animationVersion", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(versionField);
                versionField!.SetValue(bar, (int)versionField.GetValue(bar)! + 1);

                StaRunner.PumpBackgroundPasses(3);
                Assert.False(StatusPending());
                Assert.Equal(formatted, bar.FormattedSelectionText);

                // Unload must not leave the flag latched either: after the window
                // teardown the deferred path is usable again.
                window.Close();
                StaRunner.PumpBackgroundPasses(2);
                Assert.False(StatusPending());
            }
            finally
            {
                if (window.IsVisible)
                {
                    window.Close();
                }
            }
        });
    }

    [Fact]
    public void Actionbar_deferred_status_tick_does_not_write_after_unload()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var bar = new Actionbar();
            var window = new Window { Content = bar, Width = 600, Height = 200 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(() => bar.IsLoaded, "the actionbar is loaded");
                bar.IsOpen = true;
                bar.SelectionCount = 1;
                StaRunner.PumpUntil(() => !string.IsNullOrEmpty(bar.FormattedSelectionText), "the selection text is formatted");
                var formatted = bar.FormattedSelectionText;
                Assert.False(string.IsNullOrEmpty(formatted));

                bar.SelectionCount = 0; // queues the DataBind-deferred clear
                // Round-22 F22-ARCH-08: drive the unload handler synchronously
                // (queue-vs-unload dispatcher ordering is not the contract under
                // test; the version bump in OnUnloaded is).
                var versionField = typeof(Actionbar).GetField("_animationVersion", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(versionField);
                var versionBefore = (int)versionField!.GetValue(bar)!;
                bar.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
                Assert.Equal(versionBefore + 1, (int)versionField.GetValue(bar)!);
                StaRunner.PumpBackgroundPasses(3);

                // Round-22 F22-ARCH-08: the queued tick exits on its version check
                // (OnUnloaded bumps the version) instead of clearing status detached.
                Assert.Equal(formatted, bar.FormattedSelectionText);
            }
            finally
            {
                if (window.IsVisible)
                {
                    window.Close();
                }
            }
        });
    }
}
