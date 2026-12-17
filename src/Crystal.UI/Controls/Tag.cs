using Crystal.UI.Theming;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Визуальный вариант тега / чипа.
    /// </summary>
    public enum TagVariant
    {
        /// <summary>Чистая поверхность с тонкой рамкой (по умолчанию).</summary>
        Outline = 0,

        /// <summary>Мягкая тонированная подложка с деликатной семантической рамкой.</summary>
        Subtle = 1,

        /// <summary>Мягкая тонированная подложка без видимой рамки (стиль Secondary Badge).</summary>
        Soft = 2,

        /// <summary>Контрастная акцентная заливка высокой важности.</summary>
        Filled = 3
    }

    /// <summary>
    /// Семантический или палитровый цвет тега.
    /// </summary>
    public enum TagColor
    {
        Neutral = 0,
        Primary = 1,
        Success = 2,
        Warning = 3,
        Destructive = 4,
        Done = 5,
        Orange = 6,
        Pink = 7,
        Coral = 8
    }

    /// <summary>
    /// Размерная шкала тега.
    /// </summary>
    public enum TagSize
    {
        Sm = 0,
        Md = 1,
        Lg = 2
    }

    public sealed class TagClosingEventArgs(RoutedEvent routedEvent, object source)
        : RoutedEventArgs(routedEvent, source)
    {
        public bool Cancel { get; set; }
    }

    public delegate void TagClosingEventHandler(object sender, TagClosingEventArgs e);

    [TemplatePart(Name = PartCloseButtonName, Type = typeof(ButtonBase))]
    [StyleTypedProperty(Property = nameof(CloseButtonStyle), StyleTargetType = typeof(ButtonBase))]
    public partial class Tag : ContentControl, ICommandSource
    {
        public const string PartCloseButtonName = "PART_CloseButton";

        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private const double _focusRingOffset = 3.0;
        private static readonly CornerRadius _defaultCornerRadius = new(CrystalTheme.DefaultBaseRadius * 0.8);
        private static readonly CornerRadius _defaultFocusCornerRadius = new(CrystalTheme.DefaultBaseRadius * 0.8 + _focusRingOffset);

        private bool _canExecute = true;

        static Tag()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Tag),
                new FrameworkPropertyMetadata(typeof(Tag)));

            BorderThicknessProperty.OverrideMetadata(
                typeof(Tag),
                new FrameworkPropertyMetadata(new Thickness(1.0), OnCornerGeometryFactorChanged));

            CommandManager.RegisterClassCommandBinding(
                typeof(Tag),
                new CommandBinding(DismissCommand, OnDismissExecuted, OnDismissCanExecute));
        }

        #region Routed Commands & Events

        public static readonly RoutedCommand DismissCommand = new(nameof(DismissCommand), typeof(Tag));

        public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent(
            nameof(Click),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        public event RoutedEventHandler Click
        {
            add => AddHandler(ClickEvent, value);
            remove => RemoveHandler(ClickEvent, value);
        }

        public static readonly RoutedEvent SelectedEvent = EventManager.RegisterRoutedEvent(
            nameof(Selected),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        public event RoutedEventHandler Selected
        {
            add => AddHandler(SelectedEvent, value);
            remove => RemoveHandler(SelectedEvent, value);
        }

        public static readonly RoutedEvent UnselectedEvent = EventManager.RegisterRoutedEvent(
            nameof(Unselected),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        public event RoutedEventHandler Unselected
        {
            add => AddHandler(UnselectedEvent, value);
            remove => RemoveHandler(UnselectedEvent, value);
        }

        public static readonly RoutedEvent ClosingEvent = EventManager.RegisterRoutedEvent(
            nameof(Closing),
            RoutingStrategy.Bubble,
            typeof(TagClosingEventHandler),
            typeof(Tag));

        public event TagClosingEventHandler Closing
        {
            add => AddHandler(ClosingEvent, value);
            remove => RemoveHandler(ClosingEvent, value);
        }

        public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
            nameof(Closed),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        #endregion Routed Commands & Events



    }

    public class TagAutomationPeer : FrameworkElementAutomationPeer
    {
        public TagAutomationPeer(Tag owner)
            : base(owner)
        {
        }

        protected override string GetClassNameCore() => nameof(Tag);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => Owner is Tag { IsInteractive: true }
                ? AutomationControlType.Button
                : AutomationControlType.Text;

        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            return Owner is Tag { Content: string text } ? text : string.Empty;
        }
    }
}
