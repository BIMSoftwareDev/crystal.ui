using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Host of the four overlay drawers of a window: its routed open and close events, the per-drawer state queries
    /// and the methods that open, close and toggle a drawer.
    /// </summary>
    public partial class DrawerHost : ContentControl
    {
        #region Events (Opened / Closing / Closed)

        /// <summary>Identifies the <c>DrawerOpened</c> routed event.</summary>
        public static readonly RoutedEvent DrawerOpenedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerOpened),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerOpenedEventArgs>),
                typeof(DrawerHost));

        /// <summary>Occurs after a drawer has finished opening.</summary>
        public event EventHandler<DrawerOpenedEventArgs> DrawerOpened
        {
            add => AddHandler(DrawerOpenedEvent, value);
            remove => RemoveHandler(DrawerOpenedEvent, value);
        }

        /// <summary>Raises the <c>DrawerOpened</c> routed event.</summary>
        /// <param name="eventArgs">The event arguments for the <c>DrawerOpened</c> event.</param>
        protected virtual void OnDrawerOpened(DrawerOpenedEventArgs eventArgs) => RaiseEvent(eventArgs);

        /// <summary>Identifies the <c>DrawerClosing</c> routed event.</summary>
        public static readonly RoutedEvent DrawerClosingEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerClosing),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerClosingEventArgs>),
                typeof(DrawerHost));

        /// <summary>Occurs while a drawer is closing; a handler can cancel the closing.</summary>
        public event EventHandler<DrawerClosingEventArgs> DrawerClosing
        {
            add => AddHandler(DrawerClosingEvent, value);
            remove => RemoveHandler(DrawerClosingEvent, value);
        }

        /// <summary>Raises the <c>DrawerClosing</c> routed event.</summary>
        /// <param name="eventArgs">The event arguments for the <c>DrawerClosing</c> event.</param>
        protected virtual void OnDrawerClosing(DrawerClosingEventArgs eventArgs) => RaiseEvent(eventArgs);

        /// <summary>Identifies the <c>DrawerClosed</c> routed event.</summary>
        public static readonly RoutedEvent DrawerClosedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerClosed),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerClosedEventArgs>),
                typeof(DrawerHost));

        /// <summary>Occurs after a drawer has closed.</summary>
        public event EventHandler<DrawerClosedEventArgs> DrawerClosed
        {
            add => AddHandler(DrawerClosedEvent, value);
            remove => RemoveHandler(DrawerClosedEvent, value);
        }

        /// <summary>Raises the <c>DrawerClosed</c> routed event.</summary>
        /// <param name="eventArgs">The event arguments for the <c>DrawerClosed</c> event.</param>
        protected virtual void OnDrawerClosed(DrawerClosedEventArgs eventArgs) => RaiseEvent(eventArgs);

        #endregion Events (Opened / Closing / Closed)
        #region Public control methods

        /// <summary>
        /// Returns a value indicating whether the drawer at the given edge of the host is open; throws
        /// <c>ArgumentOutOfRangeException</c> for any value that is not a side of the dock.
        /// </summary>
        /// <param name="dock">The edge of the host the drawer is docked to.</param>
        public bool IsDrawerOpen(Dock dock) => dock switch
        {
            Dock.Left => IsLeftDrawerOpen,
            Dock.Top => IsTopDrawerOpen,
            Dock.Right => IsRightDrawerOpen,
            Dock.Bottom => IsBottomDrawerOpen,
            _ => throw new ArgumentOutOfRangeException(nameof(dock), dock, null)
        };

        /// <summary>
        /// Returns the open mode the drawer at the given edge is shown with: the mode set for that drawer,
        /// or the host-wide one when it has none.
        /// </summary>
        /// <param name="dock">The edge of the host the drawer is docked to.</param>
        public DrawerHostOpenMode GetEffectiveOpenMode(Dock dock)
        {
            var specific = dock switch
            {
                Dock.Left => LeftDrawerOpenMode,
                Dock.Top => TopDrawerOpenMode,
                Dock.Right => RightDrawerOpenMode,
                Dock.Bottom => BottomDrawerOpenMode,
                _ => throw new ArgumentOutOfRangeException(nameof(dock), dock, null)
            };

            return (specific ?? OpenMode) == DrawerHostOpenMode.Standard
                ? DrawerHostOpenMode.Standard
                : DrawerHostOpenMode.Modal;
        }

        /// <summary>Opens the drawer at the given edge of the host.</summary>
        /// <param name="dock">The edge of the host the drawer is docked to.</param>
        public void OpenDrawer(Dock dock) => SetDrawerOpen(dock, true);

        /// <summary>Closes the drawer at the given edge of the host.</summary>
        /// <param name="dock">The edge of the host the drawer is docked to.</param>
        public void CloseDrawer(Dock dock) => SetDrawerOpen(dock, false);

        /// <summary>Opens the drawer at the given edge of the host when it is closed and closes it otherwise.</summary>
        /// <param name="dock">The edge of the host the drawer is docked to.</param>
        public void ToggleDrawer(Dock dock) => SetDrawerOpen(dock, !IsDrawerOpen(dock));

        /// <summary>Closes every open drawer of the host.</summary>
        public void CloseAllDrawers() => SetAllDrawersOpen(false);

        #endregion Public control methods
    }
}
