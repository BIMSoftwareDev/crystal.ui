using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Localization;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-16 slice 16-A facts: close-path fault isolation on Tag/Banner/TabAssist/
/// DialogHostControlBase/Snackbar (F16-CMP-01), CrystalWindow banner callback
/// completion under throwing configure/callbacks (F16-CMP-02), the PopupBox DP
/// no-part gate (F16-CMP-03) and peer-name forwarding (F16-A11Y-03), the owed
/// realized DialogHost refocus fact (F16-CMP-04), TreeView frontier restoration
/// (F16-CMP-05), SideNavigation setter fault isolation (F16-CMP-06), the spinning
/// PackIcon static-event detach (F16-ARCH-01) and the binding-preserving Snackbar
/// announcement cycle (F16-A11Y-02).
/// </summary>
public class Slice16ComponentTests
{
    // Round-17 F17-CMP-03: exposes the protected click path for the fault-isolation facts.
    private sealed class ClickExposedTag : Tag
    {
        public void PerformClick() => OnClick();
    }

    // Round-18 F18-CMP-04: exposes the protected raise methods for the isolation fact.
    private sealed class RaiseExposedSnackbarMessage : SnackbarMessage
    {
        public void RaiseAction() => OnActionClick();

        public void RaiseClose() => OnCloseClick();
    }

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

    private sealed class ThrowingCanExecuteCommand : ICommand
    {
        public int ExecuteCount { get; private set; }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => throw new InvalidOperationException("canexecute");

        public void Execute(object? parameter) => ExecuteCount++;
    }

    private sealed class ThrowingNavigationItem : FirstLevelNavigationItem
    {
        public bool ThrowOnSet { get; set; }

        public override bool IsSelected
        {
            get => base.IsSelected;
            set
            {
                if (ThrowOnSet)
                    throw new InvalidOperationException("setter-boom");

                base.IsSelected = value;
            }
        }
    }

    private sealed class Node
    {
        public Node(string name, params Node[] children)
        {
            Name = name;
            Children = children;
        }

        public string Name { get; }

        public Node[] Children { get; }

        public override string ToString() => Name;
    }

    private sealed class BindingSource : INotifyPropertyChanged
    {
        private string _title = "Bound title";

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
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

    /// <summary>Round-18 F18-CMP-05: assigning a good template after a partless one must
    /// not classify the awaiting-apply window as known-missing: a deferred open is not
    /// reverted and Expand() does not throw while the new template is not yet applied.</summary>
    [Fact]
    public void PopupBox_template_swap_window_defers_the_open_until_apply()
    {
        StaRunner.Run(() =>
        {
            var box = RealizePopupBox(new PopupBox());
            var goodTemplate = box.Template;
            Assert.NotNull(goodTemplate);

            box.Template = new ControlTemplate(typeof(PopupBox));
            box.ApplyTemplate();
            Assert.Null(box.Template!.FindName(PopupBox.PopupPartName, box));

            box.Template = goodTemplate;
            box.IsPopupOpen = true;
            Assert.True(box.IsPopupOpen, "the deferred open must not be reverted in the template-swap window");

            var peer = new PopupBoxAutomationPeer(box);
            Assert.Null(Record.Exception(() => peer.Expand()));

            box.ApplyTemplate();
            Assert.NotNull(box.Template!.FindName(PopupBox.PopupPartName, box));
            Assert.True(box.IsPopupOpen);
        });
    }

    private static PopupBox RealizePopupBox(PopupBox box)
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var host = new Border { Width = 400, Height = 300, Child = box };
        host.Measure(new Size(400, 300));
        host.Arrange(new Rect(0, 0, 400, 300));
        box.ApplyTemplate();
        if (box.Template is null)
        {
            box.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.PopupBox");
            box.ApplyTemplate();
        }

        host.UpdateLayout();
        StaRunner.PumpBackgroundPasses(2);
        return box;
    }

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
        StaRunner.PumpUntil(() => first.IsLoaded && second.IsLoaded, "tabs are realized");
        return (window, tabs, first, second);
    }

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

    private static void InvokeDialogControlMethod(DialogHostControlBase control, string methodName)
    {
        var method = typeof(DialogHostControlBase).GetMethod(
            methodName,
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(method);
        method!.Invoke(control, new object[] { control, new RoutedEventArgs() });
    }

    private static bool IsInside(UIElement? element, DependencyObject root)
    {
        for (var current = element; current is not null; current = VisualTreeHelper.GetParent(current) as UIElement)
        {
            if (ReferenceEquals(current, root))
                return true;
        }

        return false;
    }

    // ---------- F16-CMP-01: Tag ----------

    [Fact]
    public void Tag_throwing_Closing_handler_is_traced_and_close_still_collapses()
    {
        StaRunner.Run(() =>
        {
            var tag = new Tag { AutoCollapseOnClose = true };
            var closed = 0;
            tag.Closing += (_, _) => throw new InvalidOperationException("closing-boom");
            tag.Closed += (_, _) => closed++;

            var ex = Record.Exception(() => tag.Close());

            Assert.Null(ex);
            Assert.Equal(Visibility.Collapsed, tag.Visibility);
            Assert.Equal(1, closed);
        });
    }

    [Fact]
    public void Tag_throwing_close_command_is_traced_and_counts_as_not_executed()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true, _ => throw new InvalidOperationException("command-boom"));
            var tag = new Tag { AutoCollapseOnClose = false, CloseButtonCommand = stub };
            var closed = 0;
            tag.Closed += (_, _) => closed++;

            var ex = Record.Exception(() => tag.Close());

            Assert.Null(ex);
            Assert.Equal(1, stub.ExecuteCount);
            Assert.Equal(0, closed);
            Assert.NotEqual(Visibility.Collapsed, tag.Visibility);
        });
    }

    // ---------- F16-CMP-01: Banner ----------

    [Fact]
    public void Banner_throwing_Closing_handler_is_traced_and_close_completes()
    {
        StaRunner.Run(() =>
        {
            var banner = new Banner { IsOpen = true };
            var closed = 0;
            banner.Closing += (_, _) => throw new InvalidOperationException("closing-boom");
            banner.Closed += (_, _) => closed++;

            var ex = Record.Exception(() => banner.Close());

            Assert.Null(ex);
            Assert.False(banner.IsOpen);
            Assert.Equal(1, closed);
        });
    }

    [Fact]
    public void Banner_throwing_close_command_is_traced_and_close_still_completes()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true, _ => throw new InvalidOperationException("command-boom"));
            var banner = new Banner { IsOpen = true, CloseCommand = stub };

            var ex = Record.Exception(() => banner.Close());

            Assert.Null(ex);
            Assert.Equal(1, stub.ExecuteCount);
            Assert.False(banner.IsOpen);
        });
    }

    /// <summary>Round-18 F18-CMP-08: a DP-driven close executes CloseCommand exactly
    /// once (after the Closing veto, before Closed raises).</summary>
    [Fact]
    public void Banner_dp_driven_close_executes_the_close_command_once()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true);
            var banner = new Banner { IsOpen = true, CloseCommand = stub };
            var closed = 0;
            var executionsAtClosed = -1;
            banner.Closed += (_, _) =>
            {
                closed++;
                executionsAtClosed = stub.ExecuteCount;
            };

            banner.IsOpen = false;

            Assert.False(banner.IsOpen);
            Assert.Equal(1, stub.ExecuteCount);
            Assert.Equal(1, closed);
            Assert.Equal(1, executionsAtClosed);
        });
    }

    /// <summary>Round-18 F18-CMP-08: Close() still executes the command exactly once
    /// (the DP path must not double-execute under the _closingViaClose guard).</summary>
    [Fact]
    public void Banner_close_still_executes_the_close_command_exactly_once()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true);
            var banner = new Banner { IsOpen = true, CloseCommand = stub };

            banner.Close();

            Assert.False(banner.IsOpen);
            Assert.Equal(1, stub.ExecuteCount);
        });
    }

    /// <summary>Round-18 F18-CMP-08: on the DP path CanExecute gates the execution, not
    /// the close: a cannot-execute command is not run, the banner still closes.</summary>
    [Fact]
    public void Banner_dp_driven_close_skips_a_command_that_cannot_execute()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(false);
            var banner = new Banner { IsOpen = true, CloseCommand = stub };

            banner.IsOpen = false;

            Assert.False(banner.IsOpen);
            Assert.Equal(0, stub.ExecuteCount);
        });
    }

    [Fact]
    public void Banner_dp_driven_close_with_throwing_Closing_handler_does_not_escape()
    {
        StaRunner.Run(() =>
        {
            var banner = new Banner { IsOpen = true };
            var closed = 0;
            banner.Closing += (_, _) => throw new InvalidOperationException("closing-boom");
            banner.Closed += (_, _) => closed++;

            var ex = Record.Exception(() => banner.IsOpen = false);

            Assert.Null(ex);
            Assert.False(banner.IsOpen);
            Assert.Equal(1, closed);
        });
    }

    // ---------- F16-CMP-01: TabAssist ----------

    [Fact]
    public void TabAssist_throwing_Closing_handler_is_traced_and_tab_is_still_removed()
    {
        StaRunner.Run(() =>
        {
            var (window, tabs, first, _) = RealizeTabs();
            try
            {
                TabAssist.SetAutoRemoveOnClose(tabs, true);
                tabs.AddHandler(
                    TabAssist.TabItemClosingEvent,
                    new RoutedEventHandler((_, _) => throw new InvalidOperationException("closing-boom")));

                Assert.True(TabAssist.RequestCloseTab(first));
                Assert.False(tabs.Items.Contains(first));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TabAssist_throwing_close_command_is_traced_and_tab_stays()
    {
        StaRunner.Run(() =>
        {
            var (window, tabs, first, _) = RealizeTabs();
            try
            {
                var stub = new StubCommand(true, _ => throw new InvalidOperationException("command-boom"));
                TabItemAssist.SetCloseCommand(first, stub);

                Assert.False(TabAssist.RequestCloseTab(first));
                Assert.Equal(1, stub.ExecuteCount);
                Assert.True(tabs.Items.Contains(first));
            }
            finally
            {
                window.Close();
            }
        });
    }

    // ---------- F16-CMP-01: DialogHostControlBase ----------

    [Fact]
    public void DialogHostControl_throwing_accept_command_is_traced_and_dialog_closes_with_true()
    {
        StaRunner.Run(() =>
        {
            var host = RealizeDialogHost(new DialogHost());
            var stub = new StubCommand(true, _ => throw new InvalidOperationException("accept-boom"));
            var control = new DialogHostControl { AcceptCommand = stub };
            var showTask = host.ShowInternalAsync(control, null, null, null, CancellationToken.None);

            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");
            InvokeDialogControlMethod(control, "AcceptButtonClick");
            StaRunner.PumpUntil(() => showTask.IsCompleted, "the show completes after the accepted close");

            Assert.Equal(1, stub.ExecuteCount);
            Assert.Equal(true, showTask.Result);
        });
    }

    [Fact]
    public void DialogHostControl_throwing_reject_command_is_traced_and_dialog_closes_with_false()
    {
        StaRunner.Run(() =>
        {
            var host = RealizeDialogHost(new DialogHost());
            var stub = new StubCommand(true, _ => throw new InvalidOperationException("reject-boom"));
            var control = new DialogHostControl { RejectCommand = stub };
            var showTask = host.ShowInternalAsync(control, null, null, null, CancellationToken.None);

            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");
            InvokeDialogControlMethod(control, "RejectButtonClick");
            StaRunner.PumpUntil(() => showTask.IsCompleted, "the show completes after the rejected close");

            Assert.Equal(1, stub.ExecuteCount);
            Assert.Equal(false, showTask.Result);
        });
    }

    // ---------- F16-CMP-01: Snackbar ----------

    [Fact]
    public void Snackbar_throwing_close_button_command_is_traced_and_snackbar_still_closes()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true, _ => throw new InvalidOperationException("command-boom"));
            var snackbar = new Snackbar { CloseButtonCommand = stub, IsActive = true };

            var ex = Record.Exception(() => ((RoutedCommand)Snackbar.CloseCommand).Execute(null, snackbar));

            Assert.Null(ex);
            Assert.Equal(1, stub.ExecuteCount);
            Assert.False(snackbar.IsActive);
        });
    }

    // ---------- F17-CMP-03: Actionbar / Tag clicks / Snackbar raises ----------

    [Fact]
    public void Actionbar_throwing_Dismissed_handler_is_traced_and_dismiss_still_closes()
    {
        StaRunner.Run(() =>
        {
            var bar = new Actionbar { IsOpen = true };
            bar.Dismissed += (_, _) => throw new InvalidOperationException("dismissed-boom");

            var ex = Record.Exception(() => bar.Dismiss());

            Assert.Null(ex);
            Assert.False(bar.IsOpen);
        });
    }

    [Fact]
    public void Actionbar_throwing_close_command_is_traced_and_dismiss_still_closes()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true, _ => throw new InvalidOperationException("command-boom"));
            var bar = new Actionbar { IsOpen = true, CloseCommand = stub };

            var ex = Record.Exception(() => bar.Dismiss());

            Assert.Null(ex);
            Assert.Equal(1, stub.ExecuteCount);
            Assert.False(bar.IsOpen);
        });
    }

    [Fact]
    public void Tag_throwing_Click_handler_is_traced_and_command_still_executes()
    {
        StaRunner.Run(() =>
        {
            var stub = new StubCommand(true, _ => { });
            var tag = new ClickExposedTag { Command = stub };
            tag.Click += (_, _) => throw new InvalidOperationException("click-boom");

            var ex = Record.Exception(() => tag.PerformClick());

            Assert.Null(ex);
            Assert.Equal(1, stub.ExecuteCount);
        });
    }

    [Fact]
    public void Tag_throwing_Selected_handler_is_traced_and_selection_stays_applied()
    {
        StaRunner.Run(() =>
        {
            var tag = new Tag { IsCheckable = true };
            tag.Selected += (_, _) => throw new InvalidOperationException("selected-boom");

            var ex = Record.Exception(() => tag.SetCurrentValue(Tag.IsSelectedProperty, true));

            Assert.Null(ex);
            Assert.True(tag.IsSelected);
        });
    }

    [Fact]
    public void Snackbar_throwing_IsActiveChanged_handler_is_traced_and_state_stays_applied()
    {
        StaRunner.Run(() =>
        {
            var snackbar = new Snackbar();
            snackbar.IsActiveChanged += (_, _) => throw new InvalidOperationException("active-boom");

            var ex = Record.Exception(() => snackbar.SetCurrentValue(Snackbar.IsActiveProperty, true));

            Assert.Null(ex);
            Assert.True(snackbar.IsActive);
        });
    }

    // ---------- F16-CMP-02: CrystalWindow banner ----------

    [Fact]
    public void CrystalWindow_throwing_configure_keeps_previous_banner_callback_armed()
    {
        StaRunner.Run(() =>
        {
            var window = new CrystalWindow();
            try
            {
                var completed = 0;
                window.ShowBanner(options => options.OnClosed = () => completed++);
                Assert.True(window.IsBannerOpen);
                Assert.Equal(0, completed);

                Assert.Throws<InvalidOperationException>(
                    () => window.ShowBanner(_ => throw new InvalidOperationException("configure-boom")));

                // Round-17 F17-CMP-05: the failed show leaves the previous banner
                // displayed and its callback armed (not completed early); dismissing
                // that banner completes it exactly once below.
                Assert.Equal(0, completed);
                Assert.True(window.IsBannerOpen);

                window.CloseBanner();

                Assert.Equal(1, completed);
                Assert.False(window.IsBannerOpen);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void CrystalWindow_throwing_banner_callback_does_not_strand_IsBannerOpen()
    {
        StaRunner.Run(() =>
        {
            var window = new CrystalWindow();
            try
            {
                window.ShowBanner(options => options.OnClosed = () => throw new InvalidOperationException("callback-boom"));
                Assert.True(window.IsBannerOpen);

                var ex = Record.Exception(() => window.CloseBanner());

                Assert.Null(ex);
                Assert.False(window.IsBannerOpen);
            }
            finally
            {
                window.Close();
            }
        });
    }

    // ---------- F16-CMP-03 / F16-A11Y-03: PopupBox ----------

    [Fact]
    public void PopupBox_IsPopupOpen_true_without_PART_Popup_reverts_without_events()
    {
        StaRunner.Run(() =>
        {
            var box = new PopupBox { Style = new Style(typeof(PopupBox)) };
            box.ApplyTemplate();
            Assert.False(box.HasPopupPart);

            var opened = 0;
            var closed = 0;
            box.Opened += (_, _) => opened++;
            box.Closed += (_, _) => closed++;

            var ex = Record.Exception(() => box.IsPopupOpen = true);

            Assert.Null(ex);
            Assert.False(box.IsPopupOpen);
            Assert.Equal(0, opened);
            Assert.Equal(0, closed);
        });
    }

    /// <summary>Round-20 F20-CMP-02: IsPopupOpen=true on a disabled PopupBox reverts
    /// instead of opening interactive content whose peer Expand/Collapse throw.</summary>
    [Fact]
    public void PopupBox_open_while_disabled_reverts()
    {
        StaRunner.Run(() =>
        {
            var box = RealizePopupBox(new PopupBox());
            box.IsEnabled = false;
            box.IsPopupOpen = true;
            Assert.False(box.IsPopupOpen);
        });
    }

    /// <summary>Round-20 F20-CMP-02: disabling an open PopupBox closes it.</summary>
    [Fact]
    public void PopupBox_disabling_while_open_closes()
    {
        StaRunner.Run(() =>
        {
            var box = RealizePopupBox(new PopupBox());
            box.IsPopupOpen = true;
            Assert.True(box.IsPopupOpen);
            box.IsEnabled = false;
            Assert.False(box.IsPopupOpen);
        });
    }

    /// <summary>Round-17 F17-CMP-01: an open requested before the first template is
    /// applied is a legitimate initial state - it must survive realization instead of
    /// being reverted by the no-part gate (which cannot yet know whether a part exists).</summary>
    [Fact]
    public void PopupBox_initial_open_before_template_survives_realization()
    {
        StaRunner.Run(() =>
        {
            var box = new PopupBox { IsPopupOpen = true };

            RealizePopupBox(box);

            Assert.True(box.HasPopupPart);
            Assert.True(box.IsPopupOpen);
        });
    }

    /// <summary>Round-17 F17-CMP-04: a template reapply that loses PART_Popup while open
    /// reverts IsPopupOpen like the DP gate, so state never reports Expanded with no popup.</summary>
    [Fact]
    public void PopupBox_reapply_without_part_while_open_reverts()
    {
        StaRunner.Run(() =>
        {
            var box = RealizePopupBox(new PopupBox());
            box.IsPopupOpen = true;
            Assert.True(box.IsPopupOpen);

            box.Style = new Style(typeof(PopupBox));
            box.ApplyTemplate();

            Assert.False(box.HasPopupPart);
            Assert.False(box.IsPopupOpen);
        });
    }

    [Fact]
    public void PopupBox_peer_name_forwards_the_toggle_resolved_name()
    {
        StaRunner.Run(() =>
        {
            var visible = RealizePopupBox(new PopupBox { ToggleContent = "Visible caption" });
            var visiblePeer = new PopupBoxAutomationPeer(visible);
            Assert.Equal("Visible caption", visiblePeer.GetName());

            var explicitBox = RealizePopupBox(new PopupBox
            {
                ToggleContent = "Visible caption",
                ToggleAutomationName = "Explicit name",
            });
            var explicitPeer = new PopupBoxAutomationPeer(explicitBox);
            Assert.Equal("Explicit name", explicitPeer.GetName());

            var defaultBox = RealizePopupBox(new PopupBox());
            var defaultPeer = new PopupBoxAutomationPeer(defaultBox);
            Assert.Equal(CrystalStrings.PopupBoxMoreActions, defaultPeer.GetName());
        });
    }

    // ---------- F16-CMP-04: DialogHost refocus (realized, still owed since F15-CMP-17) ----------

    [Fact]
    public void DialogHost_template_reapply_while_open_refocuses_dialog_content()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var host = new DialogHost();
            var button = new Button { Content = "Inside" };
            var content = new StackPanel { Children = { button } };
            var outside = new Button { Content = "Outside" };
            var layout = new DockPanel();
            DockPanel.SetDock(outside, Dock.Bottom);
            layout.Children.Add(outside);
            layout.Children.Add(host);
            var window = new Window { Content = layout, Width = 800, Height = 600 };
            window.Show();
            try
            {
                host.ApplyTemplate();
                if (host.Template is null)
                {
                    host.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.DialogHost");
                    host.ApplyTemplate();
                }

                layout.UpdateLayout();
                var showTask = host.ShowInternalAsync(content, null, null, null, CancellationToken.None);
                StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");
                StaRunner.PumpUntil(
                    () => IsInside(Keyboard.FocusedElement as UIElement, content),
                    "the dialog content receives focus after open");

                outside.Focus();
                StaRunner.PumpBackgroundPasses(2);
                Assert.False(IsInside(Keyboard.FocusedElement as UIElement, content));

                var template = host.Template;
                host.Template = null;
                host.ApplyTemplate();
                host.Template = template;
                host.ApplyTemplate();

                StaRunner.PumpUntil(
                    () => IsInside(Keyboard.FocusedElement as UIElement, content),
                    "the dialog content is refocused after the template reapplies");

                host.CurrentSession!.Close();
                StaRunner.PumpUntil(() => showTask.IsCompleted, "the show completes after the close");
            }
            finally
            {
                window.Close();
            }
        });
    }

    // ---------- F16-CMP-05: TreeView frontier restoration ----------

    private static CrystalTreeView NewTree(out Node root)
    {
        var branchA = new Node(
            "a",
            new Node("a1", new Node("a1x")),
            new Node("a2", new Node("a2x")));
        var branchB = new Node("b", new Node("b1", new Node("b1x")));
        root = new Node("root", branchA, branchB);

        var template = new DataTemplate(typeof(Node));
        var factory = new FrameworkElementFactory(typeof(TextBlock));
        factory.SetBinding(TextBlock.TextProperty, new Binding(nameof(Node.Name)));
        template.VisualTree = factory;

        var style = new Style(typeof(TreeViewItem));
        style.Setters.Add(new Setter(TreeViewItem.HeaderTemplateProperty, template));
        style.Setters.Add(new Setter(TreeViewItem.ItemsSourceProperty, new Binding(nameof(Node.Children))));

        return new CrystalTreeView
        {
            ItemsSource = new[] { root },
            ItemContainerStyle = style,
        };
    }

    private static CrystalTreeView RealizeTree(CrystalTreeView tree)
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var host = new Border { Width = 900, Height = 600, Child = tree };
        host.Measure(new Size(900, 600));
        host.Arrange(new Rect(0, 0, 900, 600));
        tree.ApplyTemplate();
        if (tree.Template is null)
        {
            tree.SetResourceReference(FrameworkElement.StyleProperty, "Crystal." + tree.GetType().Name);
            tree.ApplyTemplate();
        }

        host.UpdateLayout();
        return tree;
    }

    private static bool AllCollapsed(ItemsControl parent)
    {
        for (var i = 0; i < parent.Items.Count; i++)
        {
            if (parent.ItemContainerGenerator.ContainerFromItem(parent.Items[i]) is not TreeViewItem container)
                continue;

            if (container.IsExpanded)
                return false;

            if (!AllCollapsed(container))
                return false;
        }

        return true;
    }

    [Fact]
    public void TreeView_pending_absent_target_restores_frontier_expansion_and_stays_armed()
    {
        StaRunner.Run(() =>
        {
            var tree = NewTree(out _);
            RealizeTree(tree);
            var absent = new Node("absent");

            tree.BindableSelectedItem = absent;

            StaRunner.PumpUntil(
                () => AllCollapsed(tree) && ReferenceEquals(tree.BindableSelectedItem, absent),
                "the frontier expansion is restored while the pending target stays armed");
            Assert.Null(tree.SelectedItem);
        });
    }

    // ---------- F16-CMP-06: SideNavigation setter isolation ----------

    [Fact]
    public void SideNavigation_throwing_item_IsSelected_setter_is_traced_and_others_still_apply()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var throwing = new ThrowingNavigationItem { Label = "Throwing" };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = RealizeNavigation(new SideNavigation { Items = new INavigationItem[] { first, throwing, second } });
            throwing.ThrowOnSet = true;

            var ex = Record.Exception(() => navigation.SelectedItem = second);

            Assert.Null(ex);
            Assert.Same(second, navigation.SelectedItem);
            Assert.True(second.IsSelected);
            Assert.False(first.IsSelected);
        });
    }

    // ---------- F16-ARCH-01: PackIcon motion-event detach ----------

    private static bool SpinIconSubscribedToMotionEvent(PackIcon icon)
    {
        var field = typeof(MotionDurations).GetField(
            "ReducedMotionRefreshed",
            BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(field);
        if (field!.GetValue(null) is not Delegate handlers)
            return false;

        return handlers.GetInvocationList().Any(handler => ReferenceEquals(handler.Target, icon));
    }

    [Fact]
    public void PackIcon_unloaded_spinning_icon_detaches_from_the_reduced_motion_event()
    {
        StaRunner.Run(() =>
        {
            var icon = new PackIcon { Kind = PackIconKind.Pin, Spin = true };
            var panel = new StackPanel { Children = { icon } };
            var window = new Window { Content = panel, Width = 400, Height = 300 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(
                    () => icon.IsLoaded && SpinIconSubscribedToMotionEvent(icon),
                    "the spinning icon subscribes while loaded");

                panel.Children.Remove(icon);
                StaRunner.PumpUntil(
                    () => !SpinIconSubscribedToMotionEvent(icon),
                    "the unloaded spinning icon detaches from the static motion event");

                panel.Children.Add(icon);
                StaRunner.PumpUntil(
                    () => icon.IsLoaded && SpinIconSubscribedToMotionEvent(icon),
                    "the reloaded spinning icon re-subscribes");
            }
            finally
            {
                window.Close();
            }
        });
    }

    // ---------- F16-A11Y-02: binding-preserving announcement cycle ----------

    [Fact]
    public void Snackbar_announcement_cycle_preserves_the_message_binding()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var source = new BindingSource();
            var message = new SnackbarMessage { Content = "Body text" };
            message.SetBinding(
                SnackbarMessage.TitleProperty,
                new Binding(nameof(BindingSource.Title)) { Source = source });
            var snackbar = new Snackbar { Message = message };
            var window = new Window { Content = snackbar, Width = 600, Height = 300 };
            window.Show();
            try
            {
                snackbar.SetCurrentValue(Snackbar.IsActiveProperty, true);
                StaRunner.PumpUntil(
                    () => Equals(message.Title, "Bound title"),
                    "the bound title is restored after the announcement cycle");

                source.Title = "Changed title";
                StaRunner.PumpBackgroundPasses(2);

                Assert.Equal("Changed title", message.Title);
            }
            finally
            {
                window.Close();
            }
        });
    }

    // ---------- Round-17 slice 17-D: Banner live region + accordion sweep ----------

    [Fact]
    public void Banner_live_setting_scopes_to_the_content_grid_not_the_close_button()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            Window? window = null;
            try
            {
                // Shown-window realization (round-18 F18-QA-04): the round-17 form used a
                // detached host plus a SetResourceReference style fallback, proving the
                // fallback path rather than the theme-realized template. Showing the window
                // (the popup-fact pattern) realizes the template the way consumers see it.
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                var banner = new Banner { IsOpen = true };
                window = new Window { Width = 800, Height = 600, Content = banner };
                window.Show();
                window.Activate();
                StaRunner.PumpBackgroundPasses(2);
                banner.UpdateLayout();

                var root = banner.Template?.FindName("PART_Root", banner) as FrameworkElement;
                var contentGrid = banner.Template?.FindName("PART_ContentGrid", banner) as FrameworkElement;
                var closeButton = banner.Template?.FindName("PART_CloseButton", banner) as FrameworkElement;

                Assert.NotNull(root);
                Assert.NotNull(contentGrid);
                Assert.NotNull(closeButton);
                Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(contentGrid!));
                Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(root!));
                Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(closeButton!));
            }
            finally
            {
                window?.Close();
                ThemeManager.SetTheme(initial);
            }
        });
    }

    [Fact]
    public void Banner_opening_cycles_header_and_content_for_the_live_region()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var banner = new Banner { IsOpen = false, Header = "Saved", Content = "Body text" };
            var window = new Window { Content = banner, Width = 600, Height = 300 };
            window.Show();
            try
            {
                banner.SetCurrentValue(Banner.IsOpenProperty, true);

                // The cycle empties synchronously, then restores on a Background tick
                // (the ComboBox/DataGrid/Snackbar live-region pattern, F20-A11Y-01).
                Assert.Equal(string.Empty, banner.Header);
                Assert.Equal(string.Empty, banner.Content);

                StaRunner.PumpUntil(
                    () => Equals(banner.Header, "Saved") && Equals(banner.Content, "Body text"),
                    "the banner text is restored after the announcement cycle");
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Banner_announcement_cycle_preserves_the_header_binding()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var source = new BindingSource();
            var banner = new Banner { IsOpen = false, Content = "Body text" };
            banner.SetBinding(Banner.HeaderProperty, new Binding(nameof(BindingSource.Title)) { Source = source });
            var window = new Window { Content = banner, Width = 600, Height = 300 };
            window.Show();
            try
            {
                banner.SetCurrentValue(Banner.IsOpenProperty, true);
                StaRunner.PumpUntil(
                    () => Equals(banner.Header, "Bound title"),
                    "the bound header is restored after the announcement cycle");

                source.Title = "Changed title";
                StaRunner.PumpBackgroundPasses(2);

                Assert.Equal("Changed title", banner.Header);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-18 F18-CMP-01: a CloseCommand whose CanExecute throws is traced
    /// and treated as a refusal; Close() does not throw and the banner stays open.</summary>
    [Fact]
    public void Banner_close_with_throwing_CanExecute_is_refused_without_throwing()
    {
        StaRunner.Run(() =>
        {
            var banner = new Banner { IsOpen = true, CloseCommand = new ThrowingCanExecuteCommand() };

            Assert.Null(Record.Exception(() => banner.Close()));
            Assert.True(banner.IsOpen);
        });
    }

    /// <summary>Round-18 F18-CMP-01: a close command whose CanExecute throws is traced
    /// and treated as a refusal; Close() does not throw and no close is in progress.</summary>
    [Fact]
    public void Tag_close_with_throwing_CanExecute_is_refused_without_throwing()
    {
        StaRunner.Run(() =>
        {
            var tag = new Tag { CloseButtonCommand = new ThrowingCanExecuteCommand() };
            var closed = false;
            tag.Closed += (_, _) => closed = true;

            Assert.Null(Record.Exception(() => tag.Close()));
            Assert.False(closed);
        });
    }

    /// <summary>Round-18 F18-CMP-02: a throwing ToggleCheckedContentClick handler is
    /// traced; the toggle path still executes the command and closes the popup.</summary>
    [Fact]
    public void PopupBox_toggle_with_throwing_handler_still_executes_command_and_closes()
    {
        StaRunner.Run(() =>
        {
            var executed = false;
            var box = RealizePopupBox(new PopupBox
            {
                PopupMode = PopupBoxPopupMode.MouseOver,
                ToggleCheckedContent = "Checked",
                ToggleCheckedContentCommand = new StubCommand(true, _ => executed = true),
                IsPopupOpen = true,
            });
            box.ToggleCheckedContentClick += (_, _) => throw new InvalidOperationException("handler");
            var toggle = box.Template!.FindName(PopupBox.TogglePartName, box) as ToggleButton;
            Assert.NotNull(toggle);

            var raised = Record.Exception(() => toggle!.RaiseEvent(new MouseButtonEventArgs(
                Mouse.PrimaryDevice, 0, MouseButton.Left)
            {
                RoutedEvent = UIElement.PreviewMouseLeftButtonUpEvent,
                Source = toggle,
            }));

            Assert.Null(raised);
            Assert.True(executed);
            Assert.False(box.IsPopupOpen);
        });
    }

    /// <summary>Round-18 F18-CMP-04: throwing ActionClick/CloseClick handlers are traced
    /// by the raise methods themselves.</summary>
    [Fact]
    public void SnackbarMessage_raises_throwing_handlers_without_throwing()
    {
        StaRunner.Run(() =>
        {
            var message = new RaiseExposedSnackbarMessage();
            message.ActionClick += (_, _) => throw new InvalidOperationException("action");
            message.CloseClick += (_, _) => throw new InvalidOperationException("close");

            Assert.Null(Record.Exception(() => message.RaiseAction()));
            Assert.Null(Record.Exception(() => message.RaiseClose()));
        });
    }

    /// <summary>Round-18 F18-CMP-04: a throwing Badge ValueChanged handler is traced;
    /// the value still applies.</summary>
    [Fact]
    public void Badge_value_change_with_throwing_handler_still_applies()
    {
        StaRunner.Run(() =>
        {
            var badge = new Badge();
            badge.AddHandler(Badge.ValueChangedEvent, new RoutedPropertyChangedEventHandler<object?>(
                (_, _) => throw new InvalidOperationException("handler")));

            Assert.Null(Record.Exception(() => badge.Value = "updated"));
            Assert.Equal("updated", badge.Value);
        });
    }

    /// <summary>Round-18 F18-A11Y-01: the Snackbar polite live region scopes to the
    /// message text stack; icon, action and close button stay outside it (the Banner
    /// shape from round-17 F17-A11Y-03).</summary>
    [Fact]
    public void Snackbar_live_setting_scopes_to_the_message_stack_not_the_close_button()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var message = new SnackbarMessage { Title = "Title", Content = "Body" };
            var host = new Border { Width = 800, Height = 600, Child = message };
            host.Measure(new Size(800, 600));
            host.Arrange(new Rect(0, 0, 800, 600));
            message.ApplyTemplate();
            if (message.Template is null)
            {
                message.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.SnackbarMessage");
                message.ApplyTemplate();
            }

            host.UpdateLayout();

            var title = message.Template?.FindName("PART_TitlePresenter", message) as FrameworkElement;
            var closeButton = message.Template?.FindName("PART_CloseButton", message) as FrameworkElement;

            Assert.NotNull(title);
            Assert.NotNull(closeButton);
            var stack = title!.Parent as FrameworkElement;
            Assert.NotNull(stack);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(stack!));
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(closeButton!));
        });
    }

    /// <summary>Round-18 F18-A11Y-02: the Banner close button speaks the dedicated
    /// BannerClose string, not the dialog close string.</summary>
    [Fact]
    public void Banner_close_button_speaks_the_BannerClose_name()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var banner = new Banner { IsOpen = true };
            var host = new Border { Width = 800, Height = 600, Child = banner };
            host.Measure(new Size(800, 600));
            host.Arrange(new Rect(0, 0, 800, 600));
            banner.ApplyTemplate();
            if (banner.Template is null)
            {
                banner.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.Banner");
                banner.ApplyTemplate();
            }

            host.UpdateLayout();

            var closeButton = banner.Template?.FindName("PART_CloseButton", banner) as FrameworkElement;
            Assert.NotNull(closeButton);
            var peer = new FrameworkElementAutomationPeer(closeButton!);
            Assert.Equal(CrystalStrings.BannerClose, peer.GetName());
        });
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void RegisterAccordionProbe()
    {
        var expander = new Expander();
        ExpanderAssist.SetGroupName(expander, "arch02-probe-group");
    }

    [Fact]
    public void Accordion_groups_do_not_accumulate_dead_groups()
    {
        StaRunner.Run(() =>
        {
            var field = typeof(ExpanderAssist).GetField("_accordionGroups", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(field);

            System.Collections.IDictionary? Map() => field!.GetValue(null) as System.Collections.IDictionary;

            // Round-18 F18-ARCH-06: registration is lazy now - a never-loaded expander
            // never enters the group map, so the abandoned probe (created, group-named
            // and dropped without ever loading) leaves no entry behind, even after
            // collection. The round-17/18-QA-02 form asserted the deferred-collection
            // intermediate state of the old eager registration; that shape is retired.
            RegisterAccordionProbe();
            var mapAfterProbe = Map();
            Assert.True(
                mapAfterProbe is null || !mapAfterProbe.Contains("arch02-probe-group"),
                "a never-loaded expander must not register its group (lazy registration)");

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var mapAfterCollect = Map();
            Assert.True(
                mapAfterCollect is null || !mapAfterCollect.Contains("arch02-probe-group"),
                "the abandoned probe must stay out of the map after collection");

            // A loaded expander registers on load, and leaving the tree (Unloaded)
            // unregisters it again, so shown-then-removed expanders do not
            // accumulate entries either.
            var initial = ThemeManager.Theme;
            Window? window = null;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                var expander = new Expander { Header = "probe" };
                ExpanderAssist.SetGroupName(expander, "arch02-loaded-group");
                window = new Window { Width = 400, Height = 300, Content = expander };
                window.Show();
                window.Activate();
                StaRunner.PumpBackgroundPasses(2);
                expander.UpdateLayout();
                Assert.True(expander.IsLoaded);
                Assert.True(Map()!.Contains("arch02-loaded-group"), "a loaded expander registers its group");

                window.Content = null;
                StaRunner.PumpBackgroundPasses(2);
                var mapAfterUnload = Map();
                Assert.True(
                    mapAfterUnload is null || !mapAfterUnload.Contains("arch02-loaded-group"),
                    "unloading the expander must unregister its group entry");
            }
            finally
            {
                window?.Close();
                ThemeManager.SetTheme(initial);
            }

            var map = Map();
            Assert.True(map is null || map.Count == 0, "no dead group entries may remain");
        });
    }

    /// <summary>Round-18 F18-CMP-09: a Tag whose content is a TextBlock reports the
    /// element's text as its automation name instead of an empty name.</summary>
    [Fact]
    public void Tag_peer_name_falls_back_to_textblock_content_text()
    {
        StaRunner.Run(() =>
        {
            var tag = new Tag { Content = new TextBlock { Text = "Release 1.37" } };
            // Direct peer construction: FromElement returns null for an element that
            // is not in an automation tree (the CMP-05 PopupBox peer fact pattern).
            var peer = new TagAutomationPeer(tag);
            Assert.Equal("Release 1.37", peer.GetName());
        });
    }

    /// <summary>Round-18 F18-CMP-09: a Banner whose header and content are TextBlocks
    /// builds its automation name from their text.</summary>
    [Fact]
    public void Banner_peer_name_falls_back_to_textblock_header_and_content_text()
    {
        StaRunner.Run(() =>
        {
            var banner = new Banner
            {
                Header = new TextBlock { Text = "Saved" },
                Content = new TextBlock { Text = "Clash search finished" },
            };
            Assert.IsType<TextBlock>(banner.Header);
            Assert.IsType<TextBlock>(banner.Content);
            Assert.Equal("Clash search finished", ((TextBlock)banner.Content).Text);

            // Direct peer construction (see the Tag fact above).
            var peer = new BannerAutomationPeer(banner);
            Assert.Equal("Saved: Clash search finished", peer.GetName());
        });
    }

    /// <summary>Round-18 F18-ARCH-07: CollapsePeers iterates a snapshot of the group
    /// list, so a peer handler that clears its group (unregistering itself) while the
    /// collapse loop runs cannot shrink the live list under the iteration.</summary>
    [Fact]
    public void Accordion_collapse_tolerates_a_peer_handler_clearing_its_group()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            Window? window = null;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                var first = new Expander { Header = "first" };
                var second = new Expander { Header = "second" };
                ExpanderAssist.SetGroupName(first, "arch07-group");
                ExpanderAssist.SetGroupName(second, "arch07-group");
                var panel = new StackPanel();
                panel.Children.Add(first);
                panel.Children.Add(second);
                window = new Window { Width = 500, Height = 400, Content = panel };
                window.Show();
                window.Activate();
                StaRunner.PumpBackgroundPasses(2);
                panel.UpdateLayout();
                Assert.True(first.IsLoaded && second.IsLoaded);

                second.Collapsed += (_, _) => ExpanderAssist.SetGroupName(second, null);

                second.IsExpanded = true;
                StaRunner.PumpBackgroundPasses(2);
                Assert.True(second.IsExpanded);
                Assert.False(first.IsExpanded);

                var ex = Record.Exception(() => first.IsExpanded = true);
                StaRunner.PumpBackgroundPasses(2);

                Assert.Null(ex);
                Assert.True(first.IsExpanded);
                Assert.False(second.IsExpanded);
            }
            finally
            {
                window?.Close();
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-19 F19-CMP-02: PackIcon.SpinDuration coercion clamps the
    /// huge-finite range that would overflow TimeSpan.FromSeconds, and the
    /// finite validator rejects NaN/infinity at set time.</summary>
    [Fact]
    public void PackIcon_SpinDuration_coerces_into_the_documented_range()
    {
        StaRunner.Run(() =>
        {
            var icon = new PackIcon { Kind = PackIconKind.Pin };
            icon.SpinDuration = 1e12;
            Assert.Equal(3600.0, icon.SpinDuration);
            icon.SpinDuration = 0.001;
            Assert.Equal(0.05, icon.SpinDuration);
            icon.SpinDuration = -5;
            Assert.Equal(0.05, icon.SpinDuration);
            icon.SpinDuration = 2.5;
            Assert.Equal(2.5, icon.SpinDuration);
            Assert.Throws<ArgumentException>(() => icon.SpinDuration = double.NaN);
            Assert.Throws<ArgumentException>(() => icon.SpinDuration = double.PositiveInfinity);
        });
    }

    /// <summary>Round-19 F19-CMP-02: the container twin coerces and validates the
    /// same way before forwarding to its surface icon.</summary>
    [Fact]
    public void PackIconContainer_SpinDuration_coerces_into_the_documented_range()
    {
        StaRunner.Run(() =>
        {
            var container = new PackIconContainer { Kind = PackIconKind.Pin };
            container.SpinDuration = 1e12;
            Assert.Equal(3600.0, container.SpinDuration);
            container.SpinDuration = 0.001;
            Assert.Equal(0.05, container.SpinDuration);
            Assert.Throws<ArgumentException>(() => container.SpinDuration = double.NaN);
        });
    }

    /// <summary>Round-19 F19-CMP-04: Badge CornerRadius coercion sanitizes
    /// negative/NaN/infinite components on the non-pill path.</summary>
    [Fact]
    public void Badge_CornerRadius_coercion_sanitizes_invalid_components()
    {
        StaRunner.Run(() =>
        {
            var badge = new Badge();
            badge.CornerRadius = new CornerRadius(-1, double.NaN, double.PositiveInfinity, 4);
            Assert.Equal(new CornerRadius(0, 0, 0, 4), badge.CornerRadius);
        });
    }

    /// <summary>Round-19 F19-CMP-03: switching PopupMode while open reconciles
    /// the click-outside mouse capture with the new mode.</summary>
    [Fact]
    public void PopupBox_PopupMode_switch_while_open_reconciles_mouse_capture()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var box = new PopupBox();
            var window = new Window { Content = box, Width = 400, Height = 300 };
            window.Show();
            window.Activate();
            try
            {
                StaRunner.PumpUntil(
                    () => box.IsLoaded && box.Template?.FindName(PopupBox.PopupPartName, box) is not null,
                    "the popup part is realized");

                box.PopupMode = PopupBoxPopupMode.Click;
                box.IsPopupOpen = true;
                StaRunner.PumpUntil(
                    () => ReferenceEquals(Mouse.Captured, box),
                    "click mode captures the mouse while open");

                box.PopupMode = PopupBoxPopupMode.MouseOver;
                StaRunner.PumpUntil(
                    () => !ReferenceEquals(Mouse.Captured, box),
                    "switching away from click mode releases the capture");
                Assert.True(box.IsPopupOpen, "the popup is still open for the switch back");

                box.PopupMode = PopupBoxPopupMode.Click;
                StaRunner.PumpUntil(
                    () => ReferenceEquals(Mouse.Captured, box),
                    "switching back to click mode while open captures again");
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-19 F19-ARCH-03: NoScrollingBehaviour detaches when turned
    /// off instead of leaving the RequestBringIntoView handler attached.</summary>
    [Fact]
    public void Helpers_NoScrollingBehaviour_detaches_when_turned_off()
    {
        StaRunner.Run(() =>
        {
            var button = new Button();

            RequestBringIntoViewEventArgs NewBringArgs()
            {
                // The usable constructors of RequestBringIntoViewEventArgs are
                // not public (the framework creates the args internally);
                // invoke the longest constructor by reflection instead.
                var type = typeof(RequestBringIntoViewEventArgs);
                var ctor = type
                    .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .OrderByDescending(candidate => candidate.GetParameters().Length)
                    .First();
                var parameters = ctor.GetParameters();
                var arguments = new object[parameters.Length];
                for (var i = 0; i < parameters.Length; i++)
                {
                    arguments[i] = parameters[i].ParameterType == typeof(Rect) ? new Rect() : button;
                }

                var result = (RequestBringIntoViewEventArgs)ctor.Invoke(arguments);

                // The framework sets RoutedEvent internally when it creates the
                // args; RaiseEvent requires it, so set it by reflection here.
                type.GetProperty("RoutedEvent", BindingFlags.Public | BindingFlags.Instance)
                    ?.GetSetMethod(true)
                    ?.Invoke(result, new object[] { FrameworkElement.RequestBringIntoViewEvent });
                return result;
            }

            Helpers.SetNoScrollingBehaviour(button, true);
            var turnedOn = NewBringArgs();
            button.RaiseEvent(turnedOn);
            Assert.True(turnedOn.Handled);

            Helpers.SetNoScrollingBehaviour(button, false);
            var turnedOff = NewBringArgs();
            button.RaiseEvent(turnedOff);
            Assert.False(turnedOff.Handled);

            Helpers.SetNoScrollingBehaviour(button, true);
            var turnedOnAgain = NewBringArgs();
            button.RaiseEvent(turnedOnAgain);
            Assert.True(turnedOnAgain.Handled);
        });
    }

    /// <summary>Round-19 F19-ARCH-02: after an unload, Items changes are neither
    /// observed nor materialized until the next load re-inits the current items.</summary>
    [Fact]
    public void SideNavigation_Items_changed_while_unloaded_apply_on_reload()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var navigation = new CountingSideNavigation
            {
                Items = new System.Collections.ObjectModel.ObservableCollection<INavigationItem>
                {
                    new FirstLevelNavigationItem { Label = "One" },
                },
            };
            navigation.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.SideNavigation");
            var panel = new StackPanel { Children = { navigation } };
            var window = new Window { Content = panel, Width = 400, Height = 300 };
            window.Show();
            window.Activate();
            try
            {
                StaRunner.PumpUntil(
                    () => navigation.IsLoaded && navigation.MaterializedCount == 1,
                    "the loaded navigation materializes the initial items");
                var initCountAfterLoad = navigation.InitCount;
                Assert.True(initCountAfterLoad > 0);

                panel.Children.Remove(navigation);
                StaRunner.PumpUntil(() => !navigation.IsLoaded, "the navigation unloads");

                navigation.Items = new System.Collections.ObjectModel.ObservableCollection<INavigationItem>
                {
                    new FirstLevelNavigationItem { Label = "Two" },
                    new FirstLevelNavigationItem { Label = "Three" },
                };
                Assert.Equal(initCountAfterLoad, navigation.InitCount);
                Assert.Equal(1, navigation.MaterializedCount);

                panel.Children.Add(navigation);
                StaRunner.PumpUntil(
                    () => navigation.IsLoaded && navigation.MaterializedCount == 2,
                    "the reloaded navigation materializes the current items");
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-19 F19-ARCH-04: the rail unload resets the scheduled-retry
    /// flag, so a retry queued before unload cannot linger as scheduled.</summary>
    [Fact]
    public void NavigationRail_unload_resets_the_scheduled_retry_flag()
    {
        StaRunner.Run(() =>
        {
            var rail = new NavigationRail();
            var field = typeof(NavigationRail).GetField("_railRetryScheduled", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(field);
            field!.SetValue(rail, true);

            rail.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));

            Assert.False((bool)field.GetValue(rail)!);
        });
    }

    /// <summary>Round-19 F19-A11Y-01: an unnamed PackIcon peer is decorative
    /// (empty name, not a control element); an explicit name makes it informative.</summary>
    [Fact]
    public void PackIcon_peer_is_decorative_until_explicitly_named()
    {
        StaRunner.Run(() =>
        {
            var icon = new PackIcon { Kind = PackIconKind.Pin };
            var peer = new PackIconAutomationPeer(icon);
            Assert.Equal(string.Empty, peer.GetName());
            Assert.False(peer.IsControlElement());

            AutomationProperties.SetName(icon, "Search");
            Assert.Equal("Search", peer.GetName());
            Assert.True(peer.IsControlElement());
        });
    }

    /// <summary>Round-19 F19-A11Y-01: the container peer follows the same
    /// decorative-by-default rule.</summary>
    [Fact]
    public void PackIconContainer_peer_is_decorative_until_explicitly_named()
    {
        StaRunner.Run(() =>
        {
            var container = new PackIconContainer { Kind = PackIconKind.Pin };
            var peer = new PackIconContainerAutomationPeer(container);
            Assert.Equal(string.Empty, peer.GetName());
            Assert.False(peer.IsControlElement());

            AutomationProperties.SetName(container, "Home");
            Assert.Equal("Home", peer.GetName());
            Assert.True(peer.IsControlElement());
        });
    }

    /// <summary>Round-19 F19-A11Y-04: the Logo peer applies the same rule, so a
    /// CrystalWindow header no longer carries an unnamed Image node.</summary>
    [Fact]
    public void Logo_peer_is_decorative_until_explicitly_named()
    {
        StaRunner.Run(() =>
        {
            var logo = new Logo();
            var peerType = typeof(Logo).GetNestedType("LogoAutomationPeer", BindingFlags.NonPublic);
            Assert.NotNull(peerType);
            var ctor = peerType!
                .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .OrderByDescending(candidate => candidate.GetParameters().Length)
                .First();
            var peer = (AutomationPeer)ctor.Invoke(new object[] { logo });
            Assert.Equal(string.Empty, peer.GetName());
            Assert.False(peer.IsControlElement());

            AutomationProperties.SetName(logo, "Home");
            Assert.Equal("Home", peer.GetName());
            Assert.True(peer.IsControlElement());
        });
    }

    /// <summary>Round-19 F19-I18N-03: the Banner peer joins header and content
    /// through the localized BannerNameFormat key.</summary>
    [Fact]
    public void Banner_peer_name_uses_the_localized_name_format()
    {
        StaRunner.Run(() =>
        {
            var banner = new Banner { Header = "Saved", Content = "Done" };
            var peer = new BannerAutomationPeer(banner);
            Assert.Equal(
                string.Format(System.Globalization.CultureInfo.CurrentUICulture, CrystalStrings.BannerNameFormat, "Saved", "Done"),
                peer.GetName());
        });
    }

    /// <summary>Round-19 F19-UXW-03: the snackbar close button speaks and
    /// tooltips the one close term (the close-command text) by default.</summary>
    [Fact]
    public void Snackbar_close_button_speaks_and_tooltips_the_close_command_text()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var message = new SnackbarMessage { Content = "Body", IsClosable = true };
            var host = new Border { Width = 800, Height = 600, Child = message };
            host.Measure(new Size(800, 600));
            host.Arrange(new Rect(0, 0, 800, 600));
            message.ApplyTemplate();
            if (message.Template is null)
            {
                message.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.SnackbarMessage");
                message.ApplyTemplate();
            }

            host.UpdateLayout();

            var closeButton = message.Template?.FindName("PART_CloseButton", message) as FrameworkElement;
            Assert.NotNull(closeButton);
            var peer = new FrameworkElementAutomationPeer(closeButton!);
            Assert.Equal(CrystalStrings.SnackbarCloseCommand, peer.GetName());
            Assert.Equal(CrystalStrings.SnackbarCloseCommand, closeButton!.ToolTip as string);
        });
    }

    /// <summary>Round-19 F19-CMP-01: the never-effective ExpanderAssist motion
    /// properties are obsolete with a 2.0 removal promise; defaults unchanged.</summary>
    [Fact]
    public void ExpanderAssist_motion_properties_are_obsolete_with_removal_in_2_0()
    {
        StaRunner.Run(() =>
        {
            var isAnimated = typeof(ExpanderAssist).GetField("IsAnimatedProperty", BindingFlags.Public | BindingFlags.Static);
            var animationDuration = typeof(ExpanderAssist).GetField("AnimationDurationProperty", BindingFlags.Public | BindingFlags.Static);
            Assert.NotNull(isAnimated);
            Assert.NotNull(animationDuration);

            foreach (var field in new[] { isAnimated!, animationDuration! })
            {
                var attribute = field.GetCustomAttribute<ObsoleteAttribute>();
                Assert.NotNull(attribute);
                Assert.Contains("Removal in 2.0", attribute!.Message);
            }

            foreach (var name in new[] { "GetIsAnimated", "SetIsAnimated", "GetAnimationDuration", "SetAnimationDuration" })
            {
                var method = typeof(ExpanderAssist).GetMethod(name, BindingFlags.Public | BindingFlags.Static);
                Assert.NotNull(method);
                var attribute = method!.GetCustomAttribute<ObsoleteAttribute>();
                Assert.NotNull(attribute);
                Assert.Contains("Removal in 2.0", attribute!.Message);
            }

            var element = new Border();
            Assert.True((bool)element.GetValue((DependencyProperty)isAnimated!.GetValue(null)!));
            Assert.Equal(
                new Duration(TimeSpan.FromMilliseconds(200)),
                (Duration)element.GetValue((DependencyProperty)animationDuration!.GetValue(null)!));
        });
    }

}

/// <summary>Round-19 F19-ARCH-02 fact helper: counts InitItems passes.</summary>
file sealed class CountingSideNavigation : SideNavigation
{
    public int InitCount;

    public int MaterializedCount => NavigationItemsControl?.Items.Count ?? 0;

    /// <inheritdoc />
    protected override void InitItems(System.Collections.IList? values)
    {
        InitCount++;
        base.InitItems(values);
    }
}
