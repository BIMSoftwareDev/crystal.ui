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
    public partial class Tag : ContentControl, ICommandSource
    {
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

    }
}
