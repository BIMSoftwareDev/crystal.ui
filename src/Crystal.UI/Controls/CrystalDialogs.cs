using Crystal.UI.Windows.Options;
using System.Windows;
using System.Windows.Interop;

namespace Crystal.UI.Controls
{
    public static class CrystalDialogs
    {
        public static IntPtr DefaultOwnerHandle { get; set; }

        public static bool? ShowModal(Window dialog, Window? owner = null)
        {
            if (dialog is null)
                throw new ArgumentNullException(nameof(dialog));

            owner ??= ResolveOwner(dialog);

            if (owner is not null)
            {
                dialog.Owner = owner;
                dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else if (DefaultOwnerHandle != IntPtr.Zero)
            {
                new WindowInteropHelper(dialog).Owner = DefaultOwnerHandle;
                dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            using var modal = (owner as IModalHost)?.EnterModal();
            return dialog.ShowDialog();
        }

        public static bool? Show(
            string message,
            string? title = null,
            DialogLevelType? level = null,
            string? additionalMessage = null,
            Action<CrystalDialogOptions>? configure = null,
            Window? owner = null)
        {
            var dialog = new CrystalDialog(configure) { Message = message };
            if (title is not null) dialog.Title = title;
            if (level is { } l) dialog.DialogLevelType = l;
            if (additionalMessage is not null) dialog.AdditionalMessage = additionalMessage;
            return ShowModal(dialog, owner);
        }

        public static bool? Show(Action<CrystalDialogOptions> configure, Window? owner = null)
            => ShowModal(new CrystalDialog(configure), owner);

        public static bool? ShowError(
            string message,
            string? title = null,
            string? additionalMessage = null,
            Action<CrystalDialogOptions>? configure = null,
            Window? owner = null)
        {
            var dialog = CreateError(configure);
            dialog.Message = message;
            if (title is not null) dialog.Title = title;
            if (additionalMessage is not null) dialog.AdditionalMessage = additionalMessage;
            return ShowModal(dialog, owner);
        }

        public static bool? ShowError(
            Exception exception,
            string? title = null,
            Action<CrystalDialogOptions>? configure = null,
            Window? owner = null)
        {
            if (exception is null)
                throw new ArgumentNullException(nameof(exception));

            return ShowError(exception.Message, title, exception.ToString(), configure, owner);
        }

        public static bool? ShowError(Action<CrystalDialogOptions> configure, Window? owner = null)
            => ShowModal(CreateError(configure), owner);

        private static CrystalErrorDialog CreateError(Action<CrystalDialogOptions>? configure)
            => new(configure) { DialogLevelType = DialogLevelType.Error };

        private static Window? ResolveOwner(Window dialog)
        {
            var app = Application.Current;
            if (app is null || !app.Dispatcher.CheckAccess())
                return null;

            static bool IsValid(Window? w, Window dlg)
                => w is { IsLoaded: true, IsVisible: true }
                   && w.WindowState != WindowState.Minimized
                   && !ReferenceEquals(w, dlg)
                   && w.ActualWidth > 0
                   && w.ActualHeight > 0;

            var windows = app.Windows.OfType<Window>().ToList();
            return windows.FirstOrDefault(w => w.IsActive && IsValid(w, dialog))
                   ?? windows.OfType<CrystalWindow>().LastOrDefault(w => IsValid(w, dialog))
                   ?? windows.LastOrDefault(w => IsValid(w, dialog))
                   ?? (IsValid(app.MainWindow, dialog) ? app.MainWindow : null);
        }
    }
}