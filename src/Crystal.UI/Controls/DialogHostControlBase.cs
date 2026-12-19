using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Base control of the dialog surfaces that a <c>DialogHost</c> shows: title, message, level icon and the
    /// accept, reject, cancel, close and copy buttons.
    /// </summary>
    [TemplatePart(Name = CopyTextButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = AcceptButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = RejectButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = CancelButtonPartName, Type = typeof(Button))]
    [TemplatePart(Name = CloseButtonPartName, Type = typeof(Button))]
    public abstract partial class DialogHostControlBase : Control
    {
        /// <summary>Name of the template part that is the button copying the text of the dialog.</summary>
        public const string CopyTextButtonPartName = "PART_CopyTextButton";
        /// <summary>Name of the template part that is the accept button.</summary>
        public const string AcceptButtonPartName = "PART_AcceptButton";
        /// <summary>Name of the template part that is the reject button.</summary>
        public const string RejectButtonPartName = "PART_RejectButton";
        /// <summary>Name of the template part that is the cancel button.</summary>
        public const string CancelButtonPartName = "PART_CancelButton";
        /// <summary>Name of the template part that is the close button.</summary>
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

        /// <summary>Initializes a new instance of the <c>DialogHostControlBase</c> class.</summary>
        protected DialogHostControlBase()
        {
            CoerceValue(AcceptButtonLabelProperty);
            CoerceValue(RejectButtonLabelProperty);
            CoerceValue(CancelButtonLabelProperty);

            Unloaded += OnControlUnloaded;
        }

        /// <summary>
        /// Initializes a new instance of the <c>DialogHostControlBase</c> class and copies the title, message, level
        /// and button settings from the given options.
        /// </summary>
        /// <param name="dialogOptions">The options that configure the title, message, level and buttons of the dialog.</param>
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


    }
}