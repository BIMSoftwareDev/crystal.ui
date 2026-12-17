using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public partial class Actionbar : ItemsControl
    {
        #region IsOpen, Animation & Escape Behavior

        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(
                nameof(IsOpen),
                typeof(bool),
                typeof(Actionbar),
                new FrameworkPropertyMetadata(
                    true,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsOpenChanged));

        /// <summary>
        /// Управляет плавным появлением и скрытием всплывающей панели действий.
        /// </summary>
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(true, OnIsAnimationEnabledChanged));

        /// <summary>
        /// Включает или отключает анимацию появления и скрытия панели действий.
        /// </summary>
        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, value);
        }

        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(true, OnCloseOnEscapeChanged));

        /// <summary>
        /// Автоматически вызывать сброс/закрытие по клавише Escape в родительском окне, если фокус не занят попапом или редактированием ячейки.
        /// </summary>
        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, value);
        }

        #endregion IsOpen, Animation & Escape Behavior
        #region Selection Counter & Header

        public static readonly DependencyProperty SelectionCountProperty =
            DependencyProperty.Register(
                nameof(SelectionCount),
                typeof(int),
                typeof(Actionbar),
                new PropertyMetadata(0, OnStatusPropertiesChanged));

        public int SelectionCount
        {
            get => (int)GetValue(SelectionCountProperty);
            set => SetValue(SelectionCountProperty, value);
        }

        public static readonly DependencyProperty SelectionStringFormatProperty =
            DependencyProperty.Register(
                nameof(SelectionStringFormat),
                typeof(string),
                typeof(Actionbar),
                new PropertyMetadata(CrystalStrings.ActionbarSelectionFormat, OnStatusPropertiesChanged));

        public string? SelectionStringFormat
        {
            get => (string?)GetValue(SelectionStringFormatProperty);
            set => SetValue(SelectionStringFormatProperty, value);
        }

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(null, OnHeaderChanged));

        /// <summary>
        /// Произвольный контент слева от команд (переопределяет текстовый счётчик SelectionCount, если задан).
        /// </summary>
        [Bindable(true)]
        [Category("Content")]
        public object? Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplate),
                typeof(DataTemplate),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public DataTemplate? HeaderTemplate
        {
            get => (DataTemplate?)GetValue(HeaderTemplateProperty);
            set => SetValue(HeaderTemplateProperty, value);
        }

        private static readonly DependencyPropertyKey _formattedSelectionTextPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(FormattedSelectionText),
                typeof(string),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public static readonly DependencyProperty FormattedSelectionTextProperty =
            _formattedSelectionTextPropertyKey.DependencyProperty;

        [Browsable(false)]
        public string? FormattedSelectionText
        {
            get => (string?)GetValue(FormattedSelectionTextProperty);
            private set => SetValue(_formattedSelectionTextPropertyKey, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHeader),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasHeaderProperty = _hasHeaderPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasHeader
        {
            get => (bool)GetValue(HasHeaderProperty);
            private set => SetValue(_hasHeaderPropertyKey, value);
        }

        private static readonly DependencyPropertyKey _hasSelectionTextPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasSelectionText),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasSelectionTextProperty = _hasSelectionTextPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasSelectionText
        {
            get => (bool)GetValue(HasSelectionTextProperty);
            private set => SetValue(_hasSelectionTextPropertyKey, value);
        }

        private static readonly DependencyPropertyKey _hasStatusSectionPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasStatusSection),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasStatusSectionProperty = _hasStatusSectionPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasStatusSection
        {
            get => (bool)GetValue(HasStatusSectionProperty);
            private set => SetValue(_hasStatusSectionPropertyKey, value);
        }

        #endregion Selection Counter & Header
        #region Close / Clear Selection Button

        public static readonly DependencyProperty ShowCloseButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false, OnStatusPropertiesChanged));

        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, value);
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.Register(
                nameof(CloseCommand),
                typeof(ICommand),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public ICommand? CloseCommand
        {
            get => (ICommand?)GetValue(CloseCommandProperty);
            set => SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty CloseCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CloseCommandParameter),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(null));

        public object? CloseCommandParameter
        {
            get => GetValue(CloseCommandParameterProperty);
            set => SetValue(CloseCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseButtonToolTipProperty =
            DependencyProperty.Register(
                nameof(CloseButtonToolTip),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(CrystalStrings.ActionbarCloseButtonToolTip));

        public object? CloseButtonToolTip
        {
            get => GetValue(CloseButtonToolTipProperty);
            set => SetValue(CloseButtonToolTipProperty, value);
        }

        #endregion Close / Clear Selection Button
        #region UniformCornerRadius

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(Actionbar),
                new FrameworkPropertyMetadata(DefaultUniformCornerRadius),
                IsValidCornerRadius);

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        #endregion UniformCornerRadius
        #region Routed Events

        public static readonly RoutedEvent OpenedEvent =
            EventManager.RegisterRoutedEvent(nameof(Opened), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        public event RoutedEventHandler Opened
        {
            add => AddHandler(OpenedEvent, value);
            remove => RemoveHandler(OpenedEvent, value);
        }

        public static readonly RoutedEvent ClosedEvent =
            EventManager.RegisterRoutedEvent(nameof(Closed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        public static readonly RoutedEvent DismissedEvent =
            EventManager.RegisterRoutedEvent(nameof(Dismissed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        /// <summary>
        /// Вызывается при нажатии кнопки сброса (×) или клавиши Escape.
        /// </summary>
        public event RoutedEventHandler Dismissed
        {
            add => AddHandler(DismissedEvent, value);
            remove => RemoveHandler(DismissedEvent, value);
        }

        #endregion Routed Events
    }
}
