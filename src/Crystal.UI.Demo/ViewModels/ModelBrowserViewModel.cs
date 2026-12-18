using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace Crystal.UI.Demo.ViewModels
{
    /// <summary>
    /// Композит «Браузер модели»: дерево категорий Revit-модели с каскадными чекбоксами
    /// и счётчиками, строка поиска и сводка по отмеченным категориям.
    /// </summary>
    public class ModelBrowserViewModel : BindableBase
    {
        private DemoTreeNode? _selectedNode;
        private string _searchText = string.Empty;
        private string _checkedSummary = "Отметьте категории для проверки";

        public ModelBrowserViewModel()
        {
            var architecture = new DemoTreeNode
            {
                Name = "Архитектура",
                Counter = "412",
                IsChecked = true,
                Children =
                {
                    new DemoTreeNode { Name = "Стены", Counter = "184", IsChecked = true },
                    new DemoTreeNode { Name = "Перекрытия", Counter = "96" },
                    new DemoTreeNode { Name = "Окна", Counter = "58" },
                    new DemoTreeNode { Name = "Двери", Counter = "74" }
                }
            };

            var structure = new DemoTreeNode
            {
                Name = "Конструкции",
                Counter = "268",
                Children =
                {
                    new DemoTreeNode { Name = "Колонны", Counter = "112" },
                    new DemoTreeNode { Name = "Балки", Counter = "132" },
                    new DemoTreeNode { Name = "Фундамент", Counter = "24" }
                }
            };

            var mep = new DemoTreeNode
            {
                Name = "Инженерные системы",
                Counter = "736",
                Children =
                {
                    new DemoTreeNode { Name = "Трубы", Counter = "402" },
                    new DemoTreeNode { Name = "Воздуховоды", Counter = "218" },
                    new DemoTreeNode { Name = "Кабельные лотки", Counter = "116" }
                }
            };

            Nodes = [architecture, structure, mep];
            SelectedNode = architecture.Children[0];

            NodeCheckedCommand = new DelegateCommand<object?>(OnNodeChecked);
            ClearSelectionCommand = new DelegateCommand(() =>
            {
                SelectedNode = null;
                CheckedSummary = "Отметьте категории для проверки";
            });
        }

        public ObservableCollection<DemoTreeNode> Nodes { get; }

        public DemoTreeNode? SelectedNode
        {
            get => _selectedNode;
            set => SetProperty(ref _selectedNode, value);
        }

        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public string CheckedSummary
        {
            get => _checkedSummary;
            set => SetProperty(ref _checkedSummary, value);
        }

        public DelegateCommand<object?> NodeCheckedCommand { get; }
        public DelegateCommand ClearSelectionCommand { get; }

        private void OnNodeChecked(object? parameter)
        {
            if (parameter is not DemoTreeNode node)
                return;

            var state = node.IsChecked switch
            {
                true => "включена",
                false => "выключена",
                null => "частично"
            };

            CheckedSummary = node.Counter is null
                ? $"«{node.Name}» {state}"
                : $"«{node.Name}» {state} · элементов: {node.Counter}";
        }
    }
}
