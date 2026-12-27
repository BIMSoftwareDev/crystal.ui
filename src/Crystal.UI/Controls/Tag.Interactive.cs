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
    /// Tag part that makes the tag interactive: clickable and checkable states, the command it runs
    /// and its close button.
    /// </summary>
    public partial class Tag : ContentControl, ICommandSource
    {
        #region Interactive / Chip Properties

        private static readonly DependencyPropertyKey _isInteractivePropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IsInteractive),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the <c>IsInteractive</c> read-only dependency property.</summary>
        public static readonly DependencyProperty IsInteractiveProperty = _isInteractivePropertyKey.DependencyProperty;

        /// <summary>Gets whether the tag is interactive: it is clickable, checkable or has a command.</summary>
        public bool IsInteractive => (bool)GetValue(IsInteractiveProperty);

        private static readonly DependencyPropertyKey _isPressedPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IsPressed),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the <c>IsPressed</c> read-only dependency property.</summary>
        public static readonly DependencyProperty IsPressedProperty = _isPressedPropertyKey.DependencyProperty;

        /// <summary>Gets whether the tag is currently pressed.</summary>
        public bool IsPressed
        {
            get => (bool)GetValue(IsPressedProperty);
            private set => SetValue(_isPressedPropertyKey, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IsClickable</c> dependency property.</summary>
        public static readonly DependencyProperty IsClickableProperty = DependencyProperty.Register(
            nameof(IsClickable),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox, OnInteractivityFactorChanged));

        /// <summary>Gets or sets whether the tag reacts to a click like a button. Default is <c>false</c>.</summary>
        public bool IsClickable
        {
            get => (bool)GetValue(IsClickableProperty);
            set => SetValue(IsClickableProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IsCheckable</c> dependency property.</summary>
        public static readonly DependencyProperty IsCheckableProperty = DependencyProperty.Register(
            nameof(IsCheckable),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox, OnInteractivityFactorChanged));

        /// <summary>Gets or sets whether the tag can be toggled between selected and not selected. Default is <c>false</c>.</summary>
        public bool IsCheckable
        {
            get => (bool)GetValue(IsCheckableProperty);
            set => SetValue(IsCheckableProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>IsSelected</c> dependency property.</summary>
        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
            nameof(IsSelected),
            typeof(bool),
            typeof(Tag),
            new FrameworkPropertyMetadata(
                BooleanBoxes.FalseBox,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsSelectedChanged));

        /// <summary>Gets or sets whether the checkable tag is selected; two-way bound by default.</summary>
        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ShowSelectionCheckmark</c> dependency property.</summary>
        public static readonly DependencyProperty ShowSelectionCheckmarkProperty = DependencyProperty.Register(
            nameof(ShowSelectionCheckmark),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Gets or sets whether a selected checkable tag shows a check mark. The default is <c>true</c>.</summary>
        public bool ShowSelectionCheckmark
        {
            get => (bool)GetValue(ShowSelectionCheckmarkProperty);
            set => SetValue(ShowSelectionCheckmarkProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>Command</c> dependency property.</summary>
        public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
            nameof(Command),
            typeof(ICommand),
            typeof(Tag),
            new PropertyMetadata(null, OnCommandChanged));

        /// <summary>Gets or sets the command run when the tag is clicked.</summary>
        public ICommand? Command
        {
            get => (ICommand?)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        /// <summary>Identifies the <c>CommandParameter</c> dependency property.</summary>
        public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
            nameof(CommandParameter),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnCommandParameterChanged));

        /// <summary>Gets or sets the parameter passed to the command of the tag.</summary>
        public object? CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        /// <summary>Identifies the <c>CommandTarget</c> dependency property.</summary>
        public static readonly DependencyProperty CommandTargetProperty = DependencyProperty.Register(
            nameof(CommandTarget),
            typeof(IInputElement),
            typeof(Tag),
            new PropertyMetadata(null, OnCommandParameterChanged));

        /// <summary>Gets or sets the element the routed command of the tag is sent to.</summary>
        public IInputElement? CommandTarget
        {
            get => (IInputElement?)GetValue(CommandTargetProperty);
            set => SetValue(CommandTargetProperty, value);
        }

        /// <summary>Identifies the <c>HoverBackground</c> dependency property.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.Register(
            nameof(HoverBackground),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>Gets or sets the background brush of the tag while the pointer is over it.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Brush? HoverBackground
        {
            get => (Brush?)GetValue(HoverBackgroundProperty);
            set => SetValue(HoverBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>PressedBackground</c> dependency property.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register(
            nameof(PressedBackground),
            typeof(Brush),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>Gets or sets the background brush of the tag while it is pressed.</summary>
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
            try
            {
                tag.RaiseEvent(new RoutedEventArgs(routedEvent, tag));
            }
            catch (Exception ex)
            {
                // Fault isolation (round-17 F17-CMP-03): a throwing selection handler
                // must not escape the DP callback or strand IsSelected.
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a Tag selection handler threw: {ex}");
            }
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
                try
                {
                    canExecute = command is RoutedCommand routed
                        ? routed.CanExecute(parameter, CommandTarget ?? this)
                        : command.CanExecute(parameter);
                }
                catch (Exception ex)
                {
                    // A throwing CanExecute reads as cannot-execute (round-18
                    // F18-CMP-01) instead of escaping the property-change path.
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a Tag command CanExecute threw: {ex}");
                    canExecute = false;
                }
            }

            if (_canExecute != canExecute)
            {
                _canExecute = canExecute;
                CoerceValue(IsEnabledProperty);
            }
        }

        /// <summary>Gets whether the tag is enabled and its command can execute; a command that cannot execute disables the tag.</summary>
        protected override bool IsEnabledCore => base.IsEnabledCore && _canExecute;

        #endregion Interactive / Chip Properties

        #region Close / Dismiss Properties

        /// <summary>Identifies the <c>ShowCloseButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCloseButtonProperty = DependencyProperty.Register(
            nameof(ShowCloseButton),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets or sets whether the close button is shown. Default is <c>false</c>.</summary>
        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>CloseButtonCommand</c> dependency property.</summary>
        public static readonly DependencyProperty CloseButtonCommandProperty = DependencyProperty.Register(
            nameof(CloseButtonCommand),
            typeof(ICommand),
            typeof(Tag),
            new PropertyMetadata(null, OnCloseButtonCommandChanged));

        /// <summary>Gets or sets the command run by the close button.</summary>
        public ICommand? CloseButtonCommand
        {
            get => (ICommand?)GetValue(CloseButtonCommandProperty);
            set => SetValue(CloseButtonCommandProperty, value);
        }

        /// <summary>Identifies the <c>CloseButtonCommandParameter</c> dependency property.</summary>
        public static readonly DependencyProperty CloseButtonCommandParameterProperty = DependencyProperty.Register(
            nameof(CloseButtonCommandParameter),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null, OnCloseButtonCommandParameterChanged));

        /// <summary>Gets or sets the parameter passed to the close button command.</summary>
        public object? CloseButtonCommandParameter
        {
            get => GetValue(CloseButtonCommandParameterProperty);
            set => SetValue(CloseButtonCommandParameterProperty, value);
        }

        /// <summary>Identifies the <c>CloseButtonStyle</c> dependency property.</summary>
        public static readonly DependencyProperty CloseButtonStyleProperty = DependencyProperty.Register(
            nameof(CloseButtonStyle),
            typeof(Style),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>Gets or sets the style applied to the close button.</summary>
        public Style? CloseButtonStyle
        {
            get => (Style?)GetValue(CloseButtonStyleProperty);
            set => SetValue(CloseButtonStyleProperty, value);
        }

        /// <summary>Identifies the <c>CloseButtonToolTip</c> dependency property.</summary>
        public static readonly DependencyProperty CloseButtonToolTipProperty = DependencyProperty.Register(
            nameof(CloseButtonToolTip),
            typeof(object),
            typeof(Tag),
            new PropertyMetadata(null));

        /// <summary>Gets or sets the tooltip of the close button.</summary>
        public object? CloseButtonToolTip
        {
            get => GetValue(CloseButtonToolTipProperty);
            set => SetValue(CloseButtonToolTipProperty, value);
        }

        /// <summary>Identifies the <c>AutoCollapseOnClose</c> dependency property.</summary>
        public static readonly DependencyProperty AutoCollapseOnCloseProperty = DependencyProperty.Register(
            nameof(AutoCollapseOnClose),
            typeof(bool),
            typeof(Tag),
            new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Gets or sets whether the tag hides itself after its close button was clicked. Default is <c>false</c>.</summary>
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

    }
}
