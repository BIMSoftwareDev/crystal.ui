using System.Windows;
using System;
using System.Windows.Controls;

namespace CrystalRevitPlugin;

/// <summary>
/// The DockablePane content. Revit creates this control on the UI thread the first time the pane is shown.
/// </summary>
public partial class ClashPaneView : UserControl
{
    private ClashPaneViewModel _viewModel;

    private readonly Func<ClashPaneViewModel, ClashScanInput, RaiseOutcome>? _externalSearchRaiser;
    private readonly Action<ClashPaneViewModel>? _pendingRemover;
    private readonly string? _searchLogPath;

    public ClashPaneView()
        : this(null, null, null)
    {
    }

    internal ClashPaneView(
        Func<ClashPaneViewModel, ClashScanInput, RaiseOutcome>? externalSearchRaiser,
        Action<ClashPaneViewModel>? pendingRemover,
        string? searchLogPath)
    {
        _externalSearchRaiser = externalSearchRaiser;
        _pendingRemover = pendingRemover;
        _searchLogPath = searchLogPath;
        _viewModel = new ClashPaneViewModel(externalSearchRaiser, pendingRemover, searchLogPath);
        // Revit has no System.Windows.Application (Application.Current == null), so the shared
        // theme is merged into the control's own resources before the XAML is parsed.
        Resources.MergedDictionaries.Add(UiTheme.Shared);
        InitializeComponent();
        DataContext = _viewModel;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Re-arm (round-13 F13-CON-02): hide/show or dock/float reparenting fires
        // Unloaded/Loaded on this same instance; the torn-down ViewModel (and its disposed
        // snackbar queue) must be replaced or Run would stay dead until Revit restarts.
        // The fresh instance receives the same injected delegates from this view.
        if (_viewModel.IsTornDown)
        {
            // Preserve the user's state across the swap (round-14 F14-CON-03): sets,
            // tolerance, last status and results carry over; only the disposed queue /
            // cancellation machinery is fresh in the new instance.
            var tornDown = _viewModel;
            _viewModel = new ClashPaneViewModel(_externalSearchRaiser, _pendingRemover, _searchLogPath);
            _viewModel.RestoreStateFrom(tornDown);
            DataContext = _viewModel;
        }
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
