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
        /// <summary>Initializes a new instance of the <c>DividerAutomationPeer</c> class for the given divider.</summary>
        /// <param name="owner">The divider that the peer exposes to automation.</param>
        public DividerAutomationPeer(Divider owner) : base(owner)
        {
        }

        private Divider DividerOwner => (Divider)Owner;

        /// <summary>Returns the class name reported to UI automation: <c>Divider</c>.</summary>
        protected override string GetClassNameCore() => nameof(Divider);

        /// <summary>Returns <c>Separator</c> as the automation control type of the divider.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Separator;

        /// <summary>Reports the divider as a content element only when it has a header to read.</summary>
        protected override bool IsContentElementCore() => DividerOwner.HasHeader;

        /// <summary>Returns the automation name of the divider: the explicit name, or the text of its header.</summary>
        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            // Round-23 F23-A11Y-04: only a string header is the divider's name. An
            // element header keeps its own peer/text for assistive tech; echoing its
            // CLR type name here would announce the type instead of the header.
            return DividerOwner.Header switch
            {
                string text => text,
                FrameworkElement element => System.Windows.Automation.AutomationProperties.GetName(element) ?? string.Empty,
                _ => string.Empty,
            };
        }
    }
}
