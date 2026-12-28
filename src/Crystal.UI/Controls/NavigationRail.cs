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
        private ItemsControl? _railHookedControl;

        private readonly HashSet<INavigationItem> _railObservedItems = [];

        // Items whose toggle currently carries a rail-synthesized automation name, keyed by
        // item (round-13 F13-CMP-07/F13-A11Y-01): keying by toggle stranded stale names when
        // containers recycled or icons changed underneath a toggle.
        private readonly HashSet<INavigationItem> _railSynthesizedItems = [];

        private bool _railRetryScheduled;

        // Advanced on every unload (round-19 F19-ARCH-04): a scheduled retry
        // captures the generation and applies only if no unload intervened.
        private int _railRetryGeneration;

        // Bounded synthesized-name retry (round-15 F15-CMP-15): generations can lag
        // layout, but polling Background forever for a toggle that never realizes
        // (detached host, virtualized-away container) must stop and trace once.
        private const int MaxRailNameRetries = 25;

        private int _railRetryCount;

        private bool _railRetryTracedMissingToggle;

        // Names this rail applied itself, so authored toggle names are respected
        // (round-15 F15-CMP-16) while rail-applied names may be superseded.
        private ConditionalWeakTable<ToggleButton, string> _railAppliedNames = new();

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
            foreach (var observed in _railObservedItems.ToList())
            {
                if (!currentItems.Contains(observed))
                {
                    if (observed is INotifyPropertyChanged notifyingItem)
                    {
                        notifyingItem.PropertyChanged -= OnRailItemPropertyChanged;
                    }

                    _railObservedItems.Remove(observed);
                }
            }

            // Positional generic names embed the item count, so a changed set re-synthesizes
            // every name on the apply pass below instead of keeping stale numbering.
            _railSynthesizedItems.Clear();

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

            HookRailContainers();
            ApplySynthesizedRailNames();
        }

        private void HookRailContainers()
        {
            // Track the hooked control instance (round-14 F14-CMP-04): a re-template swaps
            // the items control, and the generator subscription must move to the new control
            // or synthesized names never re-apply for the new template.
            var control = NavigationItemsControl;
            if (control is null || ReferenceEquals(control, _railHookedControl))
            {
                return;
            }

            if (_railHookedControl is not null)
            {
                _railHookedControl.ItemContainerGenerator.StatusChanged -= OnRailContainersStatusChanged;
            }

            _railHookedControl = control;
            control.ItemContainerGenerator.StatusChanged += OnRailContainersStatusChanged;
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

            var items = NavigationItemsControl.Items;
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] is not FirstLevelNavigationItem navigationItem)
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
                    if (!_railRetryScheduled && _railRetryCount < MaxRailNameRetries && NavigationItemsControl is not null)
                    {
                        _railRetryScheduled = true;
                        _railRetryCount++;
                        var retryGeneration = _railRetryGeneration;
                        NavigationItemsControl.Dispatcher.BeginInvoke(
                            System.Windows.Threading.DispatcherPriority.Background,
                            new Action(() =>
                            {
                                _railRetryScheduled = false;

                                // Round-19 F19-ARCH-04: a retry queued before an unload
                                // (generation advanced) must not re-observe items.
                                if (retryGeneration == _railRetryGeneration)
                                {
                                    ApplySynthesizedRailNames();
                                }
                            }));
                    }
                    else if (!_railRetryScheduled && !_railRetryTracedMissingToggle)
                    {
                        _railRetryTracedMissingToggle = true;
                        System.Diagnostics.Trace.TraceWarning("Crystal.UI: a NavigationRail toggle stayed unrealized after the bounded synthesized-name retries; its name is applied on the next items/property change instead of polling forever (round-15 F15-CMP-15).");
                    }

                    continue;
                }

                // A realized toggle ends the retry streak for this generation pass.
                _railRetryCount = 0;

                if (_railObservedItems.Add(navigationItem) && navigationItem is INotifyPropertyChanged notifying)
                {
                    notifying.PropertyChanged += OnRailItemPropertyChanged;
                }

                if (!string.IsNullOrWhiteSpace(navigationItem.Label))
                {
                    // A real label supersedes any synthesized name (round-13 F13-CMP-07):
                    // forget the synthesis so clearing the label later re-synthesizes.
                    // An authored toggle name the rail did not apply wins over the label
                    // (round-15 F15-CMP-16): consumer-authored names are never overwritten.
                    _railSynthesizedItems.Remove(navigationItem);
                    var currentName = AutomationProperties.GetName(toggle);
                    var appliedByRail = _railAppliedNames.TryGetValue(toggle, out var appliedLabel)
                                        && string.Equals(appliedLabel, currentName, StringComparison.Ordinal);
                    if (!string.IsNullOrWhiteSpace(currentName) && !appliedByRail)
                    {
                        continue;
                    }

                    if (currentName != navigationItem.Label)
                    {
                        AutomationProperties.SetName(toggle, navigationItem.Label);
                        _railAppliedNames.Remove(toggle);
                        _railAppliedNames.Add(toggle, navigationItem.Label);
                    }

                    continue;
                }

                if (_railSynthesizedItems.Contains(navigationItem))
                {
                    continue;
                }

                // Always yields a name (round-13 F13-A11Y-01): an authored shape (string icon,
                // named element/descendant) wins, otherwise the localized positional generic
                // name \u2014 a rail toggle is never left unnamed.
                // Respect an authored toggle name the rail did not apply (round-15
                // F15-CMP-16): synthesized names never overwrite consumer-authored names.
                var existingName = AutomationProperties.GetName(toggle);
                var railApplied = _railAppliedNames.TryGetValue(toggle, out var appliedSynthesized)
                                  && string.Equals(appliedSynthesized, existingName, StringComparison.Ordinal);
                if (!string.IsNullOrWhiteSpace(existingName) && !railApplied)
                {
                    _railSynthesizedItems.Add(navigationItem);
                    continue;
                }

                var synthesizedName = SynthesizeRailItemName(navigationItem, toggle, i, items.Count);
                // Deterministic against binding timing (round-12 F12-CMP-12 follow-up):
                // the template's {Binding Label} would re-push its null over a plain
                // SetName whenever it (re)evaluates, so the synthesized name replaces the
                // binding; later Label/Icon changes re-apply through OnRailItemPropertyChanged.
                System.Windows.Data.BindingOperations.ClearBinding(toggle, AutomationProperties.NameProperty);
                AutomationProperties.SetName(toggle, synthesizedName);
                _railAppliedNames.Remove(toggle);
                _railAppliedNames.Add(toggle, synthesizedName);
                _railSynthesizedItems.Add(navigationItem);
            }
        }

        private void OnRailItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == nameof(NavigationItem.Label))
            {
                ApplySynthesizedRailNames();
            }
            else if (e.PropertyName == nameof(NavigationItem.Icon) || e.PropertyName == nameof(NavigationItem.IconTemplate))
            {
                // An icon swap must re-synthesize (round-13 F13-CMP-07/F13-A11Y-01): forget the
                // previous synthesized name first, otherwise the pass skips this item as done.
                // The realized toggle content can lag the model change by a layout pass, so a
                // second pass on Background re-synthesizes once the new content is in place.
                if (sender is INavigationItem changedItem)
                {
                    _railSynthesizedItems.Remove(changedItem);
                    ApplySynthesizedRailNames();
                    var itemToResynthesize = changedItem;
                    var retryGeneration = _railRetryGeneration;
                    Dispatcher.BeginInvoke(
                        System.Windows.Threading.DispatcherPriority.Background,
                        new Action(() =>
                        {
                            // Round-20 F20-ARCH-01: an unload before this drains advances
                            // the generation; re-applying would re-subscribe the rail to
                            // long-lived items and root this discarded rail.
                            if (retryGeneration != _railRetryGeneration)
                            {
                                return;
                            }

                            _railSynthesizedItems.Remove(itemToResynthesize);
                            ApplySynthesizedRailNames();
                        }));
                }
                else
                {
                    ApplySynthesizedRailNames();
                }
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
            _railSynthesizedItems.Clear();
            _railAppliedNames = new ConditionalWeakTable<ToggleButton, string>();
            _railRetryCount = 0;
            _railRetryScheduled = false;
            _railRetryGeneration++;
            _railRetryTracedMissingToggle = false;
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
        /// Synthesized rail name precedence: an authored string icon or a named icon element,
        /// then any realized descendant's own automation name, otherwise the localized
        /// positional generic name ("Navigation item {0} of {1}", round-13 F13-A11Y-01).
        /// Enum/PackIcon kind identifiers are CLR names, not localized text, so they
        /// deliberately fall through to the generic name instead of being announced verbatim.
        /// </summary>
        private static string SynthesizeRailItemName(FirstLevelNavigationItem item, ToggleButton toggle, int index, int count)
        {
            // Authored model shapes first (deterministic, independent of how fully the toggle
            // template has realized its icon presenter yet), then the realized descendants
            // (which cover the IconTemplate-only shape).
            var fromModel = item.Icon switch
            {
                string text when !string.IsNullOrWhiteSpace(text) => text,
                FrameworkElement element when !string.IsNullOrWhiteSpace(AutomationProperties.GetName(element)) => AutomationProperties.GetName(element),
                _ => null,
            };
            if (fromModel is not null)
            {
                return fromModel;
            }

            if (FindNamedDescendant(toggle) is { } namedDescendant)
            {
                return namedDescendant;
            }

            return string.Format(CultureInfo.CurrentCulture, CrystalStrings.NavigationRailItem, index + 1, count);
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
