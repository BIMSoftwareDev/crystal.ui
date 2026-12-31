using System.Collections;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Vertical navigation rail: a narrow <c>SideNavigation</c> whose items are <c>FirstLevelNavigationItem</c> entries shown as icons.</summary>
    public class NavigationRail : SideNavigation
    {
        // Round-23 F23-ARCH-06: synthesized-name state lives in the base class
        // (internal _side* members); the rail delegates to it instead of duplicating it.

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

            // Prune rail subscriptions/names for items the replacement dropped (round-13
            // F13-CMP-07): removed items must not stay subscribed (or referenced) for the
            // control's lifetime.
            var currentItems = new HashSet<INavigationItem>(navigationItems);
            foreach (var observed in _sideObservedItems.ToList())
            {
                if (!currentItems.Contains(observed))
                {
                    if (observed is INotifyPropertyChanged notifyingItem)
                    {
                        notifyingItem.PropertyChanged -= OnSideItemPropertyChanged;
                    }

                    _sideObservedItems.Remove(observed);
                }
            }

            // Positional generic names embed the item count, so a changed set re-synthesizes
            // every name on the apply pass below instead of keeping stale numbering.
            _sideSynthesizedItems.Clear();

            TrackItems(new List<INavigationItem>(navigationItems));

            foreach (var navigationItem in navigationItems)
            {
                if (!navigationItem.IsSelectable && navigationItem.IsSelected)
                {
                    navigationItem.IsSelected = false;
                }
            }

            // Same preset adoption as the base class (round-14 F14-CMP-03): a SelectedItem
            // bound before Items must survive InitItems instead of being replaced by the
            // first IsSelected item (or cleared) on every collection change.
            INavigationItem? adopted = null;
            if (SelectedItem is { IsSelectable: true } preset &&
                navigationItems.Any(item => ReferenceEquals(item, preset)))
            {
                preset.IsSelected = true;
                adopted = preset;
            }

            var previousSelection = SelectedItem;
            SelectedItem = adopted ?? navigationItems.FirstOrDefault(item => item.IsSelectable && item.IsSelected);
            if (SelectedItem is null && previousSelection is not null)
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: clearing the NavigationRail selection '{previousSelection.GetType().Name}' because it is not a selectable item in the current items.");
            }

            HookSideContainers();
            // Manual call required (round-25 F25-ARCH-06): this InitItems override never
            // calls base, so the base class's own pass at its InitItems end never runs
            // for the rail; skipping this line silently loses synthesized a11y names.
            ApplySynthesizedSideNames();
        }

        /// <summary>Detaches the rail's item subscriptions with the control (round-12 F12-CMP-14 follow-up).</summary>
        public NavigationRail()
        {
            Unloaded += OnRailUnloaded;
        }

        private void OnRailUnloaded(object sender, RoutedEventArgs e)
        {
            ClearSideNameSubscriptions();
        }
    }
}
