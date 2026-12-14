using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class BannerViewModel : BindableBase
    {
        private bool _isInfoOpen = true;
        private bool _isWarningOpen = true;
        private bool _isErrorOpen = true;
        private string _statusMessage = "Все баннеры открыты.";

        public BannerViewModel()
        {
            ResetBannersCommand = new DelegateCommand(ResetBanners);
            BannerClosedCommand = new DelegateCommand<string?>(OnBannerClosed);
        }

        public bool IsInfoOpen
        {
            get => _isInfoOpen;
            set => SetProperty(ref _isInfoOpen, value);
        }

        public bool IsWarningOpen
        {
            get => _isWarningOpen;
            set => SetProperty(ref _isWarningOpen, value);
        }

        public bool IsErrorOpen
        {
            get => _isErrorOpen;
            set => SetProperty(ref _isErrorOpen, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public DelegateCommand ResetBannersCommand { get; }
        public DelegateCommand<string?> BannerClosedCommand { get; }

        private void ResetBanners()
        {
            IsInfoOpen = true;
            IsWarningOpen = true;
            IsErrorOpen = true;
            StatusMessage = "Все баннеры восстановлены.";
        }

        private void OnBannerClosed(string? bannerName)
        {
            StatusMessage = $"Закрыт баннер: {bannerName}";
        }
    }
}