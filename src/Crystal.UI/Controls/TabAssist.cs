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
        /// Подчеркнутые вкладки.
        /// </summary>
        Underlined = 0,

        /// <summary>
        /// Сегментированный переключатель на приглушенной подложке.
        /// </summary>
        Segmented = 1,

        /// <summary>
        /// Капсульные вкладки без общей подложки (фильтры и боковая навигация).
        /// </summary>
        Pills = 2
    }

    /// <summary>
    /// Размерная шкала вкладок.
    /// </summary>
    public enum CrystalTabSize
    {
        Sm = 0,
        Md = 1,
        Lg = 2
    }

    /// <summary>
    /// Режим отображения кнопки закрытия на закрываемых вкладках.
    /// </summary>
    public enum TabCloseButtonDisplay
    {
        /// <summary>
        /// Кнопка закрытия видна всегда.
        /// </summary>
        Always = 0,

        /// <summary>
        /// Кнопка видна при наведении мыши или на активной вкладке (ширина вкладки не прыгает).
        /// </summary>
        HoverOrSelected = 1,

        /// <summary>
        /// Кнопка видна только на выбранной вкладке.
        /// </summary>
        SelectedOnly = 2
    }

    /// <summary>
    /// Аргументы отменяемого события перед закрытием вкладки.
    /// </summary>
    public sealed class TabItemClosingEventArgs(RoutedEvent routedEvent, object source, TabItem tabItem, object? item)
        : RoutedEventArgs(routedEvent, source)
    {
        public TabItem TabItem { get; } = tabItem ?? throw new ArgumentNullException(nameof(tabItem));

        public object? Item { get; } = item;

        public bool Cancel { get; set; }
    }

    /// <summary>
    /// Аргументы события после закрытия вкладки.
    /// </summary>
    public sealed class TabItemClosedEventArgs(RoutedEvent routedEvent, object source, TabItem tabItem, object? item)
        : RoutedEventArgs(routedEvent, source)
    {
        public TabItem TabItem { get; } = tabItem ?? throw new ArgumentNullException(nameof(tabItem));

        public object? Item { get; } = item;
    }

    /// <summary>
    /// Присоединенные свойства, команды и события уровня <see cref="TabControl"/>.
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
