using System.Windows;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Represents the content of a dialog shown through a <c>DialogHost</c>, with title, message, icon and action buttons.</summary>
    public class DialogHostControl : DialogHostControlBase
    {
        static DialogHostControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DialogHostControl),
                new FrameworkPropertyMetadata(typeof(DialogHostControl)));
        }

        private DialogHostControl(DialogHostControlOptions options) : base(options)
        {
            _options = options;
        }

        /// <summary>Initializes a new instance of the <c>DialogHostControl</c> class with the default options.</summary>
        public DialogHostControl()
        {
            _options = new DialogHostControlOptions();
        }

        /// <summary>Initializes a new instance of the <c>DialogHostControl</c> class and configures its options with the given callback.</summary>
        /// <param name="configure">The callback that configures the options of the dialog.</param>
        public DialogHostControl(Action<DialogHostControlOptions>? configure) : this(CreateOptions(configure))
        { }

        private readonly DialogHostControlOptions _options;

        private static DialogHostControlOptions CreateOptions(Action<DialogHostControlOptions>? configure)
        {
            var options = new DialogHostControlOptions();
            configure?.Invoke(options);
            return options;
        }

        /// <summary>Shows the dialog with the dialog identifier from the options of this control and awaits its result.</summary>
        /// <param name="cancellationToken">The token that cancels the waiting for the result.</param>
        public Task<bool?> ShowDialogAsync(CancellationToken cancellationToken = default)
            => ShowDialogAsync(_options.DialogIdentifier, cancellationToken);

        /// <summary>Shows the dialog with the given dialog identifier and awaits its result.</summary>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog.</param>
        /// <param name="cancellationToken">The token that cancels the waiting for the result.</param>
        public async Task<bool?> ShowDialogAsync(object? dialogIdentifier, CancellationToken cancellationToken = default)
        {
            var rawResult = await DialogHost.Show(
                this,
                dialogIdentifier,
                _options.OpenedHandler,
                _options.ClosingHandler,
                _options.ClosedHandler,
                cancellationToken).ConfigureAwait(true);

            return rawResult as bool?;
        }

        /// <summary>Shows an informational dialog with the given title and message and awaits its result.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown in the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog.</param>
        /// <param name="cancellationToken">The token that cancels the waiting for the result.</param>
        public static Task<bool?> ShowInfoDialogAsync(
            string title,
            string message,
            object? dialogIdentifier = null,
            CancellationToken cancellationToken = default)
        {
            var dialog = new DialogHostControl(options =>
            {
                options.DialogIdentifier = dialogIdentifier;
                options.DialogLevelType = Controls.DialogLevelType.Info;
                options.Title = title;
                options.Message = message;
            });

            return dialog.ShowDialogAsync(dialogIdentifier, cancellationToken);
        }

        /// <summary>Shows a success dialog with the given title and message and awaits its result.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown in the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog.</param>
        /// <param name="cancellationToken">The token that cancels the waiting for the result.</param>
        public static Task<bool?> ShowSuccessDialogAsync(
            string title,
            string message,
            object? dialogIdentifier = null,
            CancellationToken cancellationToken = default)
        {
            var dialog = new DialogHostControl(options =>
            {
                options.DialogIdentifier = dialogIdentifier;
                options.DialogLevelType = Controls.DialogLevelType.Success;
                options.Title = title;
                options.Message = message;
            });

            return dialog.ShowDialogAsync(dialogIdentifier, cancellationToken);
        }

        /// <summary>Shows a warning dialog with the given title and message and awaits its result.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown in the dialog.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog.</param>
        /// <param name="cancellationToken">The token that cancels the waiting for the result.</param>
        public static Task<bool?> ShowWarningDialogAsync(
            string title,
            string message,
            object? dialogIdentifier = null,
            CancellationToken cancellationToken = default)
        {
            var dialog = new DialogHostControl(options =>
            {
                options.DialogIdentifier = dialogIdentifier;
                options.DialogLevelType = Controls.DialogLevelType.Warning;
                options.Title = title;
                options.Message = message;
            });

            return dialog.ShowDialogAsync(dialogIdentifier, cancellationToken);
        }

        /// <summary>Shows an error dialog with the given title, message and optional additional message and awaits its result; the copy button is shown when an additional message is present.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown in the dialog.</param>
        /// <param name="additionalMessage">The additional details shown below the message.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog.</param>
        /// <param name="cancellationToken">The token that cancels the waiting for the result.</param>
        public static Task<bool?> ShowErrorDialogAsync(
            string title,
            string message,
            string? additionalMessage = null,
            object? dialogIdentifier = null,
            CancellationToken cancellationToken = default)
        {
            var dialog = new DialogHostControl(options =>
            {
                options.DialogIdentifier = dialogIdentifier;
                options.DialogLevelType = Controls.DialogLevelType.Error;
                options.Title = title;
                options.Message = message;
                options.AdditionalMessage = additionalMessage;
                options.ShowCopyTextButton = !string.IsNullOrWhiteSpace(additionalMessage);
            });

            return dialog.ShowDialogAsync(dialogIdentifier, cancellationToken);
        }

        /// <summary>Shows a confirmation dialog with the given title and message and awaits the choice of the user; the accept button reads <c>acceptLabel</c> and the cancel button <c>cancelLabel</c>, and a destructive confirmation is shown as a warning with an icon.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown in the dialog.</param>
        /// <param name="acceptLabel">The optional label of the accept button.</param>
        /// <param name="cancelLabel">The optional label of the cancel button.</param>
        /// <param name="isDestructive">Whether the confirmation is a destructive action shown as a warning with an icon.</param>
        /// <param name="dialogIdentifier">The identifier of the dialog host that shows the dialog.</param>
        /// <param name="cancellationToken">The token that cancels the waiting for the result.</param>
        public static Task<bool?> ShowConfirmDialogAsync(
            string title,
            string message,
            string? acceptLabel = null,
            string? cancelLabel = null,
            bool isDestructive = false,
            object? dialogIdentifier = null,
            CancellationToken cancellationToken = default)
        {
            var dialog = new DialogHostControl(options =>
            {
                options.DialogIdentifier = dialogIdentifier;
                options.DialogLevelType = isDestructive ? Controls.DialogLevelType.Warning : Controls.DialogLevelType.None;
                options.IsDestructive = isDestructive;
                options.ShowIcon = isDestructive;
                options.Title = title;
                options.Message = message;
                options.AcceptButtonLabel = acceptLabel ?? CrystalStrings.DialogConfirm;
                options.CancelButtonLabel = cancelLabel ?? CrystalStrings.DialogCancel;
                options.ShowCancelButton = true;
            });

            return dialog.ShowDialogAsync(dialogIdentifier, cancellationToken);
        }
    }
}