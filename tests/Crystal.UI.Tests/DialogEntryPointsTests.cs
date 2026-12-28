using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Execution facts for the dialog entry points that slice reviews named by
/// reference only (round-19): the DialogSession lifecycle behind
/// DialogHost.Show, CrystalDialogs.ShowModal and CrystalWindows.ShowCrystalDialog.
/// </summary>
public class DialogEntryPointsTests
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
    public void DialogSession_lifecycle_update_close_and_ended_guards()
    {
        StaRunner.Run(() =>
        {
            var host = Realize(new DialogHost());
            var first = new object();
            var showTask = host.ShowInternalAsync(first, null, null, null, CancellationToken.None);
            StaRunner.PumpUntil(() => host.CurrentSession is not null && host.IsOpen, "the dialog session opens");

            var session = host.CurrentSession!;
            Assert.False(session.IsEnded);
            Assert.Same(first, session.Content);

            var second = new object();
            session.UpdateContent(second);
            Assert.Same(second, host.DialogContent);
            Assert.Same(second, session.Content);

            session.Close("result");
            StaRunner.PumpUntil(() => showTask.IsCompleted, "the show task completes after the session closes");

            Assert.Equal("result", showTask.Result);
            Assert.True(session.IsEnded);
            Assert.Throws<InvalidOperationException>(() => session.UpdateContent(first));
            Assert.Throws<InvalidOperationException>(() => session.Close());
        });
    }

    [Fact]
    public void CrystalDialogs_ShowModal_centers_over_owner_and_returns_false_when_closed()
    {
        StaRunner.Run(() =>
        {
            var owner = new Window { Width = 320, Height = 220, Left = 100, Top = 100 };
            owner.Show();
            owner.Activate();
            try
            {
                StaRunner.PumpUntil(() => owner.IsVisible, "the owner window shows");

                var dialog = new Window { Width = 200, Height = 120, Title = "Probe" };
                Dispatcher.CurrentDispatcher.BeginInvoke(
                    DispatcherPriority.Input,
                    new Action(() => dialog.Close()));

                var result = CrystalDialogs.ShowModal(dialog, owner);

                Assert.Same(owner, dialog.Owner);
                Assert.Equal(WindowStartupLocation.CenterOwner, dialog.WindowStartupLocation);
                Assert.False(result);
            }
            finally
            {
                if (owner.IsVisible)
                {
                    owner.Close();
                }
            }
        });
    }

    [Fact]
    public void CrystalDialogs_ShowModal_null_dialog_throws()
    {
        StaRunner.Run(() =>
        {
            var ex = Assert.Throws<ArgumentNullException>(() => CrystalDialogs.ShowModal(null!));
            Assert.Equal("dialog", ex.ParamName);
        });
    }

    [Fact]
    public void CrystalWindows_ShowCrystalDialog_shows_a_dialog_and_returns_its_result()
    {
        StaRunner.Run(() =>
        {
            // Snapshot-diff search (round-19): only a window that appears after this
            // call is ours - a stale dialog left by an earlier test must not absorb
            // the close. Retry the modal close every tick while it stays visible
            // (DialogResult first, Close as fallback): a single Close attempt raced
            // the modal loop startup on the net8/net48 hosts and hung them.
            var before = new System.Collections.Generic.HashSet<Window>();
            foreach (Window existing in Application.Current!.Windows)
            {
                before.Add(existing);
            }

            Window? seen = null;
            var timer = new DispatcherTimer(DispatcherPriority.Normal)
            {
                Interval = TimeSpan.FromMilliseconds(50),
            };
            timer.Tick += (_, _) =>
            {
                if (seen is null)
                {
                    foreach (Window window in Application.Current!.Windows)
                    {
                        if (!before.Contains(window) && window.IsVisible)
                        {
                            seen = window;
                            break;
                        }
                    }

                    if (seen is null)
                    {
                        return;
                    }
                }

                if (!seen.IsVisible)
                {
                    timer.Stop();
                    return;
                }

                try
                {
                    seen.DialogResult = false;
                }
                catch (InvalidOperationException)
                {
                    seen.Close();
                }
            };
            timer.Start();

            bool? result;
            try
            {
                result = CrystalWindows.ShowCrystalDialog("probe message");
            }
            finally
            {
                timer.Stop();
                if (seen is { IsVisible: true })
                {
                    seen.Close();
                }
            }

            Assert.NotNull(seen);
            Assert.False(result);
        });
    }
}
