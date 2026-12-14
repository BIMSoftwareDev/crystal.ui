using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public sealed class ActionbarViewModel : BindableBase
    {
        private bool _isActionbarOpen = true;
        private bool _closeOnEscape = true;
        private bool _isAnimationEnabled = true;
        private bool _showCloseButton = true;
        private string _lastActionStatus = "Выберите элементы в списке или нажмите действие на панели";

        public bool IsActionbarOpen
        {
            get => _isActionbarOpen;
            set => SetProperty(ref _isActionbarOpen, value);
        }

        public bool CloseOnEscape
        {
            get => _closeOnEscape;
            set => SetProperty(ref _closeOnEscape, value);
        }

        public bool IsAnimationEnabled
        {
            get => _isAnimationEnabled;
            set => SetProperty(ref _isAnimationEnabled, value);
        }

        public bool ShowCloseButton
        {
            get => _showCloseButton;
            set => SetProperty(ref _showCloseButton, value);
        }

        public string LastActionStatus
        {
            get => _lastActionStatus;
            set => SetProperty(ref _lastActionStatus, value);
        }
    }
}