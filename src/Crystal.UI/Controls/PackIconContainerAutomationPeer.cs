using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Automation peer of a <c>PackIconContainer</c>: reports it to accessibility tools as an image; an unnamed container is decorative and stays out of the control tree.</summary>
    public sealed class PackIconContainerAutomationPeer(PackIconContainer owner) : FrameworkElementAutomationPeer(owner)
    {
        /// <summary>Returns the class name <c>PackIconContainer</c>.</summary>
        protected override string GetClassNameCore() => nameof(PackIconContainer);

        /// <summary>Returns <c>Image</c> as the automation control type.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        /// <summary>Returns <c>false</c>: the icon container is not a content element of its own.</summary>
        protected override bool IsContentElementCore() => false;

        /// <summary>Returns true only when an explicit automation name is set (round-19 F19-A11Y-01: decorative by default).</summary>
        protected override bool IsControlElementCore() => !string.IsNullOrEmpty(base.GetNameCore());

        /// <summary>Returns the explicitly set automation name, or an empty name when none is set: an unnamed decorative container never announces its English kind identifier.</summary>
        protected override string GetNameCore() => base.GetNameCore() ?? string.Empty;
    }
}
