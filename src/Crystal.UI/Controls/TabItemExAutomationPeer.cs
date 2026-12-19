using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Automation peer of a <c>CrystalTabControl</c> that creates the peers of its tab items.
    /// </summary>
    public class CrystalTabControlAutomationPeer(CrystalTabControl owner) : TabControlAutomationPeer(owner)
    {
        /// <summary>Creates the tab item peer that also exposes the children of the cached tab content.</summary>
        /// <param name="item">The tab item for which the item automation peer is created.</param>
        protected override ItemAutomationPeer CreateItemAutomationPeer(object item)
            => new TabItemExAutomationPeer(item, this);
    }

    /// <summary>
    /// Automation peer of one tab item: adds the children of the selected tab content to the automation tree
    /// when the tab control caches its content.
    /// </summary>
    public class TabItemExAutomationPeer(object owner, TabControlAutomationPeer tabControlAutomationPeer)
        : TabItemAutomationPeer(owner, tabControlAutomationPeer)
    {
        /// <summary>Returns the automation children of the tab header together with the children of the selected tab content.</summary>
        protected override List<AutomationPeer>? GetChildrenCore()
        {
            var headerChildren = base.GetChildrenCore();

            if (ItemsControlAutomationPeer?.Owner is not CrystalTabControl { IsContentCached: true } parentTabControl)
                return headerChildren;

            if (GetWrapper(parentTabControl) is not TabItem { IsSelected: true } tabItem)
                return headerChildren;

            var contentHost = parentTabControl.FindChildContentPresenter(tabItem.Content, tabItem);
            if (contentHost is null)
                return headerChildren;

            var contentHostPeer = new FrameworkElementAutomationPeer(contentHost);
            var contentChildren = contentHostPeer.GetChildren();
            if (contentChildren is null || contentChildren.Count == 0)
                return headerChildren;

            if (headerChildren is null)
                return contentChildren;

            headerChildren.AddRange(contentChildren);
            return headerChildren;
        }

        private UIElement? GetWrapper(CrystalTabControl owner)
        {
            if (Item is UIElement element && ReferenceEquals(ItemsControl.ItemsControlFromItemContainer(element), owner))
                return element;

            return owner.ItemContainerGenerator.ContainerFromItem(Item) as UIElement;
        }
    }
}