using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Crystal.UI.Demo.ViewModels
{
    /// <summary>
    /// Model browser composite: Revit model category tree with cascading checkboxes
    /// and counters, a search box and a summary of the checked categories.
    /// </summary>
    public class ModelBrowserViewModel : BindableBase
    {
        private DemoTreeNode? _selectedNode;
        private string _searchText = string.Empty;
        private string _checkedSummary = "Check the categories to validate";

        public ModelBrowserViewModel()
        {
            var architecture = new DemoTreeNode
            {
                Name = "Architecture",
                Counter = "412",
                IsChecked = true,
                Children =
                {
                    new DemoTreeNode { Name = "Walls", Counter = "184", IsChecked = true },
                    new DemoTreeNode { Name = "Slabs", Counter = "96" },
                    new DemoTreeNode { Name = "Windows", Counter = "58" },
                    new DemoTreeNode { Name = "Doors", Counter = "74" }
                }
            };

            var structure = new DemoTreeNode
            {
                Name = "Structures",
                Counter = "268",
                Children =
                {
                    new DemoTreeNode { Name = "Columns", Counter = "112" },
                    new DemoTreeNode { Name = "Beams", Counter = "132" },
                    new DemoTreeNode { Name = "Foundation", Counter = "24" }
                }
            };

            var mep = new DemoTreeNode
            {
                Name = "MEP systems",
                Counter = "736",
                Children =
                {
                    new DemoTreeNode { Name = "Pipes", Counter = "402" },
                    new DemoTreeNode { Name = "Ducts", Counter = "218" },
                    new DemoTreeNode { Name = "Cable trays", Counter = "116" }
                }
            };

            Nodes = [architecture, structure, mep];
            SelectedNode = architecture.Children[0];

            NodeCheckedCommand = new DelegateCommand<object?>(OnNodeChecked);
            ClearSelectionCommand = new DelegateCommand(() =>
            {
                SelectedNode = null;
                SearchText = string.Empty;
                UncheckAll(Nodes);
                CheckedSummary = "Check the categories to validate";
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
            set
            {
                if (SetProperty(ref _searchText, value))
                    ExpandToMatch(value);
            }
        }

        public string CheckedSummary
        {
            get => _checkedSummary;
            set => SetProperty(ref _checkedSummary, value);
        }

        public DelegateCommand<object?> NodeCheckedCommand { get; }
        public DelegateCommand ClearSelectionCommand { get; }

        // Round-21 F21-UXW-04: the search box expands every branch containing a match;
        // the tree itself is not filtered, so checked state stays untouched.
        private void ExpandToMatch(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return;

            foreach (var node in Nodes)
                ExpandToMatch(node, query.Trim());
        }

        private static bool ExpandToMatch(DemoTreeNode node, string query)
        {
            var matches = node.Name.Contains(query, StringComparison.OrdinalIgnoreCase);
            foreach (var child in node.Children)
                matches = ExpandToMatch(child, query) || matches;
            if (matches)
                node.IsExpanded = true;
            return matches;
        }

        private static void UncheckAll(IEnumerable<DemoTreeNode> nodes)
        {
            foreach (var node in nodes)
            {
                UncheckAll(node.Children);
                node.IsChecked = false;
            }
        }

        private void OnNodeChecked(object? parameter)
        {
            if (parameter is not DemoTreeNode node)
                return;

            var state = node.IsChecked switch
            {
                true => "on",
                false => "off",
                null => "partial"
            };

            CheckedSummary = node.Counter is null
                ? $"«{node.Name}» {state}"
                : $"{node.Name}: {state} · elements: {node.Counter}";
        }
    }
}
