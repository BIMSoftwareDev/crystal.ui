using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class DialogHostViewModel : BindableBase
    {
        public const string AsyncHostId = "DemoAsyncDialogHost";

        private string _lastResultText = "The dialog has not been shown yet.";

        public DialogHostViewModel()
        {
#pragma warning disable VSTHRD101 // demo command handlers: the async lambdas are fire-and-forget on purpose
            ShowConfirmDialogCommand = new DelegateCommand(async () => await ShowConfirmDialogAsync());
            ShowDestructiveDialogCommand = new DelegateCommand(async () => await ShowDestructiveDialogAsync());
#pragma warning restore VSTHRD101
        }

        public string LastResultText
        {
            get => _lastResultText;
            set => SetProperty(ref _lastResultText, value);
        }

        public DelegateCommand ShowConfirmDialogCommand { get; }
        public DelegateCommand ShowDestructiveDialogCommand { get; }

        private async Task ShowConfirmDialogAsync()
        {
            if (await DialogHost.IsDialogOpenAsync(AsyncHostId))
                return;

            var dialog = new DialogHostControl
            {
                Title = "Release publishing v1.29.0",
                Message = "Are you sure you want to publish the package to the corporate feed?",
                DialogLevelType = DialogLevelType.Info,
                AcceptButtonLabel = "Publish",
                CancelButtonLabel = "Cancel",
                ShowRejectButton = false
            };

            var result = await DialogHost.Show(dialog, AsyncHostId);
            LastResultText = result is null ? "The dialog was closed without a result." : $"The dialog returned {result}.";
        }

        private async Task ShowDestructiveDialogAsync()
        {
            if (await DialogHost.IsDialogOpenAsync(AsyncHostId))
                return;

            var dialog = new DialogHostControl
            {
                Title = "Deleting a repository branch",
                Message = "The feature/dialog-host branch and uncommitted changes will be deleted permanently.",
                AdditionalMessage = "git push origin --delete feature/dialog-host\nCommit: 8f4a92c (HEAD -> feature/dialog-host)",
                ShowCopyTextButton = true,
                DialogLevelType = DialogLevelType.Error,
                IsDestructive = true,
                AcceptButtonLabel = "Delete",
                CancelButtonLabel = "Cancel",
                ShowRejectButton = false
            };

            var result = await DialogHost.Show(dialog, AsyncHostId);
            LastResultText = result is null ? "The dialog was closed without a result." : $"The dialog returned {result}.";
        }
    }
}