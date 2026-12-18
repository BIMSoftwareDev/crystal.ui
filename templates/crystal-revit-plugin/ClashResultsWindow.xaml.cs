using System.Windows;
using Crystal.UI.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// A modeless results window. It shows two techniques:
/// remembering the window position (WindowPlacement) and Snackbar on CrystalWindow.
/// </summary>
public partial class ClashResultsWindow : CrystalWindow
{
    private readonly WindowPlacement _placement = WindowPlacement.For("ClashResultsWindow");

    public ClashResultsWindow()
    {
        InitializeComponent();

        _placement.Restore(this);
        _placement.Track(this);
    }

    public void ShowResults(IEnumerable<ClashResult> results)
    {
        ResultsGrid.ItemsSource = results;
    }

    private void OnExportClick(object sender, RoutedEventArgs e)
    {
        // In a real plugin this is where the Excel/HTML export goes.
        ShowSnackbar("Report saved: clashes.xlsx", SnackbarKind.Success);
    }

    private void OnRescanClick(object sender, RoutedEventArgs e)
    {
        ShowSnackbar("Re-running the check…", SnackbarKind.Loading);
    }
}
