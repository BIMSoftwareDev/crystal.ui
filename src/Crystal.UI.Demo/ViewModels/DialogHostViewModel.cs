using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class DialogHostViewModel : BindableBase
    {
        public const string AsyncHostId = "DemoAsyncDialogHost";

        private string _lastResultText = "Диалог ещё не вызывался";

        public DialogHostViewModel()
        {
            ShowConfirmDialogCommand = new DelegateCommand(async () => await ShowConfirmDialogAsync());
            ShowDestructiveDialogCommand = new DelegateCommand(async () => await ShowDestructiveDialogAsync());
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
            if (DialogHost.IsDialogOpen(AsyncHostId))
                return;

            var dialog = new DialogHostControl
            {
                Title = "Публикация релиза v2.4",
                Message = "Вы уверены, что хотите опубликовать пакет в корпоративный фид?",
                DialogLevelType = DialogLevelType.Info,
                AcceptButtonLabel = "Опубликовать",
                CancelButtonLabel = "Отмена",
                ShowRejectButton = false
            };

            var result = await DialogHost.Show(dialog, AsyncHostId);
            LastResultText = $"Результат DialogHost.Show: {result ?? "Закрыто (null)"}";
        }

        private async Task ShowDestructiveDialogAsync()
        {
            if (DialogHost.IsDialogOpen(AsyncHostId))
                return;

            var dialog = new DialogHostControl
            {
                Title = "Удаление ветки репозитория",
                Message = "Ветка feature/dialog-host и незакоммиченные изменения будут удалены безвозвратно.",
                AdditionalMessage = "git push origin --delete feature/dialog-host\nCommit: 8f4a92c (HEAD -> feature/dialog-host)",
                ShowCopyTextButton = true,
                DialogLevelType = DialogLevelType.Error,
                IsDestructive = true,
                AcceptButtonLabel = "Удалить",
                CancelButtonLabel = "Отмена",
                ShowRejectButton = false
            };

            var result = await DialogHost.Show(dialog, AsyncHostId);
            LastResultText = $"Результат DialogHost.Show: {result ?? "Закрыто (null)"}";
        }
    }
}