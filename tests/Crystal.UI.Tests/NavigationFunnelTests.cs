using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Realized-selection facts for the SideNavigation toggle funnel (round-11 F11-CMP-01/02)
/// and rail icon-name synthesis (F11-A11Y-01). The toggles are the realized template
/// parts: a click is a real <c>IsChecked</c> set on them and the async WillSelect
/// callback is pumped on the STA dispatcher the way a user click would unfold — the
/// 10-B funnel shipped with neither behavior executed by a test.
/// </summary>
public class NavigationFunnelTests
{
    private sealed class RecordingCommand : ICommand
    {
        private readonly bool _canExecute;
        private readonly Action<object?>? _execute;

        public RecordingCommand(bool canExecute, Action<object?>? execute = null)
        {
            _canExecute = canExecute;
            _execute = execute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => _canExecute;

        public void Execute(object? parameter) => _execute?.Invoke(parameter);
    }

    private sealed class CollectingTraceListener : TraceListener
    {
        private readonly List<string> _messages = new();

        public IReadOnlyList<string> Messages
        {
            get
            {
                lock (_messages)
                {
                    return _messages.ToArray();
                }
            }
        }

        public override void Write(string? message)
        {
            if (message is not null)
            {
                lock (_messages)
                {
                    _messages.Add(message);
                }
            }
        }

        public override void WriteLine(string? message)
        {
            if (message is not null)
            {
                lock (_messages)
                {
                    _messages.Add(message);
                }
            }
        }

        public override void WriteLine(string? message, string? category)
        {
            if (message is not null)
            {
                lock (_messages)
                {
                    _messages.Add(message);
                }
            }
        }
    }



    // Round-26 F26-ARCH-06: a subclass that overrides InitItems without calling base
    // and only hooks the containers still gets synthesized a11y names, because the
    // pass triggers inside HookSideContainers rather than at a manual call site a
    // subclass override can forget (the rail's own facts pin the same trigger).
    private sealed class HookOnlySideNavigation : SideNavigation
    {
        protected override void InitItems(System.Collections.IList? values)
        {
            if (NavigationItemsControl == null)
            {
                return;
            }

            var navigationItems = new List<INavigationItem>();
            if (values != null)
            {
                foreach (var item in values)
                {
                    if (item is INavigationItem navigationItem)
                    {
                        navigationItems.Add(navigationItem);
                    }
                }
            }

            NavigationItemsControl.ItemsSource = navigationItems;
            HookSideContainers();
        }
    }

    // Round-27 F27-ARCH-05: _sideRetryScheduled is private base state now;
    // the retry-schedule reset goes through reflection instead of a direct write.
    private static void SetSideRetryScheduled(SideNavigation navigation, bool value)
    {
        var field = typeof(SideNavigation).GetField("_sideRetryScheduled", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.NotNull(field);
        field!.SetValue(navigation, value);
    }

    private static (Border Host, SideNavigation Navigation) Host(SideNavigation navigation)
    {
        // Deterministic theme first: implicit style lookup needs a CrystalTheme in
        // Application.Resources (VisualTestHost.UseTheme, like the golden tests) —
        // the shared StaRunner Application is mutated by parallel test classes, so
        // relying on whatever a previous test left there flakes realization.
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));

        // Realize the way the smoke tests do: measure/arrange a fixed-size host and
        // apply the template. A shown Window races realization against the asserts
        // (Loaded/layout are dispatcher-mediated on the shared STA thread).
        var host = new Border { Width = 900, Height = 600, Child = navigation };
        host.Measure(new Size(900, 600));
        host.Arrange(new Rect(0, 0, 900, 600));
        navigation.ApplyTemplate();

        if (navigation.Template is null)
        {
            // Same fallback as the smoke tests: a detached host does not always resolve
            // the implicit style, and without a template InitItems never finds its part.
            navigation.SetResourceReference(FrameworkElement.StyleProperty, "Crystal." + navigation.GetType().Name);
            navigation.ApplyTemplate();
        }

        // Items were assigned before the template part existed, so InitItems saw no
        // items control and returned; assign a fresh list now that the part is present
        // (what LoadedHandler does for a shown control).
        navigation.Items = navigation.Items.Cast<object>().ToArray();

        host.Measure(new Size(900, 600));
        host.Arrange(new Rect(0, 0, 900, 600));
        host.UpdateLayout();
        return (host, navigation);
    }

    private static ToggleButton? TryFindToggle(DependencyObject root, INavigationItem item)
    {
        ToggleButton? found = null;
        Walk(root, node =>
        {
            if (node is ToggleButton toggle && ReferenceEquals(toggle.DataContext, item))
            {
                found = toggle;
            }
        });
        return found;
    }

    private static ToggleButton FindToggle(DependencyObject root, INavigationItem item)
    {
        // Realization is dispatcher-mediated: a just-shown window may not have its
        // template items yet (the same-thread Pump in Host does not drain the queue),
        // so wait with a real frame pump instead of asserting on a half-built tree.
        StaRunner.PumpUntil(
            () => TryFindToggle(root, item) != null,
            "the navigation item toggle is realized");
        return TryFindToggle(root, item)!;
    }

    private static void Walk(DependencyObject node, Action<DependencyObject> visit)
    {
        visit(node);
        var count = VisualTreeHelper.GetChildrenCount(node);
        for (var i = 0; i < count; i++)
        {
            Walk(VisualTreeHelper.GetChild(node, i), visit);
        }
    }

    [Fact]
    public void Vetoed_toggle_reassert_clears_the_local_value_so_later_binding_pushes_land()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = new SideNavigation { Items = new[] { first, second } };

            var (host, _) = Host(navigation);

            // Assigned after realization: container generation pushes the first
            // toggle's Checked through the funnel on its own.
            navigation.WillSelectNavigationItemCallbackAsync = (_, next) => Task.FromResult(next != second);
            try
            {
                var secondToggle = FindToggle(host, second);
                Assert.True(first.IsSelected);

                // The click flips the toggle before the veto outcome is known; the funnel
                // must hand the visual state back to the one-way binding, not freeze a
                // local value over it (F11-CMP-01).
                secondToggle.IsChecked = true;
                StaRunner.PumpUntil(
                    () => secondToggle.ReadLocalValue(ToggleButton.IsCheckedProperty) == DependencyProperty.UnsetValue,
                    "the re-assert clears the local value written by the click");
                Assert.False(secondToggle.IsChecked);
                Assert.True(first.IsSelected);
                Assert.Same(first, navigation.SelectedItem);

                // ...so a later, allowed move still pushes through the binding.
                navigation.WillSelectNavigationItemCallbackAsync = null;
                navigation.SelectedItem = second;
                StaRunner.PumpUntil(() => secondToggle.IsChecked == true, "the binding push lands after the veto");
                Assert.True(second.IsSelected);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    /// <summary>Round-18 F18-CMP-03: a throwing WillSelect handler and command are
    /// traced per stage; the selection still proceeds.</summary>
    [Fact]
    public void Throwing_WillSelect_handler_and_command_do_not_block_selection()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = new SideNavigation { Items = new[] { first, second } };

            var (host, _) = Host(navigation);
            var commandRan = false;
            navigation.WillSelectNavigationItem += (_, _) => throw new InvalidOperationException("will");
            navigation.WillSelectNavigationItemCommand = new RecordingCommand(true, _ => commandRan = true);

            var secondToggle = FindToggle(host, second);
            secondToggle.IsChecked = true;

            StaRunner.PumpUntil(
                () => second.IsSelected,
                "the selection proceeds despite the throwing WillSelect handler and command",
                () => $"commandRan={commandRan}");

            Assert.True(commandRan);
            Assert.Same(second, navigation.SelectedItem);
        });
    }

    [Fact]
    public void Rapid_toggles_during_an_async_veto_are_latched_and_the_latest_wins()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var third = new FirstLevelNavigationItem { Label = "Third" };
            var navigation = new SideNavigation { Items = new[] { first, second, third } };

            var (host, _) = Host(navigation);

            // Assigned after realization (see the veto fact): generating the item
            // containers pushes the first toggle's Checked through the funnel, which
            // would otherwise consume the gate before click A below.
            var gate = new TaskCompletionSource<bool>();
            var calls = 0;
            navigation.WillSelectNavigationItemCallbackAsync = (_, _) =>
            {
                calls++;
                return calls == 1 ? gate.Task : Task.FromResult(true);
            };
            try
            {
                var secondToggle = FindToggle(host, second);
                var thirdToggle = FindToggle(host, third);

                secondToggle.IsChecked = true; // click A: in flight at the gate
                thirdToggle.IsChecked = true;  // click B: latched while A is pending
                gate.SetResult(true);

                // Without serialization A would finish last and overwrite B's selection.
                // Binding pushes are dispatcher-mediated and can lag the SelectedItem
                // change by a queue cycle: wait for the whole final visual state, not
                // just the selection, or the toggle asserts race the binding engine.
                StaRunner.PumpUntil(
                    () => ReferenceEquals(navigation.SelectedItem, third)
                        && third.IsSelected && !second.IsSelected
                        && thirdToggle.IsChecked == true && secondToggle.IsChecked == false,
                    "the latched latest request is applied last",
                    () => $"calls={calls}, selectedIsSecond={ReferenceEquals(navigation.SelectedItem, second)}, selectedIsThird={ReferenceEquals(navigation.SelectedItem, third)}, secondIsSelected={second.IsSelected}, thirdIsSelected={third.IsSelected}, secondChecked={secondToggle.IsChecked}, thirdChecked={thirdToggle.IsChecked}, selecting={navigation.GetType().GetField("_isSelectingNavigationItem", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(navigation)}, pending={navigation.GetType().GetField("_hasPendingNavigationRequest", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(navigation)}");
                StaRunner.PumpBackgroundPasses(2);
                Assert.True(third.IsSelected);
                Assert.False(second.IsSelected);
                Assert.True(thirdToggle.IsChecked);
                Assert.False(secondToggle.IsChecked);
                Assert.Equal(
                    DependencyProperty.UnsetValue,
                    secondToggle.ReadLocalValue(ToggleButton.IsCheckedProperty));
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    /// <summary>Round-22 F22-ARCH-07: unloading during the WillSelect callback
    /// (with a second request latched) suppresses the pending selection entirely:
    /// no WillSelect fires after unload and the selection does not move.</summary>
    [Fact]
    public void Unload_during_WillSelect_suppresses_the_latched_pending_selection()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var third = new FirstLevelNavigationItem { Label = "Third" };
            var navigation = new SideNavigation { Items = new[] { first, second, third } };
            var window = new Window { Content = navigation, Width = 900, Height = 600 };
            window.Show();
            try
            {
                StaRunner.PumpUntil(
                    () => navigation.IsLoaded
                        && TryFindToggle(window, second) != null
                        && TryFindToggle(window, third) != null,
                    "the navigation toggles are realized in the shown window");

                var gate = new TaskCompletionSource<bool>();
                var calls = 0;
                var willSelectCount = 0;
                navigation.WillSelectNavigationItem += (_, _) => willSelectCount++;
                navigation.WillSelectNavigationItemCallbackAsync = (_, _) =>
                {
                    calls++;
                    return calls == 1 ? gate.Task : Task.FromResult(true);
                };

                var secondToggle = TryFindToggle(window, second)!;
                var thirdToggle = TryFindToggle(window, third)!;
                secondToggle.IsChecked = true; // click A: in flight at the gate
                thirdToggle.IsChecked = true;  // click B: latched while A is pending

                window.Content = null;
                StaRunner.PumpUntil(() => !navigation.IsLoaded, "the navigation unloads");

                gate.SetResult(true);
                StaRunner.PumpUntil(
                    () => (bool)navigation.GetType().GetField("_isSelectingNavigationItem", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(navigation)! == false,
                    "the selection pump drained",
                    () => $"willSelect={willSelectCount}, calls={calls}");
                StaRunner.PumpBackgroundPasses(2);

                Assert.Equal(1, willSelectCount);
                Assert.Same(first, navigation.SelectedItem);
                Assert.True(first.IsSelected);
                Assert.False(second.IsSelected);
                Assert.False(third.IsSelected);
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
    public void Rail_item_with_a_pack_icon_gets_the_generic_toggle_name_without_mutating_label()
    {
        StaRunner.Run(() =>
        {
            var item = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var rail = new NavigationRail { Items = new[] { item } };

            var (host, _) = Host(rail);
            try
            {
                var toggle = FindToggle(host, item);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1",
                    "the rail toggle name is the localized generic name, not the raw enum identifier",
                    () => $"name='{AutomationProperties.GetName(toggle)}' label='{item.Label}'");
                Assert.Null(item.Label);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Rail_item_with_an_unnamed_framework_element_icon_gets_the_generic_toggle_name()
    {
        StaRunner.Run(() =>
        {
            var item = new FirstLevelNavigationItem { Icon = new Border() };
            var rail = new NavigationRail { Items = new[] { item } };

            var (host, _) = Host(rail);
            try
            {
                var toggle = FindToggle(host, item);
                StaRunner.PumpBackgroundPasses(2);

                // No meaningful name exists: the toggle falls back to the localized generic
                // positional name (round-13 F13-A11Y-01) and the model is not mutated.
                Assert.Null(item.Label);
                Assert.Equal("Navigation item 1 of 1", AutomationProperties.GetName(toggle));
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void SideNavigation_labelless_items_get_synthesized_toggle_names()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var second = new FirstLevelNavigationItem { Icon = PackIconKind.Settings };
            var navigation = new SideNavigation { Items = new[] { first, second } };

            var (host, _) = Host(navigation);
            try
            {
                var firstToggle = FindToggle(host, first);
                var secondToggle = FindToggle(host, second);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(firstToggle) == "Navigation item 1 of 2"
                        && AutomationProperties.GetName(secondToggle) == "Navigation item 2 of 2",
                    "label-less SideNavigation items get synthesized positional names",
                    () => $"first='{AutomationProperties.GetName(firstToggle)}' second='{AutomationProperties.GetName(secondToggle)}'");
                Assert.Null(first.Label);
                Assert.Null(second.Label);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Hook_only_SideNavigation_subclass_gets_synthesized_names_from_the_hook()
    {
        StaRunner.Run(() =>
        {
            var item = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var navigation = new HookOnlySideNavigation { Items = new[] { item } };
            // The theme carries no "Crystal.HookOnlySideNavigation" style for the Host
            // fallback to find by type name, so point the subclass at the base style.
            navigation.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.SideNavigation");

            var (host, _) = Host(navigation);
            try
            {
                var toggle = FindToggle(host, item);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1",
                    "hook-only subclass: HookSideContainers triggers the synthesized-name pass (round-26 F26-ARCH-06)",
                    () => $"name='{AutomationProperties.GetName(toggle)}' label='{item.Label}'");
                Assert.Null(item.Label);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void SideNavigation_real_label_and_authored_toggle_name_win_over_synthesized_name()
    {
        StaRunner.Run(() =>
        {
            var item = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var navigation = new SideNavigation { Items = new[] { item } };

            var (host, _) = Host(navigation);
            try
            {
                var toggle = FindToggle(host, item);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1",
                    "initial synthesized name for the label-less side item");

                item.Label = "Home page";
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(toggle) == "Home page",
                    "a real label supersedes the synthesized name");

                AutomationProperties.SetName(toggle, "Authored name");
                item.Label = "Other label";
                StaRunner.PumpBackgroundPasses(3);
                Assert.Equal("Authored name", AutomationProperties.GetName(toggle));
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }


    [Fact]
    public void SideNavigation_mixed_realized_and_ghost_items_stop_retries_and_trace()
    {
        StaRunner.Run(() =>
        {
            var listener = new CollectingTraceListener();
            var realized = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var ghost = new FirstLevelNavigationItem { Icon = PackIconKind.Settings };
            var navigation = new SideNavigation { Items = new[] { realized } };

            var (host, _) = Host(navigation);
            try
            {
                var toggle = FindToggle(host, realized);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1",
                    "the realized item gets its synthesized name");

                Trace.Listeners.Add(listener);
                try
                {
                    navigation.Items = new object[] { realized, ghost };

                    // Drain the bounded retry synchronously: no layout runs between
                    // passes, so the ghost container stays ungenerated (its toggle
                    // stays missing) while the realized item is found on every pass.
                    for (var i = 0; i < 30; i++)
                    {
                        SetSideRetryScheduled(navigation, false);
                        navigation.ApplySynthesizedSideNames();
                    }
                }
                finally
                {
                    Trace.Listeners.Remove(listener);
                }

                Assert.Contains(listener.Messages, m => m.Contains("a SideNavigation toggle stayed unrealized"));
                host.UpdateLayout();
                StaRunner.PumpBackgroundPasses(3);
                var updatedToggle = FindToggle(host, realized);
                Assert.Equal("Navigation item 1 of 2", AutomationProperties.GetName(updatedToggle));

                // Round-24 F24-A11Y-01: the realized pass above reset the retry counter
                // and the traced flag, so a second ghost cohort draining its own bounded
                // retries must trace again instead of exhausting silently.
                var secondListener = new CollectingTraceListener();
                var secondGhost = new FirstLevelNavigationItem { Icon = PackIconKind.Settings };
                Trace.Listeners.Add(secondListener);
                try
                {
                    navigation.Items = new object[] { realized, ghost, secondGhost };
                    for (var i = 0; i < 30; i++)
                    {
                        SetSideRetryScheduled(navigation, false);
                        navigation.ApplySynthesizedSideNames();
                    }
                }
                finally
                {
                    Trace.Listeners.Remove(secondListener);
                }

                Assert.Contains(secondListener.Messages, m => m.Contains("a SideNavigation toggle stayed unrealized"));
            }
            finally
            {
            }
        });
    }

    [Fact]
    public void NavigationRail_mixed_realized_and_ghost_items_stop_retries_and_trace()
    {
        StaRunner.Run(() =>
        {
            var listener = new CollectingTraceListener();
            var realized = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var ghost = new FirstLevelNavigationItem { Icon = PackIconKind.Settings };
            var rail = new NavigationRail { Items = new[] { realized } };

            var (host, _) = Host(rail);
            try
            {
                var toggle = FindToggle(host, realized);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1",
                    "the realized rail item gets its synthesized name");

                Trace.Listeners.Add(listener);
                try
                {
                    rail.Items = new object[] { realized, ghost };

                    // Drain the bounded retry synchronously: no layout runs between
                    // passes, so the ghost container stays ungenerated (its toggle
                    // stays missing) while the realized item is found on every pass.
                    for (var i = 0; i < 30; i++)
                    {
                        SetSideRetryScheduled(rail, false);
                        rail.ApplySynthesizedSideNames();
                    }
                }
                finally
                {
                    Trace.Listeners.Remove(listener);
                }

                Assert.Contains(listener.Messages, m => m.Contains("a NavigationRail toggle stayed unrealized"));
                host.UpdateLayout();
                StaRunner.PumpBackgroundPasses(3);
                var updatedToggle = FindToggle(host, realized);
                Assert.Equal("Navigation item 1 of 2", AutomationProperties.GetName(updatedToggle));
            }
            finally
            {
            }
        });
    }

    [Fact]
    public void Direct_IsSelected_writes_are_reconciled_into_SelectedItem()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = new SideNavigation { Items = new[] { first, second } };
            var (host, _) = Host(navigation);
            try
            {
                Assert.Same(first, navigation.SelectedItem);

                second.IsSelected = true;
                StaRunner.PumpUntil(
                    () => ReferenceEquals(navigation.SelectedItem, second) && !first.IsSelected,
                    "selecting an item directly adopts it and unselects the previous one");

                second.IsSelected = false;
                StaRunner.PumpUntil(
                    () => navigation.SelectedItem is null,
                    "deselecting the selected item directly clears the selection");
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void A_toggle_inside_item_content_is_not_selection_input()
    {
        StaRunner.Run(() =>
        {
            var inner = new ToggleButton { Content = "inner" };
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second", Icon = inner };
            var navigation = new SideNavigation { Items = new[] { first, second } };
            var (host, _) = Host(navigation);
            try
            {
                Assert.Same(first, navigation.SelectedItem);

                inner.IsChecked = true;
                StaRunner.PumpBackgroundPasses(2);

                Assert.Same(first, navigation.SelectedItem);
                Assert.True(first.IsSelected);
                Assert.False(second.IsSelected);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void The_select_command_rejects_non_selectable_items()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var header = new FirstLevelNavigationItem { Label = "Header", IsSelectable = false };
            var navigation = new SideNavigation { Items = new INavigationItem[] { first, header } };
            var (host, _) = Host(navigation);
            try
            {
                var willSelectCount = 0;
                navigation.WillSelectNavigationItem += (_, _) => willSelectCount++;

                SideNavigationCommands.SelectNavigationItemCommand.Execute(header, navigation);
                StaRunner.PumpBackgroundPasses(2);

                Assert.Same(first, navigation.SelectedItem);
                Assert.Equal(0, willSelectCount);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Rail_direct_IsSelected_writes_are_reconciled_into_SelectedItem()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var rail = new NavigationRail { Items = new[] { first, second } };
            var (host, _) = Host(rail);
            try
            {
                Assert.Same(first, rail.SelectedItem);

                second.IsSelected = true;
                StaRunner.PumpUntil(
                    () => ReferenceEquals(rail.SelectedItem, second) && !first.IsSelected,
                    "a direct IsSelected write on the rail adopts the item and unselects the previous one");
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Rail_skips_null_and_wrong_type_entries_instead_of_throwing()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var rail = new NavigationRail { Items = new object[] { null!, "not-an-item", first } };
            var (host, _) = Host(rail);
            try
            {
                Assert.Same(first, rail.SelectedItem);
                Assert.NotNull(FindToggle(host, first));
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Non_selectable_items_cannot_become_the_selection_from_any_entry_point()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var header = new FirstLevelNavigationItem { Label = "Header", IsSelectable = false };
            var navigation = new SideNavigation { Items = new INavigationItem[] { first, header } };
            var (host, _) = Host(navigation);
            try
            {
                Assert.Same(first, navigation.SelectedItem);

                header.IsSelected = true;
                StaRunner.PumpUntil(() => !header.IsSelected, "the stray IsSelected write on a non-selectable item is cleared");
                Assert.Same(first, navigation.SelectedItem);

                navigation.SelectedItem = header;
                StaRunner.PumpBackgroundPasses(2);
                Assert.Same(first, navigation.SelectedItem);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Command_path_selection_is_serialized_latest_wins()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var third = new FirstLevelNavigationItem { Label = "Third" };
            var navigation = new SideNavigation { Items = new[] { first, second, third } };
            var (host, _) = Host(navigation);
            try
            {
                var gate = new TaskCompletionSource<bool>();
                navigation.WillSelectNavigationItemCallbackAsync = (_, next) =>
                    ReferenceEquals(next, second) ? gate.Task : Task.FromResult(true);

                SideNavigationCommands.SelectNavigationItemCommand.Execute(second, navigation);
                StaRunner.PumpBackgroundPasses(2);
                Assert.Same(first, navigation.SelectedItem);

                // Latched behind the in-flight veto check: must not apply immediately
                // (the pre-fix command path applied it, then the slow first click won last).
                SideNavigationCommands.SelectNavigationItemCommand.Execute(third, navigation);
                StaRunner.PumpBackgroundPasses(2);
                Assert.Same(first, navigation.SelectedItem);

                gate.SetResult(true);
                StaRunner.PumpUntil(
                    () => ReferenceEquals(navigation.SelectedItem, third),
                    "the latched latest request applies after the in-flight one settles");
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void IsSelectable_runtime_change_reaches_the_realized_toggle()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = new SideNavigation { Items = new[] { first, second } };
            var (host, _) = Host(navigation);
            try
            {
                var toggle = FindToggle(host, second);
                Assert.True(toggle.IsEnabled);

                second.IsSelectable = false;
                StaRunner.PumpUntil(() => !toggle.IsEnabled, "the toggle follows the IsSelectable change");
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }


    [Fact]
    public void Selected_item_becoming_non_selectable_clears_the_selection()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = new SideNavigation { Items = new[] { first, second } };
            var (host, _) = Host(navigation);
            try
            {
                Assert.Same(first, navigation.SelectedItem);

                first.IsSelectable = false;
                StaRunner.PumpUntil(
                    () => navigation.SelectedItem is null && !first.IsSelected,
                    "disabling the selected item clears the selection instead of holding a disabled selected item");
                Assert.NotEqual(true, FindToggle(host, first).IsChecked);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Rejected_programmatic_selection_after_runtime_disable_neither_recurses_nor_refires()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var header = new FirstLevelNavigationItem { Label = "Header", IsSelectable = false };
            var navigation = new SideNavigation { Items = new INavigationItem[] { first, header } };
            var (host, _) = Host(navigation);
            try
            {
                var selections = 0;
                navigation.NavigationItemSelected += (_, _) => selections++;
                Assert.Same(first, navigation.SelectedItem);

                // Benign restore: assigning the header keeps the selection and must not
                // re-fire NavigationItemSelected for the restored previous item.
                navigation.SelectedItem = header;
                StaRunner.PumpBackgroundPasses(2);
                Assert.Same(first, navigation.SelectedItem);
                Assert.Equal(0, selections);

                // Runtime-disable the selected item (selection clears), then assign the
                // header again: the previous value is now non-selectable too, so the restore
                // must clear instead of ping-ponging between the two (round-13 F13-CMP-01).
                first.IsSelectable = false;
                StaRunner.PumpUntil(() => navigation.SelectedItem is null, "the runtime-disabled selection clears");
                navigation.SelectedItem = header;
                StaRunner.PumpBackgroundPasses(2);
                Assert.Null(navigation.SelectedItem);
                Assert.False(header.IsSelected);
                Assert.Equal(0, selections);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Observable_collections_of_concrete_items_react_to_add_and_remove()
    {
        StaRunner.Run(() =>
        {
            var first = new NavigationItem { Label = "First", IsSelected = true };
            var second = new NavigationItem { Label = "Second" };
            var items = new System.Collections.ObjectModel.ObservableCollection<NavigationItem> { first };
            var navigation = new SideNavigation { Items = items };
            var (host, _) = Host(navigation);
            try
            {
                // Host() reassigns a realized copy; put the live collection back so the
                // INotifyCollectionChanged subscription path is the one under test.
                navigation.Items = items;
                StaRunner.PumpBackgroundPasses(2);
                Assert.Same(first, navigation.SelectedItem);
                Assert.NotNull(TryFindToggle(host, first));

                items.Add(second);
                StaRunner.PumpUntil(() => TryFindToggle(host, second) is not null, "the added concrete-type item appears without rebuilding the host");
                Assert.Same(first, navigation.SelectedItem);

                items.Remove(first);
                StaRunner.PumpUntil(
                    () => navigation.SelectedItem is null && TryFindToggle(host, first) is null,
                    "removing the selected item clears the selection and the toggle");
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Rail_observable_collection_reacts_to_add_and_remove_with_renumbered_names()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var second = new FirstLevelNavigationItem { Icon = PackIconKind.Settings };
            var items = new System.Collections.ObjectModel.ObservableCollection<FirstLevelNavigationItem> { first };
            var rail = new NavigationRail { Items = items };
            var (host, _) = Host(rail);
            try
            {
                rail.Items = items;
                StaRunner.PumpBackgroundPasses(2);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(FindToggle(host, first)) == "Navigation item 1 of 1",
                    "initial generic name");

                items.Add(second);
                StaRunner.PumpUntil(
                    () => TryFindToggle(host, second) is not null
                        && AutomationProperties.GetName(TryFindToggle(host, second)!) == "Navigation item 2 of 2"
                        && AutomationProperties.GetName(FindToggle(host, first)) == "Navigation item 1 of 2",
                    "add re-runs InitItems and renumbers the positional names");

                items.Remove(second);
                StaRunner.PumpUntil(
                    () => AutomationProperties.GetName(FindToggle(host, first)) == "Navigation item 1 of 1",
                    "remove renumbers back");
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Rail_synthesized_name_follows_label_and_icon_changes()
    {
        StaRunner.Run(() =>
        {
            var item = new FirstLevelNavigationItem { Icon = PackIconKind.Accessibility };
            var rail = new NavigationRail { Items = new[] { item } };
            var (host, _) = Host(rail);
            try
            {
                var toggle = FindToggle(host, item);
                StaRunner.PumpUntil(() => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1", "initial generic name for the enum icon");

                item.Label = "Home page";
                StaRunner.PumpUntil(() => AutomationProperties.GetName(toggle) == "Home page", "a real label supersedes the synthesized name");

                item.Label = null;
                StaRunner.PumpUntil(() => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1", "clearing the label re-synthesizes the generic name");

                item.Icon = "Dashboard";
                StaRunner.PumpUntil(() => AutomationProperties.GetName(toggle) == "Dashboard", "an icon change re-synthesizes (authored string icon wins)");

                var namedIcon = new Border();
                AutomationProperties.SetName(namedIcon, "Cases");
                item.Icon = namedIcon;
                StaRunner.PumpUntil(() => AutomationProperties.GetName(toggle) == "Cases", "a named element icon wins after the swap");

                item.Icon = null;
                StaRunner.PumpUntil(() => AutomationProperties.GetName(toggle) == "Navigation item 1 of 1", "removing the icon falls back to the generic name");
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    [Fact]
    public void Rail_item_shapes_without_meaningful_names_get_the_generic_toggle_name()
    {
        StaRunner.Run(() =>
        {
            var templateFactory = new FrameworkElementFactory(typeof(Border));
            var imageItem = new FirstLevelNavigationItem { Icon = new BitmapImage() };
            var noneItem = new FirstLevelNavigationItem { Icon = PackIconKind.None };
            var missingItem = new FirstLevelNavigationItem();
            var templateItem = new FirstLevelNavigationItem
            {
                IconTemplate = new DataTemplate { VisualTree = templateFactory },
            };
            var rail = new NavigationRail { Items = new[] { imageItem, noneItem, missingItem, templateItem } };
            var (host, _) = Host(rail);
            try
            {
                var items = new[] { imageItem, noneItem, missingItem, templateItem };
                for (var i = 0; i < items.Length; i++)
                {
                    var toggle = FindToggle(host, items[i]);
                    var expected = $"Navigation item {i + 1} of 4";
                    StaRunner.PumpUntil(
                        () => AutomationProperties.GetName(toggle) == expected,
                        $"shape {i} falls back to the generic positional name");
                }

                Assert.All(items, item => Assert.Null(item.Label));
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    /// <summary>Round-14 F14-CMP-03: a SelectedItem assigned before Items (the usual MVVM
    /// binding order) is adopted by InitItems instead of being silently cleared.</summary>
    [Fact]
    public void Preset_SelectedItem_survives_Items_assignment()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First" };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var navigation = new SideNavigation();
            navigation.SelectedItem = second;
            navigation.Items = new[] { first, second };
            var (host, _) = Host(navigation);
            try
            {
                Assert.Same(second, navigation.SelectedItem);
                Assert.True(second.IsSelected);
                Assert.False(first.IsSelected);

                var toggle = FindToggle(host, second);
                StaRunner.PumpUntil(() => toggle.IsChecked == true, "the preset item's toggle is checked");

                var third = new FirstLevelNavigationItem { Label = "Third" };
                navigation.Items = new object[] { first, second, third };
                StaRunner.PumpBackgroundPasses(2);

                Assert.Same(second, navigation.SelectedItem);
                Assert.True(second.IsSelected);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    /// <summary>Round-14 F14-CMP-03 (rail): the same preset adoption holds in the
    /// NavigationRail InitItems override.</summary>
    [Fact]
    public void Rail_preset_SelectedItem_survives_Items_assignment()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First" };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var rail = new NavigationRail();
            rail.SelectedItem = second;
            rail.Items = new[] { first, second };
            var (host, _) = Host(rail);
            try
            {
                Assert.Same(second, rail.SelectedItem);
                Assert.True(second.IsSelected);
                Assert.False(first.IsSelected);
                Assert.NotNull(FindToggle(host, second));
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    /// <summary>Round-14 F14-CMP-04: re-templating swaps the items control without a
    /// reload; OnApplyTemplate must fill the new control from the current Items (and, for
    /// the rail, re-run its InitItems so the generator hook moves to the new control).</summary>
    [Fact]
    public void Re_template_fills_the_new_items_control()
    {
        StaRunner.Run(() =>
        {
            var first = new FirstLevelNavigationItem { Label = "First", IsSelected = true };
            var second = new FirstLevelNavigationItem { Label = "Second" };
            var rail = new NavigationRail { Items = new[] { first, second } };
            var (host, _) = Host(rail);
            try
            {
                Assert.Same(first, rail.SelectedItem);

                var template = new ControlTemplate(typeof(NavigationRail));
                var rootFactory = new FrameworkElementFactory(typeof(StackPanel));
                var itemsFactory = new FrameworkElementFactory(typeof(ItemsControl));
                itemsFactory.Name = "PART_NavigationItemsControl";
                rootFactory.AppendChild(itemsFactory);
                template.VisualTree = rootFactory;

                rail.Template = template;
                rail.ApplyTemplate();
                host.UpdateLayout();

                var newItemsControl = rail.Template.FindName("PART_NavigationItemsControl", rail) as ItemsControl;
                Assert.NotNull(newItemsControl);
                Assert.Equal(2, newItemsControl!.Items.Count);
                Assert.Same(first, rail.SelectedItem);
            }
            finally
            {
                // Measure/arrange host: nothing was shown, nothing to close.
            }
        });
    }

    /// <summary>Round-20 F20-ARCH-01: an icon-change retry queued before unload must
    /// not re-observe items after the unload generation advances.</summary>
    [Fact]
    public void Rail_icon_retry_queued_before_unload_does_not_reobserve_items()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var item = new FirstLevelNavigationItem { Label = "First", Icon = PackIconKind.Accessibility };
            var rail = new NavigationRail { Items = new[] { item } };
            var window = new Window { Content = rail, Width = 400, Height = 400 };
            var closed = false;
            window.Show();
            try
            {
                ToggleButton? toggle = null;
                StaRunner.PumpUntil(
                    () => (toggle = TryFindToggle(rail, item)) is not null && AutomationProperties.GetName(toggle) == "First",
                    "the toggle shows the label name");

                item.Icon = PackIconKind.Settings;
                window.Close();
                closed = true;
                StaRunner.PumpBackgroundPasses(2);

                // The queued resynthesis must not re-observe the item after unload:
                // a leaked subscription would root the discarded rail for the item's
                // lifetime (round-20 F20-ARCH-01).
                var observedField = typeof(SideNavigation).GetField("_sideObservedItems", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
                Assert.NotNull(observedField);
                var observed = (System.Collections.IEnumerable)observedField!.GetValue(rail)!;
                var reobserved = false;
                foreach (var observedItem in observed)
                {
                    if (ReferenceEquals(observedItem, item))
                    {
                        reobserved = true;
                    }
                }

                Assert.False(reobserved, "the unload must leave the item unobserved");
            }
            finally
            {
                if (!closed)
                {
                    window.Close();
                }
            }
        });
    }
}
