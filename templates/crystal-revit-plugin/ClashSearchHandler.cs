using Autodesk.Revit.UI;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;
using System;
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
    private sealed class PendingRaise(ClashPaneViewModel viewModel)
    {
        internal ClashPaneViewModel ViewModel { get; } = viewModel;
    }

    private readonly List<PendingRaise> _pending = [];

    private readonly Dispatcher _dispatcher;

    internal ClashSearchHandler()
    {
        // Captured on the thread that creates the handler \u2014 PluginApplication.OnStartup
        // (the Revit UI thread) creates it via InitializeSearchHandler before any use:
        // fault handling marshals back through it instead of trusting an ambient
        // SynchronizationContext, which TaskScheduler.FromCurrentSynchronizationContext()
        // cannot even be queried for when it is missing (it throws). A dispatcher-less
        // thread is a programming error, never "already on the UI thread".
        _dispatcher = Dispatcher.FromThread(Thread.CurrentThread)
            ?? throw new InvalidOperationException(
                "ClashSearchHandler must be created on the Revit UI thread (Dispatcher.FromThread returned null); create it from PluginApplication.OnStartup.");
    }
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
        var raise = new PendingRaise(viewModel);
        lock (_pending)
        {
            _pending.Add(raise);
        }

        bool accepted;
        try
        {
            accepted = Event.Raise() == ExternalEventRequest.Accepted;
        }
        catch (Exception ex)
        {
            Trace.TraceError(ex.ToString());
            RemoveRaise(raise);
            return false;
        }

        if (!accepted)
        {
            RemoveRaise(raise);
        }

        return accepted;
    }

    /// <summary>Drops exactly this raise's queue entry (a denied or faulted raise must not
    /// delete an earlier accepted entry for the same ViewModel).</summary>
    private void RemoveRaise(PendingRaise raise)
    {
        lock (_pending)
        {
            _pending.Remove(raise);
        }
    }

    /// <summary>Drops every queued entry for the ViewModel (pane teardown).</summary>
    internal void RemovePending(ClashPaneViewModel viewModel)
    {
        lock (_pending)
        {
            _pending.RemoveAll(candidate => ReferenceEquals(candidate.ViewModel, viewModel));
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

#pragma warning disable VSTHRD100 // An observation wrapper has to be async void; the whole body is wrapped in try/catch.
    private async void ObserveSearchAsync(ClashPaneViewModel viewModel, Task task)
    {
        try
        {
            await task.ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            // Phase 2 handles its own errors; an escaped fault is still logged here
            // (phase 1 is where a real collect throws) and releases the busy state.
            Trace.TraceError(ex.ToString());
            AbortOnUiThread(viewModel);
        }
    }

#pragma warning restore VSTHRD100

    private void AbortOnUiThread(ClashPaneViewModel viewModel)
    {
        // _dispatcher is non-null by construction (the constructor throws otherwise), so
        // there is no "assume UI thread" fallback: off-thread aborts always marshal.
        void Abort() => viewModel.AbortSearch("Clash search failed", SnackbarKind.Error, ClashPaneViewModel.ScanFailedStatus);
        try
        {
            if (!_dispatcher.CheckAccess())
            {
                _ = _dispatcher.InvokeAsync(Abort);
            }
            else
            {
                Abort();
            }
        }
        catch (Exception ex)
        {
            Trace.TraceError(ex.ToString());
        }
    }

    public void Execute(UIApplication application)
    {
        ClashPaneViewModel? viewModel;
        lock (_pending)
        {
            viewModel = _pending.Count > 0 ? _pending[0].ViewModel : null;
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
                viewModel.AbortSearch("Clash search cancelled", SnackbarKind.Warning, ClashPaneViewModel.CancelledSnackbarText);
                return;
            }

            if (application.ActiveUIDocument?.Document is null)
            {
                viewModel.AbortSearch("Open a model first", SnackbarKind.Error, "Open a model first, then run the clash search again.");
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
            ObserveSearchAsync(viewModel, task);
        }
        catch (Exception ex)
        {
            Trace.TraceError(ex.ToString());
            viewModel.AbortSearch("Clash search failed", SnackbarKind.Error, ClashPaneViewModel.ScanFailedStatus);
        }
    }
}
