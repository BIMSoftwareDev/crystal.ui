using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace Crystal.UI.Demo.ViewModels
{
    public sealed class DemoTreeNode : BindableBase
    {
        private bool? _isChecked = false;
        private bool _isExpanded = true;

        public string Name { get; init; } = string.Empty;
        public string? Counter { get; init; }
        public ObservableCollection<DemoTreeNode> Children { get; } = [];

        public bool? IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }

        public bool IsExpanded
        {
            get => _isExpanded;
            set => SetProperty(ref _isExpanded, value);
        }
    }

    public class TreeViewViewModel : BindableBase
    {
        public TreeViewViewModel()
        {
            var readmeNode = new DemoTreeNode { Name = "README.md" };

            var srcNode = new DemoTreeNode
            {
                Name = "src",
                Counter = "3",
                Children =
                {
                    new DemoTreeNode
                    {
                        Name = "Controls",
                        Children =
                        {
                            new DemoTreeNode { Name = "Badge.cs" },
                            new DemoTreeNode { Name = "TreeViewAssist.cs" }
                        }
                    },
                    new DemoTreeNode
                    {
                        Name = "Themes",
                        Children =
                        {
                            new DemoTreeNode { Name = "Light.xaml" },
                            new DemoTreeNode { Name = "TreeView.xaml" }
                        }
                    }
                }
            };

            Nodes =
            [
                srcNode,
                new DemoTreeNode
                {
                    Name = "docs",
                    IsExpanded = false,
                    Children =
                    {
                        readmeNode,
                        new DemoTreeNode { Name = "CHANGELOG.md" }
                    }
                }
            ];

            SelectedNode = srcNode.Children[0].Children[1];

            SelectReadmeCommand = new DelegateCommand(() =>
            {
                Nodes[1].IsExpanded = true;
                SelectedNode = readmeNode;
            });

            ClearSelectionCommand = new DelegateCommand(() => SelectedNode = null);

            NodeCheckedCommand = new DelegateCommand<object?>(param =>
            {
                if (param is DemoTreeNode node)
                {
                    var state = node.IsChecked switch
                    {
                        true => "Checked",
                        false => "Unchecked",
                        null => "Indeterminate"
                    };

                    LastCheckedText = $"{node.Name}: {state}";
                }
            });
        }

        private DemoTreeNode? _selectedNode;
        private string _lastCheckedText = "Check a node in the tree...";

        public ObservableCollection<DemoTreeNode> Nodes { get; }

        public DemoTreeNode? SelectedNode
        {
            get => _selectedNode;
            set => SetProperty(ref _selectedNode, value);
        }

        public string LastCheckedText
        {
            get => _lastCheckedText;
            set => SetProperty(ref _lastCheckedText, value);
        }

        public DelegateCommand SelectReadmeCommand { get; }
        public DelegateCommand ClearSelectionCommand { get; }
        public DelegateCommand<object?> NodeCheckedCommand { get; }
    }
}