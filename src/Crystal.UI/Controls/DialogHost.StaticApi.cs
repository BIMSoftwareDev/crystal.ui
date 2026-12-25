using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Host that shows a dialog in a window or inside a region of the page; the static members of this class open, close and inspect the dialogs of a host.
    /// </summary>
    public partial class DialogHost
    {
        #region Static Show / Close API

        /// <summary>
        /// Shows a modal dialog with the given content and returns the parameter it was closed with.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        public static Task<object?> Show(object content)
            => Show(content, null, null, null, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content and an opened handler and returns the parameter it was closed with.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="openedEventHandler">The handler invoked when the dialog has opened; may be <c>null</c>.</param>
        public static Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler)
            => Show(content, null, openedEventHandler, null, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content and a closing handler, which can cancel the close, and returns the parameter it was closed with.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="closingEventHandler">The handler invoked when the dialog is about to close and can cancel it; may be <c>null</c>.</param>
        public static Task<object?> Show(object content, DialogClosingEventHandler? closingEventHandler)
            => Show(content, null, null, closingEventHandler, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content, opened handler and closing handler and returns the parameter it was closed with.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="openedEventHandler">The handler invoked when the dialog has opened; may be <c>null</c>.</param>
        /// <param name="closingEventHandler">The handler invoked when the dialog is about to close and can cancel it; may be <c>null</c>.</param>
        public static Task<object?> Show(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content, opened handler, closing handler and closed handler and returns the parameter it was closed with.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="openedEventHandler">The handler invoked when the dialog has opened; may be <c>null</c>.</param>
        /// <param name="closingEventHandler">The handler invoked when the dialog is about to close and can cancel it; may be <c>null</c>.</param>
        /// <param name="closedEventHandler">The handler invoked when the dialog has closed; may be <c>null</c>.</param>
        public static Task<object?> Show(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler, closedEventHandler, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content in the host with the given identifier.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog; <c>null</c> addresses the main host.</param>
        public static Task<object?> Show(object content, object? dialogIdentifier)
            => Show(content, dialogIdentifier, null, null, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content in the host with the given identifier and an opened handler.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog; <c>null</c> addresses the main host.</param>
        /// <param name="openedEventHandler">The handler invoked when the dialog has opened; may be <c>null</c>.</param>
        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, null, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content in the host with the given identifier and a closing handler.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog; <c>null</c> addresses the main host.</param>
        /// <param name="closingEventHandler">The handler invoked when the dialog is about to close and can cancel it; may be <c>null</c>.</param>
        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, dialogIdentifier, null, closingEventHandler, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content in the host with the given identifier, an opened handler and a closing handler.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog; <c>null</c> addresses the main host.</param>
        /// <param name="openedEventHandler">The handler invoked when the dialog has opened; may be <c>null</c>.</param>
        /// <param name="closingEventHandler">The handler invoked when the dialog is about to close and can cancel it; may be <c>null</c>.</param>
        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, closingEventHandler, null, CancellationToken.None);

        /// <summary>
        /// Shows a modal dialog with the given content in the host with the given identifier, the full set of handlers and an optional cancellation token; the task completes with the close parameter.
        /// </summary>
        /// <param name="content">The content shown inside the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog; <c>null</c> addresses the main host.</param>
        /// <param name="openedEventHandler">The handler invoked when the dialog has opened; may be <c>null</c>.</param>
        /// <param name="closingEventHandler">The handler invoked when the dialog is about to close and can cancel it; may be <c>null</c>.</param>
        /// <param name="closedEventHandler">The handler invoked when the dialog has closed; may be <c>null</c>.</param>
        /// <param name="cancellationToken">A token that cancels waiting for the dialog result.</param>
        public static async Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler,
            CancellationToken cancellationToken = default)
        {
            if (content is null) throw new ArgumentNullException(nameof(content));

            var host = await GetInstanceAsync(dialogIdentifier);
            if (host.CheckAccess())
            {
                return await host.ShowInternalAsync(content, openedEventHandler, closingEventHandler, closedEventHandler, cancellationToken);
            }

            return await host.Dispatcher
                .InvokeAsync(() => host.ShowInternalAsync(content, openedEventHandler, closingEventHandler, closedEventHandler, cancellationToken))
                .Task
                .Unwrap();
        }

        /// <summary>
        /// Closes the dialog of the host with the given identifier; <c>null</c> addresses the main host.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host whose dialog is closed; <c>null</c> addresses the main host.</param>
        [Obsolete("Use CloseAsync instead. Removal in 2.0.")]
        public static void Close(object? dialogIdentifier)
            => Close(dialogIdentifier, null);

        /// <summary>
        /// Closes the dialog of the host with the given identifier, passing the parameter on to the result of the dialog task.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host whose dialog is closed; <c>null</c> addresses the main host.</param>
        /// <param name="parameter">The parameter passed on to the result of the dialog task.</param>
        [Obsolete("Use CloseAsync instead. Removal in 2.0.")]
        public static void Close(object? dialogIdentifier, object? parameter)
        {
            var host = GetInstance(dialogIdentifier);
            if (!host.CheckAccess())
            {
                host.Dispatcher.Invoke(() => CloseOnDispatcher(host, parameter));
                return;
            }

            CloseOnDispatcher(host, parameter);
        }

        private static void CloseOnDispatcher(DialogHost host, object? parameter)
        {
            if (host.CurrentSession is { IsEnded: false } currentSession)
            {
                currentSession.Close(parameter);
                return;
            }

            throw new InvalidOperationException("DialogHost is not open.");
        }

        /// <summary>
        /// Asynchronously closes the dialog of the host with the given identifier; <c>null</c> addresses the main host.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host whose dialog is closed; <c>null</c> addresses the main host.</param>
        public static Task CloseAsync(object? dialogIdentifier)
            => CloseAsync(dialogIdentifier, null);

        /// <summary>
        /// Asynchronously closes the dialog of the host with the given identifier, passing the parameter on to the result of the dialog task.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host whose dialog is closed; <c>null</c> addresses the main host.</param>
        /// <param name="parameter">The parameter passed on to the result of the dialog task.</param>
        public static async Task CloseAsync(object? dialogIdentifier, object? parameter)
        {
            var host = await GetInstanceAsync(dialogIdentifier);
            if (!host.CheckAccess())
            {
                await host.Dispatcher.InvokeAsync(() => CloseOnDispatcher(host, parameter));
                return;
            }

            CloseOnDispatcher(host, parameter);
        }

        /// <summary>
        /// Gets the session of the dialog that is open in the host with the given identifier, or <c>null</c> when there is none.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host to query; <c>null</c> addresses the main host.</param>
        [Obsolete("Use GetDialogSessionAsync instead. Removal in 2.0.")]
        public static DialogSession? GetDialogSession(object? dialogIdentifier)
            => GetDialogSessionSync(dialogIdentifier);

        private static DialogSession? GetDialogSessionSync(object? dialogIdentifier)
        {
            var host = GetInstance(dialogIdentifier);
            return host.CheckAccess()
                ? host.CurrentSession
                : host.Dispatcher.Invoke(() => host.CurrentSession);
        }

        /// <summary>
        /// Asynchronously gets the session of the dialog that is open in the host with the given identifier, or <c>null</c> when there is none.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host to query; <c>null</c> addresses the main host.</param>
        public static async Task<DialogSession?> GetDialogSessionAsync(object? dialogIdentifier)
        {
            var host = await GetInstanceAsync(dialogIdentifier);
            return host.CheckAccess()
                ? host.CurrentSession
                : await host.Dispatcher.InvokeAsync(() => host.CurrentSession);
        }

        /// <summary>
        /// Whether a dialog is currently open in the host with the given identifier.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host to query; <c>null</c> addresses the main host.</param>
        [Obsolete("Use IsDialogOpenAsync instead. Removal in 2.0.")]
        public static bool IsDialogOpen(object? dialogIdentifier)
            => GetDialogSessionSync(dialogIdentifier)?.IsEnded == false;

        /// <summary>
        /// Asynchronously whether a dialog is currently open in the host with the given identifier.
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host to query; <c>null</c> addresses the main host.</param>
        public static async Task<bool> IsDialogOpenAsync(object? dialogIdentifier)
            => (await GetDialogSessionAsync(dialogIdentifier))?.IsEnded == false;

        /// <summary>
        /// The asynchronous counterpart of <see cref="GetInstance"/>: host lookup without a blocking
        /// dispatcher call, for <see cref="CloseAsync(object?, object?)"/> and friends (F7-ARCH-05).
        /// </summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host to find; <c>null</c> addresses the main host.</param>
        private static async Task<DialogHost> GetInstanceAsync(object? dialogIdentifier)
        {
            List<DialogHost> aliveHosts;
            lock (_loadedInstancesLock)
            {
                if (_loadedInstances.Count == 0)
                {
                    throw new InvalidOperationException("No loaded DialogHost instances.");
                }

                aliveHosts = new List<DialogHost>(_loadedInstances.Count);
                _loadedInstances.RemoveWhere(weakRef =>
                {
                    if (weakRef.TryGetTarget(out var target))
                    {
                        aliveHosts.Add(target);
                        return false;
                    }

                    return true;
                });
            }

            if (aliveHosts.Count == 0)
            {
                throw new InvalidOperationException("No loaded DialogHost instances.");
            }

            var exactMatches = await MatchHostsAsync(aliveHosts, dialogIdentifier);

            // If called without an identifier and the only/main host is marked DefaultIdentifier — support it too
            if (exactMatches.Count == 0 && dialogIdentifier is null)
            {
                exactMatches = await MatchHostsAsync(aliveHosts, DefaultIdentifier);
                if (exactMatches.Count == 0 && aliveHosts.Count == 1)
                {
                    return aliveHosts[0];
                }
            }

            if (exactMatches.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No loaded DialogHost has an {nameof(Identifier)} matching '{dialogIdentifier}'.");
            }

            if (exactMatches.Count > 1)
            {
                throw new InvalidOperationException(
                    "Multiple viable DialogHosts found. Specify a unique Identifier on each DialogHost.");
            }

            return exactMatches[0];
        }

        private static async Task<List<DialogHost>> MatchHostsAsync(List<DialogHost> hosts, object? expectedIdentifier)
        {
            var matches = new List<DialogHost>(1);
            foreach (var host in hosts)
            {
                var actualIdentifier = host.CheckAccess()
                    ? host.Identifier
                    : await host.Dispatcher.InvokeAsync(() => host.Identifier);

                if (Equals(expectedIdentifier, actualIdentifier))
                {
                    matches.Add(host);
                }
            }

            return matches;
        }

        private static DialogHost GetInstance(object? dialogIdentifier)
        {
            List<DialogHost> aliveHosts;
            lock (_loadedInstancesLock)
            {
                if (_loadedInstances.Count == 0)
                {
                    throw new InvalidOperationException("No loaded DialogHost instances.");
                }

                aliveHosts = new List<DialogHost>(_loadedInstances.Count);
                _loadedInstances.RemoveWhere(weakRef =>
                {
                    if (weakRef.TryGetTarget(out var target))
                    {
                        aliveHosts.Add(target);
                        return false;
                    }

                    return true;
                });
            }

            if (aliveHosts.Count == 0)
            {
                throw new InvalidOperationException("No loaded DialogHost instances.");
            }

            var exactMatches = MatchHosts(aliveHosts, dialogIdentifier);

            // If Show is called without an identifier and the only/main host is marked DefaultIdentifier — support it too
            if (exactMatches.Count == 0 && dialogIdentifier is null)
            {
                exactMatches = MatchHosts(aliveHosts, DefaultIdentifier);
                if (exactMatches.Count == 0 && aliveHosts.Count == 1)
                {
                    return aliveHosts[0];
                }
            }

            if (exactMatches.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No loaded DialogHost has an {nameof(Identifier)} matching '{dialogIdentifier}'.");
            }

            if (exactMatches.Count > 1)
            {
                throw new InvalidOperationException(
                    "Multiple viable DialogHosts found. Specify a unique Identifier on each DialogHost.");
            }

            return exactMatches[0];
        }

        private static List<DialogHost> MatchHosts(List<DialogHost> hosts, object? expectedIdentifier)
        {
            var matches = new List<DialogHost>(1);
            foreach (var host in hosts)
            {
                var actualIdentifier = host.CheckAccess()
                    ? host.Identifier
                    : host.Dispatcher.Invoke(() => host.Identifier);

                if (Equals(expectedIdentifier, actualIdentifier))
                {
                    matches.Add(host);
                }
            }

            return matches;
        }

        internal async Task<object?> ShowInternalAsync(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler,
            CancellationToken cancellationToken)
        {
            if (IsOpen)
            {
                throw new InvalidOperationException("DialogHost is already open.");
            }

            cancellationToken.ThrowIfCancellationRequested();
            AssertTargetableContent();

            var tcs = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
            _dialogTaskCompletionSource = tcs;

            DialogContent = content;
            _clearDynamicContentOnPopupClosed = true;

            _asyncShowOpenedEventHandler = openedEventHandler;
            _asyncShowClosingEventHandler = closingEventHandler;
            _asyncShowClosedEventHandler = closedEventHandler;

            SetCurrentValue(IsOpenProperty, BooleanBoxes.TrueBox);

            using (cancellationToken.Register(
                       state =>
                       {
                           var owner = (DialogHost)state!;
                           owner.Dispatcher.BeginInvoke(new Action(() =>
                           {
                               if (ReferenceEquals(owner._dialogTaskCompletionSource, tcs) && owner.IsOpen)
                               {
                                   // Cancel FIRST (round-12 F12-CMP-03): closing runs
                                   // HandleClosed synchronously, which would otherwise complete
                                   // the task with a null result and swallow the cancellation.
                                   tcs.TrySetCanceled(cancellationToken);
                                   owner.SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
                               }
                           }));
                       },
                       this))
            {
                return await tcs.Task.ConfigureAwait(true);
            }
        }

        #endregion Static Show / Close API

    }
}
