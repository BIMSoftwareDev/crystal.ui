using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Base class of the controls that show the content of a dialog: its buttons, commands, labels and button styles.</summary>
    public abstract partial class DialogHostControlBase : Control
    {
        #region Buttons & Commands

        /// <summary>Identifies the <c>AcceptCommand</c> dependency property.</summary>
        public static readonly DependencyProperty AcceptCommandProperty =
            DependencyProperty.Register(
                nameof(AcceptCommand),
                typeof(ICommand),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        /// <summary>Command invoked when the accept button of the dialog is pressed.</summary>
        public ICommand? AcceptCommand
        {
            get => (ICommand?)GetValue(AcceptCommandProperty);
            set => SetValue(AcceptCommandProperty, value);
        }

        /// <summary>Identifies the <c>RejectCommand</c> dependency property.</summary>
        public static readonly DependencyProperty RejectCommandProperty =
            DependencyProperty.Register(
                nameof(RejectCommand),
                typeof(ICommand),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        /// <summary>Command invoked when the reject button of the dialog is pressed.</summary>
        public ICommand? RejectCommand
        {
            get => (ICommand?)GetValue(RejectCommandProperty);
            set => SetValue(RejectCommandProperty, value);
        }

        /// <summary>Identifies the <c>AcceptButtonLabel</c> dependency property.</summary>
        public static readonly DependencyProperty AcceptButtonLabelProperty =
            DependencyProperty.Register(
                nameof(AcceptButtonLabel),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, null, CoerceAcceptButtonLabel));

        /// <summary>Text of the accept button of the dialog; defaults to the localized accept label.</summary>
        public string AcceptButtonLabel
        {
            get => (string)GetValue(AcceptButtonLabelProperty);
            set => SetValue(AcceptButtonLabelProperty, value);
        }

        /// <summary>Identifies the <c>ShowAcceptButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowAcceptButtonProperty =
            DependencyProperty.Register(
                nameof(ShowAcceptButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Whether the accept button of the dialog is shown; on by default.</summary>
        public bool ShowAcceptButton
        {
            get => (bool)GetValue(ShowAcceptButtonProperty);
            set => SetValue(ShowAcceptButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>RejectButtonLabel</c> dependency property.</summary>
        public static readonly DependencyProperty RejectButtonLabelProperty =
            DependencyProperty.Register(
                nameof(RejectButtonLabel),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, null, CoerceRejectButtonLabel));

        /// <summary>Text of the reject button of the dialog; defaults to the localized No label.</summary>
        public string RejectButtonLabel
        {
            get => (string)GetValue(RejectButtonLabelProperty);
            set => SetValue(RejectButtonLabelProperty, value);
        }

        /// <summary>Identifies the <c>ShowRejectButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowRejectButtonProperty =
            DependencyProperty.Register(
                nameof(ShowRejectButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Whether the reject button of the dialog is shown; off by default.</summary>
        public bool ShowRejectButton
        {
            get => (bool)GetValue(ShowRejectButtonProperty);
            set => SetValue(ShowRejectButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>CancelButtonLabel</c> dependency property.</summary>
        public static readonly DependencyProperty CancelButtonLabelProperty =
            DependencyProperty.Register(
                nameof(CancelButtonLabel),
                typeof(string),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null, null, CoerceCancelButtonLabel));

        /// <summary>Text of the cancel button of the dialog; defaults to the localized Cancel label.</summary>
        public string CancelButtonLabel
        {
            get => (string)GetValue(CancelButtonLabelProperty);
            set => SetValue(CancelButtonLabelProperty, value);
        }

        /// <summary>Identifies the <c>ShowCancelButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCancelButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCancelButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Whether the cancel button of the dialog is shown; off by default.</summary>
        public bool ShowCancelButton
        {
            get => (bool)GetValue(ShowCancelButtonProperty);
            set => SetValue(ShowCancelButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ShowCloseButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCloseButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Whether the close button of the dialog is shown; on by default.</summary>
        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>ShowCopyTextButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCopyTextButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCopyTextButton),
                typeof(bool),
                typeof(DialogHostControlBase),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Whether the button that copies the text of the dialog to the clipboard is shown; off by default.</summary>
        public bool ShowCopyTextButton
        {
            get => (bool)GetValue(ShowCopyTextButtonProperty);
            set => SetValue(ShowCopyTextButtonProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>AcceptButtonStyle</c> dependency property.</summary>
        public static readonly DependencyProperty AcceptButtonStyleProperty =
            DependencyProperty.Register(
                nameof(AcceptButtonStyle),
                typeof(Style),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        /// <summary>Style of the accept button of the dialog.</summary>
        public Style? AcceptButtonStyle
        {
            get => (Style?)GetValue(AcceptButtonStyleProperty);
            set => SetValue(AcceptButtonStyleProperty, value);
        }

        /// <summary>Identifies the <c>SecondaryButtonStyle</c> dependency property.</summary>
        public static readonly DependencyProperty SecondaryButtonStyleProperty =
            DependencyProperty.Register(
                nameof(SecondaryButtonStyle),
                typeof(Style),
                typeof(DialogHostControlBase),
                new PropertyMetadata(null));

        /// <summary>Style of the secondary buttons of the dialog: the reject and cancel buttons.</summary>
        public Style? SecondaryButtonStyle
        {
            get => (Style?)GetValue(SecondaryButtonStyleProperty);
            set => SetValue(SecondaryButtonStyleProperty, value);
        }

        private static object? CoerceAcceptButtonLabel(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DialogAccept;

        private static object? CoerceRejectButtonLabel(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DialogReject;

        private static object? CoerceCancelButtonLabel(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DialogCancel;

        #endregion Buttons & Commands
    }
}
