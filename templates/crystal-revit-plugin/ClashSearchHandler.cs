using Autodesk.Revit.UI;

namespace CrystalRevitPlugin;

/// <summary>
/// The ExternalEvent entry into the Revit API context for the clash search,
/// following the two-phase pattern (docs/REVIT-PLUGIN.md, "Calling the Revit
/// API from a modeless window"): phase 1 runs here, synchronously, on the Revit
/// UI thread — collect every value the async phase needs (FilteredElementCollector
/// reads need no transaction; a collecting step that writes scopes its own
/// transaction inside phase 1). Phase 2 is pure computation on the snapshot and
/// must not touch the Revit API; if it produces model writes, raise the event
/// again and apply them in a phase-3 handler behind its own transaction.
/// Never commit a transaction around fire-and-forget async work.
/// </summary>
internal sealed class ClashSearchHandler : IExternalEventHandler
{
    private ExternalEvent? _event;

    /// <summary>The pane ViewModel the search reports back to; set by the ViewModel before raising.</summary>
    public ClashPaneViewModel? ViewModel { get; set; }

    /// <summary>The event instance, created once and kept alive for the session.</summary>
    public ExternalEvent Event => _event ??= ExternalEvent.Create(this);

    public string GetName() => "Crystal.UI clash search";

    public void Execute(UIApplication application)
    {
        var viewModel = ViewModel;
        if (viewModel is null)
            return;

        var document = application.ActiveUIDocument?.Document;
        if (document is null)
        {
            _ = viewModel.ExecuteSearchAsync(viewModel.CaptureInput());
            return;
        }

        try
        {
            // Phase 1 — API context, synchronous: collect the snapshot the async
            // phase works from. In the template stub the snapshot is just the pane
            // settings; a real plugin reads the model here (FilteredElementCollector).
            var input = viewModel.CaptureInput();

            // Phase 2 — async compute on the snapshot. No Revit API calls past this line:
            // the continuation runs off the Revit UI thread.
            _ = viewModel.ExecuteSearchAsync(input);
        }
        catch (Exception)
        {
            viewModel.AbortSearch("Clash search failed — no results were updated. Check the selected sets and try again.");
        }
    }
}
