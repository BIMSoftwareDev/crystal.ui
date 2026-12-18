using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Automation peer of a <c>PackIconContainer</c>: reports it to accessibility tools as an image named after its icon.</summary>
    public sealed class PackIconContainerAutomationPeer(PackIconContainer owner) : FrameworkElementAutomationPeer(owner)
    {
        private PackIconContainer ContainerOwner => (PackIconContainer)Owner;

        /// <summary>Returns the class name <c>PackIconContainer</c>.</summary>
        protected override string GetClassNameCore() => nameof(PackIconContainer);

        /// <summary>Returns <c>Image</c> as the automation control type.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        /// <summary>Returns <c>false</c>: the icon container is not a content element of its own.</summary>
        protected override bool IsContentElementCore() => false;

        /// <summary>Returns the automation name of the container: the explicit name when one is set, the name of its icon kind otherwise.</summary>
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
