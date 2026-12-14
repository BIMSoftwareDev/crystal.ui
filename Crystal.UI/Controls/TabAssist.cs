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
    public static class TabAssist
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

        #region Variant, Size, Hover & Layout

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTabVariant),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(CrystalTabVariant.Underlined));

        public static CrystalTabVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTabVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTabSize),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(CrystalTabSize.Md));

        public static CrystalTabSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTabSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        public static readonly DependencyProperty IsScrollableProperty =
            DependencyProperty.RegisterAttached(
                "IsScrollable",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetIsScrollable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsScrollableProperty);
        }

        public static void SetIsScrollable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsScrollableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsFullWidthProperty =
            DependencyProperty.RegisterAttached(
                "IsFullWidth",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetIsFullWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsFullWidthProperty);
        }

        public static void SetIsFullWidth(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsFullWidthProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ItemSpacingProperty =
            DependencyProperty.RegisterAttached(
                "ItemSpacing",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(4.0),
                IsValidNonNegativeDouble);

        public static double GetItemSpacing(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ItemSpacingProperty);
        }

        public static void SetItemSpacing(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ItemSpacingProperty, value);
        }

        #endregion Variant, Size, Hover & Layout

        #region Strip, Underline & Vertical Left Selection Indicator

        public static readonly DependencyProperty IndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "IndicatorBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(IndicatorBrushProperty);
        }

        public static void SetIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IndicatorBrushProperty, value);
        }

        /// <summary>
        /// Включает отображение боковой полоски слева у активного вертикального таба (Left/Right)
        /// и резервирует выравнивающий отступ по аналогии с ListViewAssist.ShowSelectionIndicator.
        /// </summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Кисть бокового индикатора вертикальных вкладок. Если равна null, используется <see cref="IndicatorBrushProperty"/>.
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorBrushProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetSelectionIndicatorBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(SelectionIndicatorBrushProperty);
        }

        public static void SetSelectionIndicatorBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorBrushProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorWidthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorWidth",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(4.0),
                IsValidNonNegativeDouble);

        public static double GetSelectionIndicatorWidth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorWidthProperty);
        }

        public static void SetSelectionIndicatorWidth(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorWidthProperty, value);
        }

        /// <summary>
        /// Высота бокового индикатора вертикальной вкладки. По умолчанию double.NaN (растягивается с учетом SelectionIndicatorMargin).
        /// </summary>
        public static readonly DependencyProperty SelectionIndicatorHeightProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorHeight",
                typeof(double),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(double.NaN),
                IsValidLengthOrAuto);

        public static double GetSelectionIndicatorHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(SelectionIndicatorHeightProperty);
        }

        public static void SetSelectionIndicatorHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorHeightProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorCornerRadius",
                typeof(CornerRadius),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(DefaultIndicatorCornerRadius));

        public static CornerRadius GetSelectionIndicatorCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(SelectionIndicatorCornerRadiusProperty);
        }

        public static void SetSelectionIndicatorCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty SelectionIndicatorMarginProperty =
            DependencyProperty.RegisterAttached(
                "SelectionIndicatorMargin",
                typeof(Thickness),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(DefaultIndicatorMargin));

        public static Thickness GetSelectionIndicatorMargin(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Thickness)element.GetValue(SelectionIndicatorMarginProperty);
        }

        public static void SetSelectionIndicatorMargin(DependencyObject element, Thickness value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SelectionIndicatorMarginProperty, value);
        }

        public static readonly DependencyProperty StripBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "StripBorderBrush",
                typeof(Brush),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetStripBorderBrush(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(StripBorderBrushProperty);
        }

        public static void SetStripBorderBrush(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(StripBorderBrushProperty, value);
        }

        public static readonly DependencyProperty IsStripBorderVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsStripBorderVisible",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetIsStripBorderVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsStripBorderVisibleProperty);
        }

        public static void SetIsStripBorderVisible(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(IsStripBorderVisibleProperty, BooleanBoxes.Box(value));
        }

        #endregion Strip, Underline & Vertical Left Selection Indicator

        #region Tab Closing & Add Tab

        public static readonly DependencyProperty AreTabsClosableProperty =
            DependencyProperty.RegisterAttached(
                "AreTabsClosable",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetAreTabsClosable(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AreTabsClosableProperty);
        }

        public static void SetAreTabsClosable(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AreTabsClosableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseButtonDisplayProperty =
            DependencyProperty.RegisterAttached(
                "CloseButtonDisplay",
                typeof(TabCloseButtonDisplay),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(TabCloseButtonDisplay.Always));

        public static TabCloseButtonDisplay GetCloseButtonDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TabCloseButtonDisplay)element.GetValue(CloseButtonDisplayProperty);
        }

        public static void SetCloseButtonDisplay(DependencyObject element, TabCloseButtonDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseButtonDisplayProperty, value);
        }

        public static readonly DependencyProperty CloseOnMiddleClickProperty =
            DependencyProperty.RegisterAttached(
                "CloseOnMiddleClick",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetCloseOnMiddleClick(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(CloseOnMiddleClickProperty);
        }

        public static void SetCloseOnMiddleClick(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseOnMiddleClickProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty AutoRemoveOnCloseProperty =
            DependencyProperty.RegisterAttached(
                "AutoRemoveOnClose",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));

        public static bool GetAutoRemoveOnClose(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AutoRemoveOnCloseProperty);
        }

        public static void SetAutoRemoveOnClose(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AutoRemoveOnCloseProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.RegisterAttached(
                "CloseCommand",
                typeof(ICommand),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static ICommand? GetCloseCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(CloseCommandProperty);
        }

        public static void SetCloseCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty CanUserAddTabProperty =
            DependencyProperty.RegisterAttached(
                "CanUserAddTab",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static bool GetCanUserAddTab(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(CanUserAddTabProperty);
        }

        public static void SetCanUserAddTab(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CanUserAddTabProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty AddTabCommandProperty =
            DependencyProperty.RegisterAttached(
                "AddTabCommand",
                typeof(ICommand),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static ICommand? GetAddTabCommand(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ICommand?)element.GetValue(AddTabCommandProperty);
        }

        public static void SetAddTabCommand(DependencyObject element, ICommand? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabCommandProperty, value);
        }

        public static readonly DependencyProperty AddTabCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "AddTabCommandParameter",
                typeof(object),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static object? GetAddTabCommandParameter(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(AddTabCommandParameterProperty);
        }

        public static void SetAddTabCommandParameter(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabCommandParameterProperty, value);
        }

        public static readonly DependencyProperty AddTabToolTipProperty =
            DependencyProperty.RegisterAttached(
                "AddTabToolTip",
                typeof(object),
                typeof(TabAssist),
                new PropertyMetadata(null));

        public static object? GetAddTabToolTip(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(AddTabToolTipProperty);
        }

        public static void SetAddTabToolTip(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AddTabToolTipProperty, value);
        }

        #endregion Tab Closing & Add Tab

        #region Header Leading & Trailing Slots

        private static readonly DependencyPropertyKey _hasHeaderLeadingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderLeadingContent",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderLeadingContentProperty =
            _hasHeaderLeadingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderLeadingContentProperty);
        }

        public static readonly DependencyProperty HeaderLeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderLeadingContent",
                typeof(object),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderLeadingContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetHeaderLeadingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderLeadingContentProperty);
        }

        public static void SetHeaderLeadingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderLeadingContentProperty, value);
        }

        public static readonly DependencyProperty HeaderLeadingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderLeadingContentTemplate",
                typeof(DataTemplate),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetHeaderLeadingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderLeadingContentTemplateProperty);
        }

        public static void SetHeaderLeadingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderLeadingContentTemplateProperty, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderTrailingContentPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "HasHeaderTrailingContent",
                typeof(bool),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderTrailingContentProperty =
            _hasHeaderTrailingContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetHasHeaderTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(HasHeaderTrailingContentProperty);
        }

        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(
                    null,
                    (d, e) => d.SetValue(_hasHeaderTrailingContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null))));

        public static object? GetHeaderTrailingContent(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return element.GetValue(HeaderTrailingContentProperty);
        }

        public static void SetHeaderTrailingContent(DependencyObject element, object? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderTrailingContentProperty, value);
        }

        public static readonly DependencyProperty HeaderTrailingContentTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContentTemplate",
                typeof(DataTemplate),
                typeof(TabAssist),
                new FrameworkPropertyMetadata(null));

        public static DataTemplate? GetHeaderTrailingContentTemplate(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DataTemplate?)element.GetValue(HeaderTrailingContentTemplateProperty);
        }

        public static void SetHeaderTrailingContentTemplate(DependencyObject element, DataTemplate? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HeaderTrailingContentTemplateProperty, value);
        }

        #endregion Header Leading & Trailing Slots

        #region Close Execution Pipeline, Validation & Middle-Click

        internal static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        internal static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        private static void OnCloseTabCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is not TabItem { IsEnabled: true } tabItem || !TabItemAssist.GetIsClosable(tabItem))
            {
                e.CanExecute = false;
                return;
            }

            var parentTabControl = ItemsControl.ItemsControlFromItemContainer(tabItem) as TabControl;
            var dataItem = ResolveDataItem(parentTabControl, tabItem);
            var (command, parameter) = ResolveCloseCommand(parentTabControl, tabItem, dataItem);

            e.CanExecute = command is null || command.CanExecute(parameter);
        }

        private static void OnCloseTabCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is TabItem tabItem)
                RequestCloseTab(tabItem);
        }

        public static bool RequestCloseTab(TabItem tabItem)
        {
            if (tabItem is null || !tabItem.IsEnabled || !TabItemAssist.GetIsClosable(tabItem))
                return false;

            var parentTabControl = ItemsControl.ItemsControlFromItemContainer(tabItem) as TabControl;
            var dataItem = ResolveDataItem(parentTabControl, tabItem);

            var closingArgs = new TabItemClosingEventArgs(
                TabItemClosingEvent,
                (object?)parentTabControl ?? tabItem,
                tabItem,
                dataItem);
            tabItem.RaiseEvent(closingArgs);

            if (closingArgs.Cancel)
                return false;

            var (command, parameter) = ResolveCloseCommand(parentTabControl, tabItem, dataItem);
            if (command is not null)
            {
                if (!command.CanExecute(parameter))
                    return false;

                command.Execute(parameter);
            }
            else if (parentTabControl is not null && GetAutoRemoveOnClose(parentTabControl))
            {
                RemoveTabFromControl(parentTabControl, tabItem, dataItem);
            }

            var closedArgs = new TabItemClosedEventArgs(
                TabItemClosedEvent,
                (object?)parentTabControl ?? tabItem,
                tabItem,
                dataItem);
            ((UIElement?)parentTabControl ?? tabItem).RaiseEvent(closedArgs);
            return true;
        }

        private static void RemoveTabFromControl(TabControl tabControl, TabItem closingTabItem, object? dataItem)
        {
            if (dataItem is null)
                return;

            if (closingTabItem.IsSelected && tabControl.Items.Count > 1)
                SelectAdjacentEnabledTab(tabControl, dataItem);

            if (tabControl.ItemsSource is null)
            {
                if (tabControl.Items.Contains(dataItem))
                    tabControl.Items.Remove(dataItem);
            }
            else if (tabControl.ItemsSource is IList { IsReadOnly: false, IsFixedSize: false } list && list.Contains(dataItem))
            {
                list.Remove(dataItem);
            }
        }

        private static void SelectAdjacentEnabledTab(TabControl tabControl, object closingDataItem)
        {
            var closingIndex = tabControl.Items.IndexOf(closingDataItem);
            if (closingIndex < 0)
                return;

            for (var i = closingIndex + 1; i < tabControl.Items.Count; i++)
            {
                if (IsTabIndexSelectable(tabControl, i))
                {
                    tabControl.SetCurrentValue(Selector.SelectedIndexProperty, i);
                    return;
                }
            }

            for (var i = closingIndex - 1; i >= 0; i--)
            {
                if (IsTabIndexSelectable(tabControl, i))
                {
                    tabControl.SetCurrentValue(Selector.SelectedIndexProperty, i);
                    return;
                }
            }
        }

        private static bool IsTabIndexSelectable(TabControl tabControl, int index)
        {
            var container = tabControl.ItemContainerGenerator.ContainerFromIndex(index) as UIElement
                            ?? tabControl.Items[index] as UIElement;
            return container is null || (container.IsEnabled && container.Visibility == Visibility.Visible);
        }

        private static object? ResolveDataItem(TabControl? tabControl, TabItem tabItem)
        {
            if (tabControl is null)
                return tabItem;

            var item = tabControl.ItemContainerGenerator.ItemFromContainer(tabItem);
            return item == DependencyProperty.UnsetValue ? tabItem : item;
        }

        private static (ICommand? Command, object? Parameter) ResolveCloseCommand(
            TabControl? tabControl,
            TabItem tabItem,
            object? dataItem)
        {
            var itemCommand = TabItemAssist.GetCloseCommand(tabItem);
            if (itemCommand is not null)
                return (itemCommand, TabItemAssist.GetCloseCommandParameter(tabItem) ?? dataItem);

            if (tabControl is not null)
            {
                var controlCommand = GetCloseCommand(tabControl);
                if (controlCommand is not null)
                    return (controlCommand, dataItem);
            }

            return (null, dataItem);
        }

        private static void OnTabItemMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Middle ||
                sender is not TabItem { IsEnabled: true } tabItem ||
                !TabItemAssist.GetIsClosable(tabItem))
            {
                return;
            }

            var parentTabControl = ItemsControl.ItemsControlFromItemContainer(tabItem) as TabControl;
            if (parentTabControl is not null && !GetCloseOnMiddleClick(parentTabControl))
                return;

            if (!IsWithinTabHeader(tabItem, e.OriginalSource as DependencyObject))
                return;

            _middlePressedTab.SetTarget(tabItem);
            e.Handled = true;
        }

        private static void OnTabItemMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Middle || sender is not TabItem tabItem)
                return;

            _middlePressedTab.TryGetTarget(out var pressedTab);
            _middlePressedTab.SetTarget(null);

            if (!ReferenceEquals(pressedTab, tabItem) || !IsWithinTabHeader(tabItem, e.OriginalSource as DependencyObject))
                return;

            if (RequestCloseTab(tabItem))
                e.Handled = true;
        }

        private static bool IsWithinTabHeader(TabItem tabItem, DependencyObject? source)
        {
            if (source is null)
                return false;

            var headerRoot = tabItem.Template?.FindName(HeaderRootPartName, tabItem) as DependencyObject;
            var stopAt = headerRoot ?? tabItem;

            var current = source;
            while (current is not null)
            {
                if (ReferenceEquals(current, stopAt))
                    return true;

                if (headerRoot is not null && ReferenceEquals(current, tabItem))
                    return false;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        #endregion Close Execution Pipeline, Validation & Middle-Click
    }
}