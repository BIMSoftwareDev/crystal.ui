using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Host that shows drawers at the edges of a window or a region, with a scrim, modal and persistent open modes and a shared set of commands.
    /// </summary>
    public partial class DrawerHost : ContentControl
    {
        #region Command handlers

        private void OpenDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
                SetDrawerOpen(dock, true);
            else if (e.Parameter is null)
                SetAllDrawersOpen(true);

            e.Handled = true;
        }

        private void CloseDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
                SetDrawerOpen(dock, false);
            else if (e.Parameter is null)
                SetAllDrawersOpen(false);

            e.Handled = true;
        }

        private void ToggleDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
                SetDrawerOpen(dock, !IsDrawerOpen(dock));
            else if (e.Parameter is null)
                SetAllDrawersOpen(!IsAnyDrawerOpen);

            e.Handled = true;
        }

        private void SetDrawerOpen(Dock dock, bool value)
        {
            var property = dock switch
            {
                Dock.Left => IsLeftDrawerOpenProperty,
                Dock.Top => IsTopDrawerOpenProperty,
                Dock.Right => IsRightDrawerOpenProperty,
                Dock.Bottom => IsBottomDrawerOpenProperty,
                _ => throw new ArgumentOutOfRangeException(nameof(dock), dock, null)
            };

            SetCurrentValue(property, value);
        }

        private void SetAllDrawersOpen(bool value)
        {
            try
            {
                _lockZIndexes = true;
                SetCurrentValue(IsLeftDrawerOpenProperty, value);
                SetCurrentValue(IsTopDrawerOpenProperty, value);
                SetCurrentValue(IsRightDrawerOpenProperty, value);
                SetCurrentValue(IsBottomDrawerOpenProperty, value);
            }
            finally
            {
                _lockZIndexes = false;
                if (value)
                    RefreshZIndexes();
            }
        }

        private static bool TryResolveDock(object? parameter, out Dock dock)
        {
            if (parameter is Dock directDock)
            {
                dock = directDock;
                return true;
            }

            if (parameter is string dockText && Enum.TryParse(dockText, ignoreCase: true, out dock))
                return true;

            dock = default;
            return false;
        }

        #endregion Command handlers
    }
}
