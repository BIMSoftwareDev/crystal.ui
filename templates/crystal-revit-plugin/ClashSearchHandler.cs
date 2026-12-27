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
    private sealed class PendingRaise(ClashPaneViewModel viewModel, ClashScanInput input)
    {
        internal ClashPaneViewModel ViewModel { get; } = viewModel;

        /// <summary>The input snapshot captured at click time (round-12 F12-CON-02): the
        /// handler execute works from this, never from the pane fields' later values.</summary>
        internal ClashScanInput Input { get; } = input;
    }

    private readonly RaiseQueue<PendingRaise, ClashPaneViewModel> _pending = new(raise => raise.ViewModel);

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

    private readonly object _eventLock = new();

    private bool _disposed; // Volatile.Read/Write only - a volatile modifier adds CS0420 on the by-ref call (F17-CON-07)

    /// <summary>The event instance, created once and kept alive for the session.</summary>
    public ExternalEvent Event
    {
        get
        {
            if (Volatile.Read(ref _disposed))
            {
                throw new InvalidOperationException("ClashSearchHandler is disposed (the plugin stopped); its ExternalEvent no longer exists.");
            }

            lock (_eventLock)
            {
                if (Volatile.Read(ref _disposed))
                {
                    throw new InvalidOperationException("ClashSearchHandler is disposed (the plugin stopped); its ExternalEvent no longer exists.");
                }

                return _event ??= ExternalEvent.Create(this);
            }
        }
    }

    public string GetName() => "Crystal.UI clash search";

    /// <summary>Captures the target ViewModel and its click-time input for this raise, then raises the event.
    /// The capture is per raise (a queue consumed by <see cref="Execute"/>), so a second
    /// raise that Revit denies cannot overwrite the queued first caller's slot — the
    /// denied entry is removed again before returning false.</summary>
    internal RaiseOutcome TryRaiseFor(ClashPaneViewModel viewModel, ClashScanInput input)
    {
        var raise = new PendingRaise(viewModel, input);

        // Add + Raise are atomic under the queue lock (round-12 F12-CON-05): a concurrent
        // raise can no longer interleave between the add and the Raise() call, so the raise
        // Revit accepts always corresponds to the entry at the head of the FIFO. A denied or
        // faulted raise rolls back exactly its own entry inside the same lock acquisition.
        try
        {
            return _pending.AddAndRaise(raise, () => Event.Raise() == ExternalEventRequest.Accepted)
                ? RaiseOutcome.Accepted
                : RaiseOutcome.Denied;
        }
        catch (Exception ex)
        {
            var outcome = RaiseFailureClassifier.Classify(ex);
            if (outcome == RaiseOutcome.Unavailable)
            {
                Trace.TraceWarning($"The clash search handler is not available: {ex.Message}");
            }
            else
            {
                Trace.TraceError(ex.ToString());
            }

            return outcome;
        }
    }

    /// <summary>Drops every queued entry for the ViewModel (pane teardown).</summary>
    internal void RemovePending(ClashPaneViewModel viewModel) => _pending.RemoveAllFor(viewModel);

    /// <summary>Drops all queued entries (plugin teardown).</summary>
    internal void ClearPending() => _pending.Clear();

    /// <summary>Releases the ExternalEvent (plugin teardown, round-14 F14-CON-05): the
    /// event is rooted by Revit for the process lifetime, so abandoning the handler
    /// without disposing leaks one event per in-process plugin reload cycle. After
    /// disposal, raises fail loudly (disposed) instead of recreating a rooted event or
    /// being misreported as a busy denial.</summary>
    internal void DisposeEvent()
    {
        Volatile.Write(ref _disposed, true);
        ExternalEvent? created;
        lock (_eventLock)
        {
            created = _event;
            _event = null;
        }
        try
        {
            created?.Dispose();
        }
        catch (Exception ex)
        {
            Trace.TraceError(ex.ToString());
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
            await AbortOnUiThreadAsync(viewModel);
        }
    }

#pragma warning restore VSTHRD100

    private async Task AbortOnUiThreadAsync(ClashPaneViewModel viewModel)
    {
        // _dispatcher is non-null by construction (the constructor throws otherwise), so
        // there is no "assume UI thread" fallback: off-thread aborts always marshal, and the
        // invocation is awaited/observed by the caller (round-12 F12-CON-07).
        void Abort() => viewModel.AbortSearch("Clash search failed", SnackbarKind.Error, viewModel.ScanFailedStatus);
        try
        {
            if (!_dispatcher.CheckAccess())
            {
                await _dispatcher.InvokeAsync(Abort);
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
        if (!_pending.TryTakeNext(out var raise))
            return;

        var viewModel = raise.ViewModel;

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

            // Phase 1 — API context, synchronous: work from the snapshot captured at click
            // time and carried by this raise entry (round-12 F12-CON-02). In the template
            // stub the snapshot is just the pane settings; a real plugin reads the model
            // here (FilteredElementCollector) from that same snapshot's set names.
            var input = raise.Input;

            // Phase 2 — async compute on the snapshot. No Revit API calls past this line:
            // the continuation runs off the Revit UI thread. Observed so a faulted task
            // cannot strand the pane busy (phase 2 also handles its own errors).
            var task = viewModel.ExecuteSearchAsync(input);
            ObserveSearchAsync(viewModel, task);
        }
        catch (Exception ex)
        {
            Trace.TraceError(ex.ToString());
            viewModel.AbortSearch("Clash search failed", SnackbarKind.Error, viewModel.ScanFailedStatus);
        }
    }
}
