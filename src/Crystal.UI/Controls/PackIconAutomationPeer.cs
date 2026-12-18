using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    /// <summary>Exposes a <c>PackIcon</c> to accessibility tools as an image named after the icon it shows.</summary>
    public sealed class PackIconAutomationPeer(PackIcon owner) : FrameworkElementAutomationPeer(owner)
    {
        private PackIcon IconOwner => (PackIcon)Owner;

        /// <summary>Returns the class name reported for the icon to accessibility tools.</summary>
        protected override string GetClassNameCore() => nameof(PackIcon);

        /// <summary>Returns the automation control type of the icon, which is an image.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        /// <summary>Returns false, because the icon is not exposed as a content element of the automation tree.</summary>
        protected override bool IsContentElementCore() => false;

        /// <summary>Returns the automation name of the icon: the explicitly set name, or the name of the icon kind it shows.</summary>
        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            return IconOwner.Kind == PackIconKind.None
                ? string.Empty
                : IconOwner.Kind.ToString();
        }
    }
}
