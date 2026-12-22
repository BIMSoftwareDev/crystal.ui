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
        // One shared CrystalTheme for the whole Revit session (building a theme costs hundreds of
        // milliseconds): merged before InitializeComponent so the XAML StaticResource lookups find it.
        Resources.MergedDictionaries.Add(UiTheme.Shared);
        InitializeComponent();

#if NETFRAMEWORK
        // Revit 2024 runs on .NET Framework: a layered window (AllowsTransparency) has a known price there,
        // so the window uses the plain, non-layered style (docs/REVIT-PLUGIN.md — "Opt-out for net48").
        Style = (Style)FindResource("Crystal.Window.Square");
#endif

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
