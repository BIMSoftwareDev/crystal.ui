using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;
using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Demo.ViewModels
{
    public class WindowViewModel : BindableBase
    {
        public WindowViewModel()
        {
            // 1. CrystalWindows (CrystalDialog / CrystalErrorDialog)
            ShowSimpleDialogCommand = new DelegateCommand(ExecuteShowSimpleDialog);
            ShowThreeButtonsDialogCommand = new DelegateCommand(ExecuteShowThreeButtonsDialog);
            ShowDestructiveDialogCommand = new DelegateCommand(ExecuteShowDestructiveDialog);
            ShowErrorDialogCommand = new DelegateCommand(ExecuteShowErrorDialog);

            // 2. DialogHost (Async API в окне)
            ShowWindowDialogHostCommand = new DelegateCommand(async () => await ExecuteShowWindowDialogHostAsync());

            // 3. CrystalWindow Built-in Banner
            ShowInfoBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Info, BannerVariant.Subtle));
            ShowWarningBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Warning, BannerVariant.Subtle));
            ShowErrorFilledBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Error, BannerVariant.Filled));
            ShowSuccessBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Success, BannerVariant.Subtle));
            CloseWindowBannerCommand = new DelegateCommand(ExecuteCloseBanner);

            // 4. CrystalWindow Built-in Snackbar & Modal Scope
            ShowSnackbarCommand = new DelegateCommand(ExecuteShowSnackbar);
            ClearSnackbarsCommand = new DelegateCommand(ExecuteClearSnackbars);
            PreviewModalDimmingCommand = new DelegateCommand(async () => await ExecutePreviewModalDimmingAsync());
        }

        private string _lastResultText = "Ожидание действия...";

        public string LastResultText
        {
            get => _lastResultText;
            set => SetProperty(ref _lastResultText, value);
        }

        public DelegateCommand ShowSimpleDialogCommand { get; }
        public DelegateCommand ShowThreeButtonsDialogCommand { get; }
        public DelegateCommand ShowDestructiveDialogCommand { get; }
        public DelegateCommand ShowErrorDialogCommand { get; }

        public DelegateCommand ShowWindowDialogHostCommand { get; }

        public DelegateCommand ShowInfoBannerCommand { get; }
        public DelegateCommand ShowWarningBannerCommand { get; }
        public DelegateCommand ShowErrorFilledBannerCommand { get; }
        public DelegateCommand ShowSuccessBannerCommand { get; }
        public DelegateCommand CloseWindowBannerCommand { get; }

        public DelegateCommand ShowSnackbarCommand { get; }
        public DelegateCommand ClearSnackbarsCommand { get; }
        public DelegateCommand PreviewModalDimmingCommand { get; }

        private static CrystalWindow? GetActiveCrystalWindow()
        {
            if (Application.Current is null)
                return null;

            return Application.Current.Windows.OfType<CrystalWindow>().FirstOrDefault(w => w.IsActive)
                ?? Application.Current.MainWindow as CrystalWindow
                ?? Application.Current.Windows.OfType<CrystalWindow>().FirstOrDefault();
        }

        private void ExecuteShowSimpleDialog()
        {
            var result = CrystalWindows.ShowCrystalDialog(
                title: "Обновление конфигурации",
                message: "Применить новые параметры отображения ко всем открытым рабочим областям?",
                options: opts =>
                {
                    opts.IconKind = PackIconKind.Info;
                    opts.AcceptButtonLabel = "Применить";
                    opts.CancelButtonLabel = "Отмена";
                    opts.ShowCancelButton = true;
                });

            LastResultText = $"ShowCrystalDialog -> DialogResult: {result?.ToString() ?? "null"}";
        }

        private void ExecuteShowThreeButtonsDialog()
        {
            var result = CrystalWindows.ShowCrystalDialogResult(
                title: "Несохранённые изменения",
                message: "В документе есть несохранённые правки. Сохранить их перед закрытием вкладки?",
                options: opts =>
                {
                    opts.IconKind = PackIconKind.TriangleAlert;
                    opts.ShowAcceptButton = true;
                    opts.AcceptButtonLabel = "Сохранить";
                    opts.ShowRejectButton = true;
                    opts.RejectButtonLabel = "Не сохранять";
                    opts.ShowCancelButton = true;
                    opts.CancelButtonLabel = "Отмена";
                });

            LastResultText = $"ShowCrystalDialogResult -> Result: {result}";
        }

        private void ExecuteShowDestructiveDialog()
        {
            var result = CrystalWindows.ShowCrystalDialog(
                title: "Удаление проекта",
                message: "Вы уверены, что хотите безвозвратно удалить выбранный проект и все связанные артефакты?",
                options: opts =>
                {
                    opts.IconKind = PackIconKind.Trash;
                    opts.AcceptButtonType = AcceptButtonType.Destructive;
                    opts.AcceptButtonLabel = "Удалить";
                    opts.CancelButtonLabel = "Отмена";
                    opts.ShowCancelButton = true;
                });

            LastResultText = $"Destructive Dialog -> DialogResult: {result?.ToString() ?? "null"}";
        }

        private void ExecuteShowErrorDialog()
        {
            try
            {
                throw new InvalidOperationException(
                    "Не удалось установить соединение с сервером лицензий (Timeout 30000ms).",
                    new TimeoutException("Socket read operation timed out on endpoint 10.24.0.15:8443."));
            }
            catch (Exception ex)
            {
                var result = CrystalWindows.ShowCrystalErrorDialog(
                    title: "Ошибка синхронизации данных",
                    exception: ex);

                LastResultText = $"ShowCrystalErrorDialog -> закрыто ({result?.ToString() ?? "null"})";
            }
        }

        private async Task ExecuteShowWindowDialogHostAsync()
        {
            var window = GetActiveCrystalWindow();
            var identifier = window?.DialogIdentifier;

            var cardContent = new StackPanel { Width = 340, Margin = new Thickness(16) };
            cardContent.Children.Add(new TextBlock
            {
                Text = "Быстрое действие",
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 8)
            });
            cardContent.Children.Add(new TextBlock
            {
                Text = "Этот диалог открыт поверх текущего CrystalWindow через встроенный PART_DialogHost без создания отдельного HWND окна.",
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.75,
                Margin = new Thickness(0, 0, 0, 20)
            });

            var buttonsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var cancelBtn = new Button
            {
                Content = "Отмена",
                Command = DialogHost.CloseDialogCommand,
                CommandParameter = "Canceled",
                Margin = new Thickness(0, 0, 8, 0)
            };
            if (Application.Current?.TryFindResource("Crystal.Button.Outline") is Style outlineStyle)
                cancelBtn.Style = outlineStyle;

            var confirmBtn = new Button
            {
                Content = "Подтвердить",
                Command = DialogHost.CloseDialogCommand,
                CommandParameter = "Confirmed"
            };
            if (Application.Current?.TryFindResource("Crystal.Button.Primary") is Style primaryStyle)
                confirmBtn.Style = primaryStyle;

            buttonsPanel.Children.Add(cancelBtn);
            buttonsPanel.Children.Add(confirmBtn);
            cardContent.Children.Add(buttonsPanel);

            var dialogResult = await DialogHost.Show(cardContent, identifier);
            LastResultText = $"DialogHost.Show -> параметр закрытия: {dialogResult ?? "null"}";
        }

        private void ExecuteShowBanner(BannerColor color, BannerVariant variant)
        {
            var window = GetActiveCrystalWindow();
            if (window is null)
            {
                LastResultText = "Активное окно не является CrystalWindow.";
                return;
            }

            window.ShowBanner(opts =>
            {
                opts.Header = $"Системное уведомление ({color} / {variant})";
                opts.Content = "Демонстрация встроенного PART_Banner в шаблоне CrystalWindow.";
                opts.Color = color;
                opts.Variant = variant;
                opts.ShowIcon = true;
                opts.IsClosable = true;
                opts.OnClosed = () => LastResultText = "Баннер окна закрыт пользователем.";
            });

            LastResultText = $"Открыт баннер окна: {color} ({variant})";
        }

        private void ExecuteCloseBanner()
        {
            var window = GetActiveCrystalWindow();
            window?.CloseBanner();
            LastResultText = "Вызван CrystalWindow.CloseBanner()";
        }

        private void ExecuteShowSnackbar()
        {
            var window = GetActiveCrystalWindow();
            if (window is null)
            {
                LastResultText = "Активное окно не является CrystalWindow.";
                return;
            }

            window.ShowSnackbar($"Уведомление в очереди ({DateTime.Now:HH:mm:ss})");
            LastResultText = "Добавлено сообщение в CrystalWindow.SnackbarQueue";
        }

        private void ExecuteClearSnackbars()
        {
            var window = GetActiveCrystalWindow();
            window?.CloseAllSnackbars();
            LastResultText = "Очередь Snackbar очищена (CloseAllSnackbars)";
        }

        private async Task ExecutePreviewModalDimmingAsync()
        {
            var window = GetActiveCrystalWindow();
            if (window is null)
                return;

            LastResultText = "Активирован EnterModal() на 1.5 сек (IsModalActive = True)...";
            using (window.EnterModal())
            {
                await Task.Delay(1500);
            }
            LastResultText = "Модальный скоуп завершён (IsModalActive = False).";
        }
    }
}