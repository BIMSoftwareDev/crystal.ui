using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class BadgeViewModel : BindableBase
    {
        private int _notificationCount = 5;

        public BadgeViewModel()
        {
            IncrementCommand = new DelegateCommand(() => NotificationCount++);
            DecrementCommand = new DelegateCommand(() =>
            {
                if (NotificationCount > 0)
                    NotificationCount--;
            });
            SetOverflowCommand = new DelegateCommand(() => NotificationCount = 128);
            ResetCommand = new DelegateCommand(() => NotificationCount = 0);
        }

        public int NotificationCount
        {
            get => _notificationCount;
            set => SetProperty(ref _notificationCount, value);
        }

        public DelegateCommand IncrementCommand { get; }
        public DelegateCommand DecrementCommand { get; }
        public DelegateCommand SetOverflowCommand { get; }
        public DelegateCommand ResetCommand { get; }
    }
}