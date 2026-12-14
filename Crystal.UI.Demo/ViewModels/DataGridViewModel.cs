// Проект: Crystal.UI.Demo (Demo)
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Prism.Commands;
using Prism.Mvvm;

namespace Crystal.UI.Demo.ViewModels
{
    public class EmployeeRowItem : BindableBase
    {
        private string _code = string.Empty;
        private string _fullName = string.Empty;
        private string _role = string.Empty;
        private string _department = string.Empty;
        private decimal _rate;
        private bool _isActive;
        private Uri? _gitHubUri;

        public string Code
        {
            get => _code;
            set => SetProperty(ref _code, value);
        }

        public string FullName
        {
            get => _fullName;
            set => SetProperty(ref _fullName, value);
        }

        public string Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }

        public string Department
        {
            get => _department;
            set => SetProperty(ref _department, value);
        }

        public decimal Rate
        {
            get => _rate;
            set => SetProperty(ref _rate, value);
        }

        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        public Uri? GitHubUri
        {
            get => _gitHubUri;
            set => SetProperty(ref _gitHubUri, value);
        }
    }

    public class DataGridViewModel : BindableBase
    {
        public DataGridViewModel()
        {
            Roles = new List<string>
            {
                "Principal Architect",
                "Senior WPF Developer",
                "UI/UX Designer",
                "QA Automation",
                "DevOps Engineer"
            };

            Employees = new ObservableCollection<EmployeeRowItem>();
            StateDemoItems = new ObservableCollection<EmployeeRowItem>();

            ResetData();

            AddRowCommand = new DelegateCommand(AddRow);
            ClearStateItemsCommand = new DelegateCommand(() => StateDemoItems.Clear());
            RestoreStateItemsCommand = new DelegateCommand(PopulateStateItems);
        }

        public IReadOnlyList<string> Roles { get; }

        public ObservableCollection<EmployeeRowItem> Employees { get; }

        public ObservableCollection<EmployeeRowItem> StateDemoItems { get; }

        public DelegateCommand AddRowCommand { get; }
        public DelegateCommand ClearStateItemsCommand { get; }
        public DelegateCommand RestoreStateItemsCommand { get; }

        private void ResetData()
        {
            Employees.Clear();
            Employees.Add(new EmployeeRowItem
            {
                Code = "EMP-101",
                FullName = "Андреев Александр",
                Role = "Principal Architect",
                Department = "Core UI",
                Rate = 320000m,
                IsActive = true,
                GitHubUri = new Uri("https://github.com/andreev")
            });
            Employees.Add(new EmployeeRowItem
            {
                Code = "EMP-102",
                FullName = "Соколова Елена",
                Role = "UI/UX Designer",
                Department = "Design System",
                Rate = 240000m,
                IsActive = true,
                GitHubUri = new Uri("https://github.com/sokolova")
            });
            Employees.Add(new EmployeeRowItem
            {
                Code = "EMP-103",
                FullName = "Морозов Дмитрий",
                Role = "Senior WPF Developer",
                Department = "Core UI",
                Rate = 285000m,
                IsActive = true,
                GitHubUri = new Uri("https://github.com/morozov")
            });
            Employees.Add(new EmployeeRowItem
            {
                Code = "EMP-104",
                FullName = "Волкова Мария",
                Role = "QA Automation",
                Department = "Quality",
                Rate = 195000m,
                IsActive = false,
                GitHubUri = new Uri("https://github.com/volkova")
            });
            Employees.Add(new EmployeeRowItem
            {
                Code = "EMP-105",
                FullName = "Лебедев Артём",
                Role = "DevOps Engineer",
                Department = "Infrastructure",
                Rate = 260000m,
                IsActive = true,
                GitHubUri = new Uri("https://github.com/lebedev")
            });

            PopulateStateItems();
        }

        private void PopulateStateItems()
        {
            StateDemoItems.Clear();
            foreach (var item in Employees)
            {
                StateDemoItems.Add(item);
            }
        }

        private void AddRow()
        {
            int nextNumber = Employees.Count + 101;
            Employees.Add(new EmployeeRowItem
            {
                Code = $"EMP-{nextNumber}",
                FullName = $"Новый сотрудник {Employees.Count + 1}",
                Role = "Senior WPF Developer",
                Department = "Core UI",
                Rate = 250000m,
                IsActive = true,
                GitHubUri = new Uri("https://github.com/crystal-ui")
            });
        }
    }
}