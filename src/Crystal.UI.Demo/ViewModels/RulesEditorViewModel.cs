using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace Crystal.UI.Demo.ViewModels
{
    /// <summary>Clash rule: enable switch, severity, description.</summary>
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

    /// <summary>Validation rules editor composite.</summary>
    public class RulesEditorViewModel : BindableBase
    {
        private int _nextRuleNumber = 1;

        public RulesEditorViewModel()
        {
            Rules =
            [
                new ClashRuleItem
                {
                    Name = "Intersection of pipes with load-bearing structures",
                    Description = "Pipes and ducts must not pass through walls and slabs without sleeves.",
                    Severity = "Critical",
                    SeverityColor = TagColor.Destructive
                },
                new ClashRuleItem
                {
                    Name = "Clearance between equipment and walls",
                    Description = "The minimum clearance is 100 mm for maintenance.",
                    Severity = "Needs review",
                    SeverityColor = TagColor.Warning
                },
                new ClashRuleItem
                {
                    Name = "Intersection of cable trays with partitions",
                    Description = "Check intersections of cable trays with non-metallic partitions.",
                    Severity = "Needs review",
                    SeverityColor = TagColor.Warning,
                    IsEnabled = false
                },
                new ClashRuleItem
                {
                    Name = "Soft collision of windows with shop fronts",
                    Description = "An informational check for duplicated families.",
                    Severity = "Needs review",
                    SeverityColor = TagColor.Warning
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
                Name = $"New rule #{_nextRuleNumber++}",
                Description = "Configure the element sets and the tolerance in the rule properties.",
                Severity = "Needs review",
                SeverityColor = TagColor.Warning
            });
        }

        private void RemoveRule(ClashRuleItem? rule)
        {
            if (rule is not null)
                Rules.Remove(rule);
        }
    }
}
