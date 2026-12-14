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
    public class Tag : ContentControl, ICommandSource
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

        #region Appearance & Clamped Capsule Geometry

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant),
            typeof(TagVariant),
            typeof(Tag),
            new PropertyMetadata(TagVariant.Outline));

        public TagVariant Variant
        {
            get => (TagVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color),
            typeof(TagColor),
            typeof(Tag),
            new PropertyMetadata(TagColor.Neutral));

        public TagColor Color
        {
            get => (TagColor)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size),
            typeof(TagSize),
            typeof(Tag),
            new PropertyMetadata(TagSize.Md));

        public TagSize Size
        {
            get => (TagSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty IsPillProperty = DependencyProperty.Register(
            nameof(IsPill),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox, OnCornerGeometryFactorChanged));

        public bool IsPill
        {
            get => (bool)GetValue(IsPillProperty);
            set => SetValue(IsPillProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new FrameworkPropertyMetadata(_defaultCornerRadius, OnCornerGeometryFactorChanged));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty UniformCornerRadiusProperty = DependencyProperty.Register(
            nameof(UniformCornerRadius),
            typeof(double),
            typeof(Tag),
            new FrameworkPropertyMetadata(double.NaN, OnUniformCornerRadiusChanged));

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        private static readonly DependencyPropertyKey _effectiveCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(EffectiveCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultCornerRadius));

        public static readonly DependencyProperty EffectiveCornerRadiusProperty = _effectiveCornerRadiusPropertyKey.DependencyProperty;

        /// <summary>
        /// Фактический радиус скругления с ограничением по min(ActualWidth, ActualHeight) / 2
        /// (исключает превращение капсул в овалы в WPF Border).
        /// </summary>
        public CornerRadius EffectiveCornerRadius => (CornerRadius)GetValue(EffectiveCornerRadiusProperty);

        private static readonly DependencyPropertyKey _innerCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(InnerCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultCornerRadius));

        public static readonly DependencyProperty InnerCornerRadiusProperty = _innerCornerRadiusPropertyKey.DependencyProperty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public CornerRadius InnerCornerRadius => (CornerRadius)GetValue(InnerCornerRadiusProperty);

        private static readonly DependencyPropertyKey _focusRingCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(FocusRingCornerRadius),
            typeof(CornerRadius),
            typeof(Tag),
            new PropertyMetadata(_defaultFocusCornerRadius));

        public static readonly DependencyProperty FocusRingCornerRadiusProperty = _focusRingCornerRadiusPropertyKey.DependencyProperty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public CornerRadius FocusRingCornerRadius => (CornerRadius)GetValue(FocusRingCornerRadiusProperty);

        private static void OnUniformCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag && e.NewValue is double radius && !double.IsNaN(radius) && !double.IsInfinity(radius) && radius >= 0.0)
            {
                tag.SetCurrentValue(CornerRadiusProperty, new CornerRadius(radius));
            }
        }

        private static void OnCornerGeometryFactorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag)
                tag.UpdateCornerRadii(tag.RenderSize);
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            UpdateCornerRadii(sizeInfo.NewSize);
        }

        private void UpdateCornerRadii(Size size)
        {
            var hasValidSize = size.Width > 0.0 && size.Height > 0.0 &&
                               !double.IsNaN(size.Width) && !double.IsNaN(size.Height);

            var maxRadius = hasValidSize
                ? Math.Max(0.0, Math.Min(size.Width, size.Height) * 0.5)
                : Math.Max(0.0, (MinHeight > 0.0 && !double.IsNaN(MinHeight) ? MinHeight : 24.0) * 0.5);

            CornerRadius effective;
            if (IsPill)
            {
                effective = new CornerRadius(maxRadius);
            }
            else
            {
                var raw = CornerRadius;
                effective = new CornerRadius(
                    ClampCorner(raw.TopLeft, maxRadius),
                    ClampCorner(raw.TopRight, maxRadius),
                    ClampCorner(raw.BottomRight, maxRadius),
                    ClampCorner(raw.BottomLeft, maxRadius));
            }

            var bt = BorderThickness;
            var inset = Math.Max(Math.Max(bt.Left, bt.Right), Math.Max(bt.Top, bt.Bottom));

            var inner = new CornerRadius(
                Math.Max(0.0, effective.TopLeft - inset),
                Math.Max(0.0, effective.TopRight - inset),
                Math.Max(0.0, effective.BottomRight - inset),
                Math.Max(0.0, effective.BottomLeft - inset));

            var focus = new CornerRadius(
                effective.TopLeft + _focusRingOffset,
                effective.TopRight + _focusRingOffset,
                effective.BottomRight + _focusRingOffset,
                effective.BottomLeft + _focusRingOffset);

            SetValue(_effectiveCornerRadiusPropertyKey, effective);
            SetValue(_innerCornerRadiusPropertyKey, inner);
            SetValue(_focusRingCornerRadiusPropertyKey, focus);
        }

        private static double ClampCorner(double value, double max)
        {
            if (double.IsNaN(value) || value < 0.0)
                return 0.0;

            return value > max ? max : value;
        }

        #endregion Appearance & Clamped Capsule Geometry

        #region Dot Indicator & Leading Icon

        public static readonly DependencyProperty ShowDotProperty = DependencyProperty.Register(
            nameof(ShowDot),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowDot
        {
            get => (bool)GetValue(ShowDotProperty);
            set => SetValue(ShowDotProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty DotBrushProperty = DependencyProperty.Register(
            nameof(DotBrush),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null));

        public Brush? DotBrush
        {
            get => (Brush?)GetValue(DotBrushProperty);
            set => SetValue(DotBrushProperty, value);
        }

        public static readonly DependencyProperty HasLeadingIconProperty = DependencyProperty.Register(
            nameof(HasLeadingIcon),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool HasLeadingIcon
        {
            get => (bool)GetValue(HasLeadingIconProperty);
            set => SetValue(HasLeadingIconProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeadingIconProperty = DependencyProperty.Register(
            nameof(LeadingIcon),
            typeof(PackIconKind),
            typeof(Tag),
            new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public PackIconKind LeadingIcon
        {
            get => (PackIconKind)GetValue(LeadingIconProperty);
            set => SetValue(LeadingIconProperty, value);
        }

        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
            nameof(IconSize),
            typeof(double),
            typeof(Tag),
            new PropertyMetadata(12.0));

        [TypeConverter(typeof(LengthConverter))]
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        private static readonly DependencyPropertyKey _hasIconForegroundPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasIconForeground),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasIconForegroundProperty = _hasIconForegroundPropertyKey.DependencyProperty;

        public bool HasIconForeground => (bool)GetValue(HasIconForegroundProperty);

        public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.Register(
            nameof(IconForeground),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null, OnIconForegroundChanged));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag && !tag.HasLeadingIcon)
                tag.SetCurrentValue(HasLeadingIconProperty, BooleanBoxes.TrueBox);
        }

        private static void OnIconForegroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => d.SetValue(_hasIconForegroundPropertyKey, BooleanBoxes.Box(e.NewValue is not null));

        #endregion Dot Indicator & Leading Icon

        #region LeftContent & RightContent Slots

        private static readonly DependencyPropertyKey _hasLeftContentPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasLeftContent),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasLeftContentProperty = _hasLeftContentPropertyKey.DependencyProperty;

        public bool HasLeftContent => (bool)GetValue(HasLeftContentProperty);

        public static readonly DependencyProperty LeftContentProperty = DependencyProperty.Register(
            nameof(LeftContent),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnLeftContentChanged));

        public object? LeftContent
        {
            get => GetValue(LeftContentProperty);
            set => SetValue(LeftContentProperty, value);
        }

        public static readonly DependencyProperty LeftContentTemplateProperty = DependencyProperty.Register(
            nameof(LeftContentTemplate),
            typeof(DataTemplate),
            typeof(Tag),
            new PropertyMetadata(null));

        public DataTemplate? LeftContentTemplate
        {
            get => (DataTemplate?)GetValue(LeftContentTemplateProperty);
            set => SetValue(LeftContentTemplateProperty, value);
        }

        public static readonly DependencyProperty LeftContentStringFormatProperty = DependencyProperty.Register(
            nameof(LeftContentStringFormat),
            typeof(string),
            typeof(Tag),
            new PropertyMetadata(null));

        public string? LeftContentStringFormat
        {
            get => (string?)GetValue(LeftContentStringFormatProperty);
            set => SetValue(LeftContentStringFormatProperty, value);
        }

        private static readonly DependencyPropertyKey _hasRightContentPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasRightContent),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasRightContentProperty = _hasRightContentPropertyKey.DependencyProperty;

        public bool HasRightContent => (bool)GetValue(HasRightContentProperty);

        public static readonly DependencyProperty RightContentProperty = DependencyProperty.Register(
            nameof(RightContent),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnRightContentChanged));

        public object? RightContent
        {
            get => GetValue(RightContentProperty);
            set => SetValue(RightContentProperty, value);
        }

        public static readonly DependencyProperty RightContentTemplateProperty = DependencyProperty.Register(
            nameof(RightContentTemplate),
            typeof(DataTemplate),
            typeof(Tag),
            new PropertyMetadata(null));

        public DataTemplate? RightContentTemplate
        {
            get => (DataTemplate?)GetValue(RightContentTemplateProperty);
            set => SetValue(RightContentTemplateProperty, value);
        }

        public static readonly DependencyProperty RightContentStringFormatProperty = DependencyProperty.Register(
            nameof(RightContentStringFormat),
            typeof(string),
            typeof(Tag),
            new PropertyMetadata(null));

        public string? RightContentStringFormat
        {
            get => (string?)GetValue(RightContentStringFormatProperty);
            set => SetValue(RightContentStringFormatProperty, value);
        }

        private static void OnLeftContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => d.SetValue(_hasLeftContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null));

        private static void OnRightContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => d.SetValue(_hasRightContentPropertyKey, BooleanBoxes.Box(e.NewValue is not null));

        #endregion LeftContent & RightContent Slots

        #region Interactive / Chip Properties

        private static readonly DependencyPropertyKey _isInteractivePropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IsInteractive),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsInteractiveProperty = _isInteractivePropertyKey.DependencyProperty;

        public bool IsInteractive => (bool)GetValue(IsInteractiveProperty);

        private static readonly DependencyPropertyKey _isPressedPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IsPressed),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsPressedProperty = _isPressedPropertyKey.DependencyProperty;

        public bool IsPressed
        {
            get => (bool)GetValue(IsPressedProperty);
            private set => SetValue(_isPressedPropertyKey, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsClickableProperty = DependencyProperty.Register(
            nameof(IsClickable),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox, OnInteractivityFactorChanged));

        public bool IsClickable
        {
            get => (bool)GetValue(IsClickableProperty);
            set => SetValue(IsClickableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsCheckableProperty = DependencyProperty.Register(
            nameof(IsCheckable),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox, OnInteractivityFactorChanged));

        public bool IsCheckable
        {
            get => (bool)GetValue(IsCheckableProperty);
            set => SetValue(IsCheckableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
            nameof(IsSelected),
            typeof(bool),
            typeof(Tag),
            new FrameworkPropertyMetadata(
                BooleanBoxes.FalseBox,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsSelectedChanged));

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowSelectionCheckmarkProperty = DependencyProperty.Register(
            nameof(ShowSelectionCheckmark),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowSelectionCheckmark
        {
            get => (bool)GetValue(ShowSelectionCheckmarkProperty);
            set => SetValue(ShowSelectionCheckmarkProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
            nameof(Command),
            typeof(ICommand),
            typeof(Tag),
            new PropertyMetadata(null, OnCommandChanged));

        public ICommand? Command
        {
            get => (ICommand?)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
            nameof(CommandParameter),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnCommandParameterChanged));

        public object? CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        public static readonly DependencyProperty CommandTargetProperty = DependencyProperty.Register(
            nameof(CommandTarget),
            typeof(IInputElement),
            typeof(Tag),
            new PropertyMetadata(null, OnCommandParameterChanged));

        public IInputElement? CommandTarget
        {
            get => (IInputElement?)GetValue(CommandTargetProperty);
            set => SetValue(CommandTargetProperty, value);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.Register(
            nameof(HoverBackground),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public Brush? HoverBackground
        {
            get => (Brush?)GetValue(HoverBackgroundProperty);
            set => SetValue(HoverBackgroundProperty, value);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register(
            nameof(PressedBackground),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public Brush? PressedBackground
        {
            get => (Brush?)GetValue(PressedBackgroundProperty);
            set => SetValue(PressedBackgroundProperty, value);
        }

        private static void OnInteractivityFactorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag)
                tag.UpdateIsInteractive();
        }

        private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Tag tag)
                return;

            var routedEvent = (bool)e.NewValue ? SelectedEvent : UnselectedEvent;
            tag.RaiseEvent(new RoutedEventArgs(routedEvent, tag));
        }

        private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Tag tag)
                return;

            if (e.OldValue is ICommand oldCommand)
                CanExecuteChangedEventManager.RemoveHandler(oldCommand, tag.OnCommandCanExecuteChanged);

            if (e.NewValue is ICommand newCommand)
                CanExecuteChangedEventManager.AddHandler(newCommand, tag.OnCommandCanExecuteChanged);

            tag.UpdateIsInteractive();
            tag.UpdateCanExecute();
        }

        private static void OnCommandParameterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Tag tag)
                tag.UpdateCanExecute();
        }

        private void OnCommandCanExecuteChanged(object? sender, EventArgs e)
            => UpdateCanExecute();

        private void UpdateIsInteractive()
        {
            var interactive = IsClickable || IsCheckable || Command is not null;
            SetValue(_isInteractivePropertyKey, BooleanBoxes.Box(interactive));

            if (!interactive && IsPressed)
                IsPressed = false;
        }

        private void UpdateCanExecute()
        {
            var canExecute = true;
            var command = Command;

            if (command is not null)
            {
                var parameter = CommandParameter;
                canExecute = command is RoutedCommand routed
                    ? routed.CanExecute(parameter, CommandTarget ?? this)
                    : command.CanExecute(parameter);
            }

            if (_canExecute != canExecute)
            {
                _canExecute = canExecute;
                CoerceValue(IsEnabledProperty);
            }
        }

        protected override bool IsEnabledCore => base.IsEnabledCore && _canExecute;

        #endregion Interactive / Chip Properties

        #region Close / Dismiss Properties

        public static readonly DependencyProperty ShowCloseButtonProperty = DependencyProperty.Register(
            nameof(ShowCloseButton),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseButtonCommandProperty = DependencyProperty.Register(
            nameof(CloseButtonCommand),
            typeof(ICommand),
            typeof(Tag),
            new PropertyMetadata(null, OnCloseButtonCommandChanged));

        public ICommand? CloseButtonCommand
        {
            get => (ICommand?)GetValue(CloseButtonCommandProperty);
            set => SetValue(CloseButtonCommandProperty, value);
        }

        public static readonly DependencyProperty CloseButtonCommandParameterProperty = DependencyProperty.Register(
            nameof(CloseButtonCommandParameter),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnCloseButtonCommandParameterChanged));

        public object? CloseButtonCommandParameter
        {
            get => GetValue(CloseButtonCommandParameterProperty);
            set => SetValue(CloseButtonCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseButtonStyleProperty = DependencyProperty.Register(
            nameof(CloseButtonStyle),
            typeof(Style),
            typeof(Tag),
            new PropertyMetadata(null));

        public Style? CloseButtonStyle
        {
            get => (Style?)GetValue(CloseButtonStyleProperty);
            set => SetValue(CloseButtonStyleProperty, value);
        }

        public static readonly DependencyProperty CloseButtonToolTipProperty = DependencyProperty.Register(
            nameof(CloseButtonToolTip),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null));

        public object? CloseButtonToolTip
        {
            get => GetValue(CloseButtonToolTipProperty);
            set => SetValue(CloseButtonToolTipProperty, value);
        }

        public static readonly DependencyProperty AutoCollapseOnCloseProperty = DependencyProperty.Register(
            nameof(AutoCollapseOnClose),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool AutoCollapseOnClose
        {
            get => (bool)GetValue(AutoCollapseOnCloseProperty);
            set => SetValue(AutoCollapseOnCloseProperty, BooleanBoxes.Box(value));
        }

        private static void OnCloseButtonCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Tag tag)
                return;

            if (e.OldValue is ICommand oldCommand)
                CanExecuteChangedEventManager.RemoveHandler(oldCommand, tag.OnCloseCommandCanExecuteChanged);

            if (e.NewValue is ICommand newCommand)
                CanExecuteChangedEventManager.AddHandler(newCommand, tag.OnCloseCommandCanExecuteChanged);

            CommandManager.InvalidateRequerySuggested();
        }

        private static void OnCloseButtonCommandParameterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => CommandManager.InvalidateRequerySuggested();

        private void OnCloseCommandCanExecuteChanged(object? sender, EventArgs e)
            => CommandManager.InvalidateRequerySuggested();

        #endregion Close / Dismiss Properties

        #region Input & Action Handling

        public void Close()
        {
            if (!IsEnabled)
                return;

            var closingArgs = new TagClosingEventArgs(ClosingEvent, this);
            RaiseEvent(closingArgs);

            if (closingArgs.Cancel)
                return;

            var command = CloseButtonCommand;
            var parameter = CloseButtonCommandParameter;
            if (command is not null)
            {
                if (command is RoutedCommand routed)
                {
                    if (!routed.CanExecute(parameter, this))
                        return;

                    routed.Execute(parameter, this);
                }
                else
                {
                    if (!command.CanExecute(parameter))
                        return;

                    command.Execute(parameter);
                }
            }

            if (AutoCollapseOnClose)
                SetCurrentValue(VisibilityProperty, Visibility.Collapsed);

            RaiseEvent(new RoutedEventArgs(ClosedEvent, this));
        }

        protected virtual void OnClick()
        {
            if (IsCheckable)
                SetCurrentValue(IsSelectedProperty, BooleanBoxes.Box(!IsSelected));

            RaiseEvent(new RoutedEventArgs(ClickEvent, this));

            var command = Command;
            if (command is not null)
            {
                var parameter = CommandParameter;
                var target = CommandTarget ?? this;

                if (command is RoutedCommand routed)
                {
                    if (routed.CanExecute(parameter, target))
                        routed.Execute(parameter, target);
                }
                else if (command.CanExecute(parameter))
                {
                    command.Execute(parameter);
                }
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);

            if (e.Handled || !IsInteractive || !IsEnabled)
                return;

            if (IsFromNestedInteractiveElement(e.OriginalSource as DependencyObject))
                return;

            if (Focusable)
                Focus();

            CaptureMouse();
            if (IsMouseCaptured)
                IsPressed = true;

            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!IsMouseCaptured || e.LeftButton != MouseButtonState.Pressed)
                return;

            var pos = e.GetPosition(this);
            IsPressed = pos.X >= 0 && pos.Y >= 0 && pos.X <= RenderSize.Width && pos.Y <= RenderSize.Height;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);

            if (!IsMouseCaptured)
                return;

            var shouldClick = IsPressed;
            ReleaseMouseCapture();
            IsPressed = false;
            e.Handled = true;

            if (shouldClick && IsInteractive && IsEnabled)
                OnClick();
        }

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            IsPressed = false;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Handled || !IsEnabled)
                return;

            if ((e.KeyboardDevice.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
                return;

            if (IsInteractive && e.Key is Key.Space or Key.Enter)
            {
                IsPressed = false;
                OnClick();
                e.Handled = true;
            }
            else if (ShowCloseButton && e.Key is Key.Delete or Key.Back)
            {
                Close();
                e.Handled = true;
            }
        }

        private static void OnDismissCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is not Tag { ShowCloseButton: true, IsEnabled: true } tag)
            {
                e.CanExecute = false;
            }
            else
            {
                var cmd = tag.CloseButtonCommand;
                var param = tag.CloseButtonCommandParameter;
                e.CanExecute = cmd is null ||
                               (cmd is RoutedCommand routed ? routed.CanExecute(param, tag) : cmd.CanExecute(param));
            }

            e.Handled = true;
        }

        private static void OnDismissExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is Tag tag)
            {
                tag.Close();
                e.Handled = true;
            }
        }

        private bool IsFromNestedInteractiveElement(DependencyObject? source)
        {
            var current = source;
            while (current is not null && !ReferenceEquals(current, this))
            {
                if (current is ButtonBase or TextBoxBase)
                    return true;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        protected override AutomationPeer OnCreateAutomationPeer() => new TagAutomationPeer(this);

        #endregion Input & Action Handling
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