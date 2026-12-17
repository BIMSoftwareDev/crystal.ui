using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Media;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public abstract partial class CrystalDialogBase
    {
        private static readonly string _acceptLabelDefault = CrystalStrings.DialogAccept;
        private static readonly string _rejectLabelDefault = CrystalStrings.DialogReject;
        private static readonly string _cancelLabelDefault = CrystalStrings.DialogCancel;
        private static readonly double _uniformCornerRadiusDefault = CrystalTheme.DefaultBaseRadius;

        #region Appearance & Layout

        public static readonly DependencyProperty UniformCornerRadiusProperty
            = DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(CrystalDialogBase),
                new PropertyMetadata(_uniformCornerRadiusDefault));

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DialogLevelTypeProperty
            = DependencyProperty.Register(
                nameof(DialogLevelType),
                typeof(DialogLevelType),
                typeof(CrystalDialogBase),
                new PropertyMetadata(DialogLevelType.None));

        public DialogLevelType DialogLevelType
        {
            get => (DialogLevelType)GetValue(DialogLevelTypeProperty);
            set => SetValue(DialogLevelTypeProperty, value);
        }

        #endregion Appearance & Layout

        #region Icon

        public static readonly DependencyProperty ShowIconProperty
            = DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty IconKindProperty
            = DependencyProperty.Register(
                nameof(IconKind),
                typeof(PackIconKind),
                typeof(CrystalDialogBase),
                new PropertyMetadata(PackIconKind.Info));

        public PackIconKind IconKind
        {
            get => (PackIconKind)GetValue(IconKindProperty);
            set => SetValue(IconKindProperty, value);
        }

        public static readonly DependencyProperty IconForegroundProperty
            = DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(CrystalDialogBase),
                new PropertyMetadata(null));

        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        public static readonly DependencyProperty IsIconSolidProperty
            = DependencyProperty.Register(
                nameof(IsIconSolid),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool IsIconSolid
        {
            get => (bool)GetValue(IsIconSolidProperty);
            set => SetValue(IsIconSolidProperty, BooleanBoxes.Box(value));
        }

        #endregion Icon

        #region Content & Messages

        public static readonly DependencyProperty MessageProperty
            = DependencyProperty.Register(
                nameof(Message),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(string.Empty));

        public string? Message
        {
            get => (string?)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        private static readonly DependencyPropertyKey _hasAdditionalMessagePropertyKey
            = DependencyProperty.RegisterReadOnly(
                nameof(HasAdditionalMessage),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasAdditionalMessageProperty
            = _hasAdditionalMessagePropertyKey.DependencyProperty;

        public bool HasAdditionalMessage => (bool)GetValue(HasAdditionalMessageProperty);

        public static readonly DependencyProperty AdditionalMessageProperty
            = DependencyProperty.Register(
                nameof(AdditionalMessage),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(null, OnAdditionalMessageChanged));

        public string? AdditionalMessage
        {
            get => (string?)GetValue(AdditionalMessageProperty);
            set => SetValue(AdditionalMessageProperty, value);
        }

        public static readonly DependencyProperty IsFontMonoProperty
            = DependencyProperty.Register(
                nameof(IsFontMono),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool IsFontMono
        {
            get => (bool)GetValue(IsFontMonoProperty);
            set => SetValue(IsFontMonoProperty, BooleanBoxes.Box(value));
        }

        private static void OnAdditionalMessageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hasText = !string.IsNullOrWhiteSpace(e.NewValue as string);
            d.SetValue(_hasAdditionalMessagePropertyKey, BooleanBoxes.Box(hasText));
        }

        #endregion Content & Messages

        #region Buttons

        public static readonly DependencyProperty AcceptButtonLabelProperty
            = DependencyProperty.Register(
                nameof(AcceptButtonLabel),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(_acceptLabelDefault));

        public string? AcceptButtonLabel
        {
            get => (string?)GetValue(AcceptButtonLabelProperty);
            set => SetValue(AcceptButtonLabelProperty, value);
        }

        public static readonly DependencyProperty AcceptButtonTypeProperty
            = DependencyProperty.Register(
                nameof(AcceptButtonType),
                typeof(AcceptButtonType),
                typeof(CrystalDialogBase),
                new PropertyMetadata(AcceptButtonType.Default));

        public AcceptButtonType AcceptButtonType
        {
            get => (AcceptButtonType)GetValue(AcceptButtonTypeProperty);
            set => SetValue(AcceptButtonTypeProperty, value);
        }

        public static readonly DependencyProperty ShowAcceptButtonProperty
            = DependencyProperty.Register(
                nameof(ShowAcceptButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowAcceptButton
        {
            get => (bool)GetValue(ShowAcceptButtonProperty);
            set => SetValue(ShowAcceptButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty RejectButtonLabelProperty
            = DependencyProperty.Register(
                nameof(RejectButtonLabel),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(_rejectLabelDefault));

        public string? RejectButtonLabel
        {
            get => (string?)GetValue(RejectButtonLabelProperty);
            set => SetValue(RejectButtonLabelProperty, value);
        }

        public static readonly DependencyProperty ShowRejectButtonProperty
            = DependencyProperty.Register(
                nameof(ShowRejectButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowRejectButton
        {
            get => (bool)GetValue(ShowRejectButtonProperty);
            set => SetValue(ShowRejectButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CancelButtonLabelProperty
            = DependencyProperty.Register(
                nameof(CancelButtonLabel),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(_cancelLabelDefault));

        public string? CancelButtonLabel
        {
            get => (string?)GetValue(CancelButtonLabelProperty);
            set => SetValue(CancelButtonLabelProperty, value);
        }

        public static readonly DependencyProperty ShowCancelButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCancelButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowCancelButton
        {
            get => (bool)GetValue(ShowCancelButtonProperty);
            set => SetValue(ShowCancelButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowCloseButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowCopyTextButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCopyTextButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool ShowCopyTextButton
        {
            get => (bool)GetValue(ShowCopyTextButtonProperty);
            set => SetValue(ShowCopyTextButtonProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyPropertyKey _isTextCopiedPropertyKey
            = DependencyProperty.RegisterReadOnly(
                nameof(IsTextCopied),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsTextCopiedProperty
            = _isTextCopiedPropertyKey.DependencyProperty;

        public bool IsTextCopied => (bool)GetValue(IsTextCopiedProperty);

        #endregion Buttons
    }
}