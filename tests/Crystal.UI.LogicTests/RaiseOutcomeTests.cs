using System;
using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// The raise-outcome decision (round-15 F15-CON-01): a disposed or uninitialized
/// handler must classify as Unavailable — never as the busy denial a retry could
/// clear — while every other fault stays Faulted. Executed on any OS because the
/// classifier is pure.
/// </summary>
public sealed class RaiseOutcomeTests
{
    [Fact]
    public void Disposed_handler_fault_is_unavailable()
    {
        var outcome = RaiseFailureClassifier.Classify(
            new InvalidOperationException("ClashSearchHandler is disposed (the plugin stopped); its ExternalEvent no longer exists."));

        Assert.Equal(RaiseOutcome.Unavailable, outcome);
    }

    [Fact]
    public void Not_initialized_handler_fault_is_unavailable()
    {
        var outcome = RaiseFailureClassifier.Classify(
            new InvalidOperationException("SearchHandler is not initialized; call InitializeSearchHandler from OnStartup first."));

        Assert.Equal(RaiseOutcome.Unavailable, outcome);
    }

    [Fact]
    public void Other_invalid_operation_fault_is_faulted_not_unavailable()
    {
        var outcome = RaiseFailureClassifier.Classify(new InvalidOperationException("something else broke"));

        Assert.Equal(RaiseOutcome.Faulted, outcome);
    }

    [Fact]
    public void Non_invalid_operation_fault_is_faulted()
    {
        Assert.Equal(RaiseOutcome.Faulted, RaiseFailureClassifier.Classify(new ArgumentException("bad raise")));
        Assert.Equal(RaiseOutcome.Faulted, RaiseFailureClassifier.Classify(new TimeoutException("too slow")));
    }

    [Fact]
    public void Null_exception_is_rejected_loudly()
    {
        Assert.Throws<ArgumentNullException>(() => RaiseFailureClassifier.Classify(null!));
    }
}
