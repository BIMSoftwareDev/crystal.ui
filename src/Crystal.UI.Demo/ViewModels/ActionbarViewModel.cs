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
                    Code = "ST-01.24", Title = "Foundation slab layout plan", Section = "ST",
                    Author = "A.V. Smirnov", Size = "4.2 MB"
                },
                new ActionbarItemViewModel
                {
                    Code = "AR-03.11", Title = "Floor plans of the typical floor (block 2)", Section = "AR",
                    Author = "E.S. Kozlova", Size = "12.8 MB"
                },
                new ActionbarItemViewModel
                {
                    Code = "HVAC-02.05", Title = "Axonometric diagram of the parking ventilation", Section = "HVAC",
                    Author = "D.I. Morozov", Size = "3.1 MB"
                },
                new ActionbarItemViewModel
                {
                    Code = "ELE-04.02", Title = "Single-line diagram of the main distribution board", Section = "ELE",
                    Author = "P.N. Volkov", Size = "1.9 MB"
                },
                new ActionbarItemViewModel
                {
                    Code = "PLB-01.08", Title = "Equipment specification of the pump station", Section = "PLB",
                    Author = "M.A. Sokolova", Size = "850 KB"
                },
                new ActionbarItemViewModel
                {
                    Code = "POS-01.01", Title = "Work schedule and site plan", Section = "CDP",
                    Author = "I.K. Lebedev", Size = "6.4 MB"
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
        private string _lastActionStatus = "Select items in the list or click an action on the panel.";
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
                ? $"Action {actionName} completed for the selected items ({SelectedItemsCount})"
                : $"Action {actionName} completed";

            // Round-20 F20-UXW-03: Approve and Delete also clear the selection, like
            // closing the panel does, so the batch panel does not linger after acting.
            if (actionName is "Approve" or "Delete")
            {
                ClearSelection();
            }
        }
    }
}