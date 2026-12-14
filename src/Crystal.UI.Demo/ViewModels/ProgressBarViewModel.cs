using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class ProgressBarViewModel : BindableBase
    {
        private double _progressValue = 45;
        private string _transferMessage = "Копирование пакетов обновления в локальный кэш...";
        private string _transferCounter = "45 из 100 МБ";

        public ProgressBarViewModel()
        {
            StepBackwardCommand = new DelegateCommand(() => SetProgress(ProgressValue - 15));
            StepForwardCommand = new DelegateCommand(() => SetProgress(ProgressValue + 15));
            CompleteCommand = new DelegateCommand(() => SetProgress(100));
            ResetCommand = new DelegateCommand(() => SetProgress(0));
            CancelTransferCommand = new DelegateCommand(OnCancelTransfer);
        }

        public double ProgressValue
        {
            get => _progressValue;
            set
            {
                var clamped = Math.Clamp(value, 0, 100);
                if (SetProperty(ref _progressValue, clamped))
                {
                    TransferCounter = $"{clamped:0} из 100 МБ";
                    TransferMessage = clamped >= 100
                        ? "Синхронизация успешно завершена."
                        : "Копирование пакетов обновления в локальный кэш...";
                }
            }
        }

        public string TransferMessage
        {
            get => _transferMessage;
            set => SetProperty(ref _transferMessage, value);
        }

        public string TransferCounter
        {
            get => _transferCounter;
            set => SetProperty(ref _transferCounter, value);
        }

        public DelegateCommand StepBackwardCommand { get; }
        public DelegateCommand StepForwardCommand { get; }
        public DelegateCommand CompleteCommand { get; }
        public DelegateCommand ResetCommand { get; }
        public DelegateCommand CancelTransferCommand { get; }

        private void SetProgress(double target) => ProgressValue = target;

        private void OnCancelTransfer()
        {
            ProgressValue = 0;
            TransferMessage = "Операция отменена пользователем.";
        }
    }
}