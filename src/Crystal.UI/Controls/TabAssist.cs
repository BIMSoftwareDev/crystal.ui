using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    public enum CrystalTabVariant
    {
        /// <summary>
        /// Underlined tabs.
        /// </summary>
        Underlined = 0,

        /// <summary>
        /// Segmented toggle on a muted background.
        /// </summary>
        Segmented = 1,

        /// <summary>
        /// Capsule tabs without a shared background (filters and side navigation).
        /// </summary>
        Pills = 2
    }

    /// <summary>
    /// Size scale of tabs.
    /// </summary>
    public enum CrystalTabSize
    {
        Sm = 0,
        Md = 1,
        Lg = 2
    }

    /// <summary>
    /// Display mode of the close button on closable tabs.
    /// </summary>
    public enum TabCloseButtonDisplay
    {
        /// <summary>
        /// The close button is always visible.
        /// </summary>
        Always = 0,

        /// <summary>
        /// The button is visible on mouse hover or on the active tab (the tab width does not jump).
        /// </summary>
        HoverOrSelected = 1,

        /// <summary>
        /// The button is visible only on the selected tab.
        /// </summary>
        SelectedOnly = 2
    }

    /// <summary>
    /// Arguments of the cancellable event before a tab is closed.
    /// </summary>
    public sealed class TabItemClosingEventArgs(RoutedEvent routedEvent, object source, TabItem tabItem, object? item)
        : RoutedEventArgs(routedEvent, source)
    {
        public TabItem TabItem { get; } = tabItem ?? throw new ArgumentNullException(nameof(tabItem));

        public object? Item { get; } = item;

        public bool Cancel { get; set; }
    }

    /// <summary>
    /// Arguments of the event raised after a tab is closed.
    /// </summary>
    public sealed class TabItemClosedEventArgs(RoutedEvent routedEvent, object source, TabItem tabItem, object? item)
        : RoutedEventArgs(routedEvent, source)
    {
        public TabItem TabItem { get; } = tabItem ?? throw new ArgumentNullException(nameof(tabItem));

        public object? Item { get; } = item;
    }

    /// <summary>
    /// Attached properties, commands and events at the <see cref="TabControl"/> level.
    /// </summary>
    public static partial class TabAssist
    {
        internal const string HeaderRootPartName = "PART_HeaderRoot";

        internal static readonly CornerRadius DefaultIndicatorCornerRadius = new(2.0);
        internal static readonly Thickness DefaultIndicatorMargin = new(0, 4, 4, 4);

        internal static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private static readonly WeakReference<TabItem?> _middlePressedTab = new(null);

        public static readonly RoutedUICommand CloseTabCommand =
            new("Close Tab", nameof(CloseTabCommand), typeof(TabAssist));

        static TabAssist()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(TabItem),
                new CommandBinding(CloseTabCommand, OnCloseTabCommandExecuted, OnCloseTabCommandCanExecute));

            EventManager.RegisterClassHandler(
                typeof(TabItem),
                UIElement.MouseDownEvent,
                new MouseButtonEventHandler(OnTabItemMouseDown),
                handledEventsToo: false);

            EventManager.RegisterClassHandler(
                typeof(TabItem),
                UIElement.MouseUpEvent,
                new MouseButtonEventHandler(OnTabItemMouseUp),
                handledEventsToo: false);
        }

        #region Routed Events (TabItemClosing / TabItemClosed)

        public static readonly RoutedEvent TabItemClosingEvent =
            EventManager.RegisterRoutedEvent(
                "TabItemClosing",
                RoutingStrategy.Bubble,
                typeof(EventHandler<TabItemClosingEventArgs>),
                typeof(TabAssist));

        public static void AddTabItemClosingHandler(DependencyObject element, EventHandler<TabItemClosingEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.AddHandler(TabItemClosingEvent, handler);
        }

        public static void RemoveTabItemClosingHandler(DependencyObject element, EventHandler<TabItemClosingEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.RemoveHandler(TabItemClosingEvent, handler);
        }

        public static readonly RoutedEvent TabItemClosedEvent =
            EventManager.RegisterRoutedEvent(
                "TabItemClosed",
                RoutingStrategy.Bubble,
                typeof(EventHandler<TabItemClosedEventArgs>),
                typeof(TabAssist));

        public static void AddTabItemClosedHandler(DependencyObject element, EventHandler<TabItemClosedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.AddHandler(TabItemClosedEvent, handler);
        }

        public static void RemoveTabItemClosedHandler(DependencyObject element, EventHandler<TabItemClosedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.RemoveHandler(TabItemClosedEvent, handler);
        }

        #endregion Routed Events (TabItemClosing / TabItemClosed)




    }
}
