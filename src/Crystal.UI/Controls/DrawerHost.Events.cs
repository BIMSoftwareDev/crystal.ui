using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class DrawerHost : ContentControl
    {
        #region События (Opened / Closing / Closed)

        public static readonly RoutedEvent DrawerOpenedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerOpened),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerOpenedEventArgs>),
                typeof(DrawerHost));

        public event EventHandler<DrawerOpenedEventArgs> DrawerOpened
        {
            add => AddHandler(DrawerOpenedEvent, value);
            remove => RemoveHandler(DrawerOpenedEvent, value);
        }

        protected virtual void OnDrawerOpened(DrawerOpenedEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DrawerClosingEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerClosing),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerClosingEventArgs>),
                typeof(DrawerHost));

        public event EventHandler<DrawerClosingEventArgs> DrawerClosing
        {
            add => AddHandler(DrawerClosingEvent, value);
            remove => RemoveHandler(DrawerClosingEvent, value);
        }

        protected virtual void OnDrawerClosing(DrawerClosingEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DrawerClosedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DrawerClosed),
                RoutingStrategy.Bubble,
                typeof(EventHandler<DrawerClosedEventArgs>),
                typeof(DrawerHost));

        public event EventHandler<DrawerClosedEventArgs> DrawerClosed
        {
            add => AddHandler(DrawerClosedEvent, value);
            remove => RemoveHandler(DrawerClosedEvent, value);
        }

        protected virtual void OnDrawerClosed(DrawerClosedEventArgs eventArgs) => RaiseEvent(eventArgs);

        #endregion События (Opened / Closing / Closed)
        #region Публичные методы управления

        public bool IsDrawerOpen(Dock dock) => dock switch
        {
            Dock.Left => IsLeftDrawerOpen,
            Dock.Top => IsTopDrawerOpen,
            Dock.Right => IsRightDrawerOpen,
            Dock.Bottom => IsBottomDrawerOpen,
            _ => throw new ArgumentOutOfRangeException(nameof(dock), dock, null)
        };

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

        public void OpenDrawer(Dock dock) => SetDrawerOpen(dock, true);

        public void CloseDrawer(Dock dock) => SetDrawerOpen(dock, false);

        public void ToggleDrawer(Dock dock) => SetDrawerOpen(dock, !IsDrawerOpen(dock));

        public void CloseAllDrawers() => SetAllDrawersOpen(false);

        #endregion Публичные методы управления
    }
}
