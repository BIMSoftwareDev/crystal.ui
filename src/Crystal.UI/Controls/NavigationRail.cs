using System.Collections;
using System.Collections.Generic;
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

        private readonly HashSet<ToggleButton> _railNameHookedToggles = [];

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
                    continue;
                }

                // The Label binding can re-push (null) after generation-time application;
                // re-apply on Loaded and once more at Background priority, when bindings
                // have settled (Loaded may never fire for a detached toggle).
                if (_railNameHookedToggles.Add(toggle))
                {
                    toggle.Loaded += OnRailToggleLoaded;
                    toggle.Dispatcher.BeginInvoke(
                        System.Windows.Threading.DispatcherPriority.Background,
                        new Action(ApplySynthesizedRailNames));
                }

                if (!string.IsNullOrWhiteSpace(AutomationProperties.GetName(toggle)))
                {
                    continue;
                }

                var synthesizedName = SynthesizeRailItemName(navigationItem, toggle);
                if (synthesizedName is not null)
                {
                    AutomationProperties.SetName(toggle, synthesizedName);
                }
                else if (_unnamedRailItems.Add(navigationItem))
                {
                    System.Diagnostics.Trace.TraceWarning(
                        $"Crystal.UI: Navigation rail item '{navigationItem.GetType().Name}' has no Label and no icon to synthesize an automation name from; the rail toggle will be unnamed. Set Label explicitly.");
                }
            }
        }

        private void OnRailToggleLoaded(object sender, RoutedEventArgs e) => ApplySynthesizedRailNames();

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
