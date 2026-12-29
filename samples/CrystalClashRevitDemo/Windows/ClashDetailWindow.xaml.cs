using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Controls;
using CrystalClashRevitDemo.Models;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashDetailWindow : CrystalWindow
{
    public ClashDetailWindow()
    {
        InitializeComponent();
    }

    /// <summary>Opens the card for the selected clash row (round-19 F19-CON-05, body
    /// completed round-20 F20-UXW-02): tags, headers, schematic caption, pair-card rows,
    /// status selection and history line all follow the row; the illustrative comment is
    /// shown only for C-012, other rows state that no comment is recorded.</summary>
    public ClashDetailWindow(ClashRow? row)
        : this()
    {
        if (row is null)
        {
            return;
        }

        SeverityTag.Content = row.Severity;
        SeverityTag.Color = row.Severity == "Critical" ? TagColor.Destructive : TagColor.Warning;
        StatusTag.Content = row.Status;
        IdText.Text = row.ElementIdA.Length > 0 ? $"ID {row.ElementIdA} \u00d7 {row.ElementIdB}" : row.Id;
        ClashTitleText.Text = $"Clash {row.Id}: {row.ElementA} vs {row.ElementB}";
        ClashSubtitleText.Text = $"{row.Level} \u00b7 intersection depth {row.Depth}";
        CardA.Header = $"A \u00b7 {row.ElementA}";
        CardB.Header = $"B \u00b7 {row.ElementB}";
        ElementIdAText.Text = $"ElementId {row.ElementIdA} \u00b7 {row.CategoryA}";
        ElementIdBText.Text = $"ElementId {row.ElementIdB} \u00b7 {row.CategoryB}";
        SchematicCaptionText.Text = row.Depth == "\u2014"
            ? $"\u25cf {row.Id} \u00b7 clearance only"
            : $"\u25cf {row.Id} \u00b7 {row.Depth} intersection";
        if (!(row.CategoryA == "Walls" && row.CategoryB == "Pipes"))
        {
            SchematicCaptionText.Text += " · generic illustrative schematic";
        }

        SchematicDepthText.Text = row.Depth;
        IntersectionText.Text = $"{row.Level} \u00b7 {row.CategoryA} vs {row.CategoryB} \u00b7 depth {row.Depth}";
        WallLabelText.Text = row.CategoryA;
        PipeLabelText.Text = row.CategoryB;
        CardACategoryValue.Text = row.CategoryA;
        CardALevelValue.Text = row.Level;
        CardAElementValue.Text = row.ElementA;
        CardBCategoryValue.Text = row.CategoryB;
        CardBLevelValue.Text = row.Level;
        CardBElementValue.Text = row.ElementB;
        HistoryFoundRun.Text = $"{row.Id} \u00b7 {row.Level} \u00b7 depth {row.Depth} \u2014 sample data row";
        if (row.Id != "C-012")
        {
            CommentBox.Text = "No comment recorded for this pair in the demo data.";
        }
        StatusCombo.SelectedIndex = row.Status switch
        {
            "In progress" => 1,
            "Resolved" => 2,
            _ => 0,
        };
    }

    // Round-21 F21-UXW-08: the header status tag follows the Resolution combo.
    private void OnStatusSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (StatusCombo?.SelectedItem is ComboBoxItem item)
        {
            StatusTag.Content = item.Content?.ToString();
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
