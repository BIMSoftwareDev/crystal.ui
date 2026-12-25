using Crystal.UI.Controls;
using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Windows
{
    /// <summary>Outcome of a dialog that offers the accept, reject and cancel buttons.</summary>
    public enum CrystalDialogResult
    {
        /// <summary>The dialog was dismissed without a choice: the cancel button or the window close button.</summary>
        Canceled = 0,
        /// <summary>The accept button of the dialog was pressed.</summary>
        Accepted = 1,
        /// <summary>The reject button of the dialog was pressed.</summary>
        Rejected = 2
    }
}

namespace Crystal.UI.Windows.Options
{
    /// <summary>Options that configure a dialog opened by the <c>CrystalDialogs</c> and <c>CrystalWindows</c> helpers; a null option keeps the value of the dialog style.</summary>
    public class CrystalDialogOptions
    {
        /// <summary>Window that owns the dialog: the dialog is centered over it and blocks it while open.</summary>
        public Window? Owner { get; set; }
        /// <summary>Win32 handle of the owner window, for an owner that is not a <c>Window</c> of this application.</summary>
        public IntPtr OwnerHandle { get; set; }

        /// <summary>Width of the dialog window.</summary>
        public double? Width { get; set; }
        /// <summary>Height of the dialog window; setting it turns automatic sizing off.</summary>
        public double? Height { get; set; }
        /// <summary>Title of the dialog window.</summary>
        public string? Title { get; set; }
        /// <summary>Main text of the dialog.</summary>
        public string? Message { get; set; }
        /// <summary>Supplementary text shown under the message, for example the details of an exception.</summary>
        public string? AdditionalMessage { get; set; }
        /// <summary>Whether the text of the dialog is shown in a monospace font.</summary>
        public bool? IsFontMono { get; set; }

        /// <summary>Icon shown in the dialog, as a pack icon kind.</summary>
        public PackIconKind? IconKind { get; set; }
        /// <summary>Brush used to paint the icon of the dialog.</summary>
        public Brush? IconForeground { get; set; }
        /// <summary>Whether the dialog shows its icon.</summary>
        public bool? ShowIcon { get; set; }
        /// <summary>Whether the icon of the dialog is filled instead of outlined.</summary>
        public bool? IsIconSolid { get; set; }

        /// <summary>Severity level of the dialog, which chooses its status icon and accent color.</summary>
        public DialogLevelType? DialogLevelType { get; set; }

        /// <summary>Text of the button that accepts the dialog.</summary>
        public string? AcceptButtonLabel { get; set; }
        /// <summary>Style of the accept button: neutral or destructive.</summary>
        public AcceptButtonType? AcceptButtonType { get; set; }
        /// <summary>Whether the accept button is shown.</summary>
        public bool? ShowAcceptButton { get; set; }

        /// <summary>Text of the button that rejects the dialog.</summary>
        public string? RejectButtonLabel { get; set; }
        /// <summary>Whether the reject button is shown.</summary>
        public bool? ShowRejectButton { get; set; }

        /// <summary>Text of the button that cancels the dialog.</summary>
        public string? CancelButtonLabel { get; set; }
        /// <summary>Whether the cancel button is shown.</summary>
        public bool? ShowCancelButton { get; set; }

        /// <summary>Whether the close button of the dialog is shown.</summary>
        public bool? ShowCloseButton { get; set; }
        /// <summary>Whether the button that copies the text of the dialog to the clipboard is shown.</summary>
        public bool? ShowCopyTextButton { get; set; }

        /// <summary>Copies every option to <paramref name="target"/> (round-14 F14-ARCH-09):
        /// the single source for the option list, consumed by the hosting capture path.
        /// The dialog-apply list in <c>CrystalDialogBase.ApplyOptions</c> is the twin that
        /// must agree; <c>CrystalDialogOptionsTests</c> covers both directions.</summary>
        internal void CopyTo(CrystalDialogOptions target)
        {
            target.Owner = Owner;
            target.OwnerHandle = OwnerHandle;
            target.Width = Width;
            target.Height = Height;
            target.Title = Title;
            target.Message = Message;
            target.AdditionalMessage = AdditionalMessage;
            target.IsFontMono = IsFontMono;
            target.IconKind = IconKind;
            target.IconForeground = IconForeground;
            target.ShowIcon = ShowIcon;
            target.IsIconSolid = IsIconSolid;
            target.DialogLevelType = DialogLevelType;
            target.AcceptButtonLabel = AcceptButtonLabel;
            target.AcceptButtonType = AcceptButtonType;
            target.ShowAcceptButton = ShowAcceptButton;
            target.RejectButtonLabel = RejectButtonLabel;
            target.ShowRejectButton = ShowRejectButton;
            target.CancelButtonLabel = CancelButtonLabel;
            target.ShowCancelButton = ShowCancelButton;
            target.ShowCloseButton = ShowCloseButton;
            target.ShowCopyTextButton = ShowCopyTextButton;
        }
    }
}