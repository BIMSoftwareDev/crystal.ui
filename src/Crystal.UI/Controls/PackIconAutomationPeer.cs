using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    /// <summary>Exposes a <c>PackIcon</c> to accessibility tools as an image; an unnamed icon is decorative and stays out of the control tree.</summary>
    public sealed class PackIconAutomationPeer(PackIcon owner) : FrameworkElementAutomationPeer(owner)
    {
        /// <summary>Returns the class name reported for the icon to accessibility tools.</summary>
        protected override string GetClassNameCore() => nameof(PackIcon);

        /// <summary>Returns the automation control type of the icon, which is an image.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        /// <summary>Returns false, because the icon is not exposed as a content element of the automation tree.</summary>
        protected override bool IsContentElementCore() => false;

        /// <summary>Returns true only when an explicit automation name is set (round-19 F19-A11Y-01: decorative by default).</summary>
        protected override bool IsControlElementCore() => !string.IsNullOrEmpty(base.GetNameCore());

        /// <summary>Returns the explicitly set automation name, or an empty name when none is set: an unnamed decorative icon never announces its English kind identifier.</summary>
        protected override string GetNameCore() => base.GetNameCore() ?? string.Empty;
    }
}
