using Crystal.UI.Converters;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Crystal.UI.Controls
{
    /// <summary>Represents the content of a snackbar: a message with an optional title, icon, action button and close button.</summary>
    [TypeConverter(typeof(SnackbarMessageTypeConverter))]
    [TemplatePart(Name = ActionButtonPartName, Type = typeof(ButtonBase))]
    [TemplatePart(Name = CloseButtonPartName, Type = typeof(ButtonBase))]
    public class SnackbarMessage : ContentControl
    {
        /// <summary>Name of the template part that draws the action button of the message.</summary>
        public const string ActionButtonPartName = "PART_ActionButton";
        /// <summary>Name of the template part that draws the close button of the message.</summary>
        public const string CloseButtonPartName = "PART_CloseButton";

        private const int _inlineAutoMaxCharacters = 78;
        private const int _inlineWithTitleAutoMaxCharacters = 52;

        private ButtonBase? _actionButton;
        private ButtonBase? _closeButton;

        // Round-23 F23-CMP-03: advanced on every queued announcement cycle; a queued
        // Background restore applies only while its captured generation is current.
        private int _announcementGeneration;

        static SnackbarMessage()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(SnackbarMessage),
                new FrameworkPropertyMetadata(typeof(SnackbarMessage)));

            ContentProperty.OverrideMetadata(
                typeof(SnackbarMessage),
                new FrameworkPropertyMetadata(null, OnLayoutContentAffectingChanged));
        }

        /// <summary>
        /// Re-announces the title/body text through the Polite live region (round-15
        /// F15-A11Y-02): empties the string title/content and restores them on a
        /// Background tick, the same cycle the ComboBox/DataGrid empty states use,
        /// instead of relying on the Collapsed-to-Visible flip screen readers may miss.
        /// Only string title/content cycle (round-16 F16-A11Y-02): element content
        /// and templated text are not emptied, so they rely on the Visibility flip.
        /// The cycle uses SetCurrentValue so an existing binding on Title/Content
        /// survives the announcement. The restore prefers the fresh value of a
        /// binding over the captured string (round-21 F21-ARCH-05).
        /// </summary>
        internal void CycleTextForAnnouncement()
        {
            var title = Title as string;
            var content = Content as string;
            if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(content))
            {
                return;
            }

            // SetCurrentValue cycles without destroying an existing binding
            // (round-16 F16-A11Y-02): plain assignments replaced the binding with a
            // local value, so a bound message stopped following its source after
            // the first announcement.
            if (!string.IsNullOrEmpty(title))
            {
                SetCurrentValue(TitleProperty, string.Empty);
            }

            if (!string.IsNullOrEmpty(content))
            {
                SetCurrentValue(ContentProperty, string.Empty);
            }

            var generation = ++_announcementGeneration;

            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Background,
                new System.Action(() =>
                {
                    if (generation != _announcementGeneration || !IsLoaded)
                    {
                        return;
                    }

                    if (!string.IsNullOrEmpty(title))
                    {
                        RestoreAfterAnnouncement(TitleProperty, title);
                    }

                    if (!string.IsNullOrEmpty(content))
                    {
                        RestoreAfterAnnouncement(ContentProperty, content);
                    }
                }));
        }

        // Restore freshness (round-21 F21-ARCH-05): prefer the current value of
        // the binding over the captured string so a source update landing during
        // the empty window is not overwritten with stale text; the captured
        // string is the fallback only when the current value is still empty.
        private void RestoreAfterAnnouncement(DependencyProperty property, string captured)
        {
            var binding = GetBindingExpression(property);
            if (binding is not null)
            {
                try
                {
                    binding.UpdateTarget();
                }
                catch (System.InvalidOperationException)
                {
                    // The binding detached with the element; the captured fallback below applies.
                }
            }

            var current = GetValue(property);
            if (current is null || (current is string text && text.Length == 0))
            {
                SetCurrentValue(property, captured);
            }
        }

        #region Title & HasTitle

        private static readonly DependencyPropertyKey _hasTitlePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasTitle),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        /// <summary>Identifies the read only <c>HasTitle</c> dependency property.</summary>
        public static readonly DependencyProperty HasTitleProperty = _hasTitlePropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the message has a title, that is whether <c>Title</c> is set to a value that is not null, empty or whitespace.</summary>
        [Browsable(false)]
        public bool HasTitle => (bool)GetValue(HasTitleProperty);

        /// <summary>Identifies the <c>Title</c> dependency property.</summary>
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null, OnTitleChanged));

        /// <summary>Gets or sets the title shown above the message text.</summary>
        public object? Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        /// <summary>Identifies the <c>TitleTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty TitleTemplateProperty =
            DependencyProperty.Register(
                nameof(TitleTemplate),
                typeof(DataTemplate),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the template used to show the title.</summary>
        public DataTemplate? TitleTemplate
        {
            get => (DataTemplate?)GetValue(TitleTemplateProperty);
            set => SetValue(TitleTemplateProperty, value);
        }

        /// <summary>Identifies the <c>TitleStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty TitleStringFormatProperty =
            DependencyProperty.Register(
                nameof(TitleStringFormat),
                typeof(string),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the format string applied to the title when it is shown as text.</summary>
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

        /// <summary>Identifies the <c>Kind</c> dependency property.</summary>
        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(SnackbarKind),
                typeof(SnackbarMessage),
                new PropertyMetadata(SnackbarKind.Default));

        /// <summary>Gets or sets the semantic kind of the message, which selects its accent color and default icon; default by default.</summary>
        public SnackbarKind Kind
        {
            get => (SnackbarKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        /// <summary>Identifies the <c>Appearance</c> dependency property.</summary>
        public static readonly DependencyProperty AppearanceProperty =
            DependencyProperty.Register(
                nameof(Appearance),
                typeof(SnackbarAppearance),
                typeof(SnackbarMessage),
                new PropertyMetadata(SnackbarAppearance.Surface));

        /// <summary>Gets or sets the appearance of the snackbar surface, such as a plain surface or an inverted one; surface by default.</summary>
        public SnackbarAppearance Appearance
        {
            get => (SnackbarAppearance)GetValue(AppearanceProperty);
            set => SetValue(AppearanceProperty, value);
        }

        /// <summary>Identifies the <c>ShowIcon</c> dependency property.</summary>
        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        /// <summary>Gets or sets a value indicating whether the message shows an icon; disabled by default and enabled automatically when <c>IconKind</c> is set.</summary>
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

        /// <summary>Identifies the read only <c>HasCustomIcon</c> dependency property.</summary>
        public static readonly DependencyProperty HasCustomIconProperty = _hasCustomIconPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the message uses a custom icon set through <c>IconKind</c> instead of the icon of its kind.</summary>
        [Browsable(false)]
        public bool HasCustomIcon => (bool)GetValue(HasCustomIconProperty);

        /// <summary>Identifies the <c>IconKind</c> dependency property.</summary>
        public static readonly DependencyProperty IconKindProperty =
            DependencyProperty.Register(
                nameof(IconKind),
                typeof(PackIconKind?),
                typeof(SnackbarMessage),
                new PropertyMetadata(null, OnIconKindChanged));

        /// <summary>Gets or sets the icon shown in the message, which replaces the icon of the kind and enables <c>ShowIcon</c> when it was not set locally.</summary>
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

        /// <summary>Identifies the read only <c>HasAction</c> dependency property.</summary>
        public static readonly DependencyProperty HasActionProperty = _hasActionPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the message has action content, that is whether <c>ActionContent</c> is set to a value that is not null and not an empty string.</summary>
        [Browsable(false)]
        public bool HasAction => (bool)GetValue(HasActionProperty);

        /// <summary>Identifies the <c>ActionCommand</c> dependency property.</summary>
        public static readonly DependencyProperty ActionCommandProperty =
            DependencyProperty.Register(
                nameof(ActionCommand),
                typeof(ICommand),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the command executed by the action button of the message.</summary>
        public ICommand? ActionCommand
        {
            get => (ICommand?)GetValue(ActionCommandProperty);
            set => SetValue(ActionCommandProperty, value);
        }

        /// <summary>Identifies the <c>ActionCommandParameter</c> dependency property.</summary>
        public static readonly DependencyProperty ActionCommandParameterProperty =
            DependencyProperty.Register(
                nameof(ActionCommandParameter),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the parameter passed to the action command of the message.</summary>
        public object? ActionCommandParameter
        {
            get => GetValue(ActionCommandParameterProperty);
            set => SetValue(ActionCommandParameterProperty, value);
        }

        /// <summary>Identifies the <c>ActionContent</c> dependency property.</summary>
        public static readonly DependencyProperty ActionContentProperty =
            DependencyProperty.Register(
                nameof(ActionContent),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null, OnActionContentChanged));

        /// <summary>Gets or sets the content of the action button of the message.</summary>
        public object? ActionContent
        {
            get => GetValue(ActionContentProperty);
            set => SetValue(ActionContentProperty, value);
        }

        /// <summary>Identifies the <c>ActionContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty ActionContentTemplateProperty =
            DependencyProperty.Register(
                nameof(ActionContentTemplate),
                typeof(DataTemplate),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the template used to show the action content.</summary>
        public DataTemplate? ActionContentTemplate
        {
            get => (DataTemplate?)GetValue(ActionContentTemplateProperty);
            set => SetValue(ActionContentTemplateProperty, value);
        }

        /// <summary>Identifies the <c>ActionContentStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty ActionContentStringFormatProperty =
            DependencyProperty.Register(
                nameof(ActionContentStringFormat),
                typeof(string),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the format string applied to the action content when it is shown as text.</summary>
        public string? ActionContentStringFormat
        {
            get => (string?)GetValue(ActionContentStringFormatProperty);
            set => SetValue(ActionContentStringFormatProperty, value);
        }

        /// <summary>Identifies the <c>ActionContentTemplateSelector</c> dependency property.</summary>
        public static readonly DependencyProperty ActionContentTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(ActionContentTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the selector that chooses the template of the action content by the data object.</summary>
        public DataTemplateSelector? ActionContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(ActionContentTemplateSelectorProperty);
            set => SetValue(ActionContentTemplateSelectorProperty, value);
        }

        /// <summary>Identifies the <c>ActionButtonPlacement</c> dependency property.</summary>
        public static readonly DependencyProperty ActionButtonPlacementProperty =
            DependencyProperty.Register(
                nameof(ActionButtonPlacement),
                typeof(SnackbarActionButtonPlacementMode),
                typeof(SnackbarMessage),
                new PropertyMetadata(SnackbarActionButtonPlacementMode.Auto, OnLayoutContentAffectingChanged));

        /// <summary>Gets or sets where the action button is placed, inline with the message or on a separate line; automatic by default.</summary>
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

        /// <summary>Identifies the read only <c>EffectiveActionPlacement</c> dependency property.</summary>
        public static readonly DependencyProperty EffectiveActionPlacementProperty =
            _effectiveActionPlacementPropertyKey.DependencyProperty;

        /// <summary>Gets the placement the action button actually uses; in automatic mode it resolves to a separate line for long or multiline messages.</summary>
        [Browsable(false)]
        public SnackbarActionButtonPlacementMode EffectiveActionPlacement =>
            (SnackbarActionButtonPlacementMode)GetValue(EffectiveActionPlacementProperty);

        private static void OnActionContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var message = (SnackbarMessage)d;
            var hasAction = e.NewValue is string s ? !string.IsNullOrWhiteSpace(s) : e.NewValue is not null;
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

        /// <summary>Identifies the <c>IsClosable</c> dependency property.</summary>
        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.Register(
                nameof(IsClosable),
                typeof(bool),
                typeof(SnackbarMessage),
                new PropertyMetadata(false));

        /// <summary>Gets or sets a value indicating whether the message shows a close button; disabled by default.</summary>
        public bool IsClosable
        {
            get => (bool)GetValue(IsClosableProperty);
            set => SetValue(IsClosableProperty, value);
        }

        /// <summary>Identifies the <c>CloseToolTip</c> dependency property.</summary>
        public static readonly DependencyProperty CloseToolTipProperty =
            DependencyProperty.Register(
                nameof(CloseToolTip),
                typeof(object),
                typeof(SnackbarMessage),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the tooltip shown on the close button of the message; when null, the template falls back to the localized close text.</summary>
        public object? CloseToolTip
        {
            get => GetValue(CloseToolTipProperty);
            set => SetValue(CloseToolTipProperty, value);
        }

        // Round-20 F20-CMP-07: a negative/non-finite bound value clipped the message
        // content to an empty bar that still consumed its queue slot and timer.
        private static bool IsValidContentMaxHeight(object value)
        {
            var height = (double)value;
            return !double.IsNaN(height) && !double.IsInfinity(height) && height >= 0.0;
        }

        /// <summary>Identifies the <c>ContentMaxHeight</c> attached property.</summary>
        public static readonly DependencyProperty ContentMaxHeightProperty =
            DependencyProperty.RegisterAttached(
                "ContentMaxHeight",
                typeof(double),
                typeof(SnackbarMessage),
                new PropertyMetadata(120d),
                IsValidContentMaxHeight);

        /// <summary>Sets the value of the <c>ContentMaxHeight</c> attached property, the maximum height of the message content before it is clipped or scrolled; 120 device independent pixels by default.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetContentMaxHeight(DependencyObject element, double value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ContentMaxHeightProperty, value);
        }

        /// <summary>Gets the value of the <c>ContentMaxHeight</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static double GetContentMaxHeight(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (double)element.GetValue(ContentMaxHeightProperty);
        }

        #endregion Close Button & Content Limits

        #region Routed Events (ActionClick / CloseClick)

        /// <summary>Identifies the <c>ActionClick</c> routed event.</summary>
        public static readonly RoutedEvent ActionClickEvent =
            EventManager.RegisterRoutedEvent(
                nameof(ActionClick),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(SnackbarMessage));

        /// <summary>Occurs when the action button of the message is clicked.</summary>
        [Category("Behavior")]
        public event RoutedEventHandler ActionClick
        {
            add => AddHandler(ActionClickEvent, value);
            remove => RemoveHandler(ActionClickEvent, value);
        }

        /// <summary>Identifies the <c>CloseClick</c> routed event.</summary>
        public static readonly RoutedEvent CloseClickEvent =
            EventManager.RegisterRoutedEvent(
                nameof(CloseClick),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(SnackbarMessage));

        /// <summary>Occurs when the close button of the message is clicked.</summary>
        [Category("Behavior")]
        public event RoutedEventHandler CloseClick
        {
            add => AddHandler(CloseClickEvent, value);
            remove => RemoveHandler(CloseClickEvent, value);
        }

        #endregion Routed Events (ActionClick / CloseClick)

        /// <summary>Attaches the click handlers to the action and close buttons of the applied template and recalculates the effective placement of the action button.</summary>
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

        /// <summary>Raises the <c>ActionClick</c> routed event.</summary>
        protected virtual void OnActionClick()
        {
            // Fault isolation (round-18 F18-CMP-04): a throwing handler is traced.
            try
            {
                RaiseEvent(new RoutedEventArgs(ActionClickEvent, this));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a SnackbarMessage ActionClick handler threw: {ex}");
            }
        }

        /// <summary>Raises the <c>CloseClick</c> routed event.</summary>
        protected virtual void OnCloseClick()
        {
            try
            {
                RaiseEvent(new RoutedEventArgs(CloseClickEvent, this));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a SnackbarMessage CloseClick handler threw: {ex}");
            }
        }

        private void OnActionButtonClick(object sender, RoutedEventArgs e) => OnActionClick();

        private void OnCloseButtonClick(object sender, RoutedEventArgs e) => OnCloseClick();
    }
}