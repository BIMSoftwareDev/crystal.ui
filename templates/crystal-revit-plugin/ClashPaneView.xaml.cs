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
        // Pane teardown: cancel any queued/running search, drop its queued entries and
        // close the results window, so a closed pane never leaves a search running
        // against a stale ViewModel. Each step is guarded: a fault in one must not
        // skip the remaining cleanup (the queue removal releases a queued busy state).
        try
        {
            _viewModel.CancelSearch();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
        }

        try
        {
            _viewModel.CloseResultsWindow();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
        }

        try
        {
            _viewModel.RemoveFromHandlerQueue();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
        }
    }
}
