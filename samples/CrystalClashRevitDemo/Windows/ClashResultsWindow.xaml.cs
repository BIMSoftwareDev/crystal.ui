using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Crystal.UI.Controls;
using CrystalClashRevitDemo.Models;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashResultsWindow : CrystalWindow
{
    private readonly List<ClashRow> _allRows = DemoClashData.Rows.ToList();

    public ClashResultsWindow()
    {
        InitializeComponent();
        ResultsGrid.ItemsSource = DemoClashData.Rows;
        ResultsGrid.SelectedIndex = 0;
    }

    // The toolbar filters the sample rows in place (F13-UXW-03): free text over id and
    // element names, exact status, and grouping by level/severity through the default
    // collection view. Handlers can fire while InitializeComponent is still creating the
    // parts, so every named part is null-checked and the constructor restores the
    // unfiltered state afterwards.
    private void OnFilterChanged(object sender, RoutedEventArgs e)
    {
        if (ResultsGrid is null || SearchBox is null || StatusFilter is null
            || GroupingFilter is null || EmptyFilterText is null || ShowingText is null)
        {
            return;
        }

        var query = SearchBox.Text.Trim();
        var status = (StatusFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var filtered = _allRows.Where(row =>
            (status is null || status == "All statuses" || row.Status == status)
            && (query.Length == 0
                || row.Id.Contains(query, StringComparison.OrdinalIgnoreCase)
                || row.ElementA.Contains(query, StringComparison.OrdinalIgnoreCase)
                || row.ElementB.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();

        var view = CollectionViewSource.GetDefaultView(filtered);
        view.GroupDescriptions.Clear();
        var grouping = (GroupingFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
        if (grouping == "By level")
        {
            view.GroupDescriptions.Add(new PropertyGroupDescription("Level"));
        }
        else if (grouping == "By severity")
        {
            view.GroupDescriptions.Add(new PropertyGroupDescription("Severity"));
        }

        ResultsGrid.ItemsSource = view;
        EmptyFilterText.Visibility = filtered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        ShowingText.Text = filtered.Count == _allRows.Count
            ? "Showing 7 of 47"
            : $"Showing {filtered.Count} of 7";
        if (filtered.Count > 0)
        {
            ResultsGrid.SelectedIndex = 0;
        }
    }

    private void OnRowDoubleClick(object sender, MouseButtonEventArgs e)
        => OpenDetail();

    private void OnOpenDetailClick(object sender, RoutedEventArgs e)
        => OpenDetail();

    private void OnNewCheckClick(object sender, RoutedEventArgs e)
        => Close();

    private void OpenDetail()
    {
        // In a real plugin the card opens for the selected pair (the ElementId from SelectedItem).
        var row = ResultsGrid.SelectedItem as ClashRow;
        new ClashDetailWindow(row) { Owner = this }.ShowDialog();
    }
}
