using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Media;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Base class of the Crystal dialogs: the shared surface, icon, messages and the row of action buttons.
    /// </summary>
    public abstract partial class CrystalDialogBase
    {
        private static readonly double _uniformCornerRadiusDefault = CrystalTheme.DefaultBaseRadius;

        #region Appearance & Layout

        /// <summary>
        /// Identifies the <c>UniformCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty
            = DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(CrystalDialogBase),
                new PropertyMetadata(_uniformCornerRadiusDefault),
                IsValidNonNegativeDouble);

        /// <summary>
        /// Corner radius applied to all four corners of the dialog surface; the theme base radius by default.
        /// </summary>
        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }
        // Round-21 F21-CMP-06: the shared finite non-negative radius validator,
        // matching ButtonAssist/Card/PopupBox instead of silently zeroing in the binding.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        /// <summary>
        /// Identifies the <c>DialogLevelType</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty DialogLevelTypeProperty
            = DependencyProperty.Register(
                nameof(DialogLevelType),
                typeof(DialogLevelType),
                typeof(CrystalDialogBase),
                new PropertyMetadata(DialogLevelType.None));

        /// <summary>
        /// Severity level of the dialog (info, error, warning or success), which sets the accent colors of the surface and the icon.
        /// </summary>
        public DialogLevelType DialogLevelType
        {
            get => (DialogLevelType)GetValue(DialogLevelTypeProperty);
            set => SetValue(DialogLevelTypeProperty, value);
        }

        #endregion Appearance & Layout

        #region Icon

        /// <summary>
        /// Identifies the <c>ShowIcon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowIconProperty
            = DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Whether the icon is shown at the top of the dialog. <c>true</c> by default.
        /// </summary>
        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>IconKind</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconKindProperty
            = DependencyProperty.Register(
                nameof(IconKind),
                typeof(PackIconKind),
                typeof(CrystalDialogBase),
                new PropertyMetadata(PackIconKind.Info));

        /// <summary>
        /// Glyph of the dialog icon; the info glyph by default.
        /// </summary>
        public PackIconKind IconKind
        {
            get => (PackIconKind)GetValue(IconKindProperty);
            set => SetValue(IconKindProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IconForeground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IconForegroundProperty
            = DependencyProperty.Register(
                nameof(IconForeground),
                typeof(Brush),
                typeof(CrystalDialogBase),
                new PropertyMetadata(null));

        /// <summary>
        /// Brush of the dialog icon; when <c>null</c> the brush comes from the theme for <c>DialogLevelType</c>.
        /// </summary>
        public Brush? IconForeground
        {
            get => (Brush?)GetValue(IconForegroundProperty);
            set => SetValue(IconForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsIconSolid</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsIconSolidProperty
            = DependencyProperty.Register(
                nameof(IsIconSolid),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Whether the dialog icon is drawn in the filled (solid) style instead of the outline style.
        /// </summary>
        public bool IsIconSolid
        {
            get => (bool)GetValue(IsIconSolidProperty);
            set => SetValue(IsIconSolidProperty, BooleanBoxes.Box(value));
        }

        #endregion Icon

        #region Content & Messages

        /// <summary>
        /// Identifies the <c>Message</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty MessageProperty
            = DependencyProperty.Register(
                nameof(Message),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(string.Empty));

        /// <summary>
        /// Main text of the dialog.
        /// </summary>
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

        /// <summary>
        /// Identifies the <c>HasAdditionalMessage</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasAdditionalMessageProperty
            = _hasAdditionalMessagePropertyKey.DependencyProperty;

        /// <summary>
        /// Whether the dialog shows the additional (technical) details block; read-only, derived from <c>AdditionalMessage</c>.
        /// </summary>
        public bool HasAdditionalMessage => (bool)GetValue(HasAdditionalMessageProperty);

        /// <summary>
        /// Identifies the <c>AdditionalMessage</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty AdditionalMessageProperty
            = DependencyProperty.Register(
                nameof(AdditionalMessage),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(null, OnAdditionalMessageChanged));

        /// <summary>
        /// Additional details shown under the message, for example a stack trace or a technical description.
        /// </summary>
        public string? AdditionalMessage
        {
            get => (string?)GetValue(AdditionalMessageProperty);
            set => SetValue(AdditionalMessageProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsFontMono</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsFontMonoProperty
            = DependencyProperty.Register(
                nameof(IsFontMono),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Whether the message is rendered in a monospace font, which suits identifiers, paths and code.
        /// </summary>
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

        // The defaults are null and coerced to the localized captions when the dialog is created, so a culture
        // change made after the library's types are initialized still reaches the next dialog.
        private static object? CoerceAcceptButtonLabel(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DialogAccept;

        private static object? CoerceRejectButtonLabel(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DialogReject;

        private static object? CoerceCancelButtonLabel(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DialogCancel;

        #region Buttons

        /// <summary>
        /// Identifies the <c>AcceptButtonLabel</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty AcceptButtonLabelProperty
            = DependencyProperty.Register(
                nameof(AcceptButtonLabel),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(null, null, CoerceAcceptButtonLabel));

        /// <summary>
        /// Text of the accept button; the localized "Accept" by default.
        /// </summary>
        public string? AcceptButtonLabel
        {
            get => (string?)GetValue(AcceptButtonLabelProperty);
            set => SetValue(AcceptButtonLabelProperty, value);
        }

        /// <summary>
        /// Identifies the <c>AcceptButtonType</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty AcceptButtonTypeProperty
            = DependencyProperty.Register(
                nameof(AcceptButtonType),
                typeof(AcceptButtonType),
                typeof(CrystalDialogBase),
                new PropertyMetadata(AcceptButtonType.Default));

        /// <summary>
        /// Style of the accept button: the default primary look or the destructive one.
        /// </summary>
        public AcceptButtonType AcceptButtonType
        {
            get => (AcceptButtonType)GetValue(AcceptButtonTypeProperty);
            set => SetValue(AcceptButtonTypeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowAcceptButton</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowAcceptButtonProperty
            = DependencyProperty.Register(
                nameof(ShowAcceptButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Whether the accept button is shown. <c>true</c> by default.
        /// </summary>
        public bool ShowAcceptButton
        {
            get => (bool)GetValue(ShowAcceptButtonProperty);
            set => SetValue(ShowAcceptButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>RejectButtonLabel</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty RejectButtonLabelProperty
            = DependencyProperty.Register(
                nameof(RejectButtonLabel),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(null, null, CoerceRejectButtonLabel));

        /// <summary>
        /// Text of the reject button; the localized "No" by default.
        /// </summary>
        public string? RejectButtonLabel
        {
            get => (string?)GetValue(RejectButtonLabelProperty);
            set => SetValue(RejectButtonLabelProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowRejectButton</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowRejectButtonProperty
            = DependencyProperty.Register(
                nameof(ShowRejectButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Whether the reject button is shown. <c>false</c> by default.
        /// </summary>
        public bool ShowRejectButton
        {
            get => (bool)GetValue(ShowRejectButtonProperty);
            set => SetValue(ShowRejectButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>CancelButtonLabel</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty CancelButtonLabelProperty
            = DependencyProperty.Register(
                nameof(CancelButtonLabel),
                typeof(string),
                typeof(CrystalDialogBase),
                new PropertyMetadata(null, null, CoerceCancelButtonLabel));

        /// <summary>
        /// Text of the cancel button; the localized "Cancel" by default.
        /// </summary>
        public string? CancelButtonLabel
        {
            get => (string?)GetValue(CancelButtonLabelProperty);
            set => SetValue(CancelButtonLabelProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ShowCancelButton</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowCancelButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCancelButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Whether the cancel button is shown. <c>true</c> by default.
        /// </summary>
        public bool ShowCancelButton
        {
            get => (bool)GetValue(ShowCancelButtonProperty);
            set => SetValue(ShowCancelButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>ShowCloseButton</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowCloseButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Whether the close button in the corner of the dialog is shown. <c>true</c> by default.
        /// </summary>
        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>ShowCopyTextButton</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowCopyTextButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCopyTextButton),
                typeof(bool),
                typeof(CrystalDialogBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Whether a button that copies the dialog text to the clipboard is shown. <c>false</c> by default.
        /// </summary>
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

        /// <summary>
        /// Identifies the <c>IsTextCopied</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsTextCopiedProperty
            = _isTextCopiedPropertyKey.DependencyProperty;

        /// <summary>
        /// Whether the dialog text is currently on the clipboard; read-only, drives the "Copied" confirmation of the copy button.
        /// </summary>
        public bool IsTextCopied => (bool)GetValue(IsTextCopiedProperty);

        #endregion Buttons
    }
}