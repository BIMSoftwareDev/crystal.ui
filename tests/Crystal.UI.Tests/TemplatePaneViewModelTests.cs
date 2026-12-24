#if CRYSTAL_VMTESTS // TemplateHost is referenced on the net8 and net10 legs; the goldens stay net8-only
using System;
using System.Windows.Threading;
using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Execution-level facts for the template pane ViewModel validation (round-11 F11-CON-01:
/// the inverted finite check shipped in the 1.13.0/1.14.0 templates because no test ever
/// executed the validation). The pure rules themselves are pinned by the plain-net8.0
/// suite in tests/Crystal.UI.LogicTests; these facts pin the ViewModel wiring
/// (validation gate, normalized display, fail-fast collect) on windows-latest.
/// </summary>
public class TemplatePaneViewModelTests
{
    [Fact]
    public void Valid_tolerance_passes_validation_and_is_shown_back_normalized()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { Tolerance = "10.50" };

            Assert.True(viewModel.TryValidateInput());
            Assert.Equal("10.5", viewModel.Tolerance);
            Assert.Equal(10.5, viewModel.CaptureInput().Tolerance);
        });
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-1")]
    [InlineData("not-a-number")]
    public void Invalid_tolerance_fails_validation(string tolerance)
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { Tolerance = tolerance };

            Assert.False(viewModel.TryValidateInput());
            Assert.Equal("Invalid tolerance", viewModel.Status);
        });
    }

    [Fact]
    public void CaptureInput_throws_for_an_unvalidated_invalid_tolerance()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { Tolerance = "NaN" };

            Assert.Throws<InvalidOperationException>(() => viewModel.CaptureInput());
        });
    }

    [Fact]
    public void Tolerance_that_the_display_format_would_change_is_kept_as_typed()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { Tolerance = "10.00004" };

            Assert.True(viewModel.TryValidateInput());

            // "0.###" formatting would display (and search) 10 instead of 10.00004: the
            // typed text is kept, and the captured input carries the typed value.
            Assert.Equal("10.00004", viewModel.Tolerance);
            Assert.Equal(10.00004, viewModel.CaptureInput().Tolerance);
        });
    }

    [Fact]
    public void Raise_captures_the_click_time_input_even_if_the_fields_edit_afterwards()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { SetA = "Walls and floors", Tolerance = "10" };
            ClashScanInput? captured = null;
            viewModel.ExternalSearchRaiser = (_, input) =>
            {
                captured = input;
                return false; // denied: the pane falls back to not-busy, never a direct run
            };

            viewModel.ScanCommand.Execute(null);
            viewModel.SetA = "Edited after the click";
            viewModel.Tolerance = "999";

            Assert.NotNull(captured);
            Assert.Equal("Walls and floors", captured!.SetA);
            Assert.Equal(10, captured.Tolerance);
            Assert.False(viewModel.IsBusy);
        });
    }

    [Fact]
    public void Duplicate_phase2_entry_does_not_abort_the_running_search()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel();
            var running = viewModel.ExecuteSearchAsync(viewModel.CaptureInput());
            PumpUntil(() => viewModel.IsBusy, "the first search owns the busy state");

            // Duplicate entry (round-12 F12-CON-01): ignored, the runner keeps ownership.
            var duplicate = viewModel.ExecuteSearchAsync(viewModel.CaptureInput());
            Assert.True(duplicate.IsCompleted);
            Assert.True(viewModel.IsBusy);

            viewModel.CancelSearch();
            PumpUntil(() => running.IsCompleted, "the cancelled first search finishes");
            Assert.False(viewModel.IsBusy);
            Assert.Equal("Clash search cancelled", viewModel.Status);
            Assert.Empty(viewModel.Results);
        });
    }

    [Fact]
    public void Teardown_during_a_run_discards_the_outcome()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel();
            var running = viewModel.ExecuteSearchAsync(viewModel.CaptureInput());
            PumpUntil(() => viewModel.IsBusy, "the search owns the busy state");

            var window = viewModel.Teardown();
            Assert.Null(window);

            PumpUntil(() => running.IsCompleted, "the torn-down search finishes");
            Assert.False(viewModel.IsBusy);
            Assert.Empty(viewModel.Results);
        });
    }

    private static void PumpUntil(Func<bool> condition, string because)
    {
        // A real frame pump (like NavigationFunnelTests): same-thread Invoke would run
        // inline and never drain the queue the async continuations land on.
        var frame = new DispatcherFrame();
        for (var i = 0; i < 250 && !condition(); i++)
        {
            Dispatcher.CurrentDispatcher.BeginInvoke(
                DispatcherPriority.Background,
                () => frame.Continue = false);
            Dispatcher.PushFrame(frame);
            frame.Continue = true;
        }

        Assert.True(condition(), because);
    }
}
#endif
