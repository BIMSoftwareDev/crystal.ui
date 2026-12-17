using Crystal.UI.Theming;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;


namespace Crystal.UI.Controls
{
    public partial class Tag : ContentControl, ICommandSource
    {
        #region Input & Action Handling

        public void Close()
        {
            if (!IsEnabled)
                return;

            var closingArgs = new TagClosingEventArgs(ClosingEvent, this);
            RaiseEvent(closingArgs);

            if (closingArgs.Cancel)
                return;

            var command = CloseButtonCommand;
            var parameter = CloseButtonCommandParameter;
            if (command is not null)
            {
                if (command is RoutedCommand routed)
                {
                    if (!routed.CanExecute(parameter, this))
                        return;

                    routed.Execute(parameter, this);
                }
                else
                {
                    if (!command.CanExecute(parameter))
                        return;

                    command.Execute(parameter);
                }
            }

            if (AutoCollapseOnClose)
                SetCurrentValue(VisibilityProperty, Visibility.Collapsed);

            RaiseEvent(new RoutedEventArgs(ClosedEvent, this));
        }

        protected virtual void OnClick()
        {
            if (IsCheckable)
                SetCurrentValue(IsSelectedProperty, BooleanBoxes.Box(!IsSelected));

            RaiseEvent(new RoutedEventArgs(ClickEvent, this));

            var command = Command;
            if (command is not null)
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
        }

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

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!IsMouseCaptured || e.LeftButton != MouseButtonState.Pressed)
                return;

            var pos = e.GetPosition(this);
            IsPressed = pos.X >= 0 && pos.Y >= 0 && pos.X <= RenderSize.Width && pos.Y <= RenderSize.Height;
        }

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

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            IsPressed = false;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Handled || !IsEnabled)
                return;

            if ((e.KeyboardDevice.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
                return;

            if (IsInteractive && e.Key is Key.Space or Key.Enter)
            {
                IsPressed = false;
                OnClick();
                e.Handled = true;
            }
            else if (ShowCloseButton && e.Key is Key.Delete or Key.Back)
            {
                Close();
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
                e.CanExecute = cmd is null ||
                               (cmd is RoutedCommand routed ? routed.CanExecute(param, tag) : cmd.CanExecute(param));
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

        protected override AutomationPeer OnCreateAutomationPeer() => new TagAutomationPeer(this);

        #endregion Input & Action Handling

    }
}
