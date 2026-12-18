using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class ProgressBarViewModel : BindableBase
    {
        private double _progressValue = 45;
        private string _transferMessage = "Copying update packages into the local cache...";
        private string _transferCounter = "45 of 100 MB";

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
                    TransferCounter = $"{clamped:0} of 100 MB";
                    TransferMessage = clamped >= 100
                        ? "Synchronization completed successfully."
                        : "Copying update packages into the local cache...";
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
            TransferMessage = "The operation was cancelled by the user.";
        }
    }
}