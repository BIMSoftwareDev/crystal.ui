using System.Collections;

namespace Crystal.UI.Controls
{
    /// <summary>Vertical navigation rail: a narrow <c>SideNavigation</c> whose items are <c>FirstLevelNavigationItem</c> entries shown as icons.</summary>
    public class NavigationRail : SideNavigation
    {
        /// <summary>
        /// Fills the items control with the given first level navigation items and restores the selection,
        /// throwing a <c>NotSupportedException</c> for any other item type.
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
                        throw new NotSupportedException($"Not supported item type {item?.GetType().FullName ?? "null"}");
                    }
                }
            }

            foreach (var navigationItem in navigationItems)
            {
                EnsureRailItemName(navigationItem);
            }

            NavigationItemsControl.ItemsSource = navigationItems;

            var selectedItem = navigationItems.FirstOrDefault(item => item.IsSelected);
            if (selectedItem != null)
            {
                if (SelectedItem != selectedItem)
                {
                    SelectedItem = selectedItem;
                }
            }
            else
            {
                SelectedItem = null;
            }
        }

        /// <summary>
        /// Names a rail item for accessibility when it has no label: rail items show only their
        /// icon, so an empty <c>Label</c> would surface as an unnamed toggle button. The name is
        /// synthesized from the icon (kind name, element automation name or type name) and stored as the label (rail items render no label
        /// text), with a trace warning so consumers still set an explicit label.
        /// </summary>
        private static void EnsureRailItemName(FirstLevelNavigationItem item)
        {
            if (!string.IsNullOrWhiteSpace(item.Label))
            {
                return;
            }

            string? synthesizedName = item.Icon switch
            {
                PackIconKind kind when kind != PackIconKind.None => kind.ToString(),
                PackIcon packIcon when packIcon.Kind != PackIconKind.None => packIcon.Kind.ToString(),
                string text when !string.IsNullOrWhiteSpace(text) => text,
                System.Windows.FrameworkElement element => System.Windows.Automation.AutomationProperties.GetName(element) is { } elementName && !string.IsNullOrWhiteSpace(elementName)
                    ? elementName
                    : element.GetType().Name,
                System.Windows.Media.ImageSource => "Image",
                _ => null,
            };

            if (synthesizedName != null)
            {
                System.Diagnostics.Trace.TraceWarning(
                    $"Navigation rail item '{item.GetType().Name}' has no Label; its automation name was synthesized from its icon ('{synthesizedName}'). Set Label explicitly for a stable user-facing name.");
                item.Label = synthesizedName;
            }
            else
            {
                System.Diagnostics.Trace.TraceWarning(
                    $"Navigation rail item '{item.GetType().Name}' has no Label and no icon to synthesize an automation name from; the rail toggle will be unnamed. Set Label explicitly.");
            }
        }
    }
}