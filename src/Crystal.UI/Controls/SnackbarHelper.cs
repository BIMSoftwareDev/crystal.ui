using System.Windows;

namespace Crystal.UI.Controls
{
    public static class SnackbarHelper
    {
        private static readonly DependencyProperty ActiveShowCancellationProperty =
            DependencyProperty.RegisterAttached(
                "ActiveShowCancellation",
                typeof(CancellationTokenSource),
                typeof(SnackbarHelper),
                new PropertyMetadata(null));

        /// <summary>
        /// Находит <see cref="Snackbar"/> по имени в окне и показывает его на указанное время.
        /// Если к <see cref="Snackbar"/> подключена <see cref="SnackbarMessageQueue"/> и передан <paramref name="message"/>,
        /// сообщение ставится в очередь.
        /// </summary>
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
                previousCts.Cancel();
                previousCts.Dispose();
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
                // Перебито новым вызовом ShowSnackbar — оставляем активным новое сообщение.
            }
            finally
            {
                if (ReferenceEquals(snackbar.GetValue(ActiveShowCancellationProperty), cts))
                {
                    snackbar.ClearValue(ActiveShowCancellationProperty);
                    cts.Dispose();
                }
            }
        }
    }
}