using System.Windows;
using System.Diagnostics;
using System;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Status color role of a <c>Banner</c>.
    /// </summary>
    public enum BannerColor
    {
        /// <summary>
        /// No status color; the banner uses the neutral surface brushes.
        /// </summary>
        None,
        /// <summary>
        /// Informational status color.
        /// </summary>
        Info,
        /// <summary>
        /// Success status color.
        /// </summary>
        Success,
        /// <summary>
        /// Warning status color.
        /// </summary>
        Warning,
        /// <summary>
        /// Error status color.
        /// </summary>
        Error,
        /// <summary>
        /// Completed task status color.
        /// </summary>
        Done,
    }

    /// <summary>
    /// Visual treatment of a <c>Banner</c>.
    /// </summary>
    public enum BannerVariant
    {
        /// <summary>
        /// Subtle variant: a tinted status background with a matching border.
        /// </summary>
        Subtle,
        /// <summary>
        /// Filled variant: a solid status background with contrasting foreground and icon.
        /// </summary>
        Filled,
        /// <summary>
        /// Outline variant: a transparent background with a border.
        /// </summary>
        Outline,
    }

    /// <summary>
    /// Size of a <c>Banner</c>.
    /// </summary>
    public enum BannerSize
    {
        /// <summary>
        /// Default size.
        /// </summary>
        Default,
        /// <summary>
        /// Large size, using bigger text and spacing.
        /// </summary>
        Large,
    }

    /// <summary>
    /// Arrangement of the parts of a <c>Banner</c>.
    /// </summary>
    public enum BannerLayout
    {
        /// <summary>
        /// Icon, texts and action are laid out on one row.
        /// </summary>
        Inline,
        /// <summary>
        /// Header and content are stacked on separate lines, with the action below or beside them.
        /// </summary>
        Stacked,
    }

    /// <summary>
    /// Event data of the <c>Closing</c> event of a <c>Banner</c>, carrying the option to cancel the close.
    /// </summary>
    public sealed class BannerClosingEventArgs(RoutedEvent routedEvent, object source) : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>
        /// Gets or sets a value indicating whether the closing is cancelled and the banner stays open.
        /// </summary>
        public bool Cancel { get; set; }
    }

    /// <summary>
    /// Represents the method that handles the <c>Closing</c> event of a <c>Banner</c>.
    /// </summary>
    public delegate void BannerClosingEventHandler(object sender, BannerClosingEventArgs e);

    /// <summary>
    /// Message bar showing a status message with an optional icon, header, content and an action slot, which can be dismissed by the user.
    /// </summary>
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

        /// <summary>
        /// Routed command that closes the banner; it can execute only while <c>IsClosable</c> and <c>IsOpen</c> are both <c>true</c>.
        /// </summary>
        public static readonly RoutedCommand DismissCommand = new(nameof(DismissCommand), typeof(Banner));

        /// <summary>
        /// Identifies the <c>Closing</c> routed event.
        /// </summary>
        public static readonly RoutedEvent ClosingEvent = EventManager.RegisterRoutedEvent(
            nameof(Closing),
            RoutingStrategy.Bubble,
            typeof(BannerClosingEventHandler),
            typeof(Banner));

        /// <summary>
        /// Identifies the <c>Closed</c> routed event.
        /// </summary>
        public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
            nameof(Closed),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Banner));

        /// <summary>
        /// Occurs before the banner closes; the handler can cancel the close by setting <c>BannerClosingEventArgs.Cancel</c>.
        /// </summary>
        public event BannerClosingEventHandler Closing
        {
            add => AddHandler(ClosingEvent, value);
            remove => RemoveHandler(ClosingEvent, value);
        }

        /// <summary>
        /// Occurs after the banner has been closed, that is after <c>IsOpen</c> was set to <c>false</c>.
        /// </summary>
        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        #endregion Commands & RoutedEvents

        #region Appearance Properties

        /// <summary>
        /// Identifies the <c>Color</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color),
            typeof(BannerColor),
            typeof(Banner),
            new PropertyMetadata(BannerColor.None));

        /// <summary>
        /// Gets or sets the status color of the banner. Default is <c>BannerColor.None</c>.
        /// </summary>
        public BannerColor Color
        {
            get => (BannerColor)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Variant</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant),
            typeof(BannerVariant),
            typeof(Banner),
            new PropertyMetadata(BannerVariant.Subtle));

        /// <summary>
        /// Gets or sets the visual variant of the banner. Default is <c>BannerVariant.Subtle</c>.
        /// </summary>
        public BannerVariant Variant
        {
            get => (BannerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Size</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size),
            typeof(BannerSize),
            typeof(Banner),
            new PropertyMetadata(BannerSize.Default));

        /// <summary>
        /// Gets or sets the size of the banner. Default is <c>BannerSize.Default</c>.
        /// </summary>
        public BannerSize Size
        {
            get => (BannerSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Layout</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LayoutProperty = DependencyProperty.Register(
            nameof(Layout),
            typeof(BannerLayout),
            typeof(Banner),
            new PropertyMetadata(BannerLayout.Inline));

        /// <summary>
        /// Gets or sets how the icon, the texts and the action are arranged. Default is <c>BannerLayout.Inline</c>.
        /// </summary>
        public BannerLayout Layout
        {
            get => (BannerLayout)GetValue(LayoutProperty);
            set => SetValue(LayoutProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(Banner),
            new PropertyMetadata(default(CornerRadius)));

        /// <summary>
        /// Gets or sets the corner radius of the banner surface. Default is <c>0</c>.
        /// </summary>
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        #endregion Appearance Properties

        #region Icon Properties

        /// <summary>
        /// Identifies the <c>IconKind</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconKindProperty = DependencyProperty.Register(
            nameof(IconKind),
            typeof(PackIconKind),
            typeof(Banner),
            new PropertyMetadata(PackIconKind.None));

        /// <summary>
        /// Gets or sets the icon shown at the start of the banner. <c>PackIconKind.None</c> shows no glyph.
        /// </summary>
        public PackIconKind IconKind
        {
            get => (PackIconKind)GetValue(IconKindProperty);
            set => SetValue(IconKindProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IconForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.Register(
            nameof(IconForeground),
            typeof(Brush),
            typeof(Banner),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the brush that paints the icon. When <c>null</c> the theme brush of the banner color is used.
        /// </summary>
        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IconSize</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
            nameof(IconSize),
            typeof(double),
            typeof(Banner),
            new PropertyMetadata(16.0),
            IsValidLengthOrAuto);

        /// <summary>
        /// Gets or sets the size of the icon in device-independent pixels. Default is <c>16</c>.
        /// </summary>
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }
        // Round-21 F21-CMP-07: negative/infinite sizes bound into Width/Height failed
        // inside the binding; NaN stays accepted as Auto, matching the validated siblings.
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        /// <summary>
        /// Identifies the <c>ShowIcon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowIconProperty = DependencyProperty.Register(
            nameof(ShowIcon),
            typeof(bool),
            typeof(Banner),
            new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets or sets a value indicating whether the icon slot is shown. Default is <c>true</c>.
        /// </summary>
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

        /// <summary>
        /// Identifies the read-only <c>HasActionContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasActionContentProperty = HasActionContentPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether <c>ActionContent</c> holds an action to display.
        /// </summary>
        public bool HasActionContent => (bool)GetValue(HasActionContentProperty);

        /// <summary>
        /// Identifies the <c>ActionContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ActionContentProperty = DependencyProperty.Register(
            nameof(ActionContent),
            typeof(object),
            typeof(Banner),
            new PropertyMetadata(null, OnActionContentChanged));

        /// <summary>
        /// Gets or sets the content placed in the action slot at the end of the banner, usually a button or a link.
        /// </summary>
        public object? ActionContent
        {
            get => GetValue(ActionContentProperty);
            set => SetValue(ActionContentProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ActionContentTemplate</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ActionContentTemplateProperty = DependencyProperty.Register(
            nameof(ActionContentTemplate),
            typeof(DataTemplate),
            typeof(Banner),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the data template used to display <c>ActionContent</c>.
        /// </summary>
        public DataTemplate? ActionContentTemplate
        {
            get => (DataTemplate?)GetValue(ActionContentTemplateProperty);
            set => SetValue(ActionContentTemplateProperty, value);
        }

        private static void OnActionContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            d.SetValue(HasActionContentPropertyKey, BooleanBoxes.Box(e.NewValue is string s ? !string.IsNullOrWhiteSpace(s) : e.NewValue is not null));
        }

        #endregion Action Slot Properties

        #region Close / Dismiss Properties

        /// <summary>
        /// Identifies the <c>IsClosable</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
            nameof(IsClosable),
            typeof(bool),
            typeof(Banner),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets or sets a value indicating whether the banner shows a close button and can be dismissed by the user. Default is <c>false</c>.
        /// </summary>
        public bool IsClosable
        {
            get => (bool)GetValue(IsClosableProperty);
            set => SetValue(IsClosableProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>IsOpen</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen),
            typeof(bool),
            typeof(Banner),
            new FrameworkPropertyMetadata(
                BooleanBoxes.TrueBox,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsOpenChanged));

        /// <summary>
        /// Gets or sets a value indicating whether the banner is open. Bound two ways by default; setting it to <c>false</c> raises the <c>Closed</c> event. Default is <c>true</c>.
        /// </summary>
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>CloseCommand</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CloseCommandProperty = DependencyProperty.Register(
            nameof(CloseCommand),
            typeof(ICommand),
            typeof(Banner),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the command executed when the banner is closed. <see cref="Close"/>
        /// refuses the close while the command cannot execute; a binding-driven
        /// <c>IsOpen = false</c> close cannot be refused, so there the command runs after
        /// the <c>Closing</c> veto only when it can execute (round-18 F18-CMP-08).
        /// </summary>
        public ICommand? CloseCommand
        {
            get => (ICommand?)GetValue(CloseCommandProperty);
            set => SetValue(CloseCommandProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CloseCommandParameter</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CloseCommandParameterProperty = DependencyProperty.Register(
            nameof(CloseCommandParameter),
            typeof(object),
            typeof(Banner),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the parameter passed to <c>CloseCommand</c>.
        /// </summary>
        public object? CloseCommandParameter
        {
            get => GetValue(CloseCommandParameterProperty);
            set => SetValue(CloseCommandParameterProperty, value);
        }

        /// <summary>
        /// Identifies the <c>CloseButtonStyle</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CloseButtonStyleProperty = DependencyProperty.Register(
            nameof(CloseButtonStyle),
            typeof(Style),
            typeof(Banner),
            new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the style applied to the close button.
        /// </summary>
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

            EventManager.RegisterClassHandler(
                typeof(Banner),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnBannerLoaded));
        }

        // True while Close() itself is raising Closing / setting IsOpen, so the DP
        // callback can tell a Close()-driven close from a binding-driven one and run
        // the vetoable Closing check only for the latter (round-15 F15-CMP-08).
        private bool _closingViaClose;

        // Set once the announcement cycle has run (an open flip or the first
        // Loaded), so a default-open banner cycles exactly once on first
        // realization instead of never or on every reload (round-21 F21-A11Y-03).
        private bool _announcementCycled;

        // Round-23 F23-CMP-03: advanced on every queued announcement cycle; a queued
        // Background restore applies only while its captured generation is current.
        private int _announcementGeneration;

        /// <summary>
        /// Closes the banner: executes <c>CloseCommand</c> when one is set and sets <c>IsOpen</c> to <c>false</c>, raising <c>Closing</c> on the way. Nothing happens when the banner is already closed, when the close command cannot execute, or when a closing handler cancels the close. Setting <c>IsOpen</c> to <c>false</c> directly runs the same vetoable <c>Closing</c> check (round-15 F15-CMP-08) and executes <c>CloseCommand</c> after that check when it can execute (round-18 F18-CMP-08); the CanExecute refusal itself applies to <see cref="Close"/> only.
        /// </summary>
        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            var command = CloseCommand;
            var parameter = CloseCommandParameter;

            // Refusal vetoes the close (round-15 F15-CMP-08): a CloseCommand that
            // cannot execute keeps the banner open and raises no Closing at all.
            if (!CanExecuteCloseCommand(command, parameter))
            {
                return;
            }

            _closingViaClose = true;
            try
            {
                var closingArgs = new BannerClosingEventArgs(ClosingEvent, this);
                try
                {
                    RaiseEvent(closingArgs);
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: a Banner Closing handler threw: {ex}");
                }

                if (closingArgs.Cancel)
                {
                    return;
                }

                ExecuteCloseCommand(command, parameter);

                SetCurrentValue(IsOpenProperty, BooleanBoxes.FalseBox);
            }
            finally
            {
                _closingViaClose = false;
            }
        }

        // Shared close-command plumbing (round-18 F18-CMP-08). A throwing CanExecute
        // is traced and treated as a refusal (round-18 F18-CMP-01): the close must not
        // escape a library API as an exception. A throwing Execute is traced and the
        // close still completes (round-16 F16-CMP-01).
        private static bool CanExecuteCloseCommand(ICommand? command, object? parameter)
        {
            if (command is null)
            {
                return true;
            }

            try
            {
                return command.CanExecute(parameter);
            }
            catch (Exception ex)
            {
                Trace.TraceError($"Crystal.UI: a Banner CloseCommand CanExecute threw: {ex}");
                return false;
            }
        }

        private static void ExecuteCloseCommand(ICommand? command, object? parameter)
        {
            if (command is null)
            {
                return;
            }

            try
            {
                command.Execute(parameter);
            }
            catch (Exception ex)
            {
                Trace.TraceError($"Crystal.UI: a Banner close command threw: {ex}");
            }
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

        private static void OnBannerLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is Banner banner && banner.IsOpen && !banner._announcementCycled)
            {
                banner.CycleTextForAnnouncement();
            }
        }

        /// <summary>
        /// Re-announces the string header/content through the Polite live region on
        /// <c>PART_ContentGrid</c> (round-20 F20-A11Y-01): empties the string header and
        /// content and restores them on a Background tick, the same cycle the Snackbar
        /// message uses, instead of relying on the Collapsed-to-Visible flip screen
        /// readers may miss. Only string header/content cycle: element content and
        /// templated text are not emptied, so they rely on the visibility flip.
        /// The cycle uses SetCurrentValue so an existing binding on Header/Content
        /// survives the announcement. A banner open at first realization cycles
        /// once on its first Loaded (round-21 F21-A11Y-03); the restore prefers
        /// the fresh value of a binding over the captured string (round-21
        /// F21-ARCH-05).
        /// </summary>
        internal void CycleTextForAnnouncement()
        {
            var header = Header as string;
            var content = Content as string;
            if (string.IsNullOrEmpty(header) && string.IsNullOrEmpty(content))
            {
                return;
            }

            _announcementCycled = true;

            var generation = ++_announcementGeneration;

            // SetCurrentValue cycles without destroying an existing binding, the same
            // reason as SnackbarMessage.CycleTextForAnnouncement (round-16 F16-A11Y-02).
            if (!string.IsNullOrEmpty(header))
            {
                SetCurrentValue(HeaderProperty, string.Empty);
            }

            if (!string.IsNullOrEmpty(content))
            {
                SetCurrentValue(ContentProperty, string.Empty);
            }

            Dispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Background,
                new System.Action(() =>
                {
                    if (generation != _announcementGeneration || !IsLoaded)
                    {
                        return;
                    }

                    if (!string.IsNullOrEmpty(header))
                    {
                        RestoreAfterAnnouncement(HeaderProperty, header);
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
                catch (InvalidOperationException)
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

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Banner banner)
                return;

            if (e.NewValue is true)
            {
                // Live-region re-announce (round-20 F20-A11Y-01): the Collapsed-to-Visible
                // flip alone is not reliably announced, so cycle the string text like the
                // Snackbar message does.
                banner.CycleTextForAnnouncement();

                return;
            }

            if (e.NewValue is not false)
                return;

            if (!banner._closingViaClose)
            {
                // A DP/binding-driven close runs the same vetoable Closing check as
                // Close() (round-15 F15-CMP-08); a cancelled close reverts IsOpen.
                var closingArgs = new BannerClosingEventArgs(ClosingEvent, banner);
                try
                {
                    banner.RaiseEvent(closingArgs);
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: a Banner Closing handler threw: {ex}");
                }
                if (closingArgs.Cancel)
                {
                    banner.SetCurrentValue(IsOpenProperty, BooleanBoxes.TrueBox);
                    return;
                }

                // DP-driven close (round-18 F18-CMP-08): the command runs here too,
                // after the Closing veto and before Closed, so binding-driven closes
                // get the same side effects as Close(). CanExecute gates the execution
                // (a cannot-execute command is not run) but not the close itself,
                // which has already happened on this path.
                var command = banner.CloseCommand;
                if (command is not null && CanExecuteCloseCommand(command, banner.CloseCommandParameter))
                {
                    ExecuteCloseCommand(command, banner.CloseCommandParameter);
                }
            }

            try
            {
                banner.RaiseEvent(new RoutedEventArgs(ClosedEvent, banner));
            }
            catch (Exception ex)
            {
                Trace.TraceError($"Crystal.UI: a Banner Closed handler threw: {ex}");
            }
        }

        /// <summary>
        /// Creates the automation peer that exposes this banner to UI automation clients.
        /// </summary>
        protected override AutomationPeer OnCreateAutomationPeer() => new BannerAutomationPeer(this);
    }

    /// <summary>
    /// Exposes a <c>Banner</c> to UI automation clients as a status bar.
    /// </summary>
    public class BannerAutomationPeer(Banner owner) : FrameworkElementAutomationPeer(owner)
    {
        /// <summary>
        /// Reports the class name of the banner to automation clients.
        /// </summary>
        protected override string GetClassNameCore() => nameof(Banner);

        /// <summary>
        /// Reports the automation control type of the banner: <c>AutomationControlType.StatusBar</c>.
        /// </summary>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.StatusBar;

        /// <summary>
        /// Builds the automation name from the header and content of the banner when no explicit automation name is set.
        /// </summary>
        protected override string GetNameCore()
        {
            if (Owner is not Banner banner)
                return base.GetNameCore();

            // An explicitly set automation name still wins. The base implementation
            // is only the last resort: for a HeaderedContentControl it derives the
            // header alone, which would pre-empt the header+content composition
            // below (round-18 F18-CMP-09 follow-up).
            var name = System.Windows.Automation.AutomationProperties.GetName(banner);
            if (!string.IsNullOrEmpty(name))
            {
                return name;
            }

            // Round-18 F18-CMP-09: TextBlock header/content contribute their text, so an
            // element-shaped header or body still announces instead of going unnamed.
            var header = banner.Header switch
            {
                string s => s,
                TextBlock tb => tb.Text,
                _ => null,
            };
            var content = banner.Content switch
            {
                string s => s,
                TextBlock tb => tb.Text,
                _ => null,
            };

            if (!string.IsNullOrWhiteSpace(header) && !string.IsNullOrWhiteSpace(content))
            {
                return string.Format(System.Globalization.CultureInfo.CurrentUICulture, Crystal.UI.Localization.CrystalStrings.BannerNameFormat, header, content);
            }

            return header ?? content ?? base.GetNameCore();
        }
    }
}