using System.Windows.Input;
using System.Windows.Media;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Describes the content, buttons and handlers of a <c>DialogHostControl</c>.</summary>
    public sealed class DialogHostControlOptions
    {
        /// <summary>Gets or sets the identifier of the <c>DialogHost</c> that shows the dialog; a null value selects the default host.</summary>
        public object? DialogIdentifier { get; set; }
        /// <summary>Gets or sets the title shown at the top of the dialog.</summary>
        public string? Title { get; set; }
        /// <summary>Gets or sets the main message shown in the dialog.</summary>
        public string? Message { get; set; }
        /// <summary>Gets or sets the detailed text shown below the message and copied by the copy button.</summary>
        public string? AdditionalMessage { get; set; }

        /// <summary>Gets or sets the level of the dialog, which selects its color, icon and label; <c>DialogLevelType.None</c> by default.</summary>
        public DialogLevelType DialogLevelType { get; set; } = DialogLevelType.None;
        /// <summary>Gets or sets the geometry of the icon shown beside the message.</summary>
        public Geometry? IconGeometry { get; set; }
        /// <summary>Gets or sets the brush of the icon shown in the dialog.</summary>
        public Brush? IconForeground { get; set; }
        /// <summary>Gets or sets the background brush of the circle behind the icon of the dialog.</summary>
        public Brush? IconBackground { get; set; }
        /// <summary>Gets or sets a value indicating whether the dialog shows its icon; enabled by default.</summary>
        public bool ShowIcon { get; set; } = true;
        /// <summary>Gets or sets a value indicating whether the dialog asks for a destructive action, which styles the accept button as destructive.</summary>
        public bool IsDestructive { get; set; }

        /// <summary>Gets or sets the text of the accept button; the localized Accept label by default.
        /// The default is a placeholder verb — real dialogs should set a specific action label
        /// (for example "Delete") through this property.</summary>
        public string AcceptButtonLabel { get; set; } = CrystalStrings.DialogAccept;
        /// <summary>Gets or sets a value indicating whether the accept button is shown; enabled by default.</summary>
        public bool ShowAcceptButton { get; set; } = true;

        /// <summary>Gets or sets the text of the reject button; the localized Reject label by default.
        /// The default is a placeholder verb — real dialogs should set a specific action label
        /// (for example "Keep") through this property.</summary>
        public string RejectButtonLabel { get; set; } = CrystalStrings.DialogReject;
        /// <summary>Gets or sets a value indicating whether the reject button is shown; disabled by default.</summary>
        public bool ShowRejectButton { get; set; }

        /// <summary>Gets or sets the text of the cancel button; the localized Cancel label by default.</summary>
        public string CancelButtonLabel { get; set; } = CrystalStrings.DialogCancel;
        /// <summary>Gets or sets a value indicating whether the cancel button is shown; disabled by default.</summary>
        public bool ShowCancelButton { get; set; }

        /// <summary>Gets or sets a value indicating whether the close button of the dialog header is shown; enabled by default.</summary>
        public bool ShowCloseButton { get; set; } = true;
        /// <summary>Gets or sets a value indicating whether the button that copies the dialog text to the clipboard is shown; disabled by default.</summary>
        public bool ShowCopyTextButton { get; set; }

        /// <summary>Gets or sets the handler invoked when the dialog has been opened.</summary>
        public DialogOpenedEventHandler? OpenedHandler { get; set; }
        /// <summary>Gets or sets the handler invoked while the dialog is closing, which may cancel the close.</summary>
        public DialogClosingEventHandler? ClosingHandler { get; set; }
        /// <summary>Gets or sets the handler invoked after the dialog has been closed.</summary>
        public DialogClosedEventHandler? ClosedHandler { get; set; }

        /// <summary>Gets or sets the command executed when the accept button is clicked, in addition to closing the dialog.</summary>
        public ICommand? AcceptCommand { get; set; }
        /// <summary>Gets or sets the command executed when the reject button is clicked, in addition to closing the dialog.</summary>
        public ICommand? RejectCommand { get; set; }
    }
}