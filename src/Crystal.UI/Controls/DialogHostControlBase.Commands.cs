using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public abstract partial class DialogHostControlBase : Control
    {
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
    }
}
