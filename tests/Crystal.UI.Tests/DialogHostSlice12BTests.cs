using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-12 DialogHost facts (F12-CMP-03/F12-CMP-09): cancellation completes the Show task
/// as cancelled instead of with a null result, and throwing opened/closing handlers cannot
/// strand a half-open or unclosable dialog. Round-14 facts (F14-CMP-01/F14-CMP-02): one
/// already-open contract for Show and OpenDialogCommand, and no vetoed close parameter
/// leaking into a later bypass close.
/// </summary>
public class DialogHostSlice12BTests
{
    private static DialogHost Realize(DialogHost host)
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var border = new Border { Width = 800, Height = 600, Child = host };
        border.Measure(new Size(800, 600));
        border.Arrange(new Rect(0, 0, 800, 600));
        host.ApplyTemplate();
        if (host.Template is null)
        {
            host.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.DialogHost");
            host.ApplyTemplate();
        }

        border.UpdateLayout();
        return host;
    }


    [Fact]
    public void Cancelled_show_is_canceled_not_completed_with_null()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());
            using var cts = new CancellationTokenSource();

            var showTask = host.ShowInternalAsync("content", null, null, null, cts.Token);
            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");

            cts.Cancel();
            StaRunner.PumpUntil(() => showTask.IsCompleted, "the cancelled show completes");

            Assert.True(showTask.IsCanceled);
            Assert.False(host.IsOpen);
        });
    }

    [Fact]
    public void Throwing_opened_handler_faults_the_show_and_closes_the_dialog()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());

            var showTask = host.ShowInternalAsync(
                "content",
                (_, _) => throw new InvalidOperationException("boom"),
                null,
                null,
                CancellationToken.None);

            StaRunner.PumpUntil(() => showTask.IsCompleted, "the faulted show completes");

            Assert.True(showTask.IsFaulted);
            Assert.Equal("boom", showTask.Exception!.InnerException!.Message);
            Assert.False(host.IsOpen);
        });
    }

    [Fact]
    public void Throwing_closing_handler_cannot_block_the_close()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());

            var showTask = host.ShowInternalAsync(
                "content",
                null,
                (_, _) => throw new InvalidOperationException("close-boom"),
                null,
                CancellationToken.None);
            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");

            host.CurrentSession!.Close("done");
            StaRunner.PumpUntil(() => !host.IsOpen, "the dialog closes despite the throwing closing handler");
            StaRunner.PumpUntil(() => showTask.IsCompleted, "the show task completes after the close");

            Assert.True(showTask.Status == TaskStatus.RanToCompletion, $"status={showTask.Status} exception={showTask.Exception}");
            Assert.Equal("done", showTask.Result);
        });
    }

    [Fact]
    public void Throwing_closed_handler_cannot_strand_the_show_task_or_session()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());

            var showTask = host.ShowInternalAsync(
                "content",
                null,
                null,
                (_, _) => throw new InvalidOperationException("closed-boom"),
                CancellationToken.None);
            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");

            host.CurrentSession!.Close("done");
            StaRunner.PumpUntil(() => showTask.IsCompleted, "the show task completes despite the throwing closed handler");

            Assert.True(showTask.Status == TaskStatus.RanToCompletion, $"status={showTask.Status} exception={showTask.Exception}");
            Assert.Equal("done", showTask.Result);
            Assert.False(host.IsOpen);
            Assert.Null(host.CurrentSession);

            // The host stays reusable: the stranded TCS must not leak into the next show.
            var secondTask = host.ShowInternalAsync("again", null, null, null, CancellationToken.None);
            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens again");
            host.CurrentSession!.Close("two");
            StaRunner.PumpUntil(() => secondTask.IsCompleted, "the second show completes");
            Assert.Equal("two", secondTask.Result);
        });
    }

    /// <summary>Round-14 F14-CMP-01: a second OpenDialogCommand execution must not swap the
    /// content/DataContext under the live session; CanExecute is false while open.</summary>
    [Fact]
    public void OpenDialogCommand_second_open_preserves_the_live_session()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());

            DialogHost.OpenDialogCommand.Execute("A", host);
            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");
            var session = host.CurrentSession;

            Assert.False(DialogHost.OpenDialogCommand.CanExecute("B", host));

            Exception? thrown = null;
            try
            {
                DialogHost.OpenDialogCommand.Execute("B", host);
            }
            catch (Exception ex)
            {
                thrown = ex;
            }

            Assert.True(
                thrown is null || thrown is InvalidOperationException || thrown.InnerException is InvalidOperationException,
                $"unexpected exception: {thrown}");
            Assert.True(host.IsOpen);
            Assert.Equal("A", host.DialogContent);
            Assert.Same(session, host.CurrentSession);
        });
    }

    /// <summary>Round-14 F14-CMP-02: the parameter of a vetoed close is cleared, so a later
    /// close that bypasses InternalClose completes the Show task with null, not "vetoed".</summary>
    [Fact]
    public void Vetoed_close_parameter_does_not_leak_into_a_later_bypass_close()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());

            var showTask = host.ShowInternalAsync(
                "content",
                null,
                (_, args) => args.Cancel(),
                null,
                CancellationToken.None);
            StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");

            host.CurrentSession!.Close("vetoed");
            StaRunner.PumpUntil(
                () => host.IsOpen && host.CurrentSession is { IsEnded: false },
                "the dialog stays open after the veto");

            host.IsOpen = false;
            StaRunner.PumpUntil(() => showTask.IsCompleted, "the show task completes on the bypass close");

            Assert.True(showTask.Status == TaskStatus.RanToCompletion, $"status={showTask.Status} exception={showTask.Exception}");
            Assert.Null(showTask.Result);
        });
    }

    /// <summary>Round-19 F19-A11Y-03: focus restore is judged at dispatch time;
    /// when the invoking element was removed while the dialog was open, focus
    /// falls back to the host instead of firing on the dead element.</summary>
    [Fact]
    public void Restore_focus_falls_back_to_the_host_when_the_invoker_was_removed()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var button = new Button { Content = "Invoke" };
            var panel = new StackPanel { Children = { button } };
            var host = new DialogHost();
            panel.Children.Add(host);
            var window = new Window { Content = panel, Width = 800, Height = 600 };
            window.Show();
            window.Activate();
            try
            {
                StaRunner.PumpUntil(() => button.IsLoaded && host.IsLoaded, "the window content is loaded");
                button.Focus();
                Assert.Same(button, System.Windows.Input.Keyboard.FocusedElement);

                var showTask = host.ShowInternalAsync("content", null, null, null, CancellationToken.None);
                StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");

                panel.Children.Remove(button);
                host.CurrentSession!.Close("done");
                StaRunner.PumpUntil(() => showTask.IsCompleted, "the dialog closes after the invoker was removed");
                StaRunner.PumpUntil(
                    () => ReferenceEquals(System.Windows.Input.Keyboard.FocusedElement, host),
                    "focus falls back to the dialog host");
                Assert.Same(host, System.Windows.Input.Keyboard.FocusedElement);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>Round-20 F20-CMP-10: the focus-in retry stays armed across a
    /// visible->collapsed->visible toggle of the popup target instead of being
    /// consumed by the first visibility notification.</summary>
    [Fact]
    public void Focus_retry_survives_a_visibility_toggle_of_the_popup_target()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var button = new Button { Content = "Inside" };
            var host = new DialogHost();
            var panel = new StackPanel { Children = { host } };
            var window = new Window { Content = panel, Width = 800, Height = 600 };
            window.Show();
            var showTask = host.ShowInternalAsync(button, null, null, null, CancellationToken.None);
            try
            {
                StaRunner.PumpUntil(() => host.IsOpen, "the dialog opens");
                var part = host.Template?.FindName(DialogHost.PopupContentPartName, host) as UIElement;
                Assert.NotNull(part);

                // Re-arm the retry against a collapsed target, then toggle it
                // visible->collapsed->visible across the Input dispatch: the first
                // notification must not consume the one-shot retry.
                part!.Visibility = System.Windows.Visibility.Collapsed;
                host.FocusPopup();
                part.Visibility = System.Windows.Visibility.Visible;
                part.Visibility = System.Windows.Visibility.Collapsed;
                System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(
                    System.Windows.Threading.DispatcherPriority.Input, () => { });
                part.Visibility = System.Windows.Visibility.Visible;

                StaRunner.PumpUntil(
                    () => ReferenceEquals(System.Windows.Input.Keyboard.FocusedElement, button)
                          || ReferenceEquals(System.Windows.Input.Keyboard.FocusedElement, part),
                    "focus lands in the dialog after the visibility toggle");
                host.CurrentSession!.Close("done");
                StaRunner.PumpUntil(() => showTask.IsCompleted, "the dialog closes");
            }
            finally
            {
                window.Close();
            }
        });
    }
}
