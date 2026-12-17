using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class DialogHost
    {
        #region Static Show / Close API

        public static Task<object?> Show(object content)
            => Show(content, null, null, null, null, CancellationToken.None);

        public static Task<object?> Show(object content, DialogOpenedEventHandler? openedEventHandler)
            => Show(content, null, openedEventHandler, null, null, CancellationToken.None);

        public static Task<object?> Show(object content, DialogClosingEventHandler? closingEventHandler)
            => Show(content, null, null, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler)
            => Show(content, null, openedEventHandler, closingEventHandler, closedEventHandler, CancellationToken.None);

        public static Task<object?> Show(object content, object? dialogIdentifier)
            => Show(content, dialogIdentifier, null, null, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, null, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, dialogIdentifier, null, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler)
            => Show(content, dialogIdentifier, openedEventHandler, closingEventHandler, null, CancellationToken.None);

        public static Task<object?> Show(
            object content,
            object? dialogIdentifier,
            DialogOpenedEventHandler? openedEventHandler,
            DialogClosingEventHandler? closingEventHandler,
            DialogClosedEventHandler? closedEventHandler,
            CancellationToken cancellationToken = default)
        {
            if (content is null) throw new ArgumentNullException(nameof(content));

            var host = GetInstance(dialogIdentifier);
            if (host.CheckAccess())
            {
                return host.ShowInternalAsync(content, openedEventHandler, closingEventHandler, closedEventHandler, cancellationToken);
            }

            return host.Dispatcher
                .InvokeAsync(() => host.ShowInternalAsync(content, openedEventHandler, closingEventHandler, closedEventHandler, cancellationToken))
                .Task
                .Unwrap();
        }

        public static void Close(object? dialogIdentifier)
            => Close(dialogIdentifier, null);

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

        public static DialogSession? GetDialogSession(object? dialogIdentifier)
        {
            var host = GetInstance(dialogIdentifier);
            return host.CheckAccess()
                ? host.CurrentSession
                : host.Dispatcher.Invoke(() => host.CurrentSession);
        }

        public static bool IsDialogOpen(object? dialogIdentifier)
            => GetDialogSession(dialogIdentifier)?.IsEnded == false;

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

            // Если вызван Show без идентификатора, а единственный/главный хост помечен DefaultIdentifier — поддерживаем и его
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
                                   owner.SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
                                   tcs.TrySetCanceled(cancellationToken);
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
