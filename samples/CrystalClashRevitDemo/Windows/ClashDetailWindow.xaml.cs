using System.Windows;
using Crystal.UI.Controls;
using CrystalClashRevitDemo.Models;

namespace CrystalClashRevitDemo.Windows;

public partial class ClashDetailWindow : CrystalWindow
{
    public ClashDetailWindow()
    {
        InitializeComponent();
    }

    /// <summary>Opens the card for the selected clash row (round-19 F19-CON-05): the tags,
    /// pair-card headers and ElementId lines follow the row; the body rows below the pair
    /// cards keep the first pair's illustrative content.</summary>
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
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
