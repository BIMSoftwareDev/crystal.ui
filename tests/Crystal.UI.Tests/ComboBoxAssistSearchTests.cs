using System.Collections;
using System.Windows.Controls;
using Crystal.UI.Controls;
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
            ComboBoxAssist.SetCustomFilter(comboBox, (item, query) => ((string)item).Length == query.Length);

            ComboBoxAssist.SetSearchText(comboBox, "xxxxx");

            Assert.Equal(new[] { "Alpha" }, VisibleTexts(comboBox));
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
}
