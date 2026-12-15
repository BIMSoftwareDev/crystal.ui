using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class SnackbarViewModel : BindableBase
    {
        private SnackbarAppearance _selectedAppearance = SnackbarAppearance.Surface;
        private SnackbarPlacement _selectedPlacement = SnackbarPlacement.BottomRight;
        private bool _fadeBackground;
        private string _lastActionStatus = "Нажмите на любую кнопку, чтобы отправить уведомление в очередь.";

        public SnackbarViewModel()
        {
            MessageQueue = new SnackbarMessageQueue(TimeSpan.FromSeconds(3.5));

            ShowKindCommand = new DelegateCommand<SnackbarKind?>(OnShowKind);
            ShowWithTitleAndActionCommand = new DelegateCommand(OnShowWithTitleAndAction);
            ShowPlacementCommand = new DelegateCommand<SnackbarPlacement?>(OnShowPlacement);
            ClearQueueCommand = new DelegateCommand(() => MessageQueue.Clear());
        }

        public SnackbarMessageQueue MessageQueue { get; }

        public SnackbarAppearance SelectedAppearance
        {
            get => _selectedAppearance;
            set => SetProperty(ref _selectedAppearance, value);
        }

        public SnackbarPlacement SelectedPlacement
        {
            get => _selectedPlacement;
            set => SetProperty(ref _selectedPlacement, value);
        }

        public bool FadeBackground
        {
            get => _fadeBackground;
            set => SetProperty(ref _fadeBackground, value);
        }

        public string LastActionStatus
        {
            get => _lastActionStatus;
            set => SetProperty(ref _lastActionStatus, value);
        }

        public DelegateCommand<SnackbarKind?> ShowKindCommand { get; }
        public DelegateCommand ShowWithTitleAndActionCommand { get; }
        public DelegateCommand<SnackbarPlacement?> ShowPlacementCommand { get; }
        public DelegateCommand ClearQueueCommand { get; }

        private void OnShowKind(SnackbarKind? kindArg)
        {
            var kind = kindArg ?? SnackbarKind.Default;

            var content = kind switch
            {
                SnackbarKind.Info => "Доступно обновление библиотеки Crystal.UI до версии 2.4.",
                SnackbarKind.Success => "Изменения проекта успешно сохранены.",
                SnackbarKind.Warning => "Срок действия токена сессии истекает через 5 минут.",
                SnackbarKind.Error => "Не удалось подключиться к удалённому серверу сборки.",
                SnackbarKind.Loading => "Выполняется синхронизация ресурсов и компиляция тем...",
                SnackbarKind.Persistent => "Уведомление остаётся на экране до закрытия пользователем.",
                _ => "Настройки интерфейса применены."
            };

            MessageQueue.Enqueue(content, kind, options =>
            {
                options.Appearance = SelectedAppearance;
                options.Placement = SelectedPlacement;
                options.FadeBackground = FadeBackground;
                options.AlwaysShow = true;

                if (kind == SnackbarKind.Loading)
                {
                    options.IsClosable = true;
                }
            });
        }

        private void OnShowWithTitleAndAction()
        {
            MessageQueue.Enqueue(
                "Файл «Architecture_Spec.pdf» перемещён в корзину.",
                SnackbarKind.Info,
                options =>
                {
                    options.Title = "Элемент удалён";
                    options.Appearance = SelectedAppearance;
                    options.Placement = SelectedPlacement;
                    options.FadeBackground = FadeBackground;
                    options.IsClosable = true;
                    options.AlwaysShow = true;
                    options.WithAction("Отменить", () =>
                    {
                        LastActionStatus = $"Действие «Отменить» выполнено в {DateTime.Now:HH:mm:ss}";
                    });
                });
        }

        private void OnShowPlacement(SnackbarPlacement? placementArg)
        {
            var placement = placementArg ?? SnackbarPlacement.BottomCenter;
            SelectedPlacement = placement;

            MessageQueue.Enqueue(
                $"Позиция отображения: {placement}",
                SnackbarKind.Info,
                options =>
                {
                    options.Title = "Позиционирование (Placement)";
                    options.Placement = placement;
                    options.Appearance = SelectedAppearance;
                    options.FadeBackground = FadeBackground;
                    options.IsClosable = true;
                    options.AlwaysShow = true;
                });
        }
    }
}