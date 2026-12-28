using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// The shared focus-restore contract of the modal hosts (round-20 F20-CMP-04 /
    /// F20-A11Y-03): focus returns only to an element that is still visible, enabled
    /// and focusable at dispatch time; a removed, hidden or disabled element falls
    /// back to the host instead of a bare focus call on a dead element. Callers
    /// revalidate inside their dispatched lambda, never only at schedule time.
    /// </summary>
    internal static class FocusRestoreHelper
    {
        internal static bool TryRestoreFocus(object? target, UIElement fallback)
        {
            if (target is UIElement { IsVisible: true, IsEnabled: true, Focusable: true } uiElement
                && uiElement.Focus())
            {
                return true;
            }

            return fallback.Focus();
        }
    }
}
