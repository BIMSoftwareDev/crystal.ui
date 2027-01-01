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
        // Round-23 F23-ARCH-06: synthesized-name state lives in the base class;
        // the rail delegates to it through the internal PruneSideSubscriptions /
        // AdoptPresetSelection helpers over the base's private _side* state
        // (round-27 F27-ARCH-05) through the base InitItemsCore template
        // (round-28 F28-ARCH-06).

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
            InitItemsCore(values, static item =>
            {
                if (item is FirstLevelNavigationItem navigationItem)
                {
                    return navigationItem;
                }

                System.Diagnostics.Trace.TraceWarning(
                            $"Crystal.UI: NavigationRail skipped an item that is not a FirstLevelNavigationItem ({item?.GetType().FullName ?? "null"}).");
                return null;
            });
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
