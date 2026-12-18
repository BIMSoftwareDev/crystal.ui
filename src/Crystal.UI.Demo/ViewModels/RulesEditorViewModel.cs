using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace Crystal.UI.Demo.ViewModels
{
    /// <summary>Правило проверки коллизий: включение, серьёзность, описание.</summary>
    public sealed class ClashRuleItem : BindableBase
    {
        private bool _isEnabled = true;

        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Severity { get; init; } = string.Empty;
        public TagColor SeverityColor { get; init; } = TagColor.Neutral;

        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        }
    }

    /// <summary>Композит «Редактор правил проверки».</summary>
    public class RulesEditorViewModel : BindableBase
    {
        private int _nextRuleNumber = 1;

        public RulesEditorViewModel()
        {
            Rules =
            [
                new ClashRuleItem
                {
                    Name = "Пересечение труб с несущими конструкциями",
                    Description = "Трубы и воздуховоды не должны проходить сквозь стены и перекрытия без гильз.",
                    Severity = "Критично",
                    SeverityColor = TagColor.Destructive
                },
                new ClashRuleItem
                {
                    Name = "Зазор между оборудованием и стенами",
                    Description = "Минимальный зазор — 100 мм для обслуживания.",
                    Severity = "Внимание",
                    SeverityColor = TagColor.Warning
                },
                new ClashRuleItem
                {
                    Name = "Пересечение кабельных лотков с перегородками",
                    Description = "Проверять пересечения лотков с неметаллическими перегородками.",
                    Severity = "Внимание",
                    SeverityColor = TagColor.Warning,
                    IsEnabled = false
                },
                new ClashRuleItem
                {
                    Name = "Мягкая коллизия окон с витринами",
                    Description = "Информационная проверка на дублирование семейств.",
                    Severity = "Инфо",
                    SeverityColor = TagColor.Primary
                }
            ];

            AddRuleCommand = new DelegateCommand(AddRule);
            RemoveRuleCommand = new DelegateCommand<ClashRuleItem?>(RemoveRule);
        }

        public ObservableCollection<ClashRuleItem> Rules { get; }

        public DelegateCommand AddRuleCommand { get; }
        public DelegateCommand<ClashRuleItem?> RemoveRuleCommand { get; }

        private void AddRule()
        {
            Rules.Add(new ClashRuleItem
            {
                Name = $"Новое правило #{_nextRuleNumber++}",
                Description = "Настройте наборы элементов и допуск в свойствах правила.",
                Severity = "Инфо",
                SeverityColor = TagColor.Neutral
            });
        }

        private void RemoveRule(ClashRuleItem? rule)
        {
            if (rule is not null)
                Rules.Remove(rule);
        }
    }
}
