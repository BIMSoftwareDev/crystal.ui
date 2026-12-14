using Crystal.UI.Controls;
using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Windows
{
    public enum CrystalDialogResult
    {
        Canceled = 0,
        Accepted = 1,
        Rejected = 2
    }
}

namespace Crystal.UI.Windows.Options
{
    public class CrystalDialogOptions
    {
        public Window? Owner { get; set; }
        public IntPtr OwnerHandle { get; set; }

        public double? Width { get; set; }
        public double? Height { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? AdditionalMessage { get; set; }
        public bool? IsFontMono { get; set; }

        public PackIconKind? IconKind { get; set; }
        public Brush? IconForeground { get; set; }
        public bool? ShowIcon { get; set; }
        public bool? IsIconSolid { get; set; }

        public DialogLevelType? DialogLevelType { get; set; }

        public string? AcceptButtonLabel { get; set; }
        public AcceptButtonType? AcceptButtonType { get; set; }
        public bool? ShowAcceptButton { get; set; }

        public string? RejectButtonLabel { get; set; }
        public bool? ShowRejectButton { get; set; }

        public string? CancelButtonLabel { get; set; }
        public bool? ShowCancelButton { get; set; }

        public bool? ShowCloseButton { get; set; }
        public bool? ShowCopyTextButton { get; set; }
    }
}