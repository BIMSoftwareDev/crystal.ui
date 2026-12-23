using System.Windows;
using System.IO;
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

        // Revit 2024 runs on .NET Framework (Environment.Version 4.x): a layered window
        // (AllowsTransparency) has a known price there, so the window uses the plain,
        // non-layered style (docs/REVIT-PLUGIN.md — "Opt-out for net48"). A runtime check,
        // not a preprocessor directive: dotnet templating eats bare ones in generated projects.
        if (Environment.Version.Major < 5)
            Style = (Style)FindResource("Crystal.Window.Square");

        _placement.Restore(this);
        _placement.Track(this);
    }

    private IReadOnlyList<ClashResult> _results = Array.Empty<ClashResult>();

    public void ShowResults(IEnumerable<ClashResult> results)
    {
        _results = results.ToList();
        ResultsGrid.ItemsSource = _results;
    }

    private void OnExportClick(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = "clashes.csv",
        };
        if (dialog.ShowDialog() != true)
            return;

        var lines = new List<string> { "Id,Severity,ElementA,ElementB" };
        foreach (var result in _results)
            lines.Add($"{result.Id},{result.Severity},{EscapeCsv(result.ElementA)},{EscapeCsv(result.ElementB)}");
        File.WriteAllLines(dialog.FileName, lines);
        ShowSnackbar($"Report saved: {Path.GetFileName(dialog.FileName)}", SnackbarKind.Success);
    }

    private static string EscapeCsv(string value)
    {
        var quote = '"';
        return quote + value.Replace(quote.ToString(), new string(quote, 2)) + quote;
    }

    private void OnRescanClick(object sender, RoutedEventArgs e) => _ = RescanAsync();

    private async Task RescanAsync()
    {
        ShowSnackbar("Searching…", SnackbarKind.Loading);
        try
        {
            var found = await new ClashScanService().FindClashesAsync(
                string.Empty, string.Empty, 10, new Progress<double>(), CancellationToken.None);
            ShowResults(found);
            DismissCurrentSnackbar();
            ShowSnackbar($"Clash search complete: {found.Count} clashes", SnackbarKind.Success);
        }
        catch (Exception ex)
        {
            DismissCurrentSnackbar();
            ShowSnackbar("Clash search failed. See the Revit Output window for details.", SnackbarKind.Error);
        }
    }
}
