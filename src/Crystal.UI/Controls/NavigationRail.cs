using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Vertical navigation rail: a narrow <c>SideNavigation</c> whose items are <c>FirstLevelNavigationItem</c> entries shown as icons.</summary>
    public class NavigationRail : SideNavigation
    {
        private bool _railContainerHooked;

        // Items already traced as unnameable, so container regeneration does not spam the trace.
        private readonly HashSet<INavigationItem> _unnamedRailItems = [];

        private readonly HashSet<INavigationItem> _railObservedItems = [];

        private readonly HashSet<ToggleButton> _railSynthesizedToggles = [];

        private bool _railRetryScheduled;

        /// <summary>
        /// Fills the items control with the given first level navigation items, tracks their
        /// <c>IsSelected</c> writes like <c>SideNavigation</c> does (round-12 F12-CMP-01) and
        /// restores the selection. Entries that are not <c>FirstLevelNavigationItem</c>
        /// (including <c>null</c>) are skipped with a trace warning instead of throwing
        /// (round-12 F12-CMP-14): a shared items list with a stray header must degrade, not
        /// crash on load.
        /// </summary>
        /// <param name="values">The first level navigation items to fill the control with.</param>
        protected override void InitItems(IList? values)
        {
            if (NavigationItemsControl == null)
                return;

            var navigationItems = new List<FirstLevelNavigationItem>();

            if (values != null)
            {
                foreach (var item in values)
                {
                    if (item is FirstLevelNavigationItem navigationItem)
                    {
                        navigationItems.Add(navigationItem);
                    }
                    else
                    {
                        System.Diagnostics.Trace.TraceWarning(
                            $"Crystal.UI: NavigationRail skipped an item that is not a FirstLevelNavigationItem ({item?.GetType().FullName ?? "null"}).");
                    }
                }
            }

            NavigationItemsControl.ItemsSource = navigationItems;
            TrackItems(new List<INavigationItem>(navigationItems));

            foreach (var navigationItem in navigationItems)
            {
                if (!navigationItem.IsSelectable && navigationItem.IsSelected)
                {
                    navigationItem.IsSelected = false;
                }
            }

            SelectedItem = navigationItems.FirstOrDefault(item => item.IsSelectable && item.IsSelected);

            HookRailContainers();
            ApplySynthesizedRailNames();
        }

        private void HookRailContainers()
        {
            if (_railContainerHooked || NavigationItemsControl is null)
            {
                return;
            }

            _railContainerHooked = true;
            NavigationItemsControl.ItemContainerGenerator.StatusChanged += OnRailContainersStatusChanged;
        }

        private void OnRailContainersStatusChanged(object? sender, EventArgs e)
        {
            if (NavigationItemsControl?.ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
            {
                ApplySynthesizedRailNames();
            }
        }

        // Names a rail toggle that has no Label without mutating the item (round-12
        // F12-A11Y-01/F12-CMP-14): the synthesized name is applied to the realized toggle's
        // automation name only when the toggle would otherwise be unnamed (empty Label
        // binding result), so the same item instance keeps its real Label for other hosts.
        private void ApplySynthesizedRailNames()
        {
            if (NavigationItemsControl is null)
            {
                return;
            }

            foreach (var item in NavigationItemsControl.Items)
            {
                if (item is not FirstLevelNavigationItem navigationItem)
                {
                    continue;
                }

                var toggle = FindRailToggle(navigationItem);
                if (toggle is null)
                {
                    // The container exists but its content (the toggle) may not be realized
                    // yet at generation time: retry once when the dispatcher drains past
                    // layout, instead of waiting for a Loaded event a detached toggle
                    // never gets.
                    if (!_railRetryScheduled && NavigationItemsControl is not null)
                    {
                        _railRetryScheduled = true;
                        NavigationItemsControl.Dispatcher.BeginInvoke(
                            System.Windows.Threading.DispatcherPriority.Background,
                            new Action(() =>
                            {
                                _railRetryScheduled = false;
                                ApplySynthesizedRailNames();
                            }));
                    }

                    continue;
                }

                if (_railObservedItems.Add(navigationItem) && navigationItem is INotifyPropertyChanged notifying)
                {
                    notifying.PropertyChanged += OnRailItemPropertyChanged;
                }

                if (!string.IsNullOrWhiteSpace(navigationItem.Label))
                {
                    if (AutomationProperties.GetName(toggle) != navigationItem.Label)
                    {
                        AutomationProperties.SetName(toggle, navigationItem.Label);
                    }

                    continue;
                }

                if (_railSynthesizedToggles.Contains(toggle))
                {
                    continue;
                }

                var synthesizedName = SynthesizeRailItemName(navigationItem, toggle);
                if (synthesizedName is not null)
                {
                    // Deterministic against binding timing (round-12 F12-CMP-12 follow-up):
                    // the template's {Binding Label} would re-push its null over a plain
                    // SetName whenever it (re)evaluates, so the synthesized name replaces the
                    // binding; later Label changes re-apply through OnRailItemPropertyChanged.
                    System.Windows.Data.BindingOperations.ClearBinding(toggle, AutomationProperties.NameProperty);
                    AutomationProperties.SetName(toggle, synthesizedName);
                    _railSynthesizedToggles.Add(toggle);
                }
                else if (_unnamedRailItems.Add(navigationItem))
                {
                    System.Diagnostics.Trace.TraceWarning(
                        $"Crystal.UI: Navigation rail item '{navigationItem.GetType().Name}' has no Label and no icon to synthesize an automation name from; the rail toggle will be unnamed. Set Label explicitly.");
                }
            }
        }

        private void OnRailItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == nameof(NavigationItem.Label))
            {
                ApplySynthesizedRailNames();
            }
        }

        /// <summary>Detaches the rail's item subscriptions with the control (round-12 F12-CMP-14 follow-up).</summary>
        public NavigationRail()
        {
            Unloaded += OnRailUnloaded;
        }

        private void OnRailUnloaded(object sender, RoutedEventArgs e)
        {
            foreach (var item in _railObservedItems)
            {
                if (item is INotifyPropertyChanged notifying)
                {
                    notifying.PropertyChanged -= OnRailItemPropertyChanged;
                }
            }

            _railObservedItems.Clear();
            _railSynthesizedToggles.Clear();
            _unnamedRailItems.Clear();
        }

        private ToggleButton? FindRailToggle(FirstLevelNavigationItem item)
        {
            if (NavigationItemsControl?.ItemContainerGenerator.ContainerFromItem(item) is not DependencyObject container)
            {
                return null;
            }

            return container as ToggleButton ?? FindDescendant<ToggleButton>(container);
        }

        /// <summary>
        /// Synthesized rail name precedence: a realized pack icon's kind (covers
        /// IconTemplate-only items), then any realized descendant's own automation name, then
        /// the item <c>Icon</c> shapes that carry a real name. Meaningless fallbacks (type
        /// names, a literal "Image") are deliberately NOT used: an unnameable item returns
        /// <c>null</c> and stays unnamed (traced once by the caller).
        /// </summary>
        private static string? SynthesizeRailItemName(FirstLevelNavigationItem item, ToggleButton toggle)
        {
            // Model-icon shapes first (deterministic, independent of how fully the toggle
            // template has realized its icon presenter yet), then the realized descendants
            // (which cover the IconTemplate-only shape).
            var fromModel = item.Icon switch
            {
                PackIconKind kind when kind != PackIconKind.None => kind.ToString(),
                PackIcon icon when icon.Kind != PackIconKind.None => icon.Kind.ToString(),
                string text when !string.IsNullOrWhiteSpace(text) => text,
                FrameworkElement element when !string.IsNullOrWhiteSpace(AutomationProperties.GetName(element)) => AutomationProperties.GetName(element),
                _ => null,
            };
            if (fromModel is not null)
            {
                return fromModel;
            }

            if (FindDescendant<PackIcon>(toggle) is { Kind: not PackIconKind.None } packIcon)
            {
                return packIcon.Kind.ToString();
            }

            return FindNamedDescendant(toggle);
        }

        private static string? FindNamedDescendant(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is FrameworkElement element && !string.IsNullOrWhiteSpace(AutomationProperties.GetName(element)))
                {
                    return AutomationProperties.GetName(element);
                }

                if (FindNamedDescendant(child) is { } nested)
                {
                    return nested;
                }
            }

            return null;
        }

        private static T? FindDescendant<T>(DependencyObject root)
            where T : DependencyObject
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T match)
                {
                    return match;
                }

                if (FindDescendant<T>(child) is { } nested)
                {
                    return nested;
                }
            }

            return null;
        }
    }
}
