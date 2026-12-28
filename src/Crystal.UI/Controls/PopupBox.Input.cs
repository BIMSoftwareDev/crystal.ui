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
    /// <summary>
    /// Control that shows a popup next to a toggle button; this part handles keyboard and mouse input for it.
    /// </summary>
    public partial class PopupBox : ContentControl
    {
        #region Keyboard & Focus

        /// <summary>
        /// Closes the popup on Escape and toggles it on F4 or on a system key combined with the down or up arrow.
        /// </summary>
        /// <param name="e">The event data of the key press.</param>
        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
            if (e.Handled)
                return;

            if (e.Key == Key.Escape && IsPopupOpen)
            {
                CloseAndRestoreFocus();
                e.Handled = true;
            }
            else if ((e.Key == Key.F4 || (e.Key == Key.System && e.SystemKey is Key.Down or Key.Up)) && IsEnabled)
            {
                // Round-21 F21-CMP-01: a held F4/Alt+Arrow repeats key-downs; toggling
                // on every repeat storm-toggles the popup at the OS repeat rate.
                if (!e.IsRepeat)
                {
                    SetCurrentValue(IsPopupOpenProperty, !IsPopupOpen);
                }

                e.Handled = true;
            }
        }

        // Round-20 F20-CMP-02: closes the popup when the control is disabled while
        // open (wired through OverrideMetadata in the PopupBox static constructor;
        // UIElement has no OnIsEnabledChanged virtual).
        private static void OnPopupBoxIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PopupBox popupBox && !popupBox.IsEnabled && popupBox.IsPopupOpen)
            {
                popupBox.SetCurrentValue(IsPopupOpenProperty, false);
            }
        }

        private void PopupOnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && IsPopupOpen)
            {
                CloseAndRestoreFocus();
                e.Handled = true;
            }
        }

        private void CloseAndRestoreFocus()
        {
            var restoreFocus = IsKeyboardFocusWithin || (_popup?.IsKeyboardFocusWithin ?? false);
            Close();

            if (restoreFocus && _toggleButton is { Focusable: true, IsEnabled: true })
                _toggleButton.Focus();
        }

        /// <summary>
        /// Closes the popup when keyboard focus leaves the control, unless <c>StaysOpen</c> is set or focus moved into the popup itself.
        /// </summary>
        /// <param name="e">The event data of the property change.</param>
        protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnIsKeyboardFocusWithinChanged(e);

            if (IsPopupOpen && !IsKeyboardFocusWithin && !StaysOpen)
            {
                // Do not close if focus moved inside the visual tree of the open popup itself
                if (_popup?.IsKeyboardFocusWithin == true)
                    return;

                Close();
            }
        }

        #endregion Keyboard & Focus

        #region Mouse Hover & Click

        /// <summary>
        /// Opens the popup when the pointer enters the control while the popup mode is <c>MouseOver</c> or <c>MouseOverEager</c>, ignoring a pointer that only grazes the edge.
        /// </summary>
        /// <param name="e">The event data of the mouse enter event.</param>
        protected override void OnMouseEnter(MouseEventArgs e)
        {
            if (IsEnabled && IsLoaded
                && PopupMode is PopupBoxPopupMode.MouseOverEager or PopupBoxPopupMode.MouseOver)
            {
                if (_popupContentControl is not null && PresentationSource.FromVisual(_popupContentControl) is not null)
                {
                    var popupScreenPoint = _popupContentControl.PointToScreen(default);
                    popupScreenPoint.Offset(-_popupContentControl.Margin.Left, -_popupContentControl.Margin.Top);
                    var expectedPopupScreenPoint = PointToScreen(_popupPointFromLastRequest);

                    if (Math.Abs(popupScreenPoint.X - expectedPopupScreenPoint.X) > ActualWidth / 3d
                        || Math.Abs(popupScreenPoint.Y - expectedPopupScreenPoint.Y) > ActualHeight / 3d)
                    {
                        base.OnMouseEnter(e);
                        return;
                    }
                }

                SetCurrentValue(IsPopupOpenProperty, true);
            }

            base.OnMouseEnter(e);
        }

        /// <summary>
        /// Closes the popup when the pointer leaves the control while the popup mode is <c>MouseOver</c> or <c>MouseOverEager</c>.
        /// </summary>
        /// <param name="e">The event data of the mouse leave event.</param>
        protected override void OnMouseLeave(MouseEventArgs e)
        {
            // A release issued by SyncPopupMouseCapture during a mode switch
            // re-evaluates the hover state with the pointer elsewhere; that
            // synthetic leave must not close the popup (round-19 F19-CMP-03).
            if (!_isSyncingMouseCapture
                && (PopupMode is PopupBoxPopupMode.MouseOverEager or PopupBoxPopupMode.MouseOver))
                Close();

            base.OnMouseLeave(e);
        }

        private void ToggleButtonOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (PopupMode == PopupBoxPopupMode.Click || !IsPopupOpen)
                return;

            if (ToggleCheckedContent is not null)
            {
                OnToggleCheckedContentClick();

                // Fault isolation (round-18 F18-CMP-02): a throwing command is
                // traced and the popup still closes below with capture released.
                try
                {
                    if (ToggleCheckedContentCommand?.CanExecute(ToggleCheckedContentCommandParameter) == true)
                        ToggleCheckedContentCommand.Execute(ToggleCheckedContentCommandParameter);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a PopupBox toggle-checked-content command threw: {ex}");
                }
            }

            Close();
            if (ReferenceEquals(Mouse.Captured, this))
                Mouse.Capture(null);

            e.Handled = true;
        }

        #endregion Mouse Hover & Click

    }
}
