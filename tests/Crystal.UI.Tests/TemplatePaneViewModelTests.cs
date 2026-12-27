#if CRYSTAL_VMTESTS // TemplateHost is referenced on the net8 and net10 legs; the goldens stay net8-only
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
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
            Assert.Equal($"Tolerance must be a finite non-negative number in millimetres, got \"{tolerance}\".", viewModel.Status);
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
                return RaiseOutcome.Denied; // denied: the pane falls back to not-busy, never a direct run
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
            Assert.Equal("Clash search cancelled — no results were updated.", viewModel.Status);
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

    [Fact]
    public void Phase2_entered_off_the_ui_thread_hops_to_the_captured_dispatcher()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel();

            // Entered from a threadpool thread: the construction-captured STA dispatcher
            // is used instead of touching UI-bound state here or stranding busy.
            var running = System.Threading.Tasks.Task.Run(() => viewModel.ExecuteSearchAsync(viewModel.CaptureInput()));
            PumpUntil(
                () => running.IsCompleted && !viewModel.IsBusy && viewModel.Status.Contains("complete"),
                "the off-thread entry completes on the captured dispatcher");
        });
    }

    [Fact]
    public void Dispatcher_less_phase2_entry_releases_busy_with_a_failure_outcome()
    {
        StaRunner.Run(() =>
        {
            // Created and entered with no dispatcher anywhere (round-13 F13-CON-04).
            var viewModel = System.Threading.Tasks.Task.Run(() => new ClashPaneViewModel()).Result;
            System.Threading.Tasks.Task.Run(() => viewModel.ScanCommand.Execute(null)).Wait();

            Assert.False(viewModel.IsBusy);
            Assert.Equal("Clash search failed — no results were updated.", viewModel.Status);
        });
    }

    [Fact]
    public void Scan_launch_fault_is_observed_with_a_failure_outcome()
    {
        StaRunner.Run(() =>
        {
            // Deterministic fault injection (round-13 F13-CON-05): validation normalizes
            // "10.50" -> "10.5" through the Tolerance setter; the handler corrupts the value
            // at exactly that notification, so the direct path's CaptureInput() argument
            // throws after validation has passed \u2014 inside the launch, before
            // ExecuteSearchAsync's own try block. The observed helper must turn it into a
            // failure outcome instead of a discarded faulted task.
            var viewModel = new ClashPaneViewModel { Tolerance = "10.50" };
            var mutated = false;
            viewModel.PropertyChanged += (_, e) =>
            {
                if (!mutated && e.PropertyName == nameof(ClashPaneViewModel.Tolerance))
                {
                    mutated = true;
                    viewModel.Tolerance = "abc";
                }
            };

            viewModel.ScanCommand.Execute(null);
            PumpUntil(() => viewModel.Status == "Clash search failed — no results were updated.", "the launch fault announces a failure outcome");
            Assert.True(mutated);
            Assert.False(viewModel.IsBusy);
        });
    }

    [Fact]
    public void Pane_inputs_disable_while_busy_and_reenable_after()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel();
            Assert.True(viewModel.CanEditInputs);

            var canEditNotifications = 0;
            viewModel.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ClashPaneViewModel.CanEditInputs))
                {
                    canEditNotifications++;
                }
            };

            var running = viewModel.ExecuteSearchAsync(viewModel.CaptureInput());
            PumpUntil(() => viewModel.IsBusy, "the search owns the busy state");
            Assert.False(viewModel.CanEditInputs);

            viewModel.CancelSearch();
            PumpUntil(() => running.IsCompleted && !viewModel.IsBusy, "the cancelled search releases busy");
            Assert.True(viewModel.CanEditInputs);
            Assert.True(canEditNotifications >= 2);
        });
    }

    [Fact]
    public void Pane_rearms_a_fresh_viewmodel_after_unload_load_cycle()
    {
        StaRunner.Run(() =>
        {
            var view = new ClashPaneView();
            var host = new Border { Width = 900, Height = 600, Child = view };
            host.Measure(new Size(900, 600));
            host.Arrange(new Rect(0, 0, 900, 600));
            view.ApplyTemplate();
            host.UpdateLayout();

            var first = Assert.IsType<ClashPaneViewModel>(view.DataContext);
            view.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
            Assert.True(first.IsTornDown);

            view.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
            var second = Assert.IsType<ClashPaneViewModel>(view.DataContext);
            Assert.NotSame(first, second);
            Assert.False(second.IsTornDown);

            second.ScanCommand.Execute(null);
            PumpUntil(
                () => !second.IsBusy && second.Status.Contains("complete"),
                "the re-armed pane runs a search again");
        });
    }

    [Fact]
    public void Pane_rearm_preserves_user_state_after_unload_load_cycle()
    {
        StaRunner.Run(() =>
        {
            var view = new ClashPaneView();
            var host = new Border { Width = 900, Height = 600, Child = view };
            host.Measure(new Size(900, 600));
            host.Arrange(new Rect(0, 0, 900, 600));
            view.ApplyTemplate();
            host.UpdateLayout();

            var first = Assert.IsType<ClashPaneViewModel>(view.DataContext);
            first.SetA = "Custom structures";
            first.SetB = "Custom services";
            first.Tolerance = "2.5";
            first.Status = "Custom status";
            first.Results.Add(new ClashResult("C-001", "Critical", "Beam 1", "Duct 1"));

            view.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
            view.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));

            var second = Assert.IsType<ClashPaneViewModel>(view.DataContext);
            Assert.NotSame(first, second);
            Assert.Equal("Custom structures", second.SetA);
            Assert.Equal("Custom services", second.SetB);
            Assert.Equal("2.5", second.Tolerance);
            Assert.Equal("Custom status", second.Status);
            var result = Assert.Single(second.Results);
            Assert.Equal("C-001", result.Id);
        });
    }

    [Fact]
    public void Handler_unavailable_outcome_is_not_reported_as_busy()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel();
            viewModel.ExternalSearchRaiser = (_, _) => throw new InvalidOperationException(
                "SearchHandler is not initialized; call InitializeSearchHandler from OnStartup (Revit UI thread) first.");

            viewModel.ScanCommand.Execute(null);

            Assert.False(viewModel.IsBusy);
            Assert.Equal("The clash search handler is not available (the plugin may have stopped).", viewModel.Status);
        });
    }

    [Fact]
    public void Unavailable_outcome_is_not_reported_as_busy()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel();
            viewModel.ExternalSearchRaiser = (_, _) => RaiseOutcome.Unavailable;

            viewModel.ScanCommand.Execute(null);

            Assert.False(viewModel.IsBusy);
            Assert.Equal("The clash search handler is not available (the plugin may have stopped).", viewModel.Status);
        });
    }

    [Fact]
    public void Faulted_outcome_is_reported_as_scan_failed_not_busy()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel();
            viewModel.ExternalSearchRaiser = (_, _) => RaiseOutcome.Faulted;

            viewModel.ScanCommand.Execute(null);

            Assert.False(viewModel.IsBusy);
            Assert.Equal("Clash search failed — no results were updated.", viewModel.Status);
        });
    }

    [Fact]
    public void CaptureInput_trims_and_unicode_normalizes_set_names()
    {
        StaRunner.Run(() =>
        {
            var viewModel = new ClashPaneViewModel { SetA = "  Cafe\u0301 walls  ", SetB = " Pipes " };

            var input = viewModel.CaptureInput();

            Assert.Equal("Caf\u00e9 walls", input.SetA);
            Assert.Equal("Pipes", input.SetB);
        });
    }

    [Fact]
    public void RestoreStateFrom_maps_a_searching_predecessor_to_ready()
    {
        StaRunner.Run(() =>
        {
            var tornDown = new ClashPaneViewModel { SetA = "Custom sets", Status = "Searching\u2026 42%", Progress = 42 };
            var fresh = new ClashPaneViewModel();

            fresh.RestoreStateFrom(tornDown);

            Assert.Equal("Custom sets", fresh.SetA);
            Assert.Equal("Ready", fresh.Status);
            Assert.Equal(0, fresh.Progress);
        });
    }

    [Fact]
    public void WindowPlacement_save_preserves_other_keys_and_corrupt_file_is_backed_up()
    {
        StaRunner.Run(() =>
        {
            var dir = Path.Combine(Path.GetTempPath(), "crystal-placement-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "window-state.json");
            File.WriteAllText(path, "{\"Other\":{\"Left\":1,\"Top\":2,\"Width\":300,\"Height\":200,\"Maximized\":false}}");
            var placement = new WindowPlacement(dir, "Win1");

            placement.Save(new Window { Width = 400, Height = 300, Left = 10, Top = 20 });

            var saved = File.ReadAllText(path);
            Assert.Contains("\"Other\"", saved);
            Assert.Contains("\"Win1\"", saved);

            File.WriteAllText(path, "{not json");
            Assert.Empty(placement.ReadAll());
            Assert.True(File.Exists(path + ".bak"));
            Assert.Contains("{not json", File.ReadAllText(path + ".bak"));

            Directory.Delete(dir, recursive: true);
        });
    }

    [Fact]
    public void Injected_search_log_path_controls_the_log_promise_in_failure_sentences()
    {
        StaRunner.Run(() =>
        {
            var withLog = new ClashPaneViewModel(null, null, @"C:\logs\clash-search.log");
            Assert.Contains("clash-search.log", withLog.ScanFailedStatus);

            var withoutLog = new ClashPaneViewModel(null, null, null);
            Assert.DoesNotContain("clash-search.log", withoutLog.ScanFailedStatus);
        });
    }

    private static void PumpUntil(Func<bool> condition, string because)
    {
        // A real frame pump (like NavigationFunnelTests): same-thread Invoke would run
        // inline and never drain the queue the async continuations land on. The budget is
        // time-based, not frame-count-based: the simulated service takes ~2.15 s of real
        // Task.Delay time, which a few hundred instantly-pumped frames elapse far under.
        var frame = new DispatcherFrame();
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(15);
        for (var i = 0; !condition() && DateTime.UtcNow < deadline; i++)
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
