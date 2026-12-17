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
    public partial class PopupBox : ContentControl
    {
        #region Keyboard & Focus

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
                SetCurrentValue(IsPopupOpenProperty, !IsPopupOpen);
                e.Handled = true;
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

        protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnIsKeyboardFocusWithinChanged(e);

            if (IsPopupOpen && !IsKeyboardFocusWithin && !StaysOpen)
            {
                // Не закрываем, если фокус перешёл внутрь самого визуального дерева открытого попапа
                if (_popup?.IsKeyboardFocusWithin == true)
                    return;

                Close();
            }
        }

        #endregion Keyboard & Focus

        #region Mouse Hover & Click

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

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            if (PopupMode is PopupBoxPopupMode.MouseOverEager or PopupBoxPopupMode.MouseOver)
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

                if (ToggleCheckedContentCommand?.CanExecute(ToggleCheckedContentCommandParameter) == true)
                    ToggleCheckedContentCommand.Execute(ToggleCheckedContentCommandParameter);
            }

            Close();
            if (ReferenceEquals(Mouse.Captured, this))
                Mouse.Capture(null);

            e.Handled = true;
        }

        #endregion Mouse Hover & Click

    }
}
