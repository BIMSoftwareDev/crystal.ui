using System.Collections;
using Crystal.UI.Localization;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>Visual variant of the tabs of a <c>TabControl</c>.</summary>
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
        /// <summary>Small tab size.</summary>
        Sm = 0,
        /// <summary>Default tab size.</summary>
        Md = 1,
        /// <summary>Large tab size.</summary>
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
        /// <summary>Gets the tab item that is about to be closed.</summary>
        public TabItem TabItem { get; } = tabItem ?? throw new ArgumentNullException(nameof(tabItem));

        /// <summary>Gets the data item of that tab item.</summary>
        public object? Item { get; } = item;

        /// <summary>Gets or sets whether the close of the tab is cancelled.</summary>
        public bool Cancel { get; set; }
    }

    /// <summary>
    /// Arguments of the event raised after a tab is closed.
    /// </summary>
    public sealed class TabItemClosedEventArgs(RoutedEvent routedEvent, object source, TabItem tabItem, object? item)
        : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>Gets the tab item that was closed.</summary>
        public TabItem TabItem { get; } = tabItem ?? throw new ArgumentNullException(nameof(tabItem));

        /// <summary>Gets the data item of that tab item.</summary>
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

        /// <summary>The routed command that closes the tab item it is executed on. Its text is read from <see cref="CrystalStrings"/> at first use: set the culture before touching the command.</summary>
        public static readonly RoutedUICommand CloseTabCommand =
            new(CrystalStrings.TabCloseTab, nameof(CloseTabCommand), typeof(TabAssist));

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

        /// <summary>The routed event raised before a tab is closed; a handler may cancel the close.</summary>
        public static readonly RoutedEvent TabItemClosingEvent =
            EventManager.RegisterRoutedEvent(
                "TabItemClosing",
                RoutingStrategy.Bubble,
                typeof(EventHandler<TabItemClosingEventArgs>),
                typeof(TabAssist));

        /// <summary>Adds a handler for the tab item closing event to the specified element.</summary>
        /// <param name="element">The element the handler is attached to.</param>
        /// <param name="handler">The handler to add for the tab item closing event.</param>
        public static void AddTabItemClosingHandler(DependencyObject element, EventHandler<TabItemClosingEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.AddHandler(TabItemClosingEvent, handler);
        }

        /// <summary>Removes a handler for the tab item closing event from the specified element.</summary>
        /// <param name="element">The element the handler is detached from.</param>
        /// <param name="handler">The handler to remove for the tab item closing event.</param>
        public static void RemoveTabItemClosingHandler(DependencyObject element, EventHandler<TabItemClosingEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.RemoveHandler(TabItemClosingEvent, handler);
        }

        /// <summary>The routed event raised after a tab has been closed.</summary>
        public static readonly RoutedEvent TabItemClosedEvent =
            EventManager.RegisterRoutedEvent(
                "TabItemClosed",
                RoutingStrategy.Bubble,
                typeof(EventHandler<TabItemClosedEventArgs>),
                typeof(TabAssist));

        /// <summary>Adds a handler for the tab item closed event to the specified element.</summary>
        /// <param name="element">The element the handler is attached to.</param>
        /// <param name="handler">The handler to add for the tab item closed event.</param>
        public static void AddTabItemClosedHandler(DependencyObject element, EventHandler<TabItemClosedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.AddHandler(TabItemClosedEvent, handler);
        }

        /// <summary>Removes a handler for the tab item closed event from the specified element.</summary>
        /// <param name="element">The element the handler is detached from.</param>
        /// <param name="handler">The handler to remove for the tab item closed event.</param>
        public static void RemoveTabItemClosedHandler(DependencyObject element, EventHandler<TabItemClosedEventArgs> handler)
        {
            if (element is UIElement uiElement)
                uiElement.RemoveHandler(TabItemClosedEvent, handler);
        }

        #endregion Routed Events (TabItemClosing / TabItemClosed)




    }
}
