using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum BannerColor
    {
        None,
        Info,
        Success,
        Warning,
        Error,
        Done,
    }

    public enum BannerVariant
    {
        Subtle,
        Filled,
        Outline,
    }

    public enum BannerSize
    {
        Default,
        Large,
    }

    public enum BannerLayout
    {
        Inline,
        Stacked,
    }

    public sealed class BannerClosingEventArgs(RoutedEvent routedEvent, object source) : RoutedEventArgs(routedEvent, source)
    {
        public bool Cancel { get; set; }
    }

    public delegate void BannerClosingEventHandler(object sender, BannerClosingEventArgs e);

    [StyleTypedProperty(Property = nameof(CloseButtonStyle), StyleTargetType = typeof(ButtonBase))]
    public class Banner : HeaderedContentControl
    {
        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        #region Commands & RoutedEvents

        public static readonly RoutedCommand DismissCommand = new(nameof(DismissCommand), typeof(Banner));

        public static readonly RoutedEvent ClosingEvent = EventManager.RegisterRoutedEvent(
            nameof(Closing),
            RoutingStrategy.Bubble,
            typeof(BannerClosingEventHandler),
            typeof(Banner));

        public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
            nameof(Closed),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Banner));

        public event BannerClosingEventHandler Closing
        {
            add => AddHandler(ClosingEvent, value);
            remove => RemoveHandler(ClosingEvent, value);
        }

        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        #endregion Commands & RoutedEvents

        #region Appearance Properties

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color),
            typeof(BannerColor),
            typeof(Banner),
            new PropertyMetadata(BannerColor.None));

        public BannerColor Color
        {
            get => (BannerColor)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant),
            typeof(BannerVariant),
            typeof(Banner),
            new PropertyMetadata(BannerVariant.Subtle));

        public BannerVariant Variant
        {
            get => (BannerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size),
            typeof(BannerSize),
            typeof(Banner),
            new PropertyMetadata(BannerSize.Default));

        public BannerSize Size
        {
            get => (BannerSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty LayoutProperty = DependencyProperty.Register(
            nameof(Layout),
            typeof(BannerLayout),
            typeof(Banner),
            new PropertyMetadata(BannerLayout.Inline));

        public BannerLayout Layout
        {
            get => (BannerLayout)GetValue(LayoutProperty);
            set => SetValue(LayoutProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(Banner),
            new PropertyMetadata(default(CornerRadius)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        #endregion Appearance Properties

        #region Icon Properties

        public static readonly DependencyProperty IconKindProperty = DependencyProperty.Register(
            nameof(IconKind),
            typeof(PackIconKind),
            typeof(Banner),
            new PropertyMetadata(PackIconKind.None));

        public PackIconKind IconKind
        {
            get => (PackIconKind)GetValue(IconKindProperty);
            set => SetValue(IconKindProperty, value);
        }

        public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.Register(
            nameof(IconForeground),
            typeof(Brush),
            typeof(Banner),
            new PropertyMetadata(null));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
            nameof(IconSize),
            typeof(double),
            typeof(Banner),
            new PropertyMetadata(16.0));

        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        public static readonly DependencyProperty ShowIconProperty = DependencyProperty.Register(
            nameof(ShowIcon),
            typeof(bool),
            typeof(Banner),
            new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, BooleanBoxes.Box(value));
        }

        #endregion Icon Properties

        #region Action Slot Properties

        private static readonly DependencyPropertyKey HasActionContentPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasActionContent),
            typeof(bool),
            typeof(Banner),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasActionContentProperty = HasActionContentPropertyKey.DependencyProperty;

        public bool HasActionContent => (bool)GetValue(HasActionContentProperty);

        public static readonly DependencyProperty ActionContentProperty = DependencyProperty.Register(
            nameof(ActionContent),
            typeof(object),
            typeof(Banner),
            new PropertyMetadata(null, OnActionContentChanged));

        public object? ActionContent
        {
            get => GetValue(ActionContentProperty);
            set => SetValue(ActionContentProperty, value);
        }

        public static readonly DependencyProperty ActionContentTemplateProperty = DependencyProperty.Register(
            nameof(ActionContentTemplate),
            typeof(DataTemplate),
            typeof(Banner),
            new PropertyMetadata(null));

        public DataTemplate? ActionContentTemplate
        {
            get => (DataTemplate?)GetValue(ActionContentTemplateProperty);
            set => SetValue(ActionContentTemplateProperty, value);
        }

        private static void OnActionContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            d.SetValue(HasActionContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null));
        }

        #endregion Action Slot Properties

        #region Close / Dismiss Properties

        public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
            nameof(IsClosable),
            typeof(bool),
            typeof(Banner),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool IsClosable
        {
            get => (bool)GetValue(IsClosableProperty);
            set => SetValue(IsClosableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen),
            typeof(bool),
            typeof(Banner),
            new FrameworkPropertyMetadata(
                BooleanBoxes.TrueBox,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsOpenChanged));

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseCommandProperty = DependencyProperty.Register(
            nameof(CloseCommand),
            typeof(ICommand),
            typeof(Banner),
            new PropertyMetadata(null));

        public ICommand? CloseCommand
        {
            get => (ICommand?)GetValue(CloseCommandProperty);
            set => SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty CloseCommandParameterProperty = DependencyProperty.Register(
            nameof(CloseCommandParameter),
            typeof(object),
            typeof(Banner),
            new PropertyMetadata(null));

        public object? CloseCommandParameter
        {
            get => GetValue(CloseCommandParameterProperty);
            set => SetValue(CloseCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseButtonStyleProperty = DependencyProperty.Register(
            nameof(CloseButtonStyle),
            typeof(Style),
            typeof(Banner),
            new PropertyMetadata(null));

        public Style? CloseButtonStyle
        {
            get => (Style?)GetValue(CloseButtonStyleProperty);
            set => SetValue(CloseButtonStyleProperty, value);
        }

        #endregion Close / Dismiss Properties

        static Banner()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Banner),
                new FrameworkPropertyMetadata(typeof(Banner)));

            CommandManager.RegisterClassCommandBinding(
                typeof(Banner),
                new CommandBinding(DismissCommand, OnDismissExecuted, OnDismissCanExecute));
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            var closingArgs = new BannerClosingEventArgs(ClosingEvent, this);
            RaiseEvent(closingArgs);

            if (closingArgs.Cancel)
            {
                return;
            }

            var command = CloseCommand;
            var parameter = CloseCommandParameter;
            if (command is not null && command.CanExecute(parameter))
            {
                command.Execute(parameter);
            }

            SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
        }

        private static void OnDismissCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is Banner { IsClosable: true, IsOpen: true };
            e.Handled = true;
        }

        private static void OnDismissExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is Banner banner)
            {
                banner.Close();
                e.Handled = true;
            }
        }

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Banner banner && e.NewValue is false)
            {
                banner.RaiseEvent(new RoutedEventArgs(ClosedEvent, banner));
            }
        }

        protected override AutomationPeer OnCreateAutomationPeer() => new BannerAutomationPeer(this);
    }

    public class BannerAutomationPeer(Banner owner) : FrameworkElementAutomationPeer(owner)
    {
        protected override string GetClassNameCore() => nameof(Banner);

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.StatusBar;

        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
            {
                return name;
            }

            if (Owner is not Banner banner)
                return string.Empty;

            var header = banner.Header as string;
            var content = banner.Content as string;

            if (!string.IsNullOrWhiteSpace(header) && !string.IsNullOrWhiteSpace(content))
            {
                return $"{header}: {content}";
            }

            return header ?? content ?? string.Empty;
        }
    }
}