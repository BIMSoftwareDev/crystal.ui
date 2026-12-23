using System.Diagnostics;
using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>Helper methods to show a <c>Snackbar</c> of a window from code without holding a reference to it.</summary>
    public static class SnackbarHelper
    {
        private static readonly DependencyProperty ActiveShowCancellationProperty =
            DependencyProperty.RegisterAttached(
                "ActiveShowCancellation",
                typeof(CancellationTokenSource),
                typeof(SnackbarHelper),
                new PropertyMetadata(null));

        /// <summary>
        /// Finds a <see cref="Snackbar"/> by name in the window and shows it for the given time.
        /// If a <see cref="SnackbarMessageQueue"/> is attached to the <see cref="Snackbar"/> and <paramref name="message"/> is passed,
        /// the message is queued.
        /// </summary>
        /// <param name="window">The window that contains the snackbar.</param>
        /// <param name="snackbarName">The name of the snackbar to show.</param>
        /// <param name="message">The message to show, or null to show the default one.</param>
        /// <param name="kind">The semantic kind of the message.</param>
        /// <param name="milliseconds">The time in milliseconds the message stays visible.</param>
        public static void ShowSnackbar(
            Window window,
            string snackbarName,
            object? message = null,
            SnackbarKind kind = SnackbarKind.Default,
            double milliseconds = 3500)
        {
            if (window is null)
                throw new ArgumentNullException(nameof(window));
            if (string.IsNullOrWhiteSpace(snackbarName))
                throw new ArgumentException("Snackbar name must not be empty.", nameof(snackbarName));

            if (!window.Dispatcher.CheckAccess())
            {
                window.Dispatcher.BeginInvoke(new Action(() => ShowSnackbar(window, snackbarName, message, kind, milliseconds)));
                return;
            }

            if (window.FindName(snackbarName) is not Snackbar snackbar)
                return;

            var duration = TimeSpan.FromMilliseconds(Math.Max(0, milliseconds));

            if (snackbar.MessageQueue is { } queue && message is not null)
            {
                queue.Enqueue(message, kind, opts => opts.Duration = duration);
                return;
            }

            _ = ShowStandaloneAsync(snackbar, message, kind, duration);
        }

        private static async Task ShowStandaloneAsync(
            Snackbar snackbar,
            object? message,
            SnackbarKind kind,
            TimeSpan duration)
        {
            if (snackbar.GetValue(ActiveShowCancellationProperty) is CancellationTokenSource previousCts)
            {
                // Cancel only: the superseded invocation disposes its own CTS when its await
                // settles (disposing here races that await, F8-ARCH-04).
                previousCts.Cancel();
            }

            var cts = new CancellationTokenSource();
            snackbar.SetValue(ActiveShowCancellationProperty, cts);

            try
            {
                snackbar.SetCurrentValue(Snackbar.KindProperty, kind);
                if (message is not null)
                {
                    snackbar.SetCurrentValue(
                        Snackbar.MessageProperty,
                        message as SnackbarMessage ?? new SnackbarMessage
                        {
                            Content = message,
                            Kind = kind,
                            Appearance = snackbar.Appearance,
                            ShowIcon = snackbar.ShowIcon && kind != SnackbarKind.Default,
                            IsClosable = snackbar.IsClosable
                        });
                }

                snackbar.SetCurrentValue(Snackbar.IsActiveProperty, true);

                await Task.Delay(duration, cts.Token);

                if (!cts.IsCancellationRequested)
                    snackbar.SetCurrentValue(Snackbar.IsActiveProperty, false);
            }
            catch (OperationCanceledException)
            {
                // Superseded by a new ShowSnackbar call — keep the new message active.
            }
            catch (Exception ex)
            {
                // Fire-and-forget path: faults must reach diagnostics, and the.Active flag
                // must not stick on (same pattern as SnackbarMessageQueue itself, F8-ARCH-04).
                Trace.TraceError($"Crystal.UI: standalone snackbar failed: {ex}");
                snackbar.SetCurrentValue(Snackbar.IsActiveProperty, false);
            }
            finally
            {
                if (ReferenceEquals(snackbar.GetValue(ActiveShowCancellationProperty), cts))
                {
                    snackbar.ClearValue(ActiveShowCancellationProperty);
                }

                cts.Dispose();
            }
        }
    }
}