using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;


namespace Crystal.UI.Controls
{
    /// <summary>Represents a button that opens a popup with arbitrary content next to it.</summary>
    public partial class PopupBox : ContentControl
    {
        #region Mouse Capture & Outside Click Handling

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr GetCapture();

        private static object CoerceToolTipIsEnabled(DependencyObject d, object value)
            => ((PopupBox)d).IsPopupOpen ? false : value;

        private static bool IsValidCornerRadius(object value)
            => value is double d && d >= 0d && !double.IsPositiveInfinity(d);

        private static void OnLostMouseCapture(object sender, MouseEventArgs e)
        {
            if (sender is not PopupBox popupBox || !popupBox.IsPopupOpen || ReferenceEquals(Mouse.Captured, popupBox))
                return;

            // An intentional release from SyncPopupMouseCapture (mode switch or
            // close) is not an outside click (round-19 F19-CMP-03).
            if (popupBox._isSyncingMouseCapture)
                return;

            var captured = Mouse.Captured as DependencyObject;

            if (ReferenceEquals(e.OriginalSource, popupBox))
            {
                if (captured is null || !popupBox.IsElementInsidePopupOrSelf(captured))
                    popupBox.Close();

                return;
            }

            if (popupBox.IsElementInsidePopupOrSelf(e.OriginalSource as DependencyObject))
            {
                // A child inside the popup released capture — give the SubTree capture back to PopupBox
                if (popupBox.IsPopupOpen && captured is null && GetCapture() == IntPtr.Zero)
                {
                    Mouse.Capture(popupBox, CaptureMode.SubTree);
                    e.Handled = true;
                }
            }
            else if (popupBox.StaysOpen && popupBox.IsPopupOpen)
            {
                if (captured is null && GetCapture() == IntPtr.Zero)
                {
                    Mouse.Capture(popupBox, CaptureMode.SubTree);
                    e.Handled = true;
                }
            }
            else
            {
                popupBox.Close();
            }
        }

        private static void OnMouseButtonDown(object sender, MouseButtonEventArgs e)
        {
            var popupBox = (PopupBox)sender;

            // Click outside the popup with an active SubTree capture: OriginalSource is the PopupBox itself
            if (ReferenceEquals(Mouse.Captured, popupBox) && ReferenceEquals(e.OriginalSource, popupBox))
            {
                popupBox.Close();
                e.Handled = true;
                return;
            }

            // Do not intercept clicks inside the popup content (so TextBox, CheckBox, ScrollBar etc. keep working)
            if (popupBox._popup?.Child is { } popupChild && IsVisualDescendantOf(e.OriginalSource as DependencyObject, popupChild))
                return;

            if (!popupBox.IsKeyboardFocusWithin && popupBox.Focusable)
                popupBox.Focus();
        }

        /// <summary>Closes the open popup when the left button is released over a button inside its content, and lets the click pass through to the content otherwise.</summary>
        /// <param name="e">The event data of the left mouse button release.</param>
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (IsPopupOpen && !StaysOpen && _popup?.Child is { } popupChild)
            {
                var source = e.OriginalSource as DependencyObject;

                // Close the menu only on a click on a command/button inside the popup (ignoring scrollbars and empty padding)
                if (IsVisualDescendantOf(source, popupChild)
                    && !IsInsideScrollBarOrThumb(source)
                    && FindVisualAncestor<ButtonBase>(source) is not null)
                {
                    Close();
                    e.Handled = true;
                    return;
                }
            }

            base.OnMouseLeftButtonUp(e);
        }

        private bool IsElementInsidePopupOrSelf(DependencyObject? element)
        {
            if (element is null)
                return false;

            if (IsVisualDescendantOf(element, this))
                return true;

            return _popup?.Child is { } popupChild && IsVisualDescendantOf(element, popupChild);
        }

        private static bool IsInsideScrollBarOrThumb(DependencyObject? element)
            => FindVisualAncestor<ScrollBar>(element) is not null || FindVisualAncestor<Thumb>(element) is not null;

        private static T? FindVisualAncestor<T>(DependencyObject? current) where T : DependencyObject
        {
            while (current is not null)
            {
                if (current is T match)
                    return match;

                current = current is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        private static bool IsVisualDescendantOf(DependencyObject? node, DependencyObject? ancestor)
        {
            if (node is null || ancestor is null)
                return false;

            var current = node;
            while (current is not null)
            {
                if (ReferenceEquals(current, ancestor))
                    return true;

                current = current is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        #endregion Mouse Capture & Outside Click Handling

    }
}
