using Autodesk.Revit.UI;
using Crystal.UI.Controls;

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
    private readonly List<ClashPaneViewModel> _pending = [];
    private ExternalEvent? _event;

    /// <summary>The event instance, created once and kept alive for the session.</summary>
    public ExternalEvent Event => _event ??= ExternalEvent.Create(this);

    public string GetName() => "Crystal.UI clash search";

    /// <summary>Captures the target ViewModel for this raise and raises the event.
    /// The capture is per raise (a queue consumed by <see cref="Execute"/>), so a second
    /// raise that Revit denies cannot overwrite the queued first caller's slot — the
    /// denied entry is removed again before returning false.</summary>
    internal bool TryRaiseFor(ClashPaneViewModel viewModel)
    {
        lock (_pending)
        {
            _pending.Add(viewModel);
        }

        var accepted = Event.Raise() == ExternalEventRequest.Accepted;
        if (!accepted)
        {
            RemovePending(viewModel);
        }

        return accepted;
    }

    /// <summary>Drops every queued entry for the ViewModel (pane teardown).</summary>
    internal void RemovePending(ClashPaneViewModel viewModel)
    {
        lock (_pending)
        {
            _pending.RemoveAll(candidate => ReferenceEquals(candidate, viewModel));
        }
    }

    /// <summary>Drops all queued entries (plugin teardown).</summary>
    internal void ClearPending()
    {
        lock (_pending)
        {
            _pending.Clear();
        }
    }

    public void Execute(UIApplication application)
    {
        ClashPaneViewModel? viewModel;
        lock (_pending)
        {
            viewModel = _pending.Count > 0 ? _pending[0] : null;
            if (viewModel is not null)
            {
                _pending.RemoveAt(0);
            }
        }

        if (viewModel is null)
            return;

        try
        {
            if (viewModel.ConsumeCancelRequested())
            {
                viewModel.AbortSearch("Clash search cancelled", SnackbarKind.Warning);
                return;
            }

            if (application.ActiveUIDocument?.Document is null)
            {
                viewModel.AbortSearch("Open a model first, then run the clash search again.");
                return;
            }

            // Phase 1 — API context, synchronous: collect the snapshot the async
            // phase works from. In the template stub the snapshot is just the pane
            // settings; a real plugin reads the model here (FilteredElementCollector).
            var input = viewModel.CaptureInput();

            // Phase 2 — async compute on the snapshot. No Revit API calls past this line:
            // the continuation runs off the Revit UI thread. Observed so a faulted task
            // cannot strand the pane busy (phase 2 also handles its own errors).
            var task = viewModel.ExecuteSearchAsync(input);
            _ = task.ContinueWith(
                finished =>
                {
                    if (finished.IsFaulted)
                    {
                        viewModel.AbortSearch(ClashPaneViewModel.ScanFailedStatus);
                    }
                },
                TaskScheduler.FromCurrentSynchronizationContext());
        }
        catch (Exception)
        {
            viewModel.AbortSearch(ClashPaneViewModel.ScanFailedStatus);
        }
    }
}
