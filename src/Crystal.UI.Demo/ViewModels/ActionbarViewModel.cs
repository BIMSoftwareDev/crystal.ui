using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace Crystal.UI.Demo.ViewModels
{
    public sealed class ActionbarItemViewModel : BindableBase
    {
        private bool _isSelected;

        public string Code { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Section { get; init; } = string.Empty;
        public string Author { get; init; } = string.Empty;
        public string Size { get; init; } = string.Empty;

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }

    public sealed class ActionbarViewModel : BindableBase
    {
        public ActionbarViewModel()
        {
            Items =
            [
                new ActionbarItemViewModel
                {
                    Code = "КР-01.24", Title = "Схема расположения фундаментных плит", Section = "КЖ",
                    Author = "Смирнов А.В.", Size = "4.2 МБ"
                },
                new ActionbarItemViewModel
                {
                    Code = "АР-03.11", Title = "Поэтажные планы типового этажа (корп. 2)", Section = "АР",
                    Author = "Козлова Е.С.", Size = "12.8 МБ"
                },
                new ActionbarItemViewModel
                {
                    Code = "ОВ-02.05", Title = "Аксонометрическая схема вентиляции паркинга", Section = "ОВиК",
                    Author = "Морозов Д.И.", Size = "3.1 МБ"
                },
                new ActionbarItemViewModel
                {
                    Code = "ЭОМ-04.02", Title = "Однолинейная схема главного распределительного щита", Section = "ЭОМ",
                    Author = "Волков П.Н.", Size = "1.9 МБ"
                },
                new ActionbarItemViewModel
                {
                    Code = "ВК-01.08", Title = "Спецификация оборудования насосной станции", Section = "ВК",
                    Author = "Соколова М.А.", Size = "850 КБ"
                },
                new ActionbarItemViewModel
                {
                    Code = "ПОС-01.01", Title = "Календарный план производства работ и стройгенплан", Section = "ПОС",
                    Author = "Лебедев И.К.", Size = "6.4 МБ"
                }
            ];

            foreach (var item in Items)
            {
                item.PropertyChanged += OnItemPropertyChanged;
            }

            ClearSelectionCommand = new DelegateCommand(ClearSelection);
            ExecuteActionCommand = new DelegateCommand<string?>(OnExecuteAction);

            Items[0].IsSelected = true;
            Items[1].IsSelected = true;
        }

        private bool _isActionbarOpen = true;
        private bool _closeOnEscape = true;
        private bool _isAnimationEnabled = true;
        private bool _showCloseButton = true;
        private string _lastActionStatus = "Выберите элементы в списке или нажмите действие на панели";
        private bool _isListActionbarOpen;
        private int _selectedItemsCount;
        private bool _suppressSelectionSync;

        public ObservableCollection<ActionbarItemViewModel> Items { get; }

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

        public int SelectedItemsCount
        {
            get => _selectedItemsCount;
            private set => SetProperty(ref _selectedItemsCount, value);
        }

        public bool IsListActionbarOpen
        {
            get => _isListActionbarOpen;
            set
            {
                if (SetProperty(ref _isListActionbarOpen, value) && !value && !_suppressSelectionSync && SelectedItemsCount > 0)
                {
                    ClearSelection();
                }
            }
        }

        public bool? SelectAllState
        {
            get
            {
                if (Items.Count == 0 || SelectedItemsCount == 0)
                    return false;

                if (SelectedItemsCount == Items.Count)
                    return true;

                return null;
            }
            set
            {
                var targetState = value == true;
                SetAllItemsSelection(targetState);
            }
        }

        public ICommand ClearSelectionCommand { get; }
        public ICommand ExecuteActionCommand { get; }

        public void ClearSelection() => SetAllItemsSelection(false);

        private void SetAllItemsSelection(bool isSelected)
        {
            _suppressSelectionSync = true;
            try
            {
                foreach (var item in Items)
                {
                    item.IsSelected = isSelected;
                }
            }
            finally
            {
                _suppressSelectionSync = false;
            }

            RecalculateSelection();
        }

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ActionbarItemViewModel.IsSelected) && !_suppressSelectionSync)
            {
                RecalculateSelection();
            }
        }

        private void RecalculateSelection()
        {
            var count = Items.Count(x => x.IsSelected);

            _suppressSelectionSync = true;
            try
            {
                SelectedItemsCount = count;
                IsListActionbarOpen = count > 0;
                RaisePropertyChanged(nameof(SelectAllState));
            }
            finally
            {
                _suppressSelectionSync = false;
            }
        }

        private void OnExecuteAction(string? actionName)
        {
            if (string.IsNullOrWhiteSpace(actionName))
                return;

            LastActionStatus = SelectedItemsCount > 0
                ? $"Выполнено действие «{actionName}» для выбранных элементов ({SelectedItemsCount} шт.)"
                : $"Выполнено действие «{actionName}»";
        }
    }
}