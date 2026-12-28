using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Behavior of the ComboBox search filter: the search text filters the items in place,
/// a custom filter takes over, and clearing the text or disabling the search restores the full list.
/// </summary>
public class ComboBoxAssistSearchTests
{
    private sealed class Item
    {
        public string Name { get; set; } = string.Empty;
    }

    private static int VisibleCount(ComboBox comboBox) => comboBox.Items.Count;

    private static List<string> VisibleTexts(ComboBox comboBox) =>
        comboBox.Items.Cast<object>().Select(i => i is Item item ? item.Name : (string)i).ToList();

    private static ComboBox NewComboBox(System.Collections.IEnumerable itemsSource)
    {
        var comboBox = new ComboBox { ItemsSource = itemsSource };
        ComboBoxAssist.SetIsSearchEnabled(comboBox, true);
        return comboBox;
    }


    private static void PumpBackground()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () => frame.Continue = false);
        Dispatcher.PushFrame(frame);
        frame.Continue = true;
    }

    private static TextBlock? FindEmptyState(ComboBox comboBox)
    {
        var found = (comboBox as System.Windows.Controls.Control)?.Template?.FindName("PART_EmptyState", comboBox) as TextBlock;
        if (found is not null)
        {
            return found;
        }

        TextBlock? Walk(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBlock textBlock &&
                    (textBlock.Name == "PART_EmptyState" || textBlock.Text == Crystal.UI.Localization.CrystalStrings.ComboBoxNotFoundText))
                {
                    return textBlock;
                }

                var nested = Walk(child);
                if (nested is not null)
                {
                    return nested;
                }
            }

            return null;
        }

        return Walk(comboBox);
    }

    [Fact]
    public void Search_text_filters_string_items_case_insensitively()
    {
        StaRunner.Run(() =>
        {
            var comboBox = NewComboBox(new[] { "Alpha", "Beta", "Gamma", "Alpine" });

            ComboBoxAssist.SetSearchText(comboBox, "al");

            Assert.Equal(2, VisibleCount(comboBox));
            Assert.Equal(new[] { "Alpha", "Alpine" }, VisibleTexts(comboBox));
        });
    }

    [Fact]
    public void Clearing_search_text_restores_all_items()
    {
        StaRunner.Run(() =>
        {
            var comboBox = NewComboBox(new[] { "Alpha", "Beta", "Gamma", "Alpine" });

            ComboBoxAssist.SetSearchText(comboBox, "al");
            Assert.Equal(2, VisibleCount(comboBox));

            ComboBoxAssist.SetSearchText(comboBox, string.Empty);

            Assert.Equal(4, VisibleCount(comboBox));
        });
    }

    [Fact]
    public void Search_text_with_no_match_hides_every_item()
    {
        StaRunner.Run(() =>
        {
            var comboBox = NewComboBox(new[] { "Alpha", "Beta", "Gamma" });

            ComboBoxAssist.SetSearchText(comboBox, "zzz");

            Assert.Equal(0, VisibleCount(comboBox));
        });
    }

    [Fact]
    public void Search_filters_by_DisplayMemberPath_when_items_are_objects()
    {
        StaRunner.Run(() =>
        {
            var items = new[]
            {
                new Item { Name = "Duct 200" },
                new Item { Name = "Wall 300" },
                new Item { Name = "Duplicate 200" },
            };
            var comboBox = NewComboBox(items);
            comboBox.DisplayMemberPath = nameof(Item.Name);

            ComboBoxAssist.SetSearchText(comboBox, "200");

            Assert.Equal(new[] { "Duct 200", "Duplicate 200" }, VisibleTexts(comboBox));
        });
    }

    [Fact]
    public void Custom_filter_overrides_the_default_text_match()
    {
        StaRunner.Run(() =>
        {
            var comboBox = NewComboBox(new[] { "Alpha", "Beta", "Gamma" });
            ComboBoxAssist.SetCustomFilter(comboBox, (item, query) => ((string)item).Length == 4);

            ComboBoxAssist.SetSearchText(comboBox, "xxxxx");

            Assert.Equal(new[] { "Beta" }, VisibleTexts(comboBox));
        });
    }

    [Fact]
    public void AutoFilter_off_leaves_the_list_unfiltered()
    {
        StaRunner.Run(() =>
        {
            var comboBox = NewComboBox(new[] { "Alpha", "Beta", "Gamma" });
            ComboBoxAssist.SetAutoFilter(comboBox, false);

            ComboBoxAssist.SetSearchText(comboBox, "al");

            Assert.Equal(3, VisibleCount(comboBox));
        });
    }

    [Fact]
    public void Turning_search_off_clears_the_filter()
    {
        StaRunner.Run(() =>
        {
            var comboBox = NewComboBox(new[] { "Alpha", "Beta", "Gamma" });
            ComboBoxAssist.SetSearchText(comboBox, "al");
            Assert.Equal(1, VisibleCount(comboBox));

            ComboBoxAssist.SetIsSearchEnabled(comboBox, false);

            Assert.Equal(3, VisibleCount(comboBox));
        });
    }

    /// <summary>Round-14 F14-CMP-09: typing a query that filters to zero items cycles the
    /// empty-state live text (empty, then restored on a Background tick) like the
    /// dropdown-open path does, instead of only flipping Collapsed to Visible.</summary>
    [Fact]
    public void Typing_to_zero_results_cycles_the_empty_state_live_text()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var comboBox = NewComboBox(new[] { "Alpha", "Beta", "Gamma" });
            var window = new Window { Width = 500, Height = 400, Content = comboBox };
            window.Show();
            window.Activate();
            try
            {
                StaRunner.PumpUntil(() => comboBox.IsLoaded, "the combo box is loaded");
                comboBox.Focus();

                comboBox.IsDropDownOpen = true;

                TextBlock? emptyState = null;
                StaRunner.PumpUntil(
                    () => (emptyState = FindEmptyState(comboBox)) is not null,
                    "the empty state is realized in the open popup");

                var notFoundText = Crystal.UI.Localization.CrystalStrings.ComboBoxNotFoundText;
                StaRunner.PumpUntil(() => emptyState!.Text == notFoundText, "the empty state text is bound before typing");

                ComboBoxAssist.SetSearchText(comboBox, "zzz");

                Assert.Empty(comboBox.Items);
                Assert.Equal(string.Empty, emptyState.Text);

                StaRunner.PumpUntil(
                    () => emptyState.Visibility == Visibility.Visible && emptyState.Text == notFoundText,
                    "the empty state text is restored on the Background tick");
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-19 F19-UXW-05: both icon-only clear buttons carry a tooltip
    /// matching their automation name (the search clear button lives in the
    /// drop-down template, realized by opening the drop-down).</summary>
    [Fact]
    public void Clear_buttons_carry_tooltips_matching_their_names()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var comboBox = NewComboBox(new[] { "Alpha", "Beta" });
            var window = new Window { Content = comboBox, Width = 400, Height = 200 };
            window.Show();
            window.Activate();
            try
            {
                StaRunner.PumpUntil(() => comboBox.IsLoaded, "the combo box is loaded");

                FrameworkElement? FindNamed(DependencyObject root, string name)
                {
                    var count = VisualTreeHelper.GetChildrenCount(root);
                    for (var i = 0; i < count; i++)
                    {
                        var child = VisualTreeHelper.GetChild(root, i);
                        if (child is FrameworkElement element && element.Name == name)
                        {
                            return element;
                        }

                        var nested = FindNamed(child, name);
                        if (nested is not null)
                        {
                            return nested;
                        }
                    }

                    return null;
                }

                var clearButton = FindNamed(comboBox, "PART_ClearButton");
                Assert.NotNull(clearButton);
                Assert.Equal(Crystal.UI.Localization.CrystalStrings.ControlClear, clearButton!.ToolTip as string);

                comboBox.IsDropDownOpen = true;
                PumpBackground();
                PumpBackground();
                comboBox.UpdateLayout();

                var searchClearButton = FindNamed(comboBox, "PART_SearchClearButton");
                if (searchClearButton is null
                    && comboBox.Template?.FindName("PART_Popup", comboBox) is System.Windows.Controls.Primitives.Popup popup)
                {
                    searchClearButton = popup.Child is DependencyObject popupChild
                        ? FindNamed(popupChild, "PART_SearchClearButton")
                        : null;
                }

                Assert.NotNull(searchClearButton);
                Assert.Equal(Crystal.UI.Localization.CrystalStrings.ComboBoxClearSearch, searchClearButton!.ToolTip as string);
                comboBox.IsDropDownOpen = false;
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-20 F20-CMP-08: the clear-search command honors the same
    /// enabled/readonly gating as the clear command.</summary>
    [Fact]
    public void Clear_search_command_is_gated_when_disabled_or_readonly()
    {
        StaRunner.Run(() =>
        {
            var comboBox = NewComboBox(new[] { "alpha", "beta" });
            ComboBoxAssist.SetSearchText(comboBox, "alp");

            comboBox.IsEnabled = false;
            ComboBoxAssist.ClearSearchCommand.Execute(null, comboBox);
            Assert.Equal("alp", ComboBoxAssist.GetSearchText(comboBox));

            comboBox.IsEnabled = true;
            comboBox.IsReadOnly = true;
            ComboBoxAssist.ClearSearchCommand.Execute(null, comboBox);
            Assert.Equal("alp", ComboBoxAssist.GetSearchText(comboBox));

            comboBox.IsReadOnly = false;
            ComboBoxAssist.ClearSearchCommand.Execute(null, comboBox);
            Assert.Equal(string.Empty, ComboBoxAssist.GetSearchText(comboBox));
        });
    }
}
