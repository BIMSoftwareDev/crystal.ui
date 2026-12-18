using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Exposes an <c>Actionbar</c> to UI automation clients as a tool bar control.
    /// </summary>
    public class ActionbarAutomationPeer(Actionbar owner) : FrameworkElementAutomationPeer(owner)
    {
        /// <summary>
        /// Reports the automation control type of the action bar: <c>AutomationControlType.ToolBar</c>.
        /// </summary>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ToolBar;

        /// <summary>
        /// Reports the class name of the action bar to automation clients.
        /// </summary>
        protected override string GetClassNameCore() => nameof(Actionbar);
    }
}
