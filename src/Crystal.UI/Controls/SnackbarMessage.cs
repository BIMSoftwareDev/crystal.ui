using Crystal.UI.Converters;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Crystal.UI.Controls
{
    [TypeConverter(typeof(SnackbarMessageTypeConverter))]
    [TemplatePart(Name = ActionButtonPartName, Type = typeof(ButtonBase))]
    [TemplatePart(Name = CloseButtonPartName, Type = typeof(ButtonBase))]
    public class SnackbarMessage : ContentControl
    {
        public const string ActionButtonPartName = "PART_ActionButton";
        public const string CloseButtonPartName = "PART_CloseButton";

        private const int _inlineAutoMaxCharacters = 78;
        private const int _inlineWithTitleAutoMaxCharacters = 52;

        private ButtonBase? _actionButton;
        private ButtonBase? _closeButton;

        static SnackbarMessage()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(SnackbarMessage),
                new FrameworkPropertyMetadata(typeof(SnackbarMessage)));

            ContentProperty.OverrideMetadata(
                typeof(SnackbarMessage),
                new FrameworkPropertyMetadata(null, OnLayoutContentAffectingChanged));
        }

        #region Title & HasTitle

        private static readonly DependencyPropertyKey _hasTitlePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasTitle),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasTitleProperty = _hasTitlePropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasTitle => (bool)GetValue(HasTitleProperty);

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null, OnTitleChanged));

        public object? Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty TitleTemplateProperty =
            DependencyProperty.Register(
                nameof(TitleTemplate),
                typeof(DataTemplate),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public DataTemplate? TitleTemplate
        {
            get => (DataTemplate?)GetValue(TitleTemplateProperty);
            set => SetValue(TitleTemplateProperty, value);
        }

        public static readonly DependencyProperty TitleStringFormatProperty =
            DependencyProperty.Register(
                nameof(TitleStringFormat),
                typeof(string),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public string? TitleStringFormat
        {
            get => (string?)GetValue(TitleStringFormatProperty);
            set => SetValue(TitleStringFormatProperty, value);
        }

        private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var message = (SnackbarMessage)d;
            var hasTitle = e.NewValue is string s ? !string.IsNullOrWhiteSpace(s) : e.NewValue is not null;
            message.SetValue(_hasTitlePropertyKey, hasTitle);
            message.UpdateEffectiveActionPlacement();
        }

        #endregion Title & HasTitle

        #region Kind, Appearance & Icon

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(SnackbarKind),
                typeof(SnackbarMessage),
                new PropertyMetadata(SnackbarKind.Default));

        public SnackbarKind Kind
        {
            get => (SnackbarKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public static readonly DependencyProperty AppearanceProperty =
            DependencyProperty.Register(
                nameof(Appearance),
                typeof(SnackbarAppearance),
                typeof(SnackbarMessage),
                new PropertyMetadata(SnackbarAppearance.Surface));

        public SnackbarAppearance Appearance
        {
            get => (SnackbarAppearance)GetValue(AppearanceProperty);
            set => SetValue(AppearanceProperty, value);
        }

        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, value);
        }

        private static readonly DependencyPropertyKey _hasCustomIconPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasCustomIcon),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasCustomIconProperty = _hasCustomIconPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasCustomIcon => (bool)GetValue(HasCustomIconProperty);

        public static readonly DependencyProperty IconKindProperty =
            DependencyProperty.Register(
                nameof(IconKind),
                typeof(PackIconKind?),
                typeof(SnackbarMessage),
                new PropertyMetadata(null, OnIconKindChanged));

        public PackIconKind? IconKind
        {
            get => (PackIconKind?)GetValue(IconKindProperty);
            set => SetValue(IconKindProperty, value);
        }

        private static void OnIconKindChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var message = (SnackbarMessage)d;
            var hasIcon = e.NewValue is not null;
            message.SetValue(_hasCustomIconPropertyKey, hasIcon);

            if (hasIcon && message.ReadLocalValue(ShowIconProperty) == DependencyProperty.UnsetValue)
            {
                message.SetCurrentValue(ShowIconProperty, true);
            }
        }

        #endregion Kind, Appearance & Icon

        #region Action Button & Placement

        private static readonly DependencyPropertyKey _hasActionPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasAction),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasActionProperty = _hasActionPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasAction => (bool)GetValue(HasActionProperty);

        public static readonly DependencyProperty ActionCommandProperty =
            DependencyProperty.Register(
                nameof(ActionCommand),
                typeof(ICommand),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public ICommand? ActionCommand
        {
            get => (ICommand?)GetValue(ActionCommandProperty);
            set => SetValue(ActionCommandProperty, value);
        }

        public static readonly DependencyProperty ActionCommandParameterProperty =
            DependencyProperty.Register(
                nameof(ActionCommandParameter),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public object? ActionCommandParameter
        {
            get => GetValue(ActionCommandParameterProperty);
            set => SetValue(ActionCommandParameterProperty, value);
        }

        public static readonly DependencyProperty ActionContentProperty =
            DependencyProperty.Register(
                nameof(ActionContent),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null, OnActionContentChanged));

        public object? ActionContent
        {
            get => GetValue(ActionContentProperty);
            set => SetValue(ActionContentProperty, value);
        }

        public static readonly DependencyProperty ActionContentTemplateProperty =
            DependencyProperty.Register(
                nameof(ActionContentTemplate),
                typeof(DataTemplate),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public DataTemplate? ActionContentTemplate
        {
            get => (DataTemplate?)GetValue(ActionContentTemplateProperty);
            set => SetValue(ActionContentTemplateProperty, value);
        }

        public static readonly DependencyProperty ActionContentStringFormatProperty =
            DependencyProperty.Register(
                nameof(ActionContentStringFormat),
                typeof(string),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public string? ActionContentStringFormat
        {
            get => (string?)GetValue(ActionContentStringFormatProperty);
            set => SetValue(ActionContentStringFormatProperty, value);
        }

        public static readonly DependencyProperty ActionContentTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(ActionContentTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public DataTemplateSelector? ActionContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(ActionContentTemplateSelectorProperty);
            set => SetValue(ActionContentTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty ActionButtonPlacementProperty =
            DependencyProperty.Register(
                nameof(ActionButtonPlacement),
                typeof(SnackbarActionButtonPlacementMode),
                typeof(SnackbarMessage),
                new PropertyMetadata(SnackbarActionButtonPlacementMode.Auto, OnLayoutContentAffectingChanged));

        public SnackbarActionButtonPlacementMode ActionButtonPlacement
        {
            get => (SnackbarActionButtonPlacementMode)GetValue(ActionButtonPlacementProperty);
            set => SetValue(ActionButtonPlacementProperty, value);
        }

        private static readonly DependencyPropertyKey _effectiveActionPlacementPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(EffectiveActionPlacement),
                typeof(SnackbarActionButtonPlacementMode),
                typeof(SnackbarMessage),
                new PropertyMetadata(SnackbarActionButtonPlacementMode.Inline));

        public static readonly DependencyProperty EffectiveActionPlacementProperty =
            _effectiveActionPlacementPropertyKey.DependencyProperty;

        [Browsable(false)]
        public SnackbarActionButtonPlacementMode EffectiveActionPlacement =>
            (SnackbarActionButtonPlacementMode)GetValue(EffectiveActionPlacementProperty);

        private static void OnActionContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var message = (SnackbarMessage)d;
            var hasAction = e.NewValue is string s ? !string.IsNullOrEmpty(s) : e.NewValue is not null;
            message.SetValue(_hasActionPropertyKey, hasAction);
            message.UpdateEffectiveActionPlacement();
        }

        private static void OnLayoutContentAffectingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((SnackbarMessage)d).UpdateEffectiveActionPlacement();

        private void UpdateEffectiveActionPlacement()
        {
            var resolved = ActionButtonPlacement switch
            {
                SnackbarActionButtonPlacementMode.Inline => SnackbarActionButtonPlacementMode.Inline,
                SnackbarActionButtonPlacementMode.SeparateLine => SnackbarActionButtonPlacementMode.SeparateLine,
                _ => ShouldUseSeparateLine()
                    ? SnackbarActionButtonPlacementMode.SeparateLine
                    : SnackbarActionButtonPlacementMode.Inline
            };

            SetValue(_effectiveActionPlacementPropertyKey, resolved);
        }

        private bool ShouldUseSeparateLine()
        {
            if (!HasAction)
                return false;

            if (Content is string text)
            {
                if (text.IndexOf('\n') >= 0)
                    return true;

                var threshold = HasTitle ? _inlineWithTitleAutoMaxCharacters : _inlineAutoMaxCharacters;
                return text.Length > threshold;
            }

            return HasTitle && Content is UIElement;
        }

        #endregion Action Button & Placement

        #region Close Button & Content Limits

        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.Register(
                nameof(IsClosable),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        public bool IsClosable
        {
            get => (bool)GetValue(IsClosableProperty);
            set => SetValue(IsClosableProperty, value);
        }

        public static readonly DependencyProperty CloseToolTipProperty =
            DependencyProperty.Register(
                nameof(CloseToolTip),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        public object? CloseToolTip
        {
            get => GetValue(CloseToolTipProperty);
            set => SetValue(CloseToolTipProperty, value);
        }

        public static readonly DependencyProperty ContentMaxHeightProperty =
            DependencyProperty.RegisterAttached(
                "ContentMaxHeight",
                typeof(double),
                typeof(SnackbarMessage),
                new PropertyMetadata(120d));

        public static void SetContentMaxHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ContentMaxHeightProperty, value);
        }

        public static double GetContentMaxHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ContentMaxHeightProperty);
        }

        #endregion Close Button & Content Limits

        #region Routed Events (ActionClick / CloseClick)

        public static readonly RoutedEvent ActionClickEvent =
            EventManager.RegisterRoutedEvent(
                nameof(ActionClick),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(SnackbarMessage));

        [Category("Behavior")]
        public event RoutedEventHandler ActionClick
        {
            add => AddHandler(ActionClickEvent, value);
            remove => RemoveHandler(ActionClickEvent, value);
        }

        public static readonly RoutedEvent CloseClickEvent =
            EventManager.RegisterRoutedEvent(
                nameof(CloseClick),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(SnackbarMessage));

        [Category("Behavior")]
        public event RoutedEventHandler CloseClick
        {
            add => AddHandler(CloseClickEvent, value);
            remove => RemoveHandler(CloseClickEvent, value);
        }

        #endregion Routed Events (ActionClick / CloseClick)

        public override void OnApplyTemplate()
        {
            if (_actionButton is not null)
                _actionButton.Click -= OnActionButtonClick;
            if (_closeButton is not null)
                _closeButton.Click -= OnCloseButtonClick;

            base.OnApplyTemplate();

            _actionButton = GetTemplateChild(ActionButtonPartName) as ButtonBase;
            _closeButton = GetTemplateChild(CloseButtonPartName) as ButtonBase;

            if (_actionButton is not null)
                _actionButton.Click += OnActionButtonClick;
            if (_closeButton is not null)
                _closeButton.Click += OnCloseButtonClick;

            UpdateEffectiveActionPlacement();
        }

        protected virtual void OnActionClick()
            => RaiseEvent(new RoutedEventArgs(ActionClickEvent, this));

        protected virtual void OnCloseClick()
            => RaiseEvent(new RoutedEventArgs(CloseClickEvent, this));

        private void OnActionButtonClick(object sender, RoutedEventArgs e) => OnActionClick();

        private void OnCloseButtonClick(object sender, RoutedEventArgs e) => OnCloseClick();
    }
}