using System.Reflection;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    internal static class SelectorAutomationPeerExtensions
    {
        private static readonly MethodInfo? _raiseSelectionEventsMethodInfo
            = typeof(SelectorAutomationPeer).GetMethod("RaiseSelectionEvents", BindingFlags.NonPublic | BindingFlags.Instance);

        internal static void RaiseSelectionEvents(this SelectorAutomationPeer selectorAutomationPeer, SelectionChangedEventArgs e)
        {
            _raiseSelectionEventsMethodInfo?.Invoke(selectorAutomationPeer, [e]);
        }
    }
}