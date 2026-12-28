using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>DialogHost part that handles input: closing with Escape or a click on the cover, and the open and close routed commands.</summary>
    public partial class DialogHost
    {
        #region Input & Commands

        /// <summary>Handles the Escape key to close the current dialog when <c>CloseOnEscape</c> is set.</summary>
        /// <param name="e">The event data of the key press.</param>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            TryHandleEscapeKey(e);
        }

        private void OnDialogKeyDown(object sender, KeyEventArgs e)
            => TryHandleEscapeKey(e);

        private void TryHandleEscapeKey(KeyEventArgs e)
        {
            // Round-21 F21-CMP-02: a held Escape repeats key-downs; when a closing
            // handler vetoes, unguarded repeats re-fire InternalClose at repeat rate.
            if (!e.Handled && e.Key == Key.Escape && e.IsRepeat)
            {
                e.Handled = true;
                return;
            }

            if (!e.Handled &&
                e.Key == Key.Escape &&
                CloseOnEscape &&
                CurrentSession is { IsEnded: false })
            {
                InternalClose(CloseOnEscapeParameter);
                e.Handled = true;
            }
        }

        private void OnContentCoverMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isCoverMouseDown = true;
        }

        private void OnContentCoverMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var wasMouseDownOnCover = _isCoverMouseDown;
            _isCoverMouseDown = false;

            if (wasMouseDownOnCover && CloseOnClickAway && CurrentSession is { IsEnded: false })
            {
                InternalClose(CloseOnClickAwayParameter);
                e.Handled = true;
            }
        }

        private static void OnOpenDialogExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled || sender is not DialogHost host)
            {
                return;
            }

            // One already-open contract for both entry points (round-14 F14-CMP-01): the async
            // Show APIs throw here, so the command path must not silently swap content under a
            // live session either. Checked before any handler/content state is touched.
            if (host.IsOpen)
            {
                throw new InvalidOperationException("DialogHost is already open.");
            }

            if (e.OriginalSource is DependencyObject sourceObj)
            {
                host._attachedDialogOpenedEventHandler = GetDialogOpenedAttached(sourceObj);
                host._attachedDialogClosingEventHandler = GetDialogClosingAttached(sourceObj);
                host._attachedDialogClosedEventHandler = GetDialogClosedAttached(sourceObj);
            }

            if (e.Parameter is not null)
            {
                host.AssertTargetableContent();

                if (host._popupContentControl is not null)
                {
                    host._popupContentControl.DataContext = host.OpenDialogCommandDataContextSource switch
                    {
                        DialogHostOpenDialogCommandDataContextSource.SenderElement =>
                            (e.OriginalSource as FrameworkElement)?.DataContext ??
                            (e.OriginalSource as FrameworkContentElement)?.DataContext,
                        DialogHostOpenDialogCommandDataContextSource.DialogHostInstance => host.DataContext,
                        DialogHostOpenDialogCommandDataContextSource.None => null,
                        _ => throw new ArgumentOutOfRangeException()
                    };
                    host._clearCommandDataContextOnPopupClosed = true;
                }

                host.DialogContent = e.Parameter;
                host._clearDynamicContentOnPopupClosed = true;
            }

            host.SetCurrentValue(IsOpenProperty, BooleanBoxes.TrueBox);
            e.Handled = true;
        }

        private static void OnOpenDialogCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is DialogHost { IsOpen: false };
            e.Handled = true;
        }

        private static void OnCloseDialogCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is DialogHost { CurrentSession.IsEnded: false };
            e.Handled = true;
        }

        private static void OnCloseDialogExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled || sender is not DialogHost { CurrentSession.IsEnded: false } host)
            {
                return;
            }

            host.InternalClose(e.Parameter);
            e.Handled = true;
        }

        /// <summary>Activates the owning window when it is inactive and the pointer goes down inside the dialog host.</summary>
        /// <param name="e">The event data of the mouse button press.</param>
        protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
        {
            if (Window.GetWindow(this) is { IsActive: false } window &&
                window.OwnedWindows.OfType<Window>().All(x => !x.IsActive))
            {
                window.Activate();
            }

            base.OnPreviewMouseDown(e);
        }

        private string GetStateName() => IsOpen ? OpenStateName : ClosedStateName;

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            lock (_loadedInstancesLock)
            {
                var alreadyRegistered = false;
                _loadedInstances.RemoveWhere(weakRef =>
                {
                    if (!weakRef.TryGetTarget(out var target))
                    {
                        return true;
                    }

                    if (ReferenceEquals(target, this))
                    {
                        alreadyRegistered = true;
                    }

                    return false;
                });

                if (!alreadyRegistered)
                {
                    _loadedInstances.Add(new WeakReference<DialogHost>(this));
                }
            }

            if (IsOpen && _popup is { IsOpen: false } popup)
            {
                popup.IsOpen = true;
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            lock (_loadedInstancesLock)
            {
                _loadedInstances.RemoveWhere(weakRef =>
                    !weakRef.TryGetTarget(out var target) || ReferenceEquals(target, this));
            }

            // Round-21 F21-ARCH-06: a permanently detached open host gets a terminal
            // path for the pending async show instead of stranding the awaiter (and
            // rooting the dialog graph) forever. The check runs at Input priority: a
            // temporary detach that reloads first keeps the reload-survival contract
            // (the popup reopens on Loaded), and a window close completes the task
            // through HandleClosed first, so the identity check preserves that path.
            var pendingShow = _dialogTaskCompletionSource;
            if (pendingShow is not null)
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
                {
                    if (ReferenceEquals(_dialogTaskCompletionSource, pendingShow) && !IsLoaded)
                    {
                        _dialogTaskCompletionSource = null;
                        pendingShow.TrySetCanceled();
                    }
                }));
            }
        }

        #endregion Input & Commands

    }
}
