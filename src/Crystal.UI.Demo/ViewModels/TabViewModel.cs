using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace Crystal.UI.Demo.ViewModels
{
    public sealed class ClosableTabItemModel : BindableBase
    {
        public string Title { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;
        public string? Counter { get; init; }
    }

    public class TabViewModel : BindableBase
    {
        private int _nextTabNumber = 4;
        private ClosableTabItemModel? _selectedTab;

        public TabViewModel()
        {
            Tabs =
            [
                new ClosableTabItemModel
                {
                    Title = "Обзор проекта", Content = "Сводная аналитика и ключевые метрики по текущему проекту.",
                    Counter = "3"
                },
                new ClosableTabItemModel
                {
                    Title = "Документация", Content = "Технические регламенты, спецификации и архитектурные решения."
                },
                new ClosableTabItemModel { Title = "Задачи", Content = "Список активных задач в текущем спринте.", Counter = "12" }
            ];

            SelectedTab = Tabs[0];

            AddTabCommand = new DelegateCommand(OnAddTab);
            CloseTabCommand = new DelegateCommand<ClosableTabItemModel?>(OnCloseTab);
            ResetTabsCommand = new DelegateCommand(OnResetTabs);
        }

        public ObservableCollection<ClosableTabItemModel> Tabs { get; }

        public ClosableTabItemModel? SelectedTab
        {
            get => _selectedTab;
            set => SetProperty(ref _selectedTab, value);
        }

        public DelegateCommand AddTabCommand { get; }
        public DelegateCommand<ClosableTabItemModel?> CloseTabCommand { get; }
        public DelegateCommand ResetTabsCommand { get; }

        private void OnAddTab()
        {
            var number = _nextTabNumber++;
            var newTab = new ClosableTabItemModel
            {
                Title = $"Вкладка {number}",
                Content = $"Содержимое динамически созданной вкладки №{number}."
            };

            Tabs.Add(newTab);
            SelectedTab = newTab;
        }

        private void OnCloseTab(ClosableTabItemModel? tab)
        {
            if (tab is null || !Tabs.Contains(tab))
                return;

            var index = Tabs.IndexOf(tab);
            Tabs.Remove(tab);

            if (SelectedTab == tab && Tabs.Count > 0)
            {
                SelectedTab = Tabs[Math.Clamp(index, 0, Tabs.Count - 1)];
            }
        }

        private void OnResetTabs()
        {
            Tabs.Clear();

            _nextTabNumber = 4;

            Tabs.Add(new ClosableTabItemModel { Title = "Обзор проекта", Content = "Сводная аналитика и ключевые метрики по текущему проекту.", Counter = "3" });
            Tabs.Add(new ClosableTabItemModel { Title = "Документация", Content = "Технические регламенты, спецификации и архитектурные решения." });
            Tabs.Add(new ClosableTabItemModel { Title = "Задачи", Content = "Список активных задач в текущем спринте.", Counter = "12" });

            SelectedTab = Tabs[0];
        }
    }
}