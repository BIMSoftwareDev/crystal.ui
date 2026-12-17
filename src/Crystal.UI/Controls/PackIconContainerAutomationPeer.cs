using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public sealed class PackIconContainerAutomationPeer(PackIconContainer owner) : FrameworkElementAutomationPeer(owner)
    {
        private PackIconContainer ContainerOwner => (PackIconContainer)Owner;

        protected override string GetClassNameCore() => nameof(PackIconContainer);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        protected override bool IsContentElementCore() => false;

        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            return ContainerOwner.Kind == PackIconKind.None
                ? string.Empty
                : ContainerOwner.Kind.ToString();
        }
    }
}
