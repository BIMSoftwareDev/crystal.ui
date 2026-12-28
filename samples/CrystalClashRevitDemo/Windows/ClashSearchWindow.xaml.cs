using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Controls;
using CrystalClashRevitDemo.Models;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashSearchWindow : CrystalWindow
{
    public ClashSearchWindow()
    {
        InitializeComponent();
    }

    private void OnRunClick(object sender, RoutedEventArgs e)
    {
        // Round-20 F20-UXW-08: the level selector and the name filter are wired —
        // Run opens the results pre-filtered by them instead of always showing the
        // canned rows. The remaining inputs stay disabled (demo dressing only).
        var level = (LevelCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var query = NameFilterBox.Text.Trim();
        var rows = DemoClashData.Rows.Where(row =>
            (level is null || level == "All levels" || row.Level == level)
            && (query.Length == 0
                || row.Id.Contains(query, StringComparison.OrdinalIgnoreCase)
                || row.ElementA.Contains(query, StringComparison.OrdinalIgnoreCase)
                || row.ElementB.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();
        var caption = $"Run 12 Jun \u00b7 09:41 \u2014 set \u201cStructure vs MEP\u201d \u00b7 {(level is null || level == "All levels" ? "all levels" : level.ToLowerInvariant())} \u00b7 clearance 10 mm";
        new ClashResultsWindow(rows, caption) { Owner = this }.ShowDialog();
    }

    private void OnOpenRulesClick(object sender, RoutedEventArgs e)
    {
        new ClashRulesWindow { Owner = this }.ShowDialog();
    }
    private void OnCancelClick(object sender, RoutedEventArgs e) => Close();

}
