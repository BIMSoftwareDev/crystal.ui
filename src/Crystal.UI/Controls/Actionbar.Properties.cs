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
    /// <summary>Dependency properties and routed events of the <c>Actionbar</c>: open state, selection counter, header, close button and corner radius.</summary>
    public partial class Actionbar : ItemsControl
    {
        #region IsOpen, Animation & Escape Behavior

        /// <summary>Identifies the <c>IsOpen</c> dependency property.</summary>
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
        /// Controls the smooth show/hide of the action bar panel.
        /// </summary>
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        /// <summary>Identifies the <c>IsAnimationEnabled</c> dependency property.</summary>
        public static readonly DependencyProperty IsAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsAnimationEnabled),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(true, OnIsAnimationEnabledChanged));

        /// <summary>
        /// Enables or disables the appear/disappear animation of the action bar panel.
        /// </summary>
        public bool IsAnimationEnabled
        {
            get => (bool)GetValue(IsAnimationEnabledProperty);
            set => SetValue(IsAnimationEnabledProperty, value);
        }

        /// <summary>Identifies the <c>CloseOnEscape</c> dependency property.</summary>
        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(true, OnCloseOnEscapeChanged));

        /// <summary>
        /// Automatically reset/close on the Escape key in the parent window when focus is not taken by a popup or by cell editing.
        /// </summary>
        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, value);
        }

        #endregion IsOpen, Animation & Escape Behavior
        #region Selection Counter & Header

        /// <summary>Identifies the <c>SelectionCount</c> dependency property.</summary>
        public static readonly DependencyProperty SelectionCountProperty =
            DependencyProperty.Register(
                nameof(SelectionCount),
                typeof(int),
                typeof(Actionbar),
                new PropertyMetadata(0, OnStatusPropertiesChanged),
                IsValidSelectionCount);

        /// <summary>Number of selected items shown by the counter of the action bar; the text is built from <c>SelectionStringFormat</c>.</summary>
        public int SelectionCount
        {
            get => (int)GetValue(SelectionCountProperty);
            set => SetValue(SelectionCountProperty, value);
        }
        // Round-21 F21-CMP-08: a negative count was silently read as zero by every
        // consumer; it is rejected at set time instead.
        private static bool IsValidSelectionCount(object value)
            => value is int count && count >= 0;

        private static object? CoerceSelectionStringFormat(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.ActionbarSelectionFormat;

        private static object? CoerceCloseButtonToolTip(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.ActionbarCloseButtonToolTip;

        /// <summary>Identifies the <c>SelectionStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty SelectionStringFormatProperty =
            DependencyProperty.Register(
                nameof(SelectionStringFormat),
                typeof(string),
                typeof(Actionbar),
                new PropertyMetadata(null, OnStatusPropertiesChanged, CoerceSelectionStringFormat));

        /// <summary>Format string of the selection counter; defaults to the localized <c>Selected: {0}</c> text.</summary>
        public string? SelectionStringFormat
        {
            get => (string?)GetValue(SelectionStringFormatProperty);
            set => SetValue(SelectionStringFormatProperty, value);
        }

        /// <summary>Identifies the <c>Header</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(null, OnHeaderChanged));

        /// <summary>
        /// Free-form content to the left of the commands (overrides the SelectionCount text counter when set).
        /// </summary>
        [Bindable(true)]
        [Category("Content")]
        public object? Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        /// <summary>Identifies the <c>HeaderTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplate),
                typeof(DataTemplate),
                typeof(Actionbar),
                new PropertyMetadata(null));

        /// <summary>Template that renders the <c>Header</c> content.</summary>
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

        /// <summary>Identifies the read-only <c>FormattedSelectionText</c> dependency property.</summary>
        public static readonly DependencyProperty FormattedSelectionTextProperty =
            _formattedSelectionTextPropertyKey.DependencyProperty;

        /// <summary>Text of the selection counter: <c>SelectionCount</c> formatted with <c>SelectionStringFormat</c>.</summary>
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

        /// <summary>Identifies the read-only <c>HasHeader</c> dependency property.</summary>
        public static readonly DependencyProperty HasHeaderProperty = _hasHeaderPropertyKey.DependencyProperty;

        /// <summary>Whether the action bar shows a free-form header, which replaces the selection counter.</summary>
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

        /// <summary>Identifies the read-only <c>HasSelectionText</c> dependency property.</summary>
        public static readonly DependencyProperty HasSelectionTextProperty = _hasSelectionTextPropertyKey.DependencyProperty;

        /// <summary>Whether the selection counter text is shown: a non-empty counter while no header is set.</summary>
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

        /// <summary>Identifies the read-only <c>HasStatusSection</c> dependency property.</summary>
        public static readonly DependencyProperty HasStatusSectionProperty = _hasStatusSectionPropertyKey.DependencyProperty;

        /// <summary>Whether the status section of the action bar is shown: the header or the counter, together with the close button.</summary>
        [Browsable(false)]
        public bool HasStatusSection
        {
            get => (bool)GetValue(HasStatusSectionProperty);
            private set => SetValue(_hasStatusSectionPropertyKey, value);
        }

        #endregion Selection Counter & Header
        #region Close / Clear Selection Button

        /// <summary>Identifies the <c>ShowCloseButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCloseButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(Actionbar),
                new PropertyMetadata(false, OnStatusPropertiesChanged));

        /// <summary>Whether the close button is shown at the right end of the action bar.</summary>
        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, value);
        }

        /// <summary>Identifies the <c>CloseCommand</c> dependency property.</summary>
        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.Register(
                nameof(CloseCommand),
                typeof(ICommand),
                typeof(Actionbar),
                new PropertyMetadata(null));

        /// <summary>Command invoked when the action bar is dismissed; <c>CloseCommandParameter</c> is passed as its argument.</summary>
        public ICommand? CloseCommand
        {
            get => (ICommand?)GetValue(CloseCommandProperty);
            set => SetValue(CloseCommandProperty, value);
        }

        /// <summary>Identifies the <c>CloseCommandParameter</c> dependency property.</summary>
        public static readonly DependencyProperty CloseCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CloseCommandParameter),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(null));

        /// <summary>Parameter passed to <c>CloseCommand</c> when the action bar is dismissed.</summary>
        public object? CloseCommandParameter
        {
            get => GetValue(CloseCommandParameterProperty);
            set => SetValue(CloseCommandParameterProperty, value);
        }

        /// <summary>Identifies the <c>CloseButtonToolTip</c> dependency property.</summary>
        public static readonly DependencyProperty CloseButtonToolTipProperty =
            DependencyProperty.Register(
                nameof(CloseButtonToolTip),
                typeof(object),
                typeof(Actionbar),
                new PropertyMetadata(null, null, CoerceCloseButtonToolTip));

        /// <summary>Tooltip of the close button; defaults to the localized close text of the action bar.</summary>
        public object? CloseButtonToolTip
        {
            get => GetValue(CloseButtonToolTipProperty);
            set => SetValue(CloseButtonToolTipProperty, value);
        }

        #endregion Close / Clear Selection Button
        #region UniformCornerRadius

        /// <summary>Identifies the <c>UniformCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(Actionbar),
                new FrameworkPropertyMetadata(DefaultUniformCornerRadius),
                IsValidCornerRadius);

        /// <summary>Corner radius applied to all four corners of the action bar; defaults to 8.4.</summary>
        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        #endregion UniformCornerRadius
        #region Routed Events

        /// <summary>Identifies the <c>Opened</c> routed event.</summary>
        public static readonly RoutedEvent OpenedEvent =
            EventManager.RegisterRoutedEvent(nameof(Opened), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        /// <summary>Occurs when the action bar is opened.</summary>
        public event RoutedEventHandler Opened
        {
            add => AddHandler(OpenedEvent, value);
            remove => RemoveHandler(OpenedEvent, value);
        }

        /// <summary>Identifies the <c>Closed</c> routed event.</summary>
        public static readonly RoutedEvent ClosedEvent =
            EventManager.RegisterRoutedEvent(nameof(Closed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        /// <summary>Occurs when the action bar has closed.</summary>
        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        /// <summary>Identifies the <c>Dismissed</c> routed event.</summary>
        public static readonly RoutedEvent DismissedEvent =
            EventManager.RegisterRoutedEvent(nameof(Dismissed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Actionbar));

        /// <summary>
        /// Called when the clear button (×) or the Escape key is pressed.
        /// </summary>
        public event RoutedEventHandler Dismissed
        {
            add => AddHandler(DismissedEvent, value);
            remove => RemoveHandler(DismissedEvent, value);
        }

        #endregion Routed Events
    }
}
