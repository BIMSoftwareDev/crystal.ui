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
            {
                SetDrawerOpen(dock, true);
                e.Handled = true;
            }
            else if (e.Parameter is null)
            {
                SetAllDrawersOpen(true);
                e.Handled = true;
            }
            else
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: DrawerHost open command ignored the unrecognized dock parameter '{e.Parameter}'.");
            }
        }

        private void CloseDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
            {
                SetDrawerOpen(dock, false);
                e.Handled = true;
            }
            else if (e.Parameter is null)
            {
                SetAllDrawersOpen(false);
                e.Handled = true;
            }
            else
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: DrawerHost close command ignored the unrecognized dock parameter '{e.Parameter}'.");
            }
        }

        private void ToggleDrawerHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Handled)
                return;

            if (TryResolveDock(e.Parameter, out var dock))
            {
                SetDrawerOpen(dock, !IsDrawerOpen(dock));
                e.Handled = true;
            }
            else if (e.Parameter is null)
            {
                SetAllDrawersOpen(!IsAnyDrawerOpen);
                e.Handled = true;
            }
            else
            {
                System.Diagnostics.Trace.TraceWarning($"Crystal.UI: DrawerHost toggle command ignored the unrecognized dock parameter '{e.Parameter}'.");
            }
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
            // Defined values only (round-15 F15-CMP-09): an arbitrary cast such as
            // (Dock)999 used to flow into SetDrawerOpen and throw out of the command.
            if (parameter is Dock directDock && Enum.IsDefined(typeof(Dock), directDock))
            {
                dock = directDock;
                return true;
            }

            // Names only: numeric text ("999", "0") and flags combinations
            // ("Left,Top") parse through Enum.TryParse into undefined or unintended
            // Dock values, so match against the declared names instead.
            if (parameter is string dockText)
            {
                foreach (var name in Enum.GetNames(typeof(Dock)))
                {
                    if (string.Equals(dockText.Trim(), name, StringComparison.OrdinalIgnoreCase))
                    {
                        dock = (Dock)Enum.Parse(typeof(Dock), name);
                        return true;
                    }
                }
            }

            dock = default;
            return false;
        }

        #endregion Command handlers
    }
}
