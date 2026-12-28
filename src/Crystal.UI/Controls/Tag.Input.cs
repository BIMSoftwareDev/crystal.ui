using Crystal.UI.Theming;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;


namespace Crystal.UI.Controls
{
    /// <summary>Represents a compact label that can carry a color, a size and, optionally, an interactive, checkable and closable behaviour.</summary>
    public partial class Tag : ContentControl, ICommandSource
    {
        #region Input & Action Handling

        /// <summary>Closes the tag: when the close command can execute, raises the <c>Closing</c> event, executes the close command and collapses the tag when it should collapse on close.</summary>
        /// <remarks>The <c>Closed</c> event is raised only when the close took effect (the command executed or the tag collapsed); a no-op close raises no Closed event (round-15 F15-CMP-07). Programmatic <c>Close()</c> is intentionally not gated by <c>ShowCloseButton</c>: that flag governs the visible affordance and the keyboard/command path, while <c>Close()</c> is the programmatic dismissal API.</remarks>
        public void Close()
        {
            if (!IsEnabled)
                return;

            var command = CloseButtonCommand;
            var parameter = CloseButtonCommandParameter;

            // The refusal pre-check runs before Closing (round-15 F15-CMP-07, aligned
            // with TabAssist): a command that cannot execute means no close is in
            // progress, so Closing handlers must not observe one.
            if (command is not null)
            {
                bool canExecute;
                try
                {
                    canExecute = command is RoutedCommand routedCommand
                        ? routedCommand.CanExecute(parameter, this)
                        : command.CanExecute(parameter);
                }
                catch (Exception ex)
                {
                    // A throwing CanExecute is traced and treated as a refusal
                    // (round-18 F18-CMP-01): Closing must not observe a close that
                    // never started, and Close() must not throw.
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a Tag close command CanExecute threw: {ex}");
                    return;
                }

                if (!canExecute)
                    return;
            }

            var closingArgs = new TagClosingEventArgs(ClosingEvent, this);
            try
            {
                RaiseEvent(closingArgs);
            }
            catch (Exception ex)
            {
                Trace.TraceError($"Crystal.UI: a Tag Closing handler threw: {ex}");
            }

            if (closingArgs.Cancel)
                return;

            var commandExecuted = false;
            if (command is not null)
            {
                // A throwing close command is traced and does not count as executed
                // (round-16 F16-CMP-01): the collapse below still applies, and Closed
                // is raised only when the close actually took effect.
                try
                {
                    if (command is RoutedCommand routed)
                        routed.Execute(parameter, this);
                    else
                        command.Execute(parameter);

                    commandExecuted = true;
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: a Tag close command threw: {ex}");
                }
            }

            var collapsed = false;
            if (AutoCollapseOnClose)
            {
                SetCurrentValue(VisibilityProperty, Visibility.Collapsed);
                collapsed = true;
            }

            // Closed means closed (F15-CMP-07): with neither a command nor a collapse,
            // Close() changes nothing and must not report a dismissal that never happened.
            if (commandExecuted || collapsed)
            {
                try
                {
                    RaiseEvent(new RoutedEventArgs(ClosedEvent, this));
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: a Tag Closed handler threw: {ex}");
                }
            }
        }

        /// <summary>Runs the same click path as Space/Enter for the automation peer's Invoke pattern (round-21 F21-CMP-03).</summary>
        internal void RaiseClickFromAutomationPeer()
        {
            IsPressed = false;
            OnClick();
        }

        /// <summary>Raises the <c>Click</c> event, toggles the selected state of a checkable tag and executes the command of the tag.</summary>
        protected virtual void OnClick()
        {
            if (IsCheckable)
                SetCurrentValue(IsSelectedProperty, BooleanBoxes.Box(!IsSelected));

            // Fault isolation (round-17 F17-CMP-03): a throwing Click handler is
            // traced and the command below still executes; a throwing command is
            // traced the same way (the round-16 close-path rule, extended to clicks).
            try
            {
                RaiseEvent(new RoutedEventArgs(ClickEvent, this));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Crystal.UI: a Tag Click handler threw: {ex}");
            }

            var command = Command;
            if (command is not null)
            {
                try
                {
                    var parameter = CommandParameter;
                    var target = CommandTarget ?? this;

                    if (command is RoutedCommand routed)
                    {
                        if (routed.CanExecute(parameter, target))
                            routed.Execute(parameter, target);
                    }
                    else if (command.CanExecute(parameter))
                    {
                        command.Execute(parameter);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a Tag command threw: {ex}");
                }
            }
        }

        /// <summary>Captures the mouse and shows the pressed state when the interactive and enabled tag is pressed outside a nested button or text box.</summary>
        /// <param name="e">The event data of the left mouse button press.</param>
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);

            if (e.Handled || !IsInteractive || !IsEnabled)
                return;

            if (IsFromNestedInteractiveElement(e.OriginalSource as DependencyObject))
                return;

            if (Focusable)
                Focus();

            CaptureMouse();
            if (IsMouseCaptured)
                IsPressed = true;

            e.Handled = true;
        }

        /// <summary>Updates the pressed state while the left button is held, depending on whether the pointer is still over the tag.</summary>
        /// <param name="e">The event data of the mouse movement.</param>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!IsMouseCaptured || e.LeftButton != MouseButtonState.Pressed)
                return;

            var pos = e.GetPosition(this);
            IsPressed = pos.X >= 0 && pos.Y >= 0 && pos.X <= RenderSize.Width && pos.Y <= RenderSize.Height;
        }

        /// <summary>Releases the mouse capture and raises the click when the button was released over the interactive and enabled tag.</summary>
        /// <param name="e">The event data of the left mouse button release.</param>
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);

            if (!IsMouseCaptured)
                return;

            var shouldClick = IsPressed;
            ReleaseMouseCapture();
            IsPressed = false;
            e.Handled = true;

            if (shouldClick && IsInteractive && IsEnabled)
                OnClick();
        }

        /// <summary>Resets the pressed state when the tag loses the mouse capture.</summary>
        /// <param name="e">The event data of the lost mouse capture.</param>
        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            IsPressed = false;
        }

        /// <summary>Handles the space and enter keys by clicking an interactive tag, and delete and back by closing a tag that shows its close button.</summary>
        /// <param name="e">The event data of the key press.</param>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Handled || !IsEnabled)
                return;

            if ((e.KeyboardDevice.Modifiers & (ModifierKeys.Alt | ModifierKeys.Control)) != ModifierKeys.None)
                return;

            if (IsInteractive && e.Key is Key.Space or Key.Enter)
            {
                // Round-20 F20-CMP-03: a held Space/Enter repeats key-downs; clicking on
                // every repeat storm-toggles a checkable tag and re-executes its command.
                if (!e.IsRepeat)
                {
                    IsPressed = false;
                    OnClick();
                }

                e.Handled = true;
            }
            else if (ShowCloseButton && e.Key is Key.Delete or Key.Back)
            {
                // Round-21 F21-CMP-02: mirror the Space/Enter repeat guard above; a
                // held Delete/Back otherwise re-fires the closing pipeline per tick.
                if (!e.IsRepeat)
                {
                    Close();
                }

                e.Handled = true;
            }
        }

        private static void OnDismissCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is not Tag { ShowCloseButton: true, IsEnabled: true } tag)
            {
                e.CanExecute = false;
            }
            else
            {
                var cmd = tag.CloseButtonCommand;
                var param = tag.CloseButtonCommandParameter;
                try
                {
                    e.CanExecute = cmd is null ||
                                   (cmd is RoutedCommand routed ? routed.CanExecute(param, tag) : cmd.CanExecute(param));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a Tag close command CanExecute threw: {ex}");
                    e.CanExecute = false;
                }
            }

            e.Handled = true;
        }

        private static void OnDismissExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is Tag tag)
            {
                tag.Close();
                e.Handled = true;
            }
        }

        private bool IsFromNestedInteractiveElement(DependencyObject? source)
        {
            var current = source;
            while (current is not null && !ReferenceEquals(current, this))
            {
                if (current is ButtonBase or TextBoxBase)
                    return true;

                current = current is Visual or Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        /// <summary>Creates the automation peer that exposes the tag to accessibility tools.</summary>
        protected override AutomationPeer OnCreateAutomationPeer() => new TagAutomationPeer(this);

        #endregion Input & Action Handling

    }
}
