using System.Windows.Input;
using System.Windows.Media;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public sealed class DialogHostControlOptions
    {
        public object? DialogIdentifier { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? AdditionalMessage { get; set; }

        public DialogLevelType DialogLevelType { get; set; } = DialogLevelType.None;
        public Geometry? IconGeometry { get; set; }
        public Brush? IconForeground { get; set; }
        public Brush? IconBackground { get; set; }
        public bool ShowIcon { get; set; } = true;
        public bool IsDestructive { get; set; }

        public string AcceptButtonLabel { get; set; } = CrystalStrings.DialogAccept;
        public bool ShowAcceptButton { get; set; } = true;

        public string RejectButtonLabel { get; set; } = CrystalStrings.DialogReject;
        public bool ShowRejectButton { get; set; }

        public string CancelButtonLabel { get; set; } = CrystalStrings.DialogCancel;
        public bool ShowCancelButton { get; set; }

        public bool ShowCloseButton { get; set; } = true;
        public bool ShowCopyTextButton { get; set; }

        public DialogOpenedEventHandler? OpenedHandler { get; set; }
        public DialogClosingEventHandler? ClosingHandler { get; set; }
        public DialogClosedEventHandler? ClosedHandler { get; set; }

        public ICommand? AcceptCommand { get; set; }
        public ICommand? RejectCommand { get; set; }
    }
}