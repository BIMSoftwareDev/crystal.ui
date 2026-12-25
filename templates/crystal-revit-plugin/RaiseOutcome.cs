using System;

namespace CrystalRevitPlugin;

/// <summary>
/// Outcome of one ExternalEvent raise attempt (round-15 F15-CON-01). The handler's
/// <c>TryRaiseFor</c> used to collapse every failure to <see langword="false"/>, so a
/// disposed/unavailable handler was misreported to the user as "Revit is busy". The
/// four outcomes keep denial (retry later), unavailable handler (restart the plugin)
/// and unexpected faults (scan failed) apart.
/// </summary>
internal enum RaiseOutcome
{
    /// <summary>Revit accepted the raise; the handler will run phase 1.</summary>
    Accepted,

    /// <summary>Revit denied the raise (an event is already pending): retry later.</summary>
    Denied,

    /// <summary>The handler itself is gone (disposed or never initialized): retrying can
    /// never succeed until the plugin restarts.</summary>
    Unavailable,

    /// <summary>The raise faulted unexpectedly; the scan is reported as failed.</summary>
    Faulted,
}

/// <summary>
/// Maps a raise fault to a <see cref="RaiseOutcome"/> (round-15 F15-CON-01). Pure and
/// Revit-free so the decision runs in the plain-net8.0 logic suite; the handler and the
/// ViewModel's safety net for custom raisers both classify through here, never through
/// ad-hoc substring checks at the call site.
/// </summary>
internal static class RaiseFailureClassifier
{
    /// <summary>Classifies a fault thrown while raising the ExternalEvent.</summary>
    internal static RaiseOutcome Classify(Exception exception)
    {
        if (exception is null)
        {
            throw new ArgumentNullException(nameof(exception));
        }

        if (exception is InvalidOperationException
            && (exception.Message.IndexOf("disposed", StringComparison.Ordinal) >= 0
                || exception.Message.IndexOf("not initialized", StringComparison.Ordinal) >= 0))
        {
            return RaiseOutcome.Unavailable;
        }

        return RaiseOutcome.Faulted;
    }
}
