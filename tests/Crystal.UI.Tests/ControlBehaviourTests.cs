using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Controls;
using Crystal.UI.Localization;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Behaviour of the composite controls that had no behavioural tests: the dialog host state, the drawer
/// host open/close bookkeeping, and the DataGrid / TreeView assist attached properties.
/// </summary>
public class ControlBehaviourTests
{
    [Fact]
    public void DialogHost_defaults_and_IsOpen_toggle()
    {
        StaRunner.Run(() =>
        {
            var host = new DialogHost();

            Assert.False(host.IsOpen);
            Assert.False(host.CloseOnClickAway);
            Assert.True(host.CloseOnEscape);
            Assert.Null(host.DialogContent);

            host.DialogContent = "hello";
            host.IsOpen = true;
            Assert.True(host.IsOpen);
            Assert.Equal("hello", host.DialogContent);

            host.IsOpen = false;
            Assert.False(host.IsOpen);
        });
    }

    [Fact]
    public void DrawerHost_tracks_which_drawers_are_open()
    {
        StaRunner.Run(() =>
        {
            var host = new DrawerHost();

            Assert.False(host.IsDrawerOpen(Dock.Left));
            Assert.False(host.IsAnyDrawerOpen);

            host.OpenDrawer(Dock.Left);
            Assert.True(host.IsDrawerOpen(Dock.Left));
            Assert.True(host.IsAnyDrawerOpen);
            Assert.False(host.IsDrawerOpen(Dock.Right));

            host.OpenDrawer(Dock.Bottom);
            Assert.True(host.IsDrawerOpen(Dock.Bottom));

            host.ToggleDrawer(Dock.Left);
            Assert.False(host.IsDrawerOpen(Dock.Left));
            Assert.True(host.IsAnyDrawerOpen);

            host.CloseAllDrawers();
            Assert.False(host.IsAnyDrawerOpen);
            Assert.False(host.IsDrawerOpen(Dock.Bottom));
        });
    }

    [Fact]
    public void DataGridAssist_attached_properties_round_trip()
    {
        StaRunner.Run(() =>
        {
            var grid = new DataGrid();

            Assert.Equal(CrystalStrings.DataGridEmptyText, DataGridAssist.GetEmptyText(grid));
            Assert.False(DataGridAssist.GetIsLoading(grid));
            Assert.True(DataGridAssist.GetShowEmptyWhenNoItems(grid));

            DataGridAssist.SetEmptyText(grid, "No clashes");
            Assert.Equal("No clashes", DataGridAssist.GetEmptyText(grid));

            DataGridAssist.SetIsLoading(grid, true);
            Assert.True(DataGridAssist.GetIsLoading(grid));

            DataGridAssist.SetShowEmptyWhenNoItems(grid, false);
            Assert.False(DataGridAssist.GetShowEmptyWhenNoItems(grid));

            var label = new object();
            DataGridAssist.SetLabel(grid, label);
            Assert.Same(label, DataGridAssist.GetLabel(grid));
        });
    }

    [Fact]
    public void TreeViewAssist_checkbox_attached_properties_round_trip()
    {
        StaRunner.Run(() =>
        {
            var tree = new TreeView();

            Assert.False(TreeViewAssist.GetIsCheckBoxVisible(tree));
            Assert.False(TreeViewAssist.GetIsThreeState(tree));
            Assert.False(TreeViewAssist.GetIsCheckBoxCascading(tree));

            TreeViewAssist.SetIsCheckBoxVisible(tree, true);
            TreeViewAssist.SetIsThreeState(tree, true);
            TreeViewAssist.SetIsCheckBoxCascading(tree, true);

            Assert.True(TreeViewAssist.GetIsCheckBoxVisible(tree));
            Assert.True(TreeViewAssist.GetIsThreeState(tree));
            Assert.True(TreeViewAssist.GetIsCheckBoxCascading(tree));
        });
    }

    [Fact]
    public void SideNavigation_starts_with_no_selection()
    {
        StaRunner.Run(() =>
        {
            var navigation = new SideNavigation();

            Assert.Null(navigation.SelectedItem);
            Assert.Null(navigation.Items);
        });
    }
}
