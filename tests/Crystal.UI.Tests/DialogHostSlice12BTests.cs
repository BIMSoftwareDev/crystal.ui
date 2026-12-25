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
/// strand a half-open or unclosable dialog.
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

    private static void PumpUntil(Func<bool> condition, string because)
    {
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

    [Fact]
    public void Cancelled_show_is_canceled_not_completed_with_null()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());
            using var cts = new CancellationTokenSource();

            var showTask = host.ShowInternalAsync("content", null, null, null, cts.Token);
            PumpUntil(() => host.IsOpen, "the dialog opens");

            cts.Cancel();
            PumpUntil(() => showTask.IsCompleted, "the cancelled show completes");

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

            PumpUntil(() => showTask.IsCompleted, "the faulted show completes");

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
            PumpUntil(() => host.IsOpen, "the dialog opens");

            host.CurrentSession!.Close("done");
            PumpUntil(() => !host.IsOpen, "the dialog closes despite the throwing closing handler");
            PumpUntil(() => showTask.IsCompleted, "the show task completes after the close");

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
            PumpUntil(() => host.IsOpen, "the dialog opens");

            host.CurrentSession!.Close("done");
            PumpUntil(() => showTask.IsCompleted, "the show task completes despite the throwing closed handler");

            Assert.True(showTask.Status == TaskStatus.RanToCompletion, $"status={showTask.Status} exception={showTask.Exception}");
            Assert.Equal("done", showTask.Result);
            Assert.False(host.IsOpen);
            Assert.Null(host.CurrentSession);

            // The host stays reusable: the stranded TCS must not leak into the next show.
            var secondTask = host.ShowInternalAsync("again", null, null, null, CancellationToken.None);
            PumpUntil(() => host.IsOpen, "the dialog opens again");
            host.CurrentSession!.Close("two");
            PumpUntil(() => secondTask.IsCompleted, "the second show completes");
            Assert.Equal("two", secondTask.Result);
        });
    }
}
