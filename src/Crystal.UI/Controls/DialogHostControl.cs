using System.Windows;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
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

        public DialogHostControl()
        {
            _options = new DialogHostControlOptions();
        }

        public DialogHostControl(Action<DialogHostControlOptions>? configure) : this(CreateOptions(configure))
        { }

        private readonly DialogHostControlOptions _options;

        private static DialogHostControlOptions CreateOptions(Action<DialogHostControlOptions>? configure)
        {
            var options = new DialogHostControlOptions();
            configure?.Invoke(options);
            return options;
        }

        public Task<bool?> ShowDialogAsync(CancellationToken cancellationToken = default)
            => ShowDialogAsync(_options.DialogIdentifier, cancellationToken);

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