using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    [TemplatePart(Name = CopyTextButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = AcceptButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = RejectButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = CancelButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = CloseButtonPartName, Type = typeof(Button))]
    public abstract class DialogHostControlBase : Control
    {
        public const string CopyTextButtonPartName = "PART_CopyTextButton";
        public const string AcceptButtonPartName = "PART_AcceptButton";
        public const string RejectButtonPartName = "PART_RejectButton";
        public const string CancelButtonPartName = "PART_CancelButton";
        public const string CloseButtonPartName = "PART_CloseButton";

        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private Button? _copyTextButton;
        private Button? _acceptButton;
        private Button? _rejectButton;
        private Button? _cancelButton;
        private Button? _closeButton;
        private DispatcherTimer? _copyResetTimer;

        static DialogHostControlBase()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DialogHostControlBase),
                new FrameworkPropertyMetadata(typeof(DialogHostControlBase)));
        }

        protected DialogHostControlBase()
        {
            Unloaded += OnControlUnloaded;
        }

        protected DialogHostControlBase(DialogHostControlOptions dialogOptions) : this()
        {
            if (dialogOptions is null)
                throw new ArgumentNullException(nameof(dialogOptions));

            AcceptCommand = dialogOptions.AcceptCommand;
            RejectCommand = dialogOptions.RejectCommand;

            Title = dialogOptions.Title;
            Message = dialogOptions.Message;
            AdditionalMessage = dialogOptions.AdditionalMessage;

            DialogLevelType = dialogOptions.DialogLevelType;
            IsDestructive = dialogOptions.IsDestructive;
            ShowIcon = dialogOptions.ShowIcon;

            if (dialogOptions.IconGeometry is not null)
            {
                IconGeometry = dialogOptions.IconGeometry;
            }

            if (dialogOptions.IconForeground is not null)
            {
                IconForeground = dialogOptions.IconForeground;
            }

            if (dialogOptions.IconBackground is not null)
            {
                IconBackground = dialogOptions.IconBackground;
            }

            AcceptButtonLabel = dialogOptions.AcceptButtonLabel;
            ShowAcceptButton = dialogOptions.ShowAcceptButton;
            RejectButtonLabel = dialogOptions.RejectButtonLabel;
            ShowRejectButton = dialogOptions.ShowRejectButton;
            CancelButtonLabel = dialogOptions.CancelButtonLabel;
            ShowCancelButton = dialogOptions.ShowCancelButton;
            ShowCloseButton = dialogOptions.ShowCloseButton;
            ShowCopyTextButton = dialogOptions.ShowCopyTextButton;
        }

        #region Appearance & Content Properties

        public static readonly DependencyProperty UniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(DialogHostControlBase),
                new PropertyMetadata(12.0));

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DialogLevelTypeProperty =
            DependencyProperty.Register(
                nameof(DialogLevelType),
                typeof(DialogLevelType),
                typeof(DialogHostControlBase),
                new PropertyMetadata(Controls.DialogLevelType.None));

        public DialogLevelType DialogLevelType
        {
            get => (DialogLevelType)GetValue(DialogLevelTypeProperty);
            set => SetValue(DialogLevelTypeProperty, value);
        }

        public static readonly DependencyProperty IsDestructiveProperty =
            DependencyProperty.Register(
                nameof(IsDestructive),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool IsDestructive
        {
            get => (bool)GetValue(IsDestructiveProperty);
            set => SetValue(IsDestructiveProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IconGeometryProperty =
            DependencyProperty.Register(
                nameof(IconGeometry),
                typeof(Geometry),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Geometry? IconGeometry
        {
            get => (Geometry?)GetValue(IconGeometryProperty);
            set => SetValue(IconGeometryProperty, value);
        }

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        public static readonly DependencyProperty IconBackgroundProperty =
            DependencyProperty.Register(
                nameof(IconBackground),
                typeof(Brush),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Brush? IconBackground
        {
            get => (Brush?)GetValue(IconBackgroundProperty);
            set => SetValue(IconBackgroundProperty, value);
        }

        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyPropertyKey HasTitlePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasTitle),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasTitleProperty = HasTitlePropertyKey.DependencyProperty;

        public bool HasTitle => (bool)GetValue(HasTitleProperty);

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasTitlePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

        public string? Title
        {
            get => (string?)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        private static readonly DependencyPropertyKey HasMessagePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasMessage),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasMessageProperty = HasMessagePropertyKey.DependencyProperty;

        public bool HasMessage => (bool)GetValue(HasMessageProperty);

        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasMessagePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

        public string? Message
        {
            get => (string?)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        private static readonly DependencyPropertyKey HasAdditionalMessagePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasAdditionalMessage),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasAdditionalMessageProperty = HasAdditionalMessagePropertyKey.DependencyProperty;

        public bool HasAdditionalMessage => (bool)GetValue(HasAdditionalMessageProperty);

        public static readonly DependencyProperty AdditionalMessageProperty =
            DependencyProperty.Register(
                nameof(AdditionalMessage),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, (d, e) =>
                    d.SetValue(HasAdditionalMessagePropertyKey, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(e.NewValue as string)))));

        public string? AdditionalMessage
        {
            get => (string?)GetValue(AdditionalMessageProperty);
            set => SetValue(AdditionalMessageProperty, value);
        }

        private static readonly DependencyPropertyKey IsCopiedPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(IsCopied),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsCopiedProperty = IsCopiedPropertyKey.DependencyProperty;

        public bool IsCopied => (bool)GetValue(IsCopiedProperty);

        #endregion Appearance & Content Properties

        #region Buttons & Commands

        public static readonly DependencyProperty AcceptCommandProperty =
            DependencyProperty.Register(
                nameof(AcceptCommand),
                typeof(ICommand),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public ICommand? AcceptCommand
        {
            get => (ICommand?)GetValue(AcceptCommandProperty);
            set => SetValue(AcceptCommandProperty, value);
        }

        public static readonly DependencyProperty RejectCommandProperty =
            DependencyProperty.Register(
                nameof(RejectCommand),
                typeof(ICommand),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public ICommand? RejectCommand
        {
            get => (ICommand?)GetValue(RejectCommandProperty);
            set => SetValue(RejectCommandProperty, value);
        }

        public static readonly DependencyProperty AcceptButtonLabelProperty =
            DependencyProperty.Register(
                nameof(AcceptButtonLabel),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(CrystalStrings.DialogAccept));

        public string AcceptButtonLabel
        {
            get => (string)GetValue(AcceptButtonLabelProperty);
            set => SetValue(AcceptButtonLabelProperty, value);
        }

        public static readonly DependencyProperty ShowAcceptButtonProperty =
            DependencyProperty.Register(
                nameof(ShowAcceptButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowAcceptButton
        {
            get => (bool)GetValue(ShowAcceptButtonProperty);
            set => SetValue(ShowAcceptButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty RejectButtonLabelProperty =
            DependencyProperty.Register(
                nameof(RejectButtonLabel),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(CrystalStrings.DialogReject));

        public string RejectButtonLabel
        {
            get => (string)GetValue(RejectButtonLabelProperty);
            set => SetValue(RejectButtonLabelProperty, value);
        }

        public static readonly DependencyProperty ShowRejectButtonProperty =
            DependencyProperty.Register(
                nameof(ShowRejectButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowRejectButton
        {
            get => (bool)GetValue(ShowRejectButtonProperty);
            set => SetValue(ShowRejectButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CancelButtonLabelProperty =
            DependencyProperty.Register(
                nameof(CancelButtonLabel),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(CrystalStrings.DialogCancel));

        public string CancelButtonLabel
        {
            get => (string)GetValue(CancelButtonLabelProperty);
            set => SetValue(CancelButtonLabelProperty, value);
        }

        public static readonly DependencyProperty ShowCancelButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCancelButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowCancelButton
        {
            get => (bool)GetValue(ShowCancelButtonProperty);
            set => SetValue(ShowCancelButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowCloseButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowCopyTextButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCopyTextButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowCopyTextButton
        {
            get => (bool)GetValue(ShowCopyTextButtonProperty);
            set => SetValue(ShowCopyTextButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty AcceptButtonStyleProperty =
            DependencyProperty.Register(
                nameof(AcceptButtonStyle),
                typeof(Style),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Style? AcceptButtonStyle
        {
            get => (Style?)GetValue(AcceptButtonStyleProperty);
            set => SetValue(AcceptButtonStyleProperty, value);
        }

        public static readonly DependencyProperty SecondaryButtonStyleProperty =
            DependencyProperty.Register(
                nameof(SecondaryButtonStyle),
                typeof(Style),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        public Style? SecondaryButtonStyle
        {
            get => (Style?)GetValue(SecondaryButtonStyleProperty);
            set => SetValue(SecondaryButtonStyleProperty, value);
        }

        #endregion Buttons & Commands

        #region Template & Interaction

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            DetachButtonHandlers();

            _copyTextButton = GetTemplateChild(CopyTextButtonPartName) as Button;
            _acceptButton = GetTemplateChild(AcceptButtonPartName) as Button;
            _rejectButton = GetTemplateChild(RejectButtonPartName) as Button;
            _cancelButton = GetTemplateChild(CancelButtonPartName) as Button;
            _closeButton = GetTemplateChild(CloseButtonPartName) as Button;

            if (_copyTextButton is not null) _copyTextButton.Click += OnCopyTextButtonClick;
            if (_acceptButton is not null) _acceptButton.Click += AcceptButtonClick;
            if (_rejectButton is not null) _rejectButton.Click += RejectButtonClick;
            if (_cancelButton is not null) _cancelButton.Click += CancelButtonClick;
            if (_closeButton is not null) _closeButton.Click += CancelButtonClick;
        }

        private void DetachButtonHandlers()
        {
            if (_copyTextButton is not null) _copyTextButton.Click -= OnCopyTextButtonClick;
            if (_acceptButton is not null) _acceptButton.Click -= AcceptButtonClick;
            if (_rejectButton is not null) _rejectButton.Click -= RejectButtonClick;
            if (_cancelButton is not null) _cancelButton.Click -= CancelButtonClick;
            if (_closeButton is not null) _closeButton.Click -= CancelButtonClick;
        }

        private void OnControlUnloaded(object sender, RoutedEventArgs e)
        {
            if (_copyResetTimer is not null)
            {
                _copyResetTimer.Stop();
                _copyResetTimer = null;
            }

            SetValue(IsCopiedPropertyKey, BooleanBoxes.FalseBox);
        }

        private void OnCopyTextButtonClick(object sender, RoutedEventArgs e)
        {
            var textToCopy = !string.IsNullOrWhiteSpace(AdditionalMessage)
                ? AdditionalMessage
                : Message;

            if (string.IsNullOrEmpty(textToCopy))
            {
                return;
            }

            try
            {
                Clipboard.SetDataObject(textToCopy, copy: true);
                ShowCopiedFeedback();
            }
            catch (ExternalException)
            {
                // Буфер обмена может быть кратковременно заблокирован RDP или сторонним менеджером буфера
            }
        }

        private void ShowCopiedFeedback()
        {
            SetValue(IsCopiedPropertyKey, BooleanBoxes.TrueBox);

            _copyResetTimer ??= new DispatcherTimer(
                TimeSpan.FromSeconds(1.5),
                DispatcherPriority.Background,
                (_, _) =>
                {
                    _copyResetTimer?.Stop();
                    SetValue(IsCopiedPropertyKey, BooleanBoxes.FalseBox);
                },
                Dispatcher);

            _copyResetTimer.Stop();
            _copyResetTimer.Start();
        }

        protected virtual void AcceptButtonClick(object sender, RoutedEventArgs args)
        {
            if (AcceptCommand is { } command && command.CanExecute(null))
            {
                command.Execute(null);
            }

            CloseOwningDialog(true);
        }

        protected virtual void RejectButtonClick(object sender, RoutedEventArgs args)
        {
            if (RejectCommand is { } command && command.CanExecute(null))
            {
                command.Execute(null);
            }

            CloseOwningDialog(false);
        }

        protected virtual void CancelButtonClick(object sender, RoutedEventArgs args)
        {
            CloseOwningDialog(null);
        }

        protected void CloseOwningDialog(object? result)
        {
            if (GetDialogHost() is { CurrentSession.IsEnded: false } host)
            {
                DialogHost.CloseDialogCommand.Execute(result, host);
            }
        }

        protected DialogHost? GetDialogHost()
        {
            DependencyObject? current = this;
            while (current is not null)
            {
                if (current is DialogHost dialogHost)
                {
                    return dialogHost;
                }

                var visualParent = current is Visual ? VisualTreeHelper.GetParent(current) : null;
                current = visualParent ?? LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        #endregion Template & Interaction
    }
}