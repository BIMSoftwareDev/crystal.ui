using System;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Converters;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-15 slice 15-D component facts: PopupBox transition ordering and the
/// no-popup-part peer gate (F15-CMP-14), rail authored-name precedence
/// (F15-CMP-16/F15-A11Y-08), Snackbar live-region text cycling (F15-A11Y-02) and
/// the SharedResourceDictionary copy work budget (F15-ARCH-06).
/// </summary>
public class Slice15DComponentTests
{
    private static void Pump()
    {
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Render, () => { });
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

    private static Border Host(SideNavigation navigation)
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
        return host;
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
        PumpUntil(
            () => TryFindToggle(root, item) != null,
            "the navigation item toggle is realized");
        return TryFindToggle(root, item)!;
    }

    private static void Walk(DependencyObject node, Action<DependencyObject> visit)
    {
        visit(node);
        var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);
        for (var i = 0; i < count; i++)
        {
            Walk(System.Windows.Media.VisualTreeHelper.GetChild(node, i), visit);
        }
    }

    [Fact]
    public void PopupBox_reentrant_close_in_Opened_keeps_event_order()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var box = new PopupBox { Content = new Border { Height = 40 } };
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
            Assert.True(box.HasPopupPart);

            var events = new System.Collections.Generic.List<string>();
            var closedOnce = false;
            box.Opened += (_, _) =>
            {
                events.Add("Opened");
                if (!closedOnce)
                {
                    closedOnce = true;
                    box.IsPopupOpen = false;
                }
            };
            box.Closed += (_, _) => events.Add("Closed");

            box.IsPopupOpen = true;

            Assert.False(box.IsPopupOpen);
            Assert.Equal(new[] { "Opened", "Closed" }, events);
        });
    }

    [Fact]
    public void PopupBox_peer_Expand_without_popup_part_throws_instead_of_reporting_expanded()
    {
        StaRunner.Run(() =>
        {
            var box = new PopupBox { Style = new Style(typeof(PopupBox)) };
            box.ApplyTemplate();
            Assert.False(box.HasPopupPart);

            var peer = new PopupBoxAutomationPeer(box);

            Assert.Throws<ElementNotAvailableException>(() => peer.Expand());
            Assert.False(box.IsPopupOpen);
        });
    }

    [Fact]
    public void Rail_authored_toggle_name_survives_icon_resynthesis()
    {
        StaRunner.Run(() =>
        {
            var item = new FirstLevelNavigationItem { Icon = "Home" };
            var rail = new NavigationRail { Items = new[] { item } };
            var host = Host(rail);

            var toggle = FindToggle(host, item);
            PumpUntil(
                () => AutomationProperties.GetName(toggle) == "Home",
                "the synthesized string-icon name is applied first");

            AutomationProperties.SetName(toggle, "Authored name");
            item.Icon = "Settings";
            Pump();
            Pump();

            Assert.Equal("Authored name", AutomationProperties.GetName(toggle));
        });
    }

    [Fact]
    public void Rail_authored_toggle_name_survives_label_change()
    {
        StaRunner.Run(() =>
        {
            var item = new FirstLevelNavigationItem { Label = "First label" };
            var rail = new NavigationRail { Items = new[] { item } };
            var host = Host(rail);

            var toggle = FindToggle(host, item);
            PumpUntil(
                () => AutomationProperties.GetName(toggle) == "First label",
                "the label name is applied first");

            AutomationProperties.SetName(toggle, "Authored name");
            item.Label = "Second label";
            Pump();

            Assert.Equal("Authored name", AutomationProperties.GetName(toggle));
        });
    }

    [Fact]
    public void Snackbar_activation_cycles_message_text_for_the_live_region()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var message = new SnackbarMessage { Title = "Saved", Content = "Body text" };
            var snackbar = new Snackbar { Message = message };
            var window = new Window { Content = snackbar, Width = 600, Height = 300 };
            window.Show();
            try
            {
                snackbar.SetCurrentValue(Snackbar.IsActiveProperty, true);

                // The cycle empties synchronously, then restores on a Background tick
                // (the ComboBox/DataGrid live-region pattern, F15-A11Y-02).
                Assert.Equal(string.Empty, message.Title);
                Assert.Equal(string.Empty, message.Content);

                PumpUntil(
                    () => Equals(message.Title, "Saved") && Equals(message.Content, "Body text"),
                    "the message text is restored after the announcement cycle");
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static ResourceDictionary BuildDiamond(int depth)
    {
        var current = new ResourceDictionary { ["k"] = "v" };
        for (var i = 0; i < depth; i++)
        {
            var next = new ResourceDictionary();
            next.MergedDictionaries.Add(current);
            next.MergedDictionaries.Add(current);
            current = next;
        }

        return current;
    }

    private static void CopyEntries(ResourceDictionary source, ResourceDictionary target)
    {
        var method = typeof(SharedResourceDictionary).GetMethod(
            "CopyEntries",
            BindingFlags.NonPublic | BindingFlags.Static,
            null,
            new[] { typeof(ResourceDictionary), typeof(ResourceDictionary) },
            null);
        Assert.NotNull(method);
        method!.Invoke(null, new object[] { source, target });
    }

    [Fact]
    public void SharedResourceDictionary_copy_of_a_shallow_diamond_succeeds()
    {
        StaRunner.Run(() =>
        {
            var target = new ResourceDictionary();

            CopyEntries(BuildDiamond(3), target);

            Assert.Equal("v", target["k"]);
        });
    }

    [Fact]
    public void SharedResourceDictionary_copy_of_a_deep_diamond_hits_the_work_budget()
    {
        StaRunner.Run(() =>
        {
            var target = new ResourceDictionary();

            var failure = Assert.Throws<TargetInvocationException>(
                () => CopyEntries(BuildDiamond(18), target));

            var inner = Assert.IsType<InvalidOperationException>(failure.InnerException);
            Assert.Contains("work budget", inner.Message);
        });
    }

#pragma warning disable CS0618 // The obsolete numeric converters are the subject of F15-I18N-03.
    [Fact]
    public void NotZeroConverter_reads_numbers_with_the_supplied_culture()
    {
        var converter = new NotZeroConverter();
        var de = CultureInfo.GetCultureInfo("de-DE");

        Assert.Equal(true, converter.Convert("1,5", typeof(object), null, de));
        Assert.Equal(false, converter.Convert("0,0", typeof(object), null, de));
        Assert.Equal(true, converter.Convert(1.5, typeof(object), null, de));
        Assert.Equal(true, converter.Convert("1.5", typeof(object), null, CultureInfo.InvariantCulture));
        Assert.Null(converter.Convert(true, typeof(object), null, de));
    }

    [Fact]
    public void MathMultipleConverter_reads_numbers_with_the_supplied_culture()
    {
        var converter = new MathMultipleConverter { Operation = MathOperation.Multiply };
        var de = CultureInfo.GetCultureInfo("de-DE");

        var result = converter.Convert(new object[] { "1,5", 2.0 }, typeof(double), null, de);

        Assert.Equal(3.0, result);
    }

    [Fact]
    public void PointValueConverter_reads_numbers_with_the_supplied_culture()
    {
        var converter = new PointValueConverter();
        var de = CultureInfo.GetCultureInfo("de-DE");

        var result = converter.Convert(new object[] { "1,5", "2,5" }, typeof(double), null, de);

        Assert.Equal(new Point(1.5, 2.5), result);
    }
#pragma warning restore CS0618

    [Fact]
    public void Character_counter_formats_through_the_localized_resource_format()
    {
        var converter = new TextBoxCharacterCounterConverter();

        var result = converter.Convert(
            new object[] { "abcd", 10 },
            typeof(string),
            null,
            CultureInfo.InvariantCulture);

        Assert.Equal("4 / 10", result);
    }
}
