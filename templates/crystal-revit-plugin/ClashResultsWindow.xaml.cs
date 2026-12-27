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

    private bool _exportInProgress;
    private bool _actionsEnabled = true;

    /// <summary>Trace log path injected by the owning ViewModel (round-15 F15-ARCH-03);
    /// names the log in the save-failure sentence, null when logging never started.</summary>
    internal string? SearchLogPath { get; set; }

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
        // Reentrancy guard (round-12 F12-CON-14): disabled from the click until the write
        // finishes (finally below), so a second click cannot start a parallel export.
        _exportInProgress = true;
        ApplyButtonState();
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = "clashes.csv",
        };

        // Owned by this window: in Revit there is no Application.Current to own the dialog.
        if (dialog.ShowDialog(this) != true)
        {
            _exportInProgress = false;
            ApplyButtonState();
            return;
        }

        try
        {
            // The simulated-results disclosure travels with the export: the CSV itself
            // says its rows came from the template stub, so nobody mistakes them for a
            // real collect (round-11 F11-UXW-02).
            // Snapshot at click time, then format off the UI thread over the immutable
            // snapshot (round-15 F15-CON-02): formatting a large report must not freeze
            // the Revit UI thread; only the final write stays awaited here.
            var snapshot = _results;
            var csv = await System.Threading.Tasks.Task.Run(() =>
            {
                var lines = new List<string> { ClashCsvExport.SimulatedHeaderLine, ClashCsvExport.ColumnHeaderLine };
                foreach (var result in snapshot)
                    lines.Add(ClashCsvExport.EscapeRow(result.Id, result.Severity, result.ElementA, result.ElementB));
                return string.Join(Environment.NewLine, lines) + Environment.NewLine;
            });

            // UTF-8 with BOM: Excel reads it correctly (plain UTF-8 garbles non-ASCII names).
            using (var writer = new StreamWriter(dialog.FileName, append: false, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
            {
                await writer.WriteAsync(csv);
            }
            ShowSnackbar($"Report saved: {Path.GetFileName(dialog.FileName)}. These are simulated results from the template stub.", SnackbarKind.Success);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            var detail = SearchLogPath is { } logPath
                ? $" Details were written to the clash search log ({logPath})."
                : string.Empty;
            ShowSnackbar($"Could not save the report.{detail} If the file is open in Excel, close it and try again.", SnackbarKind.Error);
        }
        finally
        {
            // The window may have closed during the write; only re-enable a live one.
            _exportInProgress = false;
            if (IsLoaded)
            {
                // Re-apply the combined gate (ViewModel busy state AND not exporting)
                // instead of forcing enabled (round-15 F15-CON-02).
                ApplyButtonState();
            }
        }
    }

#pragma warning restore VSTHRD100

    /// <summary>Enables or disables the Export/Rescan actions while a search runs, so a
    /// busy rescan click cannot queue a second concurrent search.</summary>
    internal void SetActionButtonsEnabled(bool enabled)
    {
        _actionsEnabled = enabled;
        ApplyButtonState();
    }

    /// <summary>Single owner of the action buttons (round-15 F15-CON-02): enabled only
    /// when the ViewModel allows actions AND no export write is in progress, whichever
    /// writer changed state last.</summary>
    private void ApplyButtonState()
    {
        var enabled = _actionsEnabled && !_exportInProgress;
        ExportButton.IsEnabled = enabled;
        RescanButton.IsEnabled = enabled;
    }

    private void OnRescanClick(object sender, RoutedEventArgs e)
    {
        if (RescanRequested is null)
        {
            // Shown without a ViewModel (no subscriber): say so instead of failing silently.
            ShowSnackbar("Reopen the search from the clash pane to run the clash search again.", SnackbarKind.Warning);
            return;
        }

        RescanRequested.Invoke(this, EventArgs.Empty);
    }
}
