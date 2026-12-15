using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public class CrystalTabControlAutomationPeer(CrystalTabControl owner) : TabControlAutomationPeer(owner)
    {
        protected override ItemAutomationPeer CreateItemAutomationPeer(object item)
            => new TabItemExAutomationPeer(item, this);
    }

    public class TabItemExAutomationPeer(object owner, TabControlAutomationPeer tabControlAutomationPeer)
        : TabItemAutomationPeer(owner, tabControlAutomationPeer)
    {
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