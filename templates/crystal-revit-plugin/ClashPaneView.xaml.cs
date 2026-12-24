using System.Windows;
using System;
using System.Windows.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// The DockablePane content. Revit creates this control on the UI thread the first time the pane is shown.
/// </summary>
public partial class ClashPaneView : UserControl
{
    private readonly ClashPaneViewModel _viewModel = new();

    public ClashPaneView()
    {
        // Revit has no System.Windows.Application (Application.Current == null), so the shared
        // theme is merged into the control's own resources before the XAML is parsed.
        Resources.MergedDictionaries.Add(UiTheme.Shared);
        InitializeComponent();
        DataContext = _viewModel;
        Unloaded += OnUnloaded;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        // Pane teardown (round-12 F12-CON-08), ordered dead-first: Teardown marks the
        // ViewModel dead, detaches the results window, drops queued entries, cancels any
        // running search and disposes the snackbar queue; only then is the (already
        // detached) window closed, so a faulting Close cannot resurrect a search path.
        // Each step is guarded: a fault in one must not skip the remaining cleanup.
        ClashResultsWindow? window = null;
        try
        {
            window = _viewModel.Teardown();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
        }

        try
        {
            window?.Close();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
        }
    }
}
