using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// DockablePane provider: Revit calls <see cref="SetupDockablePane"/> once,
/// when the user first opens the pane.
/// </summary>
public sealed class ClashPaneProvider : IDockablePaneProvider
{
    private readonly Func<ClashPaneViewModel, ClashScanInput, RaiseOutcome>? _externalSearchRaiser;
    private readonly Action<ClashPaneViewModel>? _pendingRemover;
    private readonly string? _searchLogPath;

    public ClashPaneProvider()
        : this(null, null, null)
    {
    }

    /// <summary>Constructor-injected wiring (round-15 F15-ARCH-03): PluginApplication
    /// passes the handler delegates and Trace log path it owns; no process-global slot
    /// is involved anywhere in the chain.</summary>
    internal ClashPaneProvider(
        Func<ClashPaneViewModel, ClashScanInput, RaiseOutcome>? externalSearchRaiser,
        Action<ClashPaneViewModel>? pendingRemover,
        string? searchLogPath)
    {
        _externalSearchRaiser = externalSearchRaiser;
        _pendingRemover = pendingRemover;
        _searchLogPath = searchLogPath;
    }

    public void SetupDockablePane(DockablePaneProviderData data)
    {
        data.FrameworkElement = new ClashPaneView(_externalSearchRaiser, _pendingRemover, _searchLogPath);
        data.InitialState = new DockablePaneState
        {
            DockPosition = DockPosition.Right,
            MinimumWidth = 360,
            MinimumHeight = 480,
        };
        data.VisibleByDefault = true;
    }
}
