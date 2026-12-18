using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;


namespace Crystal.UI.Controls
{
    /// <summary>
    /// UI Automation Peer for <see cref="Divider"/> (role <see cref="AutomationControlType.Separator"/>).
    /// </summary>
    public sealed class DividerAutomationPeer : FrameworkElementAutomationPeer
    {
        public DividerAutomationPeer(Divider owner) : base(owner)
        {
        }

        private Divider DividerOwner => (Divider)Owner;

        protected override string GetClassNameCore() => nameof(Divider);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Separator;

        protected override bool IsContentElementCore() => DividerOwner.HasHeader;

        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            return DividerOwner.Header?.ToString() ?? string.Empty;
        }
    }
}
