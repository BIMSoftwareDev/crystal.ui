using Crystal.UI.Windows.Options;
using System.Windows;
using System.Windows.Interop;

namespace Crystal.UI.Controls
{
    /// <summary>Entry points for the built-in Crystal dialogs: message, confirmation and error dialogs shown as modal windows.</summary>
    public static class CrystalDialogs
    {
        /// <summary>
        /// Window handle used as the owner of a dialog when no owner window can be resolved; <c>IntPtr.Zero</c>
        /// leaves the dialog without an owner and centred on the screen.
        /// </summary>
        public static IntPtr DefaultOwnerHandle { get; set; }

        /// <summary>
        /// Shows the given window as a modal dialog, centred over the owner window, over <c>DefaultOwnerHandle</c>
        /// or on the screen, and holds the owner in its modal state until the dialog closes. Returns the dialog result.
        /// </summary>
        /// <param name="dialog">The window to show as a modal dialog.</param>
        /// <param name="owner">The owner window, or null to resolve one from the current application.</param>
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

        /// <summary>Shows a message dialog with the given text, optional title, level and additional message, returns the dialog result.</summary>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="title">The title of the dialog, or null to keep the default one.</param>
        /// <param name="level">The severity level of the dialog, or null to keep the default one.</param>
        /// <param name="additionalMessage">The additional text shown below the message, or null for none.</param>
        /// <param name="configure">The callback that configures the dialog options, or null for the defaults.</param>
        /// <param name="owner">The owner window, or null to resolve one from the current application.</param>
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

        /// <summary>Shows a dialog configured by the given callback and returns the dialog result.</summary>
        /// <param name="configure">The callback that configures the dialog options, or null for the defaults.</param>
        /// <param name="owner">The owner window, or null to resolve one from the current application.</param>
        public static bool? Show(Action<CrystalDialogOptions> configure, Window? owner = null)
            => ShowModal(new CrystalDialog(configure), owner);

        /// <summary>Shows an error dialog with the given message, optional title and additional message and returns the dialog result.</summary>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="title">The title of the dialog, or null to keep the default one.</param>
        /// <param name="additionalMessage">The additional text shown below the message, or null for none.</param>
        /// <param name="configure">The callback that configures the dialog options, or null for the defaults.</param>
        /// <param name="owner">The owner window, or null to resolve one from the current application.</param>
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

        /// <summary>
        /// Shows an error dialog for the given exception: its message becomes the dialog text and its full
        /// <c>ToString</c> output the additional message.
        /// </summary>
        /// <param name="exception">The exception whose message and details are shown.</param>
        /// <param name="title">The title of the dialog, or null to keep the default one.</param>
        /// <param name="configure">The callback that configures the dialog options, or null for the defaults.</param>
        /// <param name="owner">The owner window, or null to resolve one from the current application.</param>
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

        /// <summary>Shows an error dialog configured by the given callback and returns the dialog result.</summary>
        /// <param name="configure">The callback that configures the dialog options, or null for the defaults.</param>
        /// <param name="owner">The owner window, or null to resolve one from the current application.</param>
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