using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Crystal.UI.Controls
{
    public sealed class PackIconAutomationPeer(PackIcon owner) : FrameworkElementAutomationPeer(owner)
    {
        private PackIcon IconOwner => (PackIcon)Owner;

        protected override string GetClassNameCore() => nameof(PackIcon);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        protected override bool IsContentElementCore() => false;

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
