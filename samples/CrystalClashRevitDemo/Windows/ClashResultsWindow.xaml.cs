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
    private readonly List<ClashRow> _allRows;

    // Round-20 F20-UXW-08 follow-up: the golden inventory gate requires an explicit
    // public parameterless constructor (GetConstructor(Type.EmptyTypes)); the
    // optional-parameter constructor alone does not count as one.
    public ClashResultsWindow()
        : this(null, null)
    {
    }

    public ClashResultsWindow(IReadOnlyList<ClashRow>? rows = null, string? runCaption = null)
    {
        InitializeComponent();
        _allRows = (rows ?? DemoClashData.Rows).ToList();
        ResultsGrid.ItemsSource = _allRows;
        ResultsGrid.SelectedIndex = 0;
        // Round-20 F20-UXW-01: every chrome number is computed from the same rows the
        // grid shows, so the summary cards, the footer count and the export tooltips
        // cannot disagree with each other or with the grid.
        TotalClashesValue.Text = _allRows.Count.ToString();
        CriticalValueText.Text = _allRows.Count(row => row.Severity == "Critical").ToString();
        MinorValueText.Text = _allRows.Count(row => row.Severity == "Minor").ToString();
        ResolvedValueText.Text = _allRows.Count(row => row.Status == "Resolved").ToString();
        // Round-21 F21-UXW-02: pairs/subtexts/delta follow the rows actually shown;
        // a subset run hides the previous-run delta instead of claiming full-run
        // numbers, and the delta border never promises model writes.
        PairsCheckedText.Text = $"{_allRows.Count} sample pairs shown";
        ResolvedSubText.Text = "in the rows shown";
        DeltaBorder.Visibility = _allRows.Count == DemoClashData.Rows.Count
            ? Visibility.Visible : Visibility.Collapsed;
        ExportExcelButton.ToolTip = $"Export is not part of the demo \u2014 in a real plugin this exports the {_allRows.Count} rows to Excel.";
        ExportHtmlButton.ToolTip = $"Export is not part of the demo \u2014 in a real plugin this exports the {_allRows.Count} rows as an HTML report.";
        if (runCaption is not null)
        {
            RunCaptionText.Text = runCaption;
        }
    }

    // The toolbar filters the sample rows in place (F13-UXW-03): free text over id and
    // element names, exact status, and grouping by level/severity through the default
    // collection view. Handlers can fire while InitializeComponent is still creating the
    // parts, so every named part is null-checked and the constructor restores the
    // unfiltered state afterwards.
    private void OnFilterChanged(object sender, RoutedEventArgs e)
    {
        if (ResultsGrid is null || SearchBox is null || StatusFilter is null
            || GroupingFilter is null || EmptyFilterText is null || ShowingText is null || DeltaBorder is null || PairsCheckedText is null)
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
        ShowingText.Text = $"Showing {filtered.Count} of {_allRows.Count}";
        PairsCheckedText.Text = filtered.Count == _allRows.Count
            ? $"{_allRows.Count} sample pairs shown"
            : $"Showing {filtered.Count} of {_allRows.Count} sample pairs";
        DeltaBorder.Visibility = filtered.Count == _allRows.Count && _allRows.Count == DemoClashData.Rows.Count
            ? Visibility.Visible : Visibility.Collapsed;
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
        // Round-21 F21-UXW-02: with an empty filter there is no selected row; opening
        // the card anyway would fall back to the C-012 defaults, so refuse with feedback.
        var row = ResultsGrid.SelectedItem as ClashRow;
        if (row is null)
        {
            ShowSnackbar("Select a clash row first — the current filter matches no rows.");
            return;
        }

        new ClashDetailWindow(row) { Owner = this }.ShowDialog();
    }
}
