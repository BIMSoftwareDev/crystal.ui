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

    /// <summary>Raised by "Search again"; the pane ViewModel (which created this window) subscribes
    /// and runs the search through the same ExternalEvent recipe as the pane button.</summary>
    public event EventHandler? RescanRequested;

    public ClashResultsWindow()
    {
        // One shared CrystalTheme for the whole Revit session (building a theme costs tens of
        // milliseconds — see docs/PERF.md): merged before InitializeComponent so the XAML StaticResource lookups find it.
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

#pragma warning disable VSTHRD100 // A WPF click handler has to be async void to await the export; the save below is wrapped in try/catch.
    private async void OnExportClick(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = "clashes.csv",
        };

        // Owned by this window: in Revit there is no Application.Current to own the dialog.
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            // The simulated-results disclosure travels with the export: the CSV itself
            // says its rows came from the template stub, so nobody mistakes them for a
            // real collect (round-11 F11-UXW-02).
            var lines = new List<string> { "# Simulated results \u2014 replace ClashScanService with a real collect", "Id,Severity,ElementA,ElementB" };
            foreach (var result in _results)
                lines.Add(string.Join(",", EscapeCsv(result.Id), EscapeCsv(result.Severity), EscapeCsv(result.ElementA), EscapeCsv(result.ElementB)));

            // UTF-8 with BOM: Excel reads it correctly (plain UTF-8 garbles non-ASCII names).
            // Awaited so a large report never freezes the Revit UI thread.
            using (var writer = new StreamWriter(dialog.FileName, append: false, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
            {
                await writer.WriteAsync(string.Join(Environment.NewLine, lines) + Environment.NewLine);
            }
            ShowSnackbar($"Report saved: {Path.GetFileName(dialog.FileName)}", SnackbarKind.Success);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            var detail = ClashPaneViewModel.SearchLogPath is { } logPath
                ? $" Details were written to the clash search log ({logPath})."
                : string.Empty;
            ShowSnackbar($"Could not save the report. Close the file in Excel and try again.{detail}", SnackbarKind.Error);
        }
    }

#pragma warning restore VSTHRD100

    /// <summary>Enables or disables the Export/Rescan actions while a search runs, so a
    /// busy rescan click cannot queue a second concurrent search.</summary>
    internal void SetActionButtonsEnabled(bool enabled)
    {
        ExportButton.IsEnabled = enabled;
        RescanButton.IsEnabled = enabled;
    }

    private static string EscapeCsv(string value)
    {
        // Formula-injection guard: a value opening with =, +, - or @ (element names are
        // model-controlled) would execute as a formula when the CSV opens in a spreadsheet;
        // a leading apostrophe forces text interpretation.
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            value = "'" + value;
        }

        var quote = '"';
        return quote + value.Replace(quote.ToString(), new string(quote, 2)) + quote;
    }

    private void OnRescanClick(object sender, RoutedEventArgs e)
    {
        if (RescanRequested is null)
        {
            // Shown without a ViewModel (no subscriber): say so instead of failing silently.
            ShowSnackbar("Reopen the search from the clash pane to rescan.", SnackbarKind.Warning);
            return;
        }

        RescanRequested.Invoke(this, EventArgs.Empty);
    }
}
